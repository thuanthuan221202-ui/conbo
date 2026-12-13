using System.Collections;
using UnityEngine;

// World-space strokes use the same unlit, vertex-coloured material as the impact sparks.
public sealed class BossRoomEffects : MonoBehaviour
{
	private static readonly Color Gold = new Color(1f, 0.67f, 0.12f);
	private static readonly Color Amber = new Color(1f, 0.25f, 0.025f, 0.8f);
	private static readonly Color Mint = new Color(0.15f, 1f, 0.87f);
	private static readonly Color Blue = new Color(0.08f, 0.44f, 1f, 0.8f);
	private LineRenderer[] strokes;
	private float lastSample;
	private Vector3[] tipHistory;

	private static BossRoomEffects Create(string label, float lifetime)
	{
		BossRoomEffects effect = new GameObject(label).AddComponent<BossRoomEffects>();
		Destroy(effect.gameObject, lifetime);
		return effect;
	}

	private LineRenderer Line(Color color, float width, int count)
	{
		LineRenderer line = new GameObject("Stroke").AddComponent<LineRenderer>();
		line.transform.SetParent(transform, false);
		line.sharedMaterial = BossRoomActor.SparkMaterial;
		line.positionCount = count;
		line.startWidth = line.endWidth = width;
		line.startColor = line.endColor = color;
		line.numCapVertices = 3;
		line.numCornerVertices = 2;
		return line;
	}

	private void Ribbon(int pair, Color color, float width)
	{
		LineRenderer outer = Line(color, width, 0);
		LineRenderer core = Line(Color.white, width * 0.32f, 0);
		outer.startWidth = core.startWidth = 0;
		core.sortingOrder = 1;
		strokes[pair] = outer;
		strokes[pair + 1] = core;
	}

	private void Append(int pair, Vector3 point)
	{
		for (int j = pair; j < pair + 2; j++)
		{
			LineRenderer line = strokes[j];
			int count = line.positionCount;
			if (count >= 12)
			{
				for (int i = 1; i < count; i++) line.SetPosition(i - 1, line.GetPosition(i));
				count--;
			}
			line.positionCount = count + 1;
			line.SetPosition(count, point);
		}
	}

	public static BossRoomEffects Swing(Transform parent)
	{
		BossRoomEffects effect = Create("Imp hammer arcs", 1.3f);
		effect.transform.SetParent(parent, false);
		effect.strokes = new LineRenderer[4];
		effect.tipHistory = new Vector3[2];
		effect.Ribbon(0, Amber, 0.24f);
		effect.Ribbon(2, Gold, 0.21f);
		effect.lastSample = Time.time;
		effect.StartCoroutine(effect.FadeSwing());
		return effect;
	}

	public void Trace(Vector3 left, Vector3 right)
	{
		if (Time.deltaTime <= 0f) return;
		lastSample = Time.time;
		Sweep(0, left);
		Sweep(1, right);
	}

	private void Sweep(int hand, Vector3 tip)
	{
		int pair = hand * 2;
		Vector3 previous = tipHistory[hand];
		tipHistory[hand] = tip;
		if (previous == Vector3.zero || (tip - previous).sqrMagnitude < 0.003f) return;

		// Sample an arc around the shoulder even when the hit event advances several frames.
		Vector3 pivot = transform.position + Vector3.up * 1.25f;
		Vector3 start = previous - pivot;
		Vector3 end = tip - pivot;
		int segments = Mathf.Clamp(Mathf.CeilToInt(Vector3.Distance(tip, previous) * 4f), 1, 10);
		for (int i = 1; i <= segments; i++)
		{
			Vector3 point = pivot + Vector3.Slerp(start, end, (float)i / segments);
			Append(pair, point + Vector3.right * 0.38f);
		}
	}

	private IEnumerator FadeSwing()
	{
		while (Time.time - lastSample < 0.22f)
		{
			float fade = Mathf.Clamp01(1f - (Time.time - lastSample) / 0.22f);
			foreach (LineRenderer stroke in strokes)
			{
				stroke.widthMultiplier = fade;
			}
			yield return null;
		}
		Destroy(gameObject);
	}

	private static Material flameMaterial;
	private static Material FlameMaterial()
	{
		if (flameMaterial) return flameMaterial;
		const int size = 32;
		var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
		tex.wrapMode = TextureWrapMode.Clamp;
		for (int y = 0; y < size; y++)
		for (int x = 0; x < size; x++)
		{
			float h = y / (size - 1f);
			float width = Mathf.Max(.01f, (1 - h) * Mathf.Sqrt(h) * 1.22f);
			float d = Mathf.Abs(x / (size - 1f) - .5f) / width;
			tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.SmoothStep(0, 1, (1 - d) * 1.55f) * Mathf.Sin(h * Mathf.PI)));
		}
		tex.Apply(false, true);
		flameMaterial = new Material(BossRoomActor.SparkMaterial);
		flameMaterial.mainTexture = tex;
		return flameMaterial;
	}

	internal static ParticleSystem BackFlame(Transform parent)
	{
		var flame = new GameObject("Rogue combo flame").AddComponent<ParticleSystem>();
		flame.transform.SetParent(parent, false);
		flame.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
		var main = flame.main;
		main.playOnAwake = false;
		main.startLifetime = new ParticleSystem.MinMaxCurve(.27f, .46f);
		main.startSize = new ParticleSystem.MinMaxCurve(.15f, .36f);
		main.startSpeed = 0;
		main.simulationSpace = ParticleSystemSimulationSpace.Local;
		var shape = flame.shape;
		shape.shapeType = ParticleSystemShapeType.Sphere;
		shape.radius = .12f;
		var velocity = flame.velocityOverLifetime;
		velocity.enabled = true;
		velocity.space = ParticleSystemSimulationSpace.World;
		velocity.y = 1.4f;
		var emission = flame.emission;
		emission.rateOverTime = 58;
		var color = flame.colorOverLifetime;
		var heat = new Gradient();
		heat.SetKeys(new[] { new GradientColorKey(Color.yellow, 0),
			new GradientColorKey(new Color(1,.26f,.02f), .45f), new GradientColorKey(Color.red, 1) },
			new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.85f,.52f), new GradientAlphaKey(0,1) });
		color.enabled = true;
		color.color = heat;
		var shrink = flame.sizeOverLifetime;
		shrink.enabled = true;
		shrink.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0,1,1,0));
		var renderer = flame.GetComponent<ParticleSystemRenderer>();
		renderer.sharedMaterial = FlameMaterial();
		renderer.renderMode = ParticleSystemRenderMode.VerticalBillboard;
		return flame;
	}

	internal static void FrostBurst(Vector3 center, float radius)
	{
		var fx = Create("Ice blast", .38f);
		fx.StartCoroutine(fx.ExpandFrost(center, radius));
	}

	private IEnumerator ExpandFrost(Vector3 center, float radius)
	{
		var ring = Line(Color.cyan, .08f, 32);
		ring.loop = true;
		for (float age = 0; age < .33f; age += Time.deltaTime)
		{
			float remaining = 1f - age / .33f;
			ring.startColor = ring.endColor = new Color(.58f,.91f,1,remaining);
			ring.startWidth = ring.endWidth = .105f * remaining;
			for (int i = 0; i < ring.positionCount; i++)
			{
				float angle = i * Mathf.PI * 2 / ring.positionCount;
				ring.SetPosition(i, center + new Vector3(0, .36f * Mathf.Sin(angle), Mathf.Cos(angle)) *
					(radius * (1 - remaining * remaining)));
			}
			yield return null;
		}
		ring.enabled = false;
	}

	public static BossRoomEffects Glow(Vector3 point)
	{
		var effect = new GameObject("Mage focus").AddComponent<BossRoomEffects>();
		effect.transform.position = point;
		for (int i = 0; i < 3; i++)
		{
			LineRenderer glow = effect.Line(i == 0 ? Blue : i == 1 ? Mint : Color.white, 0.32f - i * 0.095f, 2);
			glow.useWorldSpace = false;
			glow.widthMultiplier *= .8f;
			glow.sortingOrder = 2 + i;
			glow.numCapVertices = 10;
			glow.SetPosition(0, Vector3.zero);
			glow.SetPosition(1, Vector3.up * 0.018f);
		}
		return effect;
	}

	public static void Fracture(Vector3 point)
	{
		BossRoomEffects effect = Create("Imp ground break", 1.1f);
		point.x += 0.97f;
		point.y += 0.09f;
		effect.StartCoroutine(effect.BreakGround(point));
	}

	private IEnumerator BreakGround(Vector3 point)
	{
		const int count = 9;
		LineRenderer[] fissures = new LineRenderer[count];
		LineRenderer[] chips = new LineRenderer[count];
		Vector3[] directions = new Vector3[count];
		for (int i = 0; i < count; i++)
		{
			float angle = 2f * Mathf.PI * i / count;
			Vector3 dir = directions[i] = new Vector3(0.42f * Mathf.Cos(angle), 0, Mathf.Sin(angle));
			Vector3 bend = Vector3.Cross(dir, Vector3.up) * (i % 2 == 0 ? 0.15f : -0.13f);
			LineRenderer baseLine = Line(new Color(0.16f, 0.06f, 0.025f), 0.26f, 5);
			LineRenderer hot = fissures[i] = Line(Gold, 0.11f, 5);
			hot.sortingOrder = 1;
			baseLine.endWidth = hot.endWidth = 0f;
			for (int j = 0; j < 5; j++)
			{
				Vector3 v = point + dir * j * (0.32f + 0.055f * (i % 3)) + (j % 2 == 1 ? bend : Vector3.zero);
				baseLine.SetPosition(j, v);
				hot.SetPosition(j, v + Vector3.up * 0.012f);
			}
			chips[i] = Line(new Color(0.28f, 0.13f, 0.07f), 0.21f, 2);
			chips[i].numCapVertices = 0;
			chips[i].endWidth = 0.085f;
			chips[i].endColor = new Color(0.85f, 0.48f, 0.22f);
		}
		for (float t = 0; t < 0.94f; t += Time.deltaTime)
		{
			for (int i = 0; i < count; i++)
			{
				float phase = t / (0.42f + (i % 4) * 0.07f);
				chips[i].enabled = phase < 1f;
				Vector3 pos = point + directions[i] * (0.28f + phase * 1.35f) + Vector3.up * (phase * (1f - phase) * (3.5f + i % 3));
				chips[i].SetPosition(0, pos);
				chips[i].SetPosition(1, pos + Quaternion.Euler(phase * 420f, 0, 0) * Vector3.up * 0.18f);
				fissures[i].startColor = fissures[i].endColor = Color.Lerp(Color.white, Amber, t * 3f);
			}
			yield return null;
		}
		Destroy(gameObject);
	}
}
