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
		if (enemyId == WaterWyvern.Id) return BossRoomActor.WyvernBadge();
		if (enemyId == BossRoomActor.BossId) return BossRoomActor.Badge(true);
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
			string hId = enemyId.Substring("EnemyAlly_".Length);
			HelperSchema helper = Singleton<HelpersDatabase>.Instance.GetAnyMode(hId);
			if (helper == null)
			{
				helper = Singleton<HelpersDatabase>.Instance[hId];
			}
			if (helper != null)
			{
				Texture2D hTex = helper.HUDIcon != null ? helper.HUDIcon : (helper.championIcon != null ? helper.championIcon : helper.TryGetHUDIcon());
				if (hTex != null)
				{
					return hTex;
				}
			}
		}
		Texture2D cached;
		if (rawPortraits.TryGetValue(enemyId, out cached) && cached != null)
		{
			return cached;
		}
		Texture2D icon2D = TryGetReal2DIcon(enemyId);
		if (icon2D != null)
		{
			rawPortraits[enemyId] = icon2D;
			return icon2D;
		}
		if (failedIds.Contains(enemyId))
		{
			return null;
		}
		return RenderPortrait(enemyId);
	}

	private static Texture2D TryGetReal2DIcon(string enemyId)
	{
		if (string.IsNullOrEmpty(enemyId))
		{
			return null;
		}
		string raw = enemyId;
		if (raw.StartsWith("EnemyAlly_", StringComparison.OrdinalIgnoreCase))
		{
			raw = raw.Substring("EnemyAlly_".Length);
		}
		string low = raw.ToLowerInvariant();
		if (low == "onmoraki" || low == "onmoraki_boss") return BossRoomActor.OnmorakiBadge();
		if (low == "onmoraki_alt") return Resources.Load<Texture2D>("ui/textures/dynamicicons/allies/Ally_Onmoraki_ALT");
		if (Singleton<HelpersDatabase>.Exists)
		{
			string[] candidates = new string[]
			{
				raw,
				low.StartsWith("evil_") ? raw.Substring(5) : null,
				low.EndsWith("_zm") ? raw.Substring(0, raw.Length - 3) : null,
				low.StartsWith("zm_") ? raw.Substring(3) : null
			};
			for (int i = 0; i < candidates.Length; i++)
			{
				if (string.IsNullOrEmpty(candidates[i])) continue;
				HelperSchema hs = Singleton<HelpersDatabase>.Instance.GetAnyMode(candidates[i]);
				if (hs != null)
				{
					Texture2D tex = hs.HUDIcon != null ? hs.HUDIcon : (hs.championIcon != null ? hs.championIcon : hs.TryGetHUDIcon());
					if (tex != null) return tex;
				}
			}
		}
		string iconName = ResolveDynamicAllyIconName(low);
		if (!string.IsNullOrEmpty(iconName))
		{
			Texture2D loaded = Resources.Load<Texture2D>("ui/textures/dynamicicons/allies/" + iconName);
			if (loaded != null)
			{
				return loaded;
			}
		}
		string zrIconName = ResolveZrAllyIconName(low);
		if (!string.IsNullOrEmpty(zrIconName))
		{
			Texture2D zrTex = Resources.Load<Texture2D>("ui/textures/dynamicicons/zr_allies/" + zrIconName);
			if (zrTex != null)
			{
				return zrTex;
			}
		}
		return null;
	}

	private static readonly Dictionary<string, string> sZrAllyIconMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "shuten_doji", "story_shutendoji" },
		{ "shutendoji", "story_shutendoji" },
		{ "doji_kin", "story_shutendoji" },
		{ "shuten_doji_boss", "story_shutendoji" },
		{ "zombiehero", "zombiehero_icon" },
		{ "herozombie", "zombiehero_icon" },
		{ "zombiehero_2", "zombiehero_icon" },
		{ "akaname", "akaname_icon" },
		{ "amanojaku", "amanojaku_icon" },
		{ "amanojaku_boss", "amanojaku_icon" },
		{ "chochinobake", "lantern_blue_icon" },
		{ "chochinobake_blue", "lantern_blue_icon" },
		{ "possessed_lantern", "lantern_blue_icon" },
		{ "chochinobake_red", "lantern_red_icon" },
		{ "chochinobake_purple", "lantern_purple_icon" },
		{ "jurogumo", "jorogumo_icon" },
		{ "jorogumo", "jorogumo_icon" },
		{ "onibaba", "demonic_healer_icon" },
		{ "onmoraki", "onmoraki_icon" },
		{ "onmoraki_boss", "onmoraki_icon" },
		{ "onmoraki_alt", "onmoraki_alt_icon" },
		{ "oni", "oni_icon" },
		{ "oni_boss", "oni_icon" },
		{ "tengu", "tengu_icon" },
		{ "tengu_air", "tengu_icon" },
		{ "shogun", "undeadshogun_icon" },
		{ "shogun_svz2", "undeadshogun_icon" },
		{ "komusou", "komusou_icon" },
		{ "necromancer", "necromancer_icon" },
		{ "nio_guardian", "nio_gurdian_icon" },
		{ "nio_guardian_boss", "nio_gurdian_icon" },
		{ "nobusuma", "nobosuma_icon" },
		{ "harionago", "harionago_icon" },
		{ "harionago_boss", "harionago_icon" },
		{ "ghost_ronin", "ghost_ronin_icon" },
		{ "taiko_drummer", "taiko_zombie_icon" },
		{ "taiko_zombie", "taiko_zombie_icon" },
		{ "horseman", "zombiehorseman_icon" },
		{ "zombie_horseman", "zombiehorseman_icon" },
		{ "nightmare_zombie_horseman", "zombiehorseman_icon" },
		{ "wayundo_wood", "wayundo_wood_icon" },
		{ "wayundo", "wayundo_wood_icon" },
		{ "wayundo_fire", "wayundo_fire_icon" },
		{ "wayundo_metal", "wayundo_metal_icon" },
		{ "crawlingtorso", "hopimg_default_icon" },
		{ "crawling_torso", "hopimg_default_icon" },
		{ "zombie_split", "hopimg_default_icon" },
		{ "h_zombie_sword", "h_zombie_green_icon" },
		{ "h_zombie_ax", "h_zombie_green_icon" },
		{ "h_zombie_warhammer", "h_zombie_purple_icon" },
		{ "h_zombie_spear", "heavy_z_blue" },
		{ "h_zombie_bow", "heavy_z_blue" },
		{ "l_zombie_melee", "lzombie_icon" },
		{ "l_zombie_unarmed", "lzombie_icon" },
		{ "l_zombie_sword", "lzombie_green_icon" },
		{ "l_zombie_ax", "lzombie_green_icon" },
		{ "l_zombie_bow", "lzmbie_pink_icon" },
		{ "l_zombie_archer", "lzmbie_pink_icon" }
	};

	private static string ResolveZrAllyIconName(string low)
	{
		if (string.IsNullOrEmpty(low)) return null;
		string res;
		return sZrAllyIconMap.TryGetValue(low, out res) ? res : null;
	}

	private static string ResolveDynamicAllyIconName(string low)
	{
		if (low == "evil_wayundo_wood_2") return "Ally_Zato";
		if (low == "evil_wayundo_wood_3") return "Ally_Nobunga";
		if (low == "evil_wayundo_wood_4") return "Ally_TakedaShingen";
		if (low == "evil_panzer_charm") return "Ally_PanzerSamurai";
		if (low == "evil_farmer_charm") return "Ally_Farmer";
		if (low == "taiko_drummer_2") return "Ally_Riflesmith";
		if (low.Contains("shutendoji") || low.Contains("shuten_doji") || low.Contains("doji_kin")) return "Ally_Doji_Kin";
		if (low.Contains("doji")) return "Ally_Doji";
		if (low.Contains("akaname")) return "Ally_Akaname";
		if (low.Contains("amanojaku")) return "Ally_Amanojaku";
		if (low.Contains("chochinobake")) return low.Contains("red") ? "Ally_chochinobake_Red" : "Ally_Chochinobake";
		if (low.Contains("jurogumo")) return "Ally_Jurogumo";
		if (low.Contains("onibaba")) return "Ally_Onibaba";
		if (low.Contains("onmoraki")) return "Ally_Onmoraki";
		if (low.Contains("oni")) return "Ally_Oni";
		if (low.Contains("tengu")) return "Ally_Tengu";
		if (low.Contains("shogun")) return "Ally_Shogun";
		if (low.Contains("komusou")) return "Ally_Komusou";
		if (low.Contains("necromancer")) return "Ally_Necromancer";
		if (low.Contains("nio_guardian") || low.Contains("nioguardian")) return "Ally_Nio_guardian";
		if (low.Contains("nobusuma")) return "Ally_Nobusuma";
		if (low.Contains("harionago")) return "Ally_Harionago";
		if (low.Contains("ghost_ronin") || low.Contains("ghostronin")) return "Ally_Ghost_Ronin";
		if (low.Contains("taiko")) return "Ally_Zombie_Taiko 1";
		if (low.Contains("wayundo"))
		{
			if (low.Contains("metal") || low.Contains("iron")) return "Ally_Wayundo_Metal";
			if (low.Contains("fire")) return "Ally_Wayundo_Fire";
			return "Ally_Wayundo";
		}
		if (low.Contains("crawling")) return "Ally_Crawling_Torsos_Gold";
		if (low.Contains("hoping") || low.Contains("hopping"))
		{
			if (low.Contains("blue")) return "Ally_Hoping_Blue";
			if (low.Contains("red")) return "Ally_Hoping_Red";
			return "Ally_Hoping";
		}
		if (low.Contains("zombiehorseman") || low.Contains("zombie_horse")) return "Ally_Zombie_Horse";
		if (low.Contains("h_zombie_ax") || low.Contains("hzombieax")) return "Ally_H_Zombie_Axe";
		if (low.Contains("h_zombie_bow") || low.Contains("hzombiearch")) return "Ally_H_Zombie_Bow";
		if (low.Contains("h_zombie_spear") || low.Contains("hzombiespear")) return "Ally_H_Zombie_Spear";
		if (low.Contains("h_zombie_warhammer")) return "Ally_H_Zombie_Warhammer";
		if (low.Contains("heavy_zombie") || low.Contains("heavyzombie") || low.Contains("h_zombie")) return "Ally_H_Zombie_Blue";
		if (low.Contains("zombie_ax")) return "Ally_Zombie_Axe";
		if (low.Contains("zombie_bow") || low.Contains("zombiearch")) return "Ally_Zombie_Bow 1";
		if (low.Contains("zombie_spear") || low.Contains("zombiespear")) return "Ally_Zombie_Spear 1";
		if (low.Contains("zombie_warhammer")) return "Ally_Zombie_Warhammer";
		if (low.Contains("zombie")) return "Ally_Zombie";
		if (low.Contains("farmerbig")) return "Ally_Farmer_ZM";
		if (low.Contains("stilts")) return "Ally_FarmerOnStilts";
		if (low.Contains("rocket")) return "Ally_RocketFarmer";
		if (low.Contains("farmer")) return "Ally_Farmer";
		if (low.Contains("swordsmith")) return "Ally_Swordsmith";
		if (low.Contains("takeda")) return "Ally_TakedaShingen";
		if (low.Contains("nobunaga")) return "Ally_Nobunga";
		if (low.Contains("samurai_silver") || low.Contains("samuraisilver")) return "Ally_PanzerSamuraiSilver";
		if (low.Contains("panzer") || low.Contains("heavysamurai") || low.Contains("hsamurai")) return "Ally_PanzerSamurai";
		if (low.Contains("shield")) return "Ally_ShieldSamurai";
		if (low.Contains("spearhorse") || low.Contains("spear_horse")) return "Ally_SpearHorseman";
		if (low.Contains("horsemaster") || low.Contains("horse_master")) return "Ally_HorseMaster";
		if (low.Contains("horsearcher") || low.Contains("horse_archer")) return "Ally_HorseArcher";
		if (low.Contains("horse")) return "Ally_Horse";
		if (low.Contains("rifle")) return "Ally_Riflesmith";
		if (low.Contains("frostie") || low.Contains("icearcher") || low.Contains("archerice")) return "Ally_FrostieTheBowman";
		if (low.Contains("archer") || low.Contains("bow")) return "Ally_Bowman";
		if (low.Contains("spear")) return "Ally_SpearWarrior";
		if (low.Contains("priest")) return "Ally_Priest";
		if (low.Contains("handmaiden")) return "Ally_Handmaiden";
		if (low.Contains("ninja")) return "Ally_Assassin";
		if (low.Contains("blind") || low.Contains("zato")) return "Ally_Zato";
		if (low.Contains("rocky")) return "Ally_RockyTMan";
		if (low.Contains("samurai")) return "Ally_SwordWarrior";
		return null;
	}

	public static bool IsCorruptedHumanVariant(string enemyId)
	{
		if (string.IsNullOrEmpty(enemyId))
		{
			return false;
		}
		string raw = enemyId;
		if (raw.StartsWith("EnemyAlly_", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string low = raw.ToLowerInvariant();
		if (low == "evil_farmer" || low == "evil_nobunaga" || low == "evil_takeda" ||
			low == "evil_panzer" || low == "evil_ninja" || low == "evil_ice" ||
			low == "evil_zombie_gun" || low == "evil_wayundo_wood_2" || low == "evil_wayundo_wood_3" ||
			low == "evil_wayundo_wood_4" || low == "evil_panzer_charm" || low == "evil_farmer_charm" ||
			low == "taiko_drummer_2" || low.StartsWith("corrupt_"))
		{
			return true;
		}
		// Real monsters/demons/zombies are NOT corrupted human allies
		if (!string.IsNullOrEmpty(ResolveZrAllyIconName(low)) ||
			low.Contains("doji") || low.Contains("akaname") || low.Contains("amanojaku") ||
			low.Contains("chochinobake") || low.Contains("jurogumo") || low.Contains("jorogumo") ||
			low.Contains("onibaba") || low.Contains("onmoraki") || low.Contains("oni") ||
			low.Contains("tengu") || low.Contains("shogun") || low.Contains("komusou") ||
			low.Contains("necromancer") || low.Contains("nio_guardian") || low.Contains("nioguardian") ||
			low.Contains("nobusuma") || low.Contains("harionago") || low.Contains("ghost_ronin") ||
			low.Contains("ghostronin") || low.Contains("taiko") || low.Contains("wayundo") ||
			low.Contains("crawling") || low.Contains("hoping") || low.Contains("hopping") ||
			low.Contains("zombie"))
		{
			return false;
		}
		if (low.Contains("farmer") || low.Contains("stilts") || low.Contains("rocket") ||
			low.Contains("swordsmith") || low.Contains("takeda") || low.Contains("nobunaga") ||
			low.Contains("panzer") || low.Contains("heavysamurai") || low.Contains("hsamurai") ||
			low.Contains("samurai") || low.Contains("shield") || low.Contains("horse") ||
			low.Contains("rifle") || low.Contains("frostie") || low.Contains("icearcher") ||
			low.Contains("archer") || low.Contains("bow") || low.Contains("spear") ||
			low.Contains("priest") || low.Contains("handmaiden") || low.Contains("ninja") ||
			low.Contains("blind") || low.Contains("zato") || low.Contains("rocky"))
		{
			return true;
		}
		return false;
	}

	private static Texture2D RecolorRedBackgroundToPurple(Texture2D src, bool deepBluePurple)
	{
		if (src == null)
		{
			return null;
		}
		RenderTexture prev = RenderTexture.active;
		RenderTexture rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32);
		try
		{
			Graphics.Blit(src, rt);
			RenderTexture.active = rt;
			Texture2D dst = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false);
			dst.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
			Color32[] pixels = dst.GetPixels32();
			for (int i = 0; i < pixels.Length; i++)
			{
				Color32 p = pixels[i];
				if (p.a < 10) continue;
				// Only recolor the crimson/red radial sunburst background; keep character face, gold armor, hat, skin, white/black ring 100% original!
				if (p.r >= 115 && p.r > p.g * 1.45f && p.r > p.b * 1.55f && p.g <= 95 && p.b <= 75)
				{
					float v = p.r / 255f;
					byte nr, ng, nb;
					if (deepBluePurple)
					{
						// Shuten Doji deep blue-purple sunburst for high-cost (>= 45) dark allies
						nr = (byte)Mathf.Clamp((int)(v * 82f), 0, 255);
						ng = (byte)Mathf.Clamp((int)(v * 24f), 0, 255);
						nb = (byte)Mathf.Clamp((int)(v * 245f), 0, 255);
					}
					else
					{
						// Farmer [Z] vivid magenta-purple sunburst for standard (< 45) dark allies
						nr = (byte)Mathf.Clamp((int)(v * 185f), 0, 255);
						ng = (byte)Mathf.Clamp((int)(v * 26f), 0, 255);
						nb = (byte)Mathf.Clamp((int)(v * 235f), 0, 255);
					}
					pixels[i] = new Color32(nr, ng, nb, p.a);
				}
			}
			dst.SetPixels32(pixels);
			dst.Apply(false, true);
			return dst;
		}
		catch (Exception)
		{
			return src;
		}
		finally
		{
			RenderTexture.active = prev;
			RenderTexture.ReleaseTemporary(rt);
		}
	}

	public static Texture2D GetCircleBadge(string enemyId)
	{
		return GetCircleBadge(enemyId, 0);
	}

	public static Texture2D GetCircleBadge(string enemyId, int summonCost)
	{
		if (string.IsNullOrEmpty(enemyId))
		{
			return null;
		}
		// These are finished circular portraits. BuildCircleBadge expects a raw
		// Size x Size image and would read the larger artwork with a wrong stride.
		if (WaterWyvern.IsWyvern(enemyId)) return BossRoomActor.WyvernBadge();
		if (BossRoomActor.IsImp(enemyId)) return BossRoomActor.Badge(true);
		Texture2D badge;
		if (circleBadges.TryGetValue(enemyId, out badge) && badge != null)
		{
			return badge;
		}
		// Real 2D icons are already circular badges; for corrupted human allies, recolor ONLY the red background to purple while keeping character colors intact
		Texture2D real2D = TryGetReal2DIcon(enemyId);
		if (real2D != null)
		{
			Texture2D finalTex = IsCorruptedHumanVariant(enemyId) ? RecolorRedBackgroundToPurple(real2D, summonCost >= 45) : real2D;
			circleBadges[enemyId] = finalTex;
			return finalTex;
		}
		Texture2D portrait = GetPortrait(enemyId);
		if (portrait == null)
		{
			return null;
		}
		try
		{
			badge = BuildCircleBadge(portrait);
		}
		catch (Exception)
		{
			badge = portrait;
		}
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
