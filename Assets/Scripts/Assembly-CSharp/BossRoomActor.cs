using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Vertex clips sampled at 15 Hz from Unity Boss Room CharacterSet.fbx.
// Gameplay, collision, animation delivery events and health bars stay on the original controller.
public sealed class BossRoomActor : MonoBehaviour
{
	public const string HeroId = "HeroBossRoomMage";
	public const string BossId = "ImpBoss";
	internal static bool IsImp(string id) => id == BossId || id == "MonsterAlly_" + BossId;
	public const string RogueId = "HeroRogueHooded";
	public static bool IsGuest(string id) => id == HeroId || id == RogueId;
	public static string HeroName(string id) => id == RogueId ? "Rogue Hooded" : "Mage";
	public static string HeroDescription(string id) => id == RogueId
		? "ROGUE HOODED: Twin blades and a frost crossbow. Uses shared skills."
		: "MAGE: Calls lightning down on enemies. Uses shared skills.";
	public static Texture2D HeroBadge(string id) => id == RogueId ? LoadBadge(2, "rogueBadge") : Badge(false);
	public static Texture2D WyvernBadge() => LoadBadge(3, "wyvernBadge");
	private bool rogue;
	internal bool SuppressAnimationShake
	{
		get
		{
			return boss;
		}
	}

	// Mesh slots and vertex indices in the packed CharacterSet clips.
	private const int Staff = 7;
	private const int Crossbow = 7;
	private const int CrossbowTip = 1042;

	// The first 36 vertices are the turquoise crystal, not the wood above it.
	private Vector3 CrystalCenter()
	{
		Vector3 sum = Vector3.zero;
		for (int i = 0; i < 36; i++) sum += buffers[Staff][i];
		return visual.TransformPoint(sum / 36f);
	}

	public Vector3 BoltOrigin => VisualPoint(Crossbow, CrossbowTip);
	private const int LeftHammer = 9;
	private const int RightHammer = 11;
	private const int HammerTip = 371;
	private const string Folder = "BossRoom/";

	private sealed class Part
	{
		public string texture;
		public Vector2[] uv;
		public int[] triangles;
	}

	private sealed class Model
	{
		public Part[] parts;
		public Dictionary<string, short[][]> clips = new Dictionary<string, short[][]>();

		public Model(string name)
		{
			using (BinaryReader reader = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>(Folder + name).bytes)))
			{
				parts = new Part[reader.ReadInt32()];
				int coordinates = 0;
				for (int i = 0; i < parts.Length; i++)
				{
					Part part = parts[i] = new Part();
					part.texture = reader.ReadString();
					part.uv = new Vector2[reader.ReadInt32()];
					coordinates += part.uv.Length * 3;
					for (int j = 0; j < part.uv.Length; j++)
						part.uv[j] = new Vector2(reader.ReadSingle(), reader.ReadSingle());
					int count = reader.ReadInt32();
					part.triangles = new int[count * 2];
					for (int j = 0; j < count; j++)
						part.triangles[j] = part.triangles[count * 2 - j - 1] = reader.ReadUInt16();
				}
				int clipCount = reader.ReadInt32();
				for (int i = 0; i < clipCount; i++)
				{
					string key = reader.ReadString();
					short[][] frames = new short[reader.ReadInt32()][];
					clips.Add(key, frames);
					for (int f = 0; f < frames.Length; f++)
					{
						frames[f] = new short[coordinates];
						Buffer.BlockCopy(reader.ReadBytes(coordinates * 2), 0, frames[f], 0, coordinates * 2);
					}
				}
			}
		}
	}

	private static readonly Dictionary<string, Model> models = new Dictionary<string, Model>();
	private static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
	private readonly List<Mesh> meshes = new List<Mesh>();
	private readonly List<Vector3[]> buffers = new List<Vector3[]>();
	private readonly List<Renderer> original = new List<Renderer>();
	private Character actor;
	private Transform visual;
	private Model model;
	private bool boss;
	private string state;
	private float started;
	private float castUntil;
	private string cast;
	private bool alternate;
	private bool preview;
	private float contact = float.NegativeInfinity;
	private float bossClock;
	private float bossStart;
	private float bossImpact = float.NegativeInfinity;

	public void BeginSwing()
	{
		alternate = !alternate;
		bossStart = bossClock;
		bossImpact = float.NegativeInfinity;
	}
	private float shotUntil;
	private float released = float.NegativeInfinity;
	private BossRoomEffects swing;
	private BossRoomEffects charge;
	private ParticleSystem comboFlame;
	private RogueAura aura;
	private int consecutiveHits;
	private float lastHit;

	internal void RegisterBoltHit()
	{
		if (!rogue || actor.health <= 0 || !isActiveAndEnabled) return;
		if (Time.time - lastHit >= 2f) ResetCombo();
		lastHit = Time.time;
		if (consecutiveHits >= 30) return;
		if (++consecutiveHits % 10 != 0) return;
		if (!aura)
		{
			aura = new GameObject("Rogue aura").AddComponent<RogueAura>();
			aura.transform.SetParent(transform, false);
		}
		if (!comboFlame) comboFlame = BossRoomEffects.BackFlame(transform);
		aura.Ignite(consecutiveHits / 10, comboFlame);
		PositionFlame();
		if (!comboFlame.isPlaying) comboFlame.Play();
	}

	private void PositionFlame()
	{
		var game = WeakGlobalMonoBehavior<InGameImpl>.Instance;
		if (game) aura.Follow(visual.position, game.gameCamera);
		comboFlame.transform.position = visual.position - Forward * .55f + Vector3.up * .77f;
	}

	private void ResetCombo()
	{
		consecutiveHits = 0;
		if (aura) aura.gameObject.SetActive(false);
		if (comboFlame) comboFlame.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
	}
	private static readonly Texture2D[] badges = new Texture2D[6];
	internal static Texture2D OnmorakiBadge() => LoadBadge(5, "onmorakiBadge");
	public static Texture2D CrossbowBadge() => LoadBadge(4, "rogueCrossbow");

	public static Texture2D Badge(bool isBoss)
	{
		return LoadBadge(isBoss ? 1 : 0, isBoss ? "impBadge" : "mageBadge");
	}

	private static Texture2D LoadBadge(int slot, string name)
	{
		if (!badges[slot])
		{
			Texture2D icon = new Texture2D(2, 2, TextureFormat.RGBA32, false);
			icon.LoadImage(Resources.Load<TextAsset>(Folder + name).bytes);
			icon.name = name;
			badges[slot] = icon;
		}
		return badges[slot];
	}

	public static void Attach(Character character, bool isBoss, bool isRogue = false)
	{
		GameObject root = character.controlledObject;
		BossRoomActor view = root.GetComponent<BossRoomActor>();
		if (!view) view = root.AddComponent<BossRoomActor>();
		view.actor = character;
		view.boss = isBoss;
		view.rogue = isRogue;
		view.preview = !WeakGlobalMonoBehavior<InGameImpl>.Exists;
		view.ResetCombo();
		view.contact = float.NegativeInfinity;
		view.shotUntil = 0f;
		view.state = null;
		view.castUntil = 0;
		view.alternate = false;
		view.lastMelee = null;
		view.lastRanged = null;
		if (!view.visual) view.Build(isBoss ? "boss" : isRogue ? "rogue" : "mage");
		view.visual.localScale = Vector3.one * (isBoss ? (view.preview ? 0.55f : 1.14f) : isRogue ? .94f : .72f);
		view.HideOriginal();
		view.LateUpdate();
	}

	private static Material GetMaterial(string name)
	{
		Material mat;
		if (materials.TryGetValue(name, out mat) && mat && mat.mainTexture) return mat;
		bool face = name.Contains("Eyes") || name.Contains("Mouth");
		Shader shader = Shader.Find(face ? "Sprites/Default" : "Griptonite/Texture/Opaque/Unlit_VCOL");
		if (!shader) shader = Shader.Find("Sprites/Default");
		mat = new Material(shader);
		Texture2D texture = new Texture2D(2, 2);
		texture.LoadImage(Resources.Load<TextAsset>(Folder + name).bytes, true);
		mat.mainTexture = texture;
		materials[name] = mat;
		return mat;
	}

	private void Build(string key)
	{
		if (!models.TryGetValue(key, out model)) models[key] = model = new Model(key);
		visual = new GameObject(key).transform;
		visual.SetParent(transform, false);

		foreach (Part part in model.parts)
		{
			GameObject piece = new GameObject(part.texture);
			piece.transform.SetParent(visual, false);
			Mesh mesh = piece.AddComponent<MeshFilter>().mesh;
			mesh.MarkDynamic();
			Vector3[] buffer = new Vector3[part.uv.Length];
			buffers.Add(buffer);
			meshes.Add(mesh);
			mesh.vertices = buffer;
			mesh.uv = part.uv;
			Color32[] colors = new Color32[buffer.Length];
			for (int i = 0; i < colors.Length; i++) colors[i] = new Color32(255, 255, 255, 255);
			mesh.colors32 = colors;
			mesh.triangles = part.triangles;
			piece.AddComponent<MeshRenderer>().sharedMaterial = GetMaterial(part.texture);
		}
	}

	private void HideOriginal()
	{
		original.Clear();
		foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
		{
			if (r.transform.IsChildOf(visual) || !(r is MeshRenderer || r is SkinnedMeshRenderer)) continue;
			original.Add(r);
			r.enabled = false;
		}
	}

	public void Cast(string ability)
	{
		if (rogue)
		{
			cast = "cast";
			castUntil = Time.time + .9f;
			return;
		}
		cast = ability.IndexOf("freeze", StringComparison.OrdinalIgnoreCase) >= 0 ? "skill2 freeze" : "skill3 fireblast";
		castUntil = Time.time + 1.25f;
		Flash(visual.position + Vector3.up * 0.9f, cast == "skill2 freeze" ? Color.cyan : new Color(1f, 0.42f, 0.08f), 0.85f);
	}

	private string CurrentClip()
	{
		if (preview) return boss ? "run" : "idle";
		if (actor.health <= 0) return boss ? "defeat start" : rogue ? "death" : "hitreact minor";
		if (rogue)
		{
			if (Time.time < shotUntil && !actor.controller.isMoving && actor.controller.currentAnimation != "attack") return "throw";
			if (Time.time - contact < .19f || actor.controller.isAttacking)
				return alternate ? "attack2" : "attack1";
		}
		if (boss && (actor.controller.isAttacking || bossClock - bossImpact < .33f))
			return alternate ? "leap attack" : "attack1";
		if (!boss && Time.time - contact < .33f) return "attack1";
		if (!boss && actor.controller.isMoving) return "run";
		if (Time.time < shotUntil) return "attack1";
		if (actor.controller.isInHurtState && !actor.controller.isAttacking) return boss ? "hitreact critical" : "hitreact minor";
		if (Time.time < castUntil) return cast;
		if (actor.controller.isAttacking) return "attack1";
		return actor.controller.isMoving ? "run" : "idle";
	}

	private void LateUpdate()
	{
		if (actor == null || actor.controller == null || !visual) return;
		// Only hide the original rig and its equipment. Later children include live spell effects.
		HideWeapon(actor.meleeWeaponPrefab);
		HideWeapon(actor.rangedWeaponPrefab);
		foreach (Renderer r in original) if (r && r.enabled) r.enabled = false;
		if (preview)
		{
			visual.localPosition = Vector3.zero;
			visual.rotation = Quaternion.Euler(0, boss ? 205f : 155f, 0);
		}
		else
		{
			visual.rotation = Quaternion.Euler(0, actor.controller.facing == FacingType.Left ? 142f : 34f, 0);
			visual.position = actor.position + Vector3.up * (actor.mountedHealth > 0 ? 0.65f : 0f);
		}
		if (boss && (preview || actor.health <= 0 ||
			(actor.controller.impactPauseTime <= 0 && !actor.controller.animPlayer.paused)))
			bossClock += Time.deltaTime * (preview || actor.health <= 0 ? 1f : actor.controller.speedModifier);
		string next = CurrentClip();
		if (next != state)
		{
			state = next;
			started = boss ? bossClock : Time.time;
		}
		short[][] frames = model.clips[state];
		float tick = ((boss ? bossClock : Time.time) - started) * 15f;
		// Contact is frame 16 for the leap and frame 15 for the standing swing.
		if (boss && (state == "attack1" || state == "leap attack"))
			tick = bossImpact >= bossStart ? (alternate ? 16f : 15f) + (bossClock - bossImpact) * 15f : Mathf.Min(14f, (bossClock - bossStart) * 52.5f);
		if (state == "run" || state == "idle") tick %= frames.Length - 1;
		else tick = Mathf.Min(tick, frames.Length - 1);
		if (rogue && state == "throw")
			tick = released >= started ? 6f + (Time.time - released) * 72f : Mathf.Min(5f, tick * 4.8f);
		if (rogue && (state == "attack1" || state == "attack2"))
			tick = contact >= started ? 8f + (Time.time - contact) * 48f : Mathf.Min(7f, tick * 3.2f);
		tick = Mathf.Clamp(tick, 0, frames.Length - 1);
		if (!boss && state == "attack1" && Time.time < shotUntil)
		{
			// Wind up until delivery, then recover from the forward-pointing pose.
			tick = released >= started ? Mathf.Min(15f, 7f + (Time.time - released) * 15f) : Mathf.Min(5f, tick);
		}
		if (!preview && !boss && state == "run" && actor.controller.walkDirection != actor.controller.facing)
		{
			// Backpedal facing the enemy, then turn and run toward home as the original rig does.
			if (actor.controller.IsRunningBack)
			{
				float turn = 1f;
				if (actor.controller.currentAnimation == "backpedalturn" && actor.controller.animPlayer.actionAnimState != null)
					turn = Mathf.SmoothStep(0, 1, actor.controller.animPlayer.actionAnimState.normalizedTime);
				var home = Quaternion.Euler(0, actor.controller.walkDirection == FacingType.Left ? 142f : 34f, 0);
				visual.rotation = Quaternion.Slerp(visual.rotation, home, turn);
			}
			else tick = frames.Length - 1 - tick;
		}
		ApplyPose(frames, tick);
		if (preview) return;
		if (consecutiveHits > 0)
		{
			if (Time.time - lastHit >= 2f || actor.health <= 0) ResetCombo();
			else if (consecutiveHits >= 10) PositionFlame();
		}
		if (!boss && !rogue)
		{
			if (!charge) charge = BossRoomEffects.Glow(CrystalCenter());
			charge.transform.position = CrystalCenter();
			charge.gameObject.SetActive(actor.health > 0);
			charge.transform.localScale = Vector3.one * (Time.time < shotUntil ? .85f : .5f);
		}
		if (boss && (state == "attack1" || state == "leap attack") && tick < 17f)
		{
			if (!swing) swing = BossRoomEffects.Swing(visual);
			swing.Trace(VisualPoint(LeftHammer, HammerTip), VisualPoint(RightHammer, HammerTip));
		}
		else swing = null;
	}

	private Vector3 VisualPoint(int part, int vertex)
	{
		return visual.TransformPoint(buffers[part][vertex]);
	}

	private void ApplyPose(short[][] frames, float tick)
	{
		int index = (int)tick;
		short[] a = frames[index];
		short[] b = frames[Math.Min(index + 1, frames.Length - 1)];
		float weight = tick - index;
		int offset = 0;
		for (int i = 0; i < meshes.Count; i++)
		{
			Vector3[] vertices = buffers[i];
			for (int j = 0; j < vertices.Length; j++)
			{
				for (int axis = 0; axis < 3; axis++, offset++)
					vertices[j][axis] = Mathf.LerpUnclamped(a[offset], b[offset], weight) / 4096f;
			}
			meshes[i].vertices = vertices;
			meshes[i].RecalculateBounds();
		}
	}

	private GameObject lastMelee;
	private GameObject lastRanged;

	private void HideWeapon(GameObject weapon)
	{
		if (!weapon || weapon == lastMelee || weapon == lastRanged) return;
		if (weapon == actor.meleeWeaponPrefab) lastMelee = weapon;
		else lastRanged = weapon;
		foreach (MeshRenderer renderer in weapon.GetComponentsInChildren<MeshRenderer>(true))
			original.Add(renderer);
	}

	private Vector3 Forward
	{
		get { return actor.controller.facing == FacingType.Left ? Vector3.back : Vector3.forward; }
	}

	public void BeginShot()
	{
		shotUntil = Time.time + (rogue ? .3f : .85f);
		released = float.NegativeInfinity;
		if (rogue) { started = Time.time; return; }
		started = Time.time;
	}

	public void Fire()
	{
		released = Time.time;
		if (rogue)
		{
			state = "throw";
			ApplyPose(model.clips[state], 6f);
			started = released;
			shotUntil = released + .24f;
			return;
		}
		state = "attack1";
		shotUntil = released + 0.52f;
		ApplyPose(model.clips[state], 7f);
		Vector3 origin = CrystalCenter();
		Flash(origin, new Color(0.4f, 0.75f, 1f), 0.48f);
	}

	public void Strike()
	{
		// The donor animation can deliver a pending attack during scene teardown.
		if (!isActiveAndEnabled || !visual || !WeakGlobalMonoBehavior<InGameImpl>.Exists ||
			!WeakGlobalMonoBehavior<InGameImpl>.Instance.gameCamera) return;
		contact = Time.time;
		if (rogue)
		{
			shotUntil = 0;
			started = contact;
			state = alternate ? "attack2" : "attack1";
			PixelSpell.Slash(actor, alternate);
			return;
		}
		if (!boss || bossImpact >= bossStart) return;
		bossImpact = bossClock;
		Vector3 point = visual.position + Forward * 1.52f + Vector3.up * .23f;
		if (alternate && !preview) CameraShaker.RequestShake(point, .65f);
		StartCoroutine(Shockwave(point));
		BossRoomEffects.Fracture(point - Vector3.up * .18f);
		Flash(point, new Color(1f, .55f, .12f), .95f);
	}

	private System.Collections.IEnumerator Shockwave(Vector3 point)
	{
		LineRenderer ring = new GameObject("Imp impact").AddComponent<LineRenderer>();
		Destroy(ring.gameObject, 0.4f);
		ring.sharedMaterial = SparkMaterial;
		ring.loop = true;
		ring.positionCount = 36;
		point.x += 0.97f;
		point.y -= 0.08f;
		for (float elapsed = 0; elapsed < 0.36f && ring; elapsed += Time.deltaTime)
		{
			float fraction = elapsed / 0.36f;
			float radius = Mathf.Lerp(0.16f, 1.32f, fraction);
			ring.startWidth = ring.endWidth = 0.15f * (1f - fraction);
			ring.startColor = ring.endColor = new Color(1f, 0.65f, 0.18f, 1f - fraction);
			for (int i = 0; i < ring.positionCount; i++)
			{
				float angle = i * 2f * Mathf.PI / ring.positionCount;
				ring.SetPosition(i, point + new Vector3(0.48f * Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius);
			}
			yield return null;
		}
	}

	private static Material sparkMaterial;
	internal static Material SparkMaterial
	{
		get
		{
			if (!sparkMaterial) sparkMaterial = new Material(Shader.Find("Sprites/Default"));
			return sparkMaterial;
		}
	}

	private static void Flash(Vector3 point, Color tint, float radius)
	{
		GameObject effect = new GameObject("Boss Room impact");
		effect.transform.position = point;
		ParticleSystem sparks = effect.AddComponent<ParticleSystem>();
		sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
		var main = sparks.main;
		main.loop = false;
		main.startLifetime = new ParticleSystem.MinMaxCurve(0.18f, 0.4f);
		main.startSpeed = new ParticleSystem.MinMaxCurve(radius * 1.5f, radius * 3.6f);
		main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.1f);
		main.startColor = new ParticleSystem.MinMaxGradient(Color.white, tint);
		main.gravityModifier = 0.35f;
		var emission = sparks.emission;
		emission.enabled = false;
		var shape = sparks.shape;
		shape.shapeType = ParticleSystemShapeType.Sphere;
		shape.radius = 0.06f;
		ParticleSystemRenderer renderer = sparks.GetComponent<ParticleSystemRenderer>();
		renderer.sharedMaterial = SparkMaterial;
		renderer.renderMode = ParticleSystemRenderMode.Stretch;
		renderer.lengthScale = 1.8f;
		renderer.velocityScale = 0.055f;
		sparks.Play();
		sparks.Emit(27);
		Destroy(effect, 0.55f);
	}

	private void OnDisable()
	{
		ResetCombo();
		if (charge) Destroy(charge.gameObject);
		if (swing) Destroy(swing.gameObject);
	}

	private void OnDestroy()
	{
		foreach (Mesh mesh in meshes) if (mesh) Destroy(mesh);
	}
}
