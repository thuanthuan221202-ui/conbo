using System;
using System.Collections.Generic;
using UnityEngine;

public static class EnemyPortraitCache
{
	private static Dictionary<string, Texture2D> rawPortraits = new Dictionary<string, Texture2D>();
	private static Dictionary<string, Texture2D> circleBadges = new Dictionary<string, Texture2D>();
	private static HashSet<string> failedIds = new HashSet<string>();

	private static GameObject rigGo;
	private static Camera cam;
	private static Light dirLight;
	private static RenderTexture rt;
	private const int RenderLayer = 30;
	private const int Size = 96;

	private static void EnsureRig()
	{
		if (rt == null)
		{
			rt = new RenderTexture(Size, Size, 16, RenderTextureFormat.ARGB32);
			rt.hideFlags = HideFlags.DontSave;
			rt.Create();
		}
		if (rigGo == null)
		{
			rigGo = new GameObject("EnemyPortraitRenderRig");
			rigGo.hideFlags = HideFlags.DontSave;
			UnityEngine.Object.DontDestroyOnLoad(rigGo);

			GameObject camGo = new GameObject("Cam");
			camGo.transform.SetParent(rigGo.transform, false);
			cam = camGo.AddComponent<Camera>();
			cam.clearFlags = CameraClearFlags.SolidColor;
			cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
			cam.cullingMask = 1 << RenderLayer;
			cam.orthographic = true;
			cam.orthographicSize = 1.2f;
			cam.nearClipPlane = 0.1f;
			cam.farClipPlane = 30f;
			cam.targetTexture = rt;
			cam.enabled = false;

			GameObject lightGo = new GameObject("Light");
			lightGo.transform.SetParent(rigGo.transform, false);
			lightGo.transform.rotation = Quaternion.Euler(28f, -35f, 0f);
			dirLight = lightGo.AddComponent<Light>();
			dirLight.type = LightType.Directional;
			dirLight.intensity = 1.25f;
			dirLight.cullingMask = 1 << RenderLayer;
			dirLight.enabled = false;
		}
	}

	private static void SetLayerRecursive(GameObject go, int layer)
	{
		go.layer = layer;
		for (int i = 0; i < go.transform.childCount; i++)
		{
			SetLayerRecursive(go.transform.GetChild(i).gameObject, layer);
		}
	}

	public static Texture2D GetPortrait(string enemyId)
	{
		if (string.IsNullOrEmpty(enemyId))
		{
			return null;
		}
		if (enemyId.StartsWith("EnemyHero_") && Singleton<HeroesDatabase>.Exists)
		{
			HeroSchema hs = Singleton<HeroesDatabase>.Instance[enemyId.Substring("EnemyHero_".Length)];
			if (hs != null && hs.icon != null)
			{
				return hs.icon;
			}
		}
		if (enemyId.StartsWith("EnemyAlly_") && Singleton<HelpersDatabase>.Exists)
		{
			HelperSchema helper = Singleton<HelpersDatabase>.Instance[enemyId.Substring("EnemyAlly_".Length)];
			if (helper != null)
			{
				if (helper.HUDIcon != null)
				{
					return helper.HUDIcon;
				}
				if (helper.championIcon != null)
				{
					return helper.championIcon;
				}
			}
		}
		Texture2D cached;
		if (rawPortraits.TryGetValue(enemyId, out cached) && cached != null)
		{
			return cached;
		}
		if (failedIds.Contains(enemyId))
		{
			return null;
		}
		return RenderPortrait(enemyId);
	}

	public static Texture2D GetCircleBadge(string enemyId)
	{
		if (string.IsNullOrEmpty(enemyId))
		{
			return null;
		}
		Texture2D badge;
		if (circleBadges.TryGetValue(enemyId, out badge) && badge != null)
		{
			return badge;
		}
		Texture2D portrait = GetPortrait(enemyId);
		if (portrait == null)
		{
			return null;
		}
		badge = BuildCircleBadge(portrait);
		circleBadges[enemyId] = badge;
		return badge;
	}

	private static Texture2D RenderPortrait(string enemyId)
	{
		try
		{
			if (!Singleton<EnemiesDatabase>.Exists || !Singleton<EnemiesDatabase>.Instance.Contains(enemyId))
			{
				return null;
			}
			EnemySchema schema = Singleton<EnemiesDatabase>.Instance[enemyId];
			if (schema == null || DataBundleRecordKey.IsNullOrEmpty(schema.resources))
			{
				failedIds.Add(enemyId);
				return null;
			}
			Singleton<EnemiesDatabase>.Instance.LoadInGameData(enemyId);
			GameObject model = CharacterSchema.Deserialize(schema.resources);
			if (model == null)
			{
				failedIds.Add(enemyId);
				return null;
			}

			EnsureRig();
			model.SetActive(true);
			model.transform.position = new Vector3(0f, 5000f, 0f);
			model.transform.rotation = Quaternion.Euler(0f, 155f, 0f);
			SetLayerRecursive(model, RenderLayer);

			Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
			if (renderers == null || renderers.Length == 0)
			{
				UnityEngine.Object.Destroy(model);
				failedIds.Add(enemyId);
				return null;
			}
			Bounds bounds = renderers[0].bounds;
			for (int i = 1; i < renderers.Length; i++)
			{
				if (renderers[i] != null)
				{
					bounds.Encapsulate(renderers[i].bounds);
				}
			}

			float maxExtent = Mathf.Max(bounds.extents.x, bounds.extents.y, 0.35f);
			cam.transform.position = new Vector3(bounds.center.x, bounds.center.y, bounds.center.z - 8f);
			cam.orthographicSize = maxExtent * 1.15f;

			dirLight.enabled = true;
			RenderTexture prev = RenderTexture.active;
			RenderTexture.active = rt;
			cam.Render();
			Texture2D tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
			tex.hideFlags = HideFlags.DontSave;
			tex.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
			tex.Apply();
			RenderTexture.active = prev;
			dirLight.enabled = false;

			UnityEngine.Object.Destroy(model);
			rawPortraits[enemyId] = tex;
			return tex;
		}
		catch
		{
			failedIds.Add(enemyId);
			return null;
		}
	}

	private static Texture2D BuildCircleBadge(Texture2D portrait)
	{
		Texture2D badge = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
		badge.hideFlags = HideFlags.DontSave;
		Color[] src = portrait.GetPixels();
		Color[] dst = new Color[Size * Size];
		float half = (Size - 1) * 0.5f;
		float outerR = half - 1f;
		float rimInnerR = outerR - 4.5f;
		Color rimGold = new Color(0.96f, 0.80f, 0.24f, 1f);
		Color rimDark = new Color(0.22f, 0.08f, 0.04f, 1f);
		Color bgCenter = new Color(0.75f, 0.14f, 0.08f, 1f);
		Color bgEdge = new Color(0.32f, 0.04f, 0.04f, 1f);

		for (int y = 0; y < Size; y++)
		{
			for (int x = 0; x < Size; x++)
			{
				float dx = x - half;
				float dy = y - half;
				float d = Mathf.Sqrt(dx * dx + dy * dy);
				int idx = y * Size + x;
				if (d > outerR)
				{
					dst[idx] = new Color(0f, 0f, 0f, 0f);
				}
				else if (d > outerR - 1.5f)
				{
					dst[idx] = rimDark;
				}
				else if (d > rimInnerR)
				{
					dst[idx] = rimGold;
				}
				else
				{
					float t = d / Mathf.Max(1f, rimInnerR);
					Color bg = Color.Lerp(bgCenter, bgEdge, t * t);
					Color p = src[idx];
					dst[idx] = Color.Lerp(bg, p, p.a);
					dst[idx].a = 1f;
				}
			}
		}
		badge.SetPixels(dst);
		badge.Apply();
		return badge;
	}
}
