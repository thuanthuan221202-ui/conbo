using System.Collections.Generic;
using UnityEngine;

internal sealed class WingedSamurai : MonoBehaviour
{
	internal const string HeroId = "HeroWingedSamurai";
	internal const string DisplayName = "SAMURAI THIÊN DỰC";

	private Hero hero;
	private Transform model;
	private Transform back;
	private Transform[] wings;
	private Transform originalParent;
	private Material[] wingMaterials;
	private Mesh[] wingMeshes;
	private Vector3 hoverOffset;

	internal static void Install(Hero hero, GameObject model)
	{
		WingedSamurai view = hero.controlledObject.AddComponent<WingedSamurai>();
		view.hero = hero;
		view.model = model.transform;
		view.originalParent = view.model.parent;
		view.back = ObjectUtils.FindTransformInChildren(view.model, "herob:Hero_spine_mid_jnt");
		if (view.back == null)
		{
			view.back = view.model;
		}
		view.CreateWings();
	}

	private void CreateWings()
	{
		Renderer body = model.GetComponentInChildren<SkinnedMeshRenderer>();
		Material basis = body != null ? body.sharedMaterial : null;
		Color[] colors =
		{
			new Color(.14f, .26f, .38f), new Color(.25f, .64f, .78f),
			new Color(.62f, .87f, .91f), new Color(.99f, .72f, .35f),
			new Color(.94f, .95f, .86f)
		};
		wingMaterials = new Material[colors.Length];
		for (int i = 0; i < colors.Length; i++)
		{
			wingMaterials[i] = basis != null ? new Material(basis) : new Material(Shader.Find("Standard"));
			wingMaterials[i].mainTexture = Texture2D.whiteTexture;
			wingMaterials[i].color = colors[i];
		}
		wings = new Transform[2];
		wingMeshes = new Mesh[2];
		for (int i = 0; i < 2; i++)
		{
			GameObject wing = new GameObject(i == 0 ? "Winged Samurai / Right" : "Winged Samurai / Left");
			wing.layer = gameObject.layer;
			wing.transform.SetParent(transform, false);
			wing.transform.localScale = new Vector3(i == 0 ? 1f : -1f, 1f, 1f);
			wings[i] = wing.transform;
			wingMeshes[i] = CreateWingMesh();
			wing.AddComponent<MeshFilter>().sharedMesh = wingMeshes[i];
			wing.AddComponent<MeshRenderer>().sharedMaterials = wingMaterials;
		}
	}

	private static Mesh CreateWingMesh()
	{
		List<Vector3> vertices = new List<Vector3>();
		List<int>[] faces = { new List<int>(), new List<int>(), new List<int>(), new List<int>(), new List<int>() };
		// Long flight feathers curve from a swept spine. Shorter feathers cover their bases.
		for (int i = 0; i < 8; i++)
		{
			float t = i / 7f;
			Vector3 root = new Vector3(.15f + .87f * t, .05f + .45f * t, -.16f - .21f * t);
			Vector3 tip = new Vector3(.38f + 1.04f * t, -.68f + 1.58f * t, -.41f - .34f * t);
			AddFeather(vertices, faces[i % 2], faces[2], root, tip, .125f - .034f * t);
			AddFeather(vertices, faces[2], faces[4], root + new Vector3(-.06f, .025f, .028f),
				Vector3.Lerp(root, tip, .51f) + new Vector3(.15f, .15f, .034f), .092f);
		}
		for (int i = 0; i < 4; i++)
		{
			float u = i / 3f;
			AddFeather(vertices, faces[3], faces[4], new Vector3(.04f + u * .15f, .01f, 0f),
				new Vector3(.38f + u * .52f, .19f + u * .35f, -.16f - u * .17f), .104f);
		}
		Mesh mesh = new Mesh { name = "Samurai Thiên Dực - feathered wing", subMeshCount = faces.Length };
		mesh.SetVertices(vertices);
		for (int i = 0; i < faces.Length; i++)
		{
			mesh.SetTriangles(faces[i], i);
		}
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		return mesh;
	}

	private static void AddFeather(List<Vector3> v, List<int> dark, List<int> light, Vector3 root, Vector3 tip, float width)
	{
		Vector3 edge = Vector3.Cross(tip - root, Vector3.forward).normalized * width;
		Vector3 middle = Vector3.Lerp(root, tip, .47f);
		int n = v.Count;
		v.Add(root);
		v.Add(Vector3.Lerp(root, tip, .28f) - edge * .76f);
		v.Add(Vector3.Lerp(root, tip, .69f) - edge * .49f);
		v.Add(tip);
		v.Add(Vector3.Lerp(root, tip, .72f) + edge * .62f);
		v.Add(Vector3.Lerp(root, tip, .33f) + edge);
		v.Add(middle + Vector3.forward * .033f);
		v.Add(middle - Vector3.forward * .026f);
		for (int i = 0; i < 6; i++)
		{
			int next = n + (i + 1) % 6;
			List<int> panel = i < 3 ? dark : light;
			panel.Add(n + i);
			panel.Add(next);
			panel.Add(n + 6);
			panel.Add(next);
			panel.Add(n + i);
			panel.Add(n + 7);
		}
	}

	private void LateUpdate()
	{
		if (model == null || hero == null)
		{
			return;
		}
		bool canHover = model.parent == originalParent && hero.health > 0f &&
			hero.mountedHealthMax <= 0f && !hero.controller.isInHurtState;
		float speedFactor = hero.controller.isMoving ? 1f : 0f;
		float phase = Time.time * (7f + 2f * speedFactor);
		if (model.parent == originalParent)
		{
			Vector3 basePosition = model.localPosition - hoverOffset;
			float height = canHover ? .46f + .065f * Mathf.Sin(phase) : 0f;
			hoverOffset = originalParent.InverseTransformVector(Vector3.up * height);
			model.localPosition = basePosition + hoverOffset;
		}
		else
		{
			hoverOffset = Vector3.zero;
		}
		for (int i = 0; i < wings.Length; i++)
		{
			float side = i == 0 ? 1f : -1f;
			Transform wing = wings[i];
			wing.position = back.position + transform.TransformDirection(new Vector3(side * .11f, .09f, -.11f));
			float beat = canHover ? Mathf.Sin(phase) : -.35f;
			wing.localRotation = Quaternion.Euler(4f, side * (-22f + beat * 22f), side * (12f + beat * 30f));
		}
	}

	private void OnDestroy()
	{
		if (wingMeshes != null)
		{
			foreach (Mesh mesh in wingMeshes) Destroy(mesh);
		}
		if (wingMaterials != null)
		{
			foreach (Material material in wingMaterials) Destroy(material);
		}
	}
}
