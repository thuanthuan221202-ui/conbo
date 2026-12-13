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
	private Transform orb;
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

	public static BossRoomEffects Glow(Vector3 point, float life)
	{
		BossRoomEffects effect = Create("Mage focus", life);
		effect.transform.position = point;
		for (int i = 0; i < 3; i++)
		{
			LineRenderer glow = effect.Line(i == 0 ? Blue : i == 1 ? Mint : Color.white, 0.32f - i * 0.095f, 2);
			glow.useWorldSpace = false;
			glow.sortingOrder = 2 + i;
			glow.numCapVertices = 10;
			glow.SetPosition(0, Vector3.zero);
			glow.SetPosition(1, Vector3.up * 0.018f);
		}
		return effect;
	}

	public static BossRoomEffects Bolt(Vector3 point)
	{
		BossRoomEffects effect = Create("Mage arc", 4f);
		effect.strokes = new LineRenderer[2];
		effect.Ribbon(0, Mint, 0.17f);
		effect.Append(0, point);
		effect.orb = Glow(point, 4f).transform;
		effect.orb.SetParent(effect.transform, true);
		return effect;
	}

	public void Fly(Vector3 point, bool arrived)
	{
		if (!orb) return;
		orb.position = point;
		Append(0, point);
		if (!arrived) return;
		for (int i = 0; i < 9; i++)
		{
			float a = 2f * Mathf.PI * i / 9f;
			Vector3 direction = new Vector3(0, Mathf.Sin(a), Mathf.Cos(a));
			LineRenderer ray = Line(i % 2 == 0 ? Mint : Color.white, 0.085f, 2);
			ray.endWidth = 0;
			ray.SetPosition(0, point);
			ray.SetPosition(1, point + direction * (i % 2 == 0 ? 0.58f : 0.36f));
		}
		Finish();
	}

	public void Finish()
	{
		if (!orb) return;
		orb = null;
		StartCoroutine(Fade());
	}

	private IEnumerator Fade()
	{
		LineRenderer[] lines = GetComponentsInChildren<LineRenderer>();
		for (float t = 0; t < 0.18f; t += Time.deltaTime)
		{
			foreach (LineRenderer line in lines)
			{
				Color color = line.endColor;
				color.a = 1f - t / 0.18f;
				line.startColor = line.endColor = color;
			}
			yield return null;
		}
		Destroy(gameObject);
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
