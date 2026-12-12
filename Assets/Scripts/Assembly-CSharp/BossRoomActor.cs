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
	public const string DisplayName = "Mage";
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

	public static void Attach(Character character, bool isBoss)
	{
		GameObject root = character.controlledObject;
		BossRoomActor view = root.GetComponent<BossRoomActor>();
		if (!view) view = root.AddComponent<BossRoomActor>();
		view.actor = character;
		view.boss = isBoss;
		view.state = null;
		view.castUntil = 0;
		view.alternate = false;
		if (!view.visual) view.Build(isBoss ? "boss" : "mage");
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
		visual.localScale = Vector3.one * (boss ? 1.14f : 0.72f);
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
		cast = ability.IndexOf("freeze", StringComparison.OrdinalIgnoreCase) >= 0 ? "skill2 freeze" : "skill3 fireblast";
		castUntil = Time.time + 1.25f;
	}

	private string CurrentClip()
	{
		if (actor.health <= 0) return boss ? "defeat start" : "hitreact minor";
		if (actor.controller.isInHurtState) return boss ? "hitreact critical" : "hitreact minor";
		if (Time.time < castUntil) return cast;
		if (actor.controller.isAttacking)
		{
			if (boss && state != "attack1" && state != "leap attack") alternate = !alternate;
			return alternate ? "leap attack" : "attack1";
		}
		return actor.controller.isMoving ? "run" : "idle";
	}

	private void LateUpdate()
	{
		if (actor == null || actor.controller == null || !visual) return;
		if (Time.frameCount % 15 == 0) HideOriginal();
		foreach (Renderer r in original) if (r && r.enabled) r.enabled = false;
		visual.rotation = Quaternion.Euler(0, actor.controller.facing == FacingType.Left ? 142f : 34f, 0);
		visual.position = actor.position + Vector3.up * (actor.mountedHealth > 0 ? 0.65f : 0f);
		string next = CurrentClip();
		if (next != state)
		{
			state = next;
			started = Time.time;
		}
		short[][] frames = model.clips[state];
		float tick = (Time.time - started) * 15f;
		if (state == "run" || state == "idle") tick %= frames.Length - 1;
		else tick = Mathf.Min(tick, frames.Length - 1);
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

	private void OnDestroy()
	{
		foreach (Mesh mesh in meshes) if (mesh) Destroy(mesh);
	}
}
