using UnityEngine;

// A soft inner halo, bright uneven rim and translucent tongues of flame.
// Reuse the same mesh through all three stages of a streak.
public sealed class RogueAura : MonoBehaviour
{
	private const int Steps = 96, Bands = 6;
	private readonly Vector3[] vertices = new Vector3[Steps * Bands];
	private Mesh mesh;
	private int stage;

	private void Awake()
	{
		mesh = gameObject.AddComponent<MeshFilter>().mesh;
		mesh.MarkDynamic();
		mesh.vertices = vertices;
		var triangles = new int[Steps * (Bands - 1) * 6];
		int n = 0;
		for (int i = 0; i < Steps; i++)
		for (int j = 0; j < Bands - 1; j++)
		{
			int a = i * Bands + j, b = (i + 1) % Steps * Bands + j;
			triangles[n++] = a;
			triangles[n++] = b;
			triangles[n++] = a + 1;
			triangles[n++] = b;
			triangles[n++] = b + 1;
			triangles[n++] = a + 1;
		}
		mesh.triangles = triangles;
		var renderer = gameObject.AddComponent<MeshRenderer>();
		renderer.sharedMaterial = BossRoomActor.SparkMaterial;
		renderer.sortingOrder = -2;
	}

	public void Ignite(int tier, ParticleSystem flame)
	{
		stage = tier;
		Color edge = tier == 1 ? new Color(1,.63f,.012f) : tier == 2 ? new Color(1,.045f,.01f) : new Color(.03f,.35f,1);
		Color core = tier == 1 ? new Color(1,1,.58f) : tier == 2 ? new Color(1,.54f,.2f) : new Color(.53f,.99f,1);
		var colors = new Color[vertices.Length];
		for (int i = 0; i < colors.Length; i += Bands)
		{
			colors[i] = edge * new Color(1,1,1,.05f);
			colors[i+1] = edge * new Color(1,1,1,.33f);
			colors[i+2] = core;
			colors[i+3] = edge * new Color(1,1,1,.86f);
			colors[i+4] = edge * new Color(1,1,1,.26f);
			colors[i+5] = Color.clear;
		}
		mesh.colors = colors;
		var heat = new Gradient();
		heat.SetKeys(new[] { new GradientColorKey(Color.white,0), new GradientColorKey(core,.28f), new GradientColorKey(edge,.77f) },
			new[] { new GradientAlphaKey(1,0), new GradientAlphaKey(.92f,.55f), new GradientAlphaKey(0,1) });
		var color = flame.colorOverLifetime;
		color.enabled = true;
		color.color = heat;
		var rate = flame.emission;
		rate.rateOverTime = 60 + 25 * tier;
		var speed = flame.velocityOverLifetime;
		speed.y = 1.8f + .4f * tier;
		gameObject.SetActive(true);
	}

	public void Follow(Vector3 feet, Camera cam)
	{
		if (!cam) return;
		transform.SetPositionAndRotation(feet + Vector3.up * .96f + cam.transform.forward * .68f, cam.transform.rotation);
		float t = Time.time * 9;
		float scale = .96f + .07f * stage + .025f * Mathf.Sin(t);
		for (int i = 0; i < Steps; i++)
		{
			float a = 2 * Mathf.PI * i / Steps;
			float y = Mathf.Sin(a), x = Mathf.Cos(a);
			float flare = Mathf.Max(0, Mathf.Sin(17*a+t) + .58f*Mathf.Sin(29*a-1.4f*t));
			float top = Mathf.Clamp01(y + .94f);
			float wave = .05f * Mathf.Sin(7*a-t) + .025f * Mathf.Cos(13*a+t);
			Vector3 rim = new Vector3(x * (.81f + .12f*y) * scale, y * (y > 0 ? 1.18f * scale : .97f),0);
			Vector3 tip = new Vector3(.07f*x + .055f*Mathf.Sin(t+a), .25f + .035f*stage, 0) * (top*flare);
			int n = i * Bands;
			vertices[n] = rim * .38f;
			vertices[n+1] = rim * .74f;
			vertices[n+2] = rim * (.95f+wave) + tip*.32f;
			vertices[n+3] = rim * (1+wave) + tip;
			vertices[n+4] = rim * (1.11f+wave) + tip*1.25f;
			vertices[n+5] = rim * 1.36f + tip*1.38f;
		}
		mesh.vertices = vertices;
		mesh.RecalculateBounds();
	}

	private void OnDestroy() { if (mesh) Destroy(mesh); }
}
