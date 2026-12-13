using UnityEngine;
using System.Collections.Generic;

// One dynamic mesh for the entire cast, including trails and impacts.
public sealed class VanKiemQuyTong : MonoBehaviour
{
	public const string Id = "VanKiemQuyTong";
	private const int RowSize = 7;
	private const float Flight = 0.34f;
	private static readonly Color Cyan = new Color(0.05f, 0.92f, 1f);
	private static readonly Color Gold = new Color(1f, 0.74f, 0.14f);
	private readonly List<Vector3> vertices = new List<Vector3>(640);
	private readonly List<Color> colors = new List<Color>(640);
	private readonly List<int> indices = new List<int>(960);
	private readonly Blade[] blades = new Blade[3 * RowSize];
	private Hero caster;
	private AbilityLevelSchema stats;
	private Mesh mesh;
	private float age;
	private int nextTarget;

	private struct Blade
	{
		public Vector3 start, end;
		public Character target;
		public bool launched, landed;
	}

	public static void Execute(Character executor)
	{
		Hero hero = executor as Hero;
		if (hero == null || !hero.controlledObject) return;
		var rain = new GameObject(Id).AddComponent<VanKiemQuyTong>();
		rain.caster = hero;
		rain.stats = Singleton<AbilitiesDatabase>.Instance[Id].levelData[0];
		rain.mesh = new Mesh { name = Id };
		rain.mesh.MarkDynamic();
		rain.gameObject.AddComponent<MeshFilter>().sharedMesh = rain.mesh;
		rain.gameObject.AddComponent<MeshRenderer>().sharedMaterial = BossRoomActor.SparkMaterial;
		var targets = hero.GetEnemiesAhead(rain.stats.radius);
		Vector3 center = hero.position;
		if (targets.Count > 0) center.z = (center.z + targets[0].position.z) * 0.5f;
		for (int i = 0; i < rain.blades.Length; i++)
		{
			int row = i / RowSize;
			float col = i % RowSize - 3;
			rain.blades[i].start = center + new Vector3(0.15f, 1.87f + row * 0.64f - col * col * 0.031f, col * (0.73f + row * 0.1f));
			rain.blades[i].end = center + Vector3.forward * col * 0.46f;
		}
	}

	private bool Valid(Character target)
	{
		return target != null && target.controlledObject && target.health > 0 && target.ownerId != caster.ownerId
			&& Mathf.Abs(target.position.z - caster.position.z) <= stats.radius;
	}

	private void Update()
	{
		var game = WeakGlobalMonoBehavior<InGameImpl>.Instance;
		if (!game || game.gameOver || !caster.controlledObject || caster.health <= 0 || age > 2.6f)
		{
			Destroy(gameObject);
			return;
		}
		if (Time.deltaTime <= 0f) return;
		age += Time.deltaTime;
		vertices.Clear();
		colors.Clear();
		indices.Clear();
		for (int i = 0; i < blades.Length; i++)
		{
			float launch = 0.52f + i / RowSize * 0.55f + i % RowSize * 0.055f;
			DrawBlade(ref blades[i], age - launch, Mathf.Clamp01((age - i * 0.015f) * 6));
		}
		mesh.Clear();
		mesh.SetVertices(vertices);
		mesh.SetColors(colors);
		mesh.SetTriangles(indices, 0);
	}

	private void DrawBlade(ref Blade b, float time, float size)
	{
		if (size <= 0) return;
		if (time >= 0 && !b.launched)
		{
			b.launched = true;
			var targets = caster.GetEnemiesAhead(stats.radius);
			if (targets.Count > 0) b.target = targets[nextTarget++ % targets.Count];
		}
		if (!b.landed && Valid(b.target)) b.end = b.target.position + Vector3.up * 0.67f;
		if (time >= Flight)
		{
			if (!b.landed)
			{
				b.landed = true;
				if (Valid(b.target)) b.target.RecievedAttack(EAttackType.Slice, stats.damage, caster);
			}
			float fade = 1 - (time - Flight) / 0.21f;
			if (fade > 0)
			{
				Strip(b.end, Vector3.up, -0.45f * fade, 0.45f * fade, 0.055f, 0.01f, Gold);
				Strip(b.end, Vector3.forward, -0.35f * fade, 0.35f * fade, 0.04f, 0.01f, Color.white);
			}
			return;
		}
		float t = Mathf.Clamp01(time / Flight);
		Vector3 tip = Vector3.Lerp(b.start, b.end, t * t);
		Vector3 axis = (b.start - b.end).normalized;
		if (t > 0) Strip(tip, axis, 0, Mathf.Min(2f, (b.start-tip).magnitude), 0.12f, 0, new Color(0, 0.85f, 1, 0.38f));
		Strip(tip, axis, 0, size * 0.54f, 0, 0.09f, Cyan);
		Strip(tip, axis, 0, size * 0.54f, 0, 0.045f, Color.white);
		Strip(tip, axis, size * 0.51f, size * 0.56f, size * 0.16f, size * 0.13f, Gold);
		Strip(tip, axis, size * 0.56f, size * 0.7f, 0.025f, 0.035f, Gold);
	}

	private void Strip(Vector3 origin, Vector3 axis, float a, float b, float wa, float wb, Color tint)
	{
		Vector3 side = Vector3.Cross(Vector3.right, axis).normalized;
		int n = vertices.Count;
		vertices.Add(origin + axis * a - side * wa);
		vertices.Add(origin + axis * a + side * wa);
		vertices.Add(origin + axis * b + side * wb);
		vertices.Add(origin + axis * b - side * wb);
		for (int i = 0; i < 4; i++) colors.Add(tint);
		indices.Add(n); indices.Add(n+1); indices.Add(n+2);
		indices.Add(n); indices.Add(n+2); indices.Add(n+3);
	}

	private void OnDestroy()
	{
		if (mesh) Destroy(mesh);
	}

	internal static Texture2D CreateIcon()
	{
		var icon = new Texture2D(128, 128, TextureFormat.RGBA32, false);
		for (int y = 0; y < 128; y++)
		for (int x = 0; x < 128; x++)
		{
			Vector2 p = new Vector2(x - 63.5f, y - 63.5f);
			float r = p.magnitude;
			Color color = r > 62 ? Color.clear : r > 58 ? Gold : Color.Lerp(Cyan, new Color(0.02f, 0.04f, 0.24f), r / 55);
			for (int i = -1; i <= 1; i++)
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
