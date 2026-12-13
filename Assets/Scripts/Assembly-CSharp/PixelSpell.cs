using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Display the source renderer's transparent 2.5D frames. The time track includes
// its easing and hit stops, so gameplay events use source time, not frame numbers.
public sealed class PixelSpell : MonoBehaviour
{
	public const string Swords = "VanKiemQuyTong";
	public const string Cavalry = "KyBinhMa";
	private const string Thunder = "thunder-strike";
	private const int Fps = 20;
	private sealed class Clip
	{
		public readonly float[] times;
		public readonly Sprite[] sprites;

		public Clip(string name)
		{
			var asset = Resources.Load<TextAsset>("BossRoom/" + name);
			var atlas = new Texture2D(2, 2, TextureFormat.RGBA32, false);
			using (var reader = new BinaryReader(new MemoryStream(asset.bytes)))
			{
				times = new float[reader.ReadInt32()];
				for (int i = 0; i < times.Length; i++) times[i] = reader.ReadSingle();
				atlas.LoadImage(reader.ReadBytes((int)(reader.BaseStream.Length - reader.BaseStream.Position)), true);
			}
			atlas.filterMode = FilterMode.Point;
			atlas.wrapMode = TextureWrapMode.Clamp;
			sprites = new Sprite[times.Length];
			// Match each exported camera's ground projection on both depth layers.
			bool rain = name == "sword-rain" || name == "sword-rain-sky";
			Vector2 pivot = name == Thunder ? new Vector2(.5f, .208f) :
				rain ? new Vector2(.55f, .235f) : new Vector2(.55f, .29f);
			float pixelsPerUnit = name == Thunder ? 23.8f : rain ? 22.8f : 24f;
			int w = atlas.width / 8, h = w * 5 / 8;
			for (int i = 0; i < times.Length; i++)
			{
				Rect rect = new Rect(i % 8 * w, atlas.height - h * (1 + i / 8), w, h);
				sprites[i] = Sprite.Create(atlas, rect, pivot, pixelsPerUnit, 0, SpriteMeshType.FullRect);
			}
		}
	}

	private static readonly Dictionary<string, Clip> clips = new Dictionary<string, Clip>();
	private Clip clip, sky;
	private SpriteRenderer background;
	private Vector3 anchor;
	private SpriteRenderer display;
	private Character caster, target;
	private string kind;
	private float age, damage, direction, center;
	private int delivered, level;
	private Dictionary<Character, int> bladeHits;
	private static readonly object cavalrySlow = new object();

	internal static bool IsShared(string id) => id == Cavalry || id == Swords;
	internal static string Title(string id) => id == Cavalry ? "KY BINH MA" : "VAN KIEM QUY TONG";
	private static float ElectricDamage(int rank) => 50f * Mathf.Pow(1.5f, rank - 3);

	internal static string Description(string id, int rank)
	{
		if (id == Cavalry) return "Ghost riders trample foes. Lv 3+: knockback and 50% slow for 2s.";
		return "40 swords and a giant blade. Lv 3+: shock for " +
			ElectricDamage(Mathf.Max(3, rank)).ToString("0.##") + " damage/s for 3s.";
	}

	private HashSet<Character> struck;

	private static PixelSpell Spawn(Character source, string id, Vector3 point)
	{
		string name = id == Swords ? "sword-rain" : id == Cavalry ? "phantom-cavalry" : Thunder;
		Clip data;
		if (!clips.TryGetValue(name, out data) || !data.sprites[0])
			clips[name] = data = new Clip(name);
		var fx = new GameObject(name).AddComponent<PixelSpell>();
		fx.caster = source;
		fx.kind = id;
		fx.clip = data;
		fx.direction = source.LeftToRight ? 1 : -1;
		fx.center = point.z;
		fx.anchor = point;
		fx.display = fx.gameObject.AddComponent<SpriteRenderer>();
		fx.display.sprite = data.sprites[0];
		fx.display.flipX = fx.direction < 0;
		fx.display.sortingOrder = 8;
		if (id != Thunder)
		{
			string key = name + "-sky";
			if (!clips.TryGetValue(key, out fx.sky) || !fx.sky.sprites[0])
				clips[key] = fx.sky = new Clip(key);
			fx.background = new GameObject(key).AddComponent<SpriteRenderer>();
			fx.background.transform.SetParent(fx.transform, false);
			fx.background.flipX = fx.display.flipX;
			fx.background.sortingOrder = -1;
		}
		return fx;
	}

	public static void Strike(Character source, Character victim, float rangedDamage)
	{
		var fx = Spawn(source, Thunder, GroundPoint(victim));
		fx.target = victim;
		fx.damage = rangedDamage;
	}

	private static Vector3 GroundPoint(Character victim)
	{
		Vector3 point = victim.position;
		var rail = WeakGlobalInstance<RailManager>.Instance;
		if (rail != null) point.y = rail.GetY(point.z);
		return point;
	}

	public static void Execute(Character source, string id)
	{
		var hero = source as Hero;
		if (hero == null || !hero.controlledObject) return;
		var stats = Singleton<AbilitiesDatabase>.Instance[id];
		var handler = new AbilityHandler { schema = stats };
		handler.Activate(hero);
		float distance = stats.AIMaxRange * .5f;
		Character focus = null;
		if (id == Swords)
		{
			var enemies = hero.GetEnemiesAhead(stats.AIMaxRange);
			if (enemies.Count > 0)
			{
				distance = stats.AIMaxRange;
				foreach (var unit in enemies)
				{
					float gap = Mathf.Abs(unit.position.z - hero.position.z);
					if (gap > distance) continue;
					focus = unit;
					distance = gap;
				}
			}
		}
		var fx = Spawn(hero, id, hero.position + Vector3.forward * (hero.LeftToRight ? distance : -distance));
		fx.level = handler.abilityLevel;
		fx.damage = handler.levelDamage;
		fx.target = focus;
		if (id == Cavalry) fx.struck = new HashSet<Character>();
		else fx.bladeHits = new Dictionary<Character, int>();
	}

	private void Update()
	{
		var game = WeakGlobalMonoBehavior<InGameImpl>.Instance;
		age += Time.deltaTime;
		int frame = (int)(age * Fps);
		if (!game || game.gameOver || frame >= clip.times.Length)
		{
			Destroy(gameObject);
			return;
		}
		display.sprite = clip.sprites[frame];
		if (background) background.sprite = sky.sprites[frame];
		float t = clip.times[frame];
		if (kind == Thunder)
		{
			if (target != null && target.controlledObject && target.health > 0)
			{
				if (t < .65f) anchor = GroundPoint(target);
				if (damage > 0 && t >= .22f && delivered == 0)
				{
					delivered++;
					target.RecievedAttack(EAttackType.Arrow, damage, caster);
				}
			}
		}
		else if (caster.controlledObject && caster.health > 0)
		{
			if (kind == Swords) SwordHits(t);
			else CavalryHits(t);
		}
	}

	private void LateUpdate()
	{
		var game = WeakGlobalMonoBehavior<InGameImpl>.Instance;
		if (!game || !game.gameCamera) return;
		Camera cam = game.gameCamera;
		// Preserve projected size and foot position while separating the two depth layers.
		Vector3 screen = cam.WorldToScreenPoint(anchor);
		if (screen.z <= 0) return;
		float depth = screen.z;
		screen.z = Mathf.Max(cam.nearClipPlane + .1f, depth - 2f);
		transform.SetPositionAndRotation(cam.ScreenToWorldPoint(screen), cam.transform.rotation);
		transform.localScale = Vector3.one * (cam.orthographic ? 1 : screen.z / depth);
		if (background)
		{
			float frontDepth = screen.z;
			screen.z = depth + 2f;
			background.transform.position = cam.ScreenToWorldPoint(screen);
			background.transform.localScale = Vector3.one * (cam.orthographic ? 1 : screen.z / frontDepth);
		}
	}

	private void SwordHits(float t)
	{
		// Lock the formation on the first drop, not during the casting windup.
		if (t < 1.42f && target != null && target.controlledObject && target.health > 0)
			center = anchor.z = target.position.z;
		// Source uses 40 small swords followed by a single large blade at 3 s.
		while (delivered < 40 && t >= 1.55f + 1.12f * Mathf.Pow(delivered / 39f, .62f))
		{
			var units = WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRange(center - 1.9f, center + 1.9f, 1 - caster.ownerId);
			if (units.Count > 0)
			{
				var unit = units[delivered % units.Count];
				int count;
				bladeHits.TryGetValue(unit, out count);
				bladeHits[unit] = count + 1;
				unit.RecievedAttack(EAttackType.Slice, damage / 56f, caster);
			}
			delivered++;
		}
		if (t >= 3 && delivered == 40)
		{
			delivered++;
			foreach (var unit in WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRange(center - 1.9f, center + 1.9f, 1 - caster.ownerId))
			{
				// Keep the original 40:16 split on a single target. Each enemy
				// caught in the finisher receives one Cart's total base damage.
				int count;
				bladeHits.TryGetValue(unit, out count);
				unit.RecievedAttack(EAttackType.Slice, damage * (1f - count / 56f), caster);
				if (level >= 3 && unit.health > 0 && !unit.isBase)
					unit.Electrify(caster, ElectricDamage(level));
			}
		}
	}

	private void CavalryHits(float t)
	{
		if (t < 1.25f || t > 2.95f) return;
		// Project the two staggered ranks onto the six-unit combat lane.
		float front = (t - 1.25f) * 3.7f;
		foreach (var unit in WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRange(center - 3, center + 3, 1 - caster.ownerId))
		{
			float distance = (unit.position.z - center) * direction + 3;
			if (distance <= front && distance >= front - 1.5f && struck.Add(unit))
			{
				unit.RecievedAttack(EAttackType.Trample, damage, caster);
				if (level >= 3 && unit.health > 0 && !unit.isBase)
				{
					unit.ApplyBuff(0f, .5f, 2f, cavalrySlow, null, "head_effect");
					unit.TryKnockback(100);
				}
			}
		}
	}

	private static readonly Color Cyan = new Color(0.05f, 0.92f, 1f);
	private static readonly Color Gold = new Color(1f, 0.74f, 0.14f);
	internal static Texture2D CreateIcon(bool cavalry)
	{
		var icon = new Texture2D(128, 128, TextureFormat.RGBA32, false);
		for (int y = 0; y < 128; y++)
		for (int x = 0; x < 128; x++)
		{
			Vector2 p = new Vector2(x - 63.5f, y - 63.5f);
			float r = p.magnitude;
			Color color = r > 62 ? Color.clear : r > 58 ? Gold : Color.Lerp(Cyan, new Color(0.02f, 0.04f, 0.24f), r / 55);
			if (cavalry)
			{
				float spiral = Mathf.Sin(2 * Mathf.Atan2(p.y, p.x) + r * .14f);
				if (r < 58) color = Color.Lerp(new Color(0,.09f,.09f), new Color(.24f,1,.72f), Mathf.SmoothStep(0,1,spiral));
				if (Mathf.Abs(r - 49) < 2 || r < 6) color = Color.white;
			}
			else for (int i = -1; i <= 1; i++)
			{
				float u = Mathf.Abs(p.x - i * (24 + p.y * 0.32f));
				float v = p.y + Mathf.Abs(i) * 10;
				if (v > -21 && v < 52 && u < Mathf.Min(6, (52-v)*0.36f)) color = u < 4 ? Color.white : Cyan;
				if ((v > -26 && v <= -20 && u < 13) || (v > -39 && v <= -26 && u < 3)) color = Gold;
			}
			icon.SetPixel(x, y, color);
		}
		icon.Apply(false, true);
		return icon;
	}
}
