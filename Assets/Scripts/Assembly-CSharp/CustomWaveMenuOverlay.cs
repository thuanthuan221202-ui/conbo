using System;
using System.Collections.Generic;
using UnityEngine;

public class CustomWaveMenuOverlay : MonoBehaviour
{
	private static CustomWaveMenuOverlay instance;
	private static bool isOpen;

	// Wizard step: 0 = Map & Settings, 1 = Select Enemies
	private int currentStep;
	private bool isCollapsed;
	private Rect activeOverlayRect;

	// Touch-drag scroll state
	private Vector2 enemyScrollPos;
	private Vector2 settingsScrollPos;
	private bool isDraggingScroll;
	private float dragLastY;
	private float dragTotalMoved;
	private int activeSliderIndex = -1;
	private readonly Rect[] sliderScreenRects = new Rect[7];

	// Enemy data
	private List<string> cachedEnemyIds;

	private string[] cachedEnemySourceIds;
	private Dictionary<string, string> cachedEnemyNames = new Dictionary<string, string>();
	private Dictionary<string, bool> cachedEnemyBoss = new Dictionary<string, bool>();
	private int thumbBuildCursor;

	// Scenic map preview textures
	private Texture2D[] mapPreviews;

	// UI Styles & Textures
	private Texture2D bgTex;
	private Texture2D parchmentTex;
	private Texture2D darkCardTex;
	private Texture2D goldBorderTex;
	private GUIStyle bgBoxStyle;
	private GUIStyle parchmentStyle;
	private GUIStyle darkCardStyle;
	private GUIStyle goldBorderStyle;
	private GUIStyle titleStyle;
	private GUIStyle stepActiveStyle;
	private GUIStyle stepInactiveStyle;
	private GUIStyle sectionStyle;
	private GUIStyle darkLabelStyle;
	private GUIStyle lightLabelStyle;
	private GUIStyle smallHintStyle;
	private GUIStyle smallSubStyle;
	private GUIStyle countStyle;
	private GUIStyle btnStyle;
	private GUIStyle activeBtnStyle;
	private GUIStyle pmBtnStyle;
	private GUIStyle pmActiveBtnStyle;
	private GUIStyle rowBgStyle;
	private GUIStyle rowSelBgStyle;
	private GUIStyle vScrollBarStyle;
	private GUIStyle vScrollThumbStyle;
	private int lastScreenH;

	public static bool IsOpen
	{
		get { return isOpen; }
	}

	private static void EnsureInstance()
	{
		if (instance == null)
		{
			GameObject go = new GameObject("CustomWaveMenuOverlay");
			go.hideFlags = HideFlags.DontSave;
			DontDestroyOnLoad(go);
			instance = go.AddComponent<CustomWaveMenuOverlay>();
		}
	}

	public static void Open()
	{
		EnsureInstance();
		if (Singleton<EnemiesDatabase>.Exists)
		{
			Singleton<EnemiesDatabase>.Instance.RefreshCustomEnemyStats();
		}
		instance.RefreshEnemyList();
		instance.isCollapsed = false;
		isOpen = true;
	}

	public static void Close(bool restoreInput = true)
	{
		isOpen = false;
		if (instance != null)
		{
			instance.activeOverlayRect = Rect.zero;
			instance.isDraggingScroll = false;
		}
	}

	public static bool IsBlockingScreenPoint(Vector2 bottomLeftPos)
	{
		if (!isOpen || instance == null)
		{
			return false;
		}
		if (WeakGlobalMonoBehavior<EquipMenuImpl>.Exists && WeakGlobalMonoBehavior<EquipMenuImpl>.Instance.IsShowingEnemyInfo)
		{
			return false;
		}
		Vector2 guiPoint = new Vector2(bottomLeftPos.x, Screen.height - bottomLeftPos.y);
		return instance.activeOverlayRect.Contains(guiPoint);
	}

	private void RefreshEnemyList()
	{
		if (!Singleton<EnemiesDatabase>.Exists || Singleton<EnemiesDatabase>.Instance.allIDs == null)
		{
			return;
		}
		string[] ids = Singleton<EnemiesDatabase>.Instance.allIDs;
		if (ReferenceEquals(cachedEnemySourceIds, ids))
		{
			return;
		}
		cachedEnemySourceIds = ids;
		cachedEnemyIds = new List<string>();
		cachedEnemyNames.Clear();
		cachedEnemyBoss.Clear();
		thumbBuildCursor = 0;
		for (int i = 0; i < ids.Length; i++)
		{
			string id = ids[i];
			if (string.IsNullOrEmpty(id))
			{
				continue;
			}
			if (id.StartsWith("Test_", StringComparison.OrdinalIgnoreCase) ||
				id.IndexOf("tutorial", StringComparison.OrdinalIgnoreCase) >= 0 ||
				id.IndexOf("_charm", StringComparison.OrdinalIgnoreCase) >= 0 ||
				id.StartsWith("evil_", StringComparison.OrdinalIgnoreCase) ||
				id.StartsWith("Corrupt_", StringComparison.OrdinalIgnoreCase) ||
				id.StartsWith("zombiehero_boss_", StringComparison.OrdinalIgnoreCase) ||
				id.EndsWith("_2", StringComparison.OrdinalIgnoreCase) ||
				id.EndsWith("_3", StringComparison.OrdinalIgnoreCase) ||
				id.EndsWith("_4", StringComparison.OrdinalIgnoreCase) ||
				string.Equals(id, "EnemyAlly_CartOfDoom", StringComparison.OrdinalIgnoreCase) ||
				string.Equals(id, "EnemyAlly_DragonDamageHelper", StringComparison.OrdinalIgnoreCase) ||
				id.StartsWith("EnemyAlly_Charm", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			// Skip raw enemy versions of player allies that already exist as synced [PHE TA] EnemyAlly_*
			if (!id.StartsWith("EnemyAlly_") && !id.StartsWith("EnemyHero_") && Singleton<EnemiesDatabase>.Instance.Contains("EnemyAlly_" + id))
			{
				continue;
			}
			EnemySchema schema = Singleton<EnemiesDatabase>.Instance[id];
			if (schema == null || schema.health <= 0 || DataBundleRecordKey.IsNullOrEmpty(schema.resources))
			{
				continue;
			}
			string disp = id;
			if (!DataBundleRecordKey.IsNullOrEmpty(schema.displayName))
			{
				string localized = StringUtils.GetStringFromStringRef(schema.displayName);
				if (!string.IsNullOrEmpty(localized))
				{
					disp = localized;
				}
			}
			cachedEnemyIds.Add(id);
			cachedEnemyNames[id] = id == BossRoomActor.BossId ? "Imp Boss" : id == WaterWyvern.Id ? "Wyvern Water" : disp;
			cachedEnemyBoss[id] = schema.boss;
		}
		// Disambiguate duplicate display names so variants are clearly distinct
		Dictionary<string, List<string>> nameGroups = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < cachedEnemyIds.Count; i++)
		{
			string id = cachedEnemyIds[i];
			string prefix = id.StartsWith("EnemyHero_") ? "[HERO] " : (id.StartsWith("EnemyAlly_") ? "[PHE TA] " : (cachedEnemyBoss[id] ? "[BOSS] " : ""));
			string key = prefix + cachedEnemyNames[id];
			List<string> grp;
			if (!nameGroups.TryGetValue(key, out grp))
			{
				grp = new List<string>();
				nameGroups[key] = grp;
			}
			grp.Add(id);
		}
		foreach (KeyValuePair<string, List<string>> kv in nameGroups)
		{
			if (kv.Value.Count <= 1)
			{
				continue;
			}
			for (int i = 0; i < kv.Value.Count; i++)
			{
				string id = kv.Value[i];
				string shortTag = id;
				if (shortTag.StartsWith("EnemyAlly_")) shortTag = shortTag.Substring("EnemyAlly_".Length);
				else if (shortTag.StartsWith("EnemyHero_")) shortTag = shortTag.Substring("EnemyHero_".Length);
				cachedEnemyNames[id] = cachedEnemyNames[id] + " (" + shortTag + ")";
			}
		}
		cachedEnemyIds.Sort((a, b) =>
		{
			int groupOrder = GetEnemyGroup(a).CompareTo(GetEnemyGroup(b));
			if (groupOrder != 0)
			{
				return groupOrder;
			}
			int nameOrder = string.Compare(cachedEnemyNames[a], cachedEnemyNames[b], StringComparison.OrdinalIgnoreCase);
			return nameOrder != 0 ? nameOrder : string.CompareOrdinal(a, b);
		});
	}

	private static int GetEnemyGroup(string id)
	{
		EnemySchema schema = Singleton<EnemiesDatabase>.Instance[id];
		if (!string.IsNullOrEmpty(schema.enemyAllyId))
		{
			return schema.enemyAllyFromRising ? 1 : 0;
		}
		return 2;
	}

	private void Update()
	{
		if (!isOpen || isCollapsed || currentStep != 1 || cachedEnemyIds == null || thumbBuildCursor >= cachedEnemyIds.Count)
		{
			return;
		}
		EnemyPortraitCache.GetPortrait(cachedEnemyIds[thumbBuildCursor++]);
	}

	private void BuildMapPreviews()
	{
		if (mapPreviews != null && mapPreviews.Length > 0 && mapPreviews[0] != null)
		{
			return;
		}
		mapPreviews = new Texture2D[CustomWaveConfig.AvailableScenes.Length];
		Color[] skyTops = new Color[]
		{
			new Color(0.45f, 0.18f, 0.14f),
			new Color(0.32f, 0.68f, 0.88f),
			new Color(0.08f, 0.12f, 0.28f),
			new Color(0.75f, 0.48f, 0.24f),
			new Color(0.14f, 0.09f, 0.26f),
			new Color(0.28f, 0.60f, 0.82f),
			new Color(0.05f, 0.09f, 0.20f)
		};
		Color[] skyBots = new Color[]
		{
			new Color(0.78f, 0.42f, 0.22f),
			new Color(0.84f, 0.92f, 0.85f),
			new Color(0.15f, 0.24f, 0.40f),
			new Color(0.95f, 0.78f, 0.52f),
			new Color(0.26f, 0.18f, 0.42f),
			new Color(0.80f, 0.90f, 0.95f),
			new Color(0.12f, 0.20f, 0.35f)
		};
		Color[] groundCols = new Color[]
		{
			new Color(0.30f, 0.20f, 0.15f),
			new Color(0.36f, 0.54f, 0.24f),
			new Color(0.12f, 0.22f, 0.18f),
			new Color(0.38f, 0.32f, 0.26f),
			new Color(0.16f, 0.14f, 0.22f),
			new Color(0.32f, 0.40f, 0.48f),
			new Color(0.12f, 0.16f, 0.24f)
		};

		int w = 128;
		int h = 64;
		for (int i = 0; i < mapPreviews.Length; i++)
		{
			Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
			t.hideFlags = HideFlags.DontSave;
			bool isNight = CustomWaveConfig.AvailableScenes[i].IndexOf("night", StringComparison.OrdinalIgnoreCase) >= 0;
			Color orbCol = isNight ? new Color(0.92f, 0.95f, 1f) : new Color(1f, 0.88f, 0.45f);
			Vector2 orbPos = new Vector2(w * 0.78f, h * 0.72f);

			for (int y = 0; y < h; y++)
			{
				float fy = (float)y / h;
				for (int x = 0; x < w; x++)
				{
					Color c;
					float hill = 0.28f + 0.12f * Mathf.Sin(x * 0.06f + i) + 0.05f * Mathf.Cos(x * 0.14f);
					if (fy < 0.24f)
					{
						c = groundCols[i];
					}
					else if (fy < hill)
					{
						c = Color.Lerp(groundCols[i], Color.black, 0.35f);
					}
					else
					{
						c = Color.Lerp(skyBots[i], skyTops[i], (fy - 0.24f) / 0.76f);
						float dist = Vector2.Distance(new Vector2(x, y), orbPos);
						if (dist < 8f)
						{
							c = Color.Lerp(c, orbCol, 1f - dist / 8f);
						}
					}
					t.SetPixel(x, y, c);
				}
			}
			t.Apply();
			mapPreviews[i] = t;
		}
	}

	private static Texture2D MakeTex(Color col)
	{
		Texture2D t = new Texture2D(1, 1);
		t.hideFlags = HideFlags.DontSave;
		t.SetPixel(0, 0, col);
		t.Apply();
		return t;
	}

	private void EnsureStyles()
	{
		BuildMapPreviews();
		if (bgBoxStyle != null && bgTex != null && parchmentTex != null && darkCardTex != null && goldBorderTex != null && lastScreenH == Screen.height)
		{
			return;
		}
		lastScreenH = Screen.height;
		int baseFont = Mathf.Max(16, Screen.height / 40);

		bgTex = MakeTex(new Color(0.14f, 0.04f, 0.03f, 0.97f));
		parchmentTex = MakeTex(new Color(0.91f, 0.81f, 0.59f, 0.98f));
		darkCardTex = MakeTex(new Color(0.18f, 0.09f, 0.06f, 0.96f));
		goldBorderTex = MakeTex(new Color(0.86f, 0.65f, 0.15f, 1f));

		bgBoxStyle = new GUIStyle(GUI.skin.box);
		bgBoxStyle.normal.background = bgTex;

		parchmentStyle = new GUIStyle(GUI.skin.box);
		parchmentStyle.normal.background = parchmentTex;

		darkCardStyle = new GUIStyle(GUI.skin.box);
		darkCardStyle.normal.background = darkCardTex;

		goldBorderStyle = new GUIStyle(GUI.skin.box);
		goldBorderStyle.normal.background = goldBorderTex;

		titleStyle = new GUIStyle(GUI.skin.label);
		titleStyle.fontSize = Mathf.Max(19, Screen.height / 32);
		titleStyle.fontStyle = FontStyle.Bold;
		titleStyle.normal.textColor = new Color(1f, 0.88f, 0.36f);
		titleStyle.alignment = TextAnchor.MiddleLeft;

		stepActiveStyle = new GUIStyle(GUI.skin.button);
		stepActiveStyle.fontSize = baseFont;
		stepActiveStyle.fontStyle = FontStyle.Bold;
		stepActiveStyle.normal.background = MakeTex(new Color(0.76f, 0.50f, 0.10f, 1f));
		stepActiveStyle.hover.background = stepActiveStyle.normal.background;
		stepActiveStyle.normal.textColor = Color.white;

		stepInactiveStyle = new GUIStyle(GUI.skin.button);
		stepInactiveStyle.fontSize = baseFont;
		stepInactiveStyle.normal.background = MakeTex(new Color(0.28f, 0.15f, 0.10f, 1f));
		stepInactiveStyle.hover.background = stepInactiveStyle.normal.background;
		stepInactiveStyle.normal.textColor = new Color(0.85f, 0.80f, 0.70f);

		sectionStyle = new GUIStyle(GUI.skin.label);
		sectionStyle.fontSize = Mathf.Max(16, Screen.height / 38);
		sectionStyle.fontStyle = FontStyle.Bold;
		sectionStyle.normal.textColor = new Color(0.34f, 0.12f, 0.06f);
		sectionStyle.alignment = TextAnchor.MiddleLeft;

		darkLabelStyle = new GUIStyle(GUI.skin.label);
		darkLabelStyle.fontSize = baseFont;
		darkLabelStyle.fontStyle = FontStyle.Bold;
		darkLabelStyle.normal.textColor = new Color(0.18f, 0.07f, 0.03f);
		darkLabelStyle.alignment = TextAnchor.MiddleLeft;

		lightLabelStyle = new GUIStyle(GUI.skin.label);
		lightLabelStyle.fontSize = Mathf.Max(14, Screen.height / 44);
		lightLabelStyle.fontStyle = FontStyle.Bold;
		lightLabelStyle.normal.textColor = Color.white;
		lightLabelStyle.alignment = TextAnchor.MiddleCenter;

		smallHintStyle = new GUIStyle(GUI.skin.label);
		smallHintStyle.fontSize = Mathf.Max(13, Screen.height / 48);
		smallHintStyle.fontStyle = FontStyle.Bold;
		smallHintStyle.normal.textColor = new Color(0.22f, 0.08f, 0.03f);
		smallHintStyle.alignment = TextAnchor.MiddleLeft;
		smallHintStyle.wordWrap = true;

		smallSubStyle = new GUIStyle(GUI.skin.label);
		smallSubStyle.fontSize = Mathf.Max(12, Screen.height / 52);
		smallSubStyle.normal.textColor = new Color(0.92f, 0.90f, 0.84f);
		smallSubStyle.alignment = TextAnchor.MiddleCenter;
		smallSubStyle.wordWrap = true;

		countStyle = new GUIStyle(GUI.skin.label);
		countStyle.fontSize = Mathf.Max(20, Screen.height / 30);
		countStyle.fontStyle = FontStyle.Bold;
		countStyle.normal.textColor = new Color(0.58f, 0.08f, 0.04f);
		countStyle.alignment = TextAnchor.MiddleCenter;

		btnStyle = new GUIStyle(GUI.skin.button);
		btnStyle.fontSize = baseFont;
		btnStyle.normal.background = MakeTex(new Color(0.28f, 0.16f, 0.11f, 1f));
		btnStyle.hover.background = btnStyle.normal.background;
		btnStyle.active.background = MakeTex(new Color(0.68f, 0.45f, 0.10f, 1f));
		btnStyle.normal.textColor = Color.white;

		activeBtnStyle = new GUIStyle(btnStyle);
		activeBtnStyle.normal.background = MakeTex(new Color(0.76f, 0.48f, 0.08f, 1f));
		activeBtnStyle.hover.background = activeBtnStyle.normal.background;
		activeBtnStyle.fontStyle = FontStyle.Bold;

		pmBtnStyle = new GUIStyle(btnStyle);
		pmBtnStyle.fontSize = Mathf.Max(22, Screen.height / 26);
		pmBtnStyle.fontStyle = FontStyle.Bold;
		pmBtnStyle.normal.background = MakeTex(new Color(0.40f, 0.22f, 0.12f, 1f));
		pmBtnStyle.hover.background = pmBtnStyle.normal.background;

		pmActiveBtnStyle = new GUIStyle(pmBtnStyle);
		pmActiveBtnStyle.normal.background = MakeTex(new Color(0.76f, 0.48f, 0.08f, 1f));
		pmActiveBtnStyle.hover.background = pmActiveBtnStyle.normal.background;

		rowBgStyle = new GUIStyle(GUI.skin.box);
		rowBgStyle.normal.background = MakeTex(new Color(0.84f, 0.73f, 0.50f, 1f));

		rowSelBgStyle = new GUIStyle(GUI.skin.box);
		rowSelBgStyle.normal.background = MakeTex(new Color(0.96f, 0.85f, 0.52f, 1f));

		float scrollBarW = Mathf.Max(64f, Screen.width * 0.062f);
		vScrollBarStyle = new GUIStyle(GUI.skin.verticalScrollbar);
		vScrollBarStyle.fixedWidth = scrollBarW;
		vScrollBarStyle.normal.background = MakeTex(new Color(0.24f, 0.12f, 0.07f, 0.92f));

		vScrollThumbStyle = new GUIStyle(GUI.skin.verticalScrollbarThumb);
		vScrollThumbStyle.fixedWidth = scrollBarW;
		vScrollThumbStyle.fixedHeight = Mathf.Max(68f, Screen.height * 0.11f);
		vScrollThumbStyle.normal.background = MakeTex(new Color(0.88f, 0.62f, 0.14f, 1f));
		vScrollThumbStyle.hover.background = MakeTex(new Color(0.96f, 0.72f, 0.20f, 1f));
		vScrollThumbStyle.active.background = MakeTex(new Color(1f, 0.80f, 0.28f, 1f));
	}

	private void ReloadShowcase()
	{
		if (WeakGlobalInstance<EnemiesShowCase>.Instance != null)
		{
			WeakGlobalInstance<EnemiesShowCase>.Instance.Reload(WaveManager.WaveType.Wave_SinglePlayer, Singleton<Profile>.Instance.waveToPlay);
			WeakGlobalInstance<EnemiesShowCase>.Instance.highlight = true;
		}
	}

	private bool IsPointInAnySlider(Vector2 screenPos)
	{
		if (currentStep != 0 || isCollapsed)
		{
			return false;
		}
		for (int i = 0; i < sliderScreenRects.Length; i++)
		{
			if (sliderScreenRects[i].Contains(screenPos))
			{
				return true;
			}
		}
		return false;
	}

	private void HandleTouchDragScroll(Rect viewRect, float maxScrollY, ref Vector2 scrollPos)
	{
		Event e = Event.current;
		if (e == null)
		{
			return;
		}
		if (e.type == EventType.MouseDown && viewRect.Contains(e.mousePosition))
		{
			if (IsPointInAnySlider(e.mousePosition))
			{
				isDraggingScroll = false;
				return;
			}
			isDraggingScroll = true;
			dragLastY = e.mousePosition.y;
			dragTotalMoved = 0f;
		}
		else if (e.type == EventType.MouseDrag && isDraggingScroll)
		{
			if (activeSliderIndex >= 0)
			{
				isDraggingScroll = false;
				return;
			}
			float dy = e.mousePosition.y - dragLastY;
			dragLastY = e.mousePosition.y;
			dragTotalMoved += Mathf.Abs(dy);
			scrollPos.y = Mathf.Clamp(scrollPos.y - dy, 0f, Mathf.Max(0f, maxScrollY));
			if (dragTotalMoved > 12f)
			{
				e.Use();
			}
		}
		else if (e.type == EventType.MouseUp)
		{
			isDraggingScroll = false;
			if (activeSliderIndex >= 0 && !viewRect.Contains(e.mousePosition))
			{
				activeSliderIndex = -1;
			}
		}
	}

	private void OnGUI()
	{
		if (!isOpen)
		{
			activeOverlayRect = Rect.zero;
			return;
		}
		if (WeakGlobalMonoBehavior<EquipMenuImpl>.Exists && (WeakGlobalMonoBehavior<EquipMenuImpl>.Instance.IsShowingEnemyInfo || !WeakGlobalMonoBehavior<EquipMenuImpl>.Instance.IsOnWavePage))
		{
			activeOverlayRect = Rect.zero;
			return;
		}
		EnsureStyles();

		float pad = Mathf.Max(14f, Screen.width * 0.02f);
		float fullW = Screen.width - pad * 2f;
		float topH = Mathf.Max(46f, Screen.height * 0.08f);

		if (isCollapsed)
		{
			// Compact header strip at very top — native parchment wave info & full bright 3D EnemiesShowCase below remain completely unobstructed!
			float barH = topH + 16f;
			activeOverlayRect = new Rect(0f, 0f, Screen.width, barH);
			GUI.Box(activeOverlayRect, GUIContent.none, bgBoxStyle);
			DrawHeader(pad, 6f, fullW, topH);
			return;
		}

		// Expanded panel occupies ONLY the top 52% (leaving bottom 3D EnemiesShowCase & BACK/SHOP/NEXT buttons completely visible & interactive)
		float panelH = Screen.height * 0.525f;
		activeOverlayRect = new Rect(0f, 0f, Screen.width, panelH);
		GUI.Box(activeOverlayRect, GUIContent.none, bgBoxStyle);
		DrawHeader(pad, 6f, fullW, topH);

		float bodyY = topH + 12f;
		float bodyH = panelH - bodyY - 8f;
		GUI.Box(new Rect(pad - 3f, bodyY - 3f, fullW + 6f, bodyH + 6f), GUIContent.none, goldBorderStyle);
		GUI.Box(new Rect(pad, bodyY, fullW, bodyH), GUIContent.none, parchmentStyle);

		if (currentStep == 0)
		{
			DrawStep1Map(pad + 10f, bodyY + 8f, fullW - 20f, bodyH - 16f);
		}
		else
		{
			DrawStep2Enemies(pad + 10f, bodyY + 8f, fullW - 20f, bodyH - 16f);
		}
		if (Event.current != null && Event.current.rawType == EventType.MouseUp)
		{
			isDraggingScroll = false;
			activeSliderIndex = -1;
		}
	}

	private static readonly string[] kEnemyHeroIds = new string[8]
	{
		string.Empty,
		"HeroBalanced",
		"HeroAttack",
		"HeroDefense",
		"HeroAbility",
		"HeroLeadership",
		"HeroZombie",
		"HeroGhost_Bonus"
	};

	private static readonly string[] kEnemyHeroNames = new string[8]
	{
		"Không",
		"Samurai",
		"Kunoichi",
		"Ronin",
		"Pháp Sư",
		"Daimyo",
		"Zombie",
		"Hồn Ma"
	};

	private static readonly string[] kEnemyCharmIds = new string[10]
	{
		string.Empty,
		"haste",
		"power",
		"peace",
		"command",
		"magic",
		"Invincibility",
		"Destruction",
		"friendship",
		"TagTeam"
	};

	private static readonly string[] kEnemyCharmNames = new string[10]
	{
		"Không",
		"Nhanh",
		"Chí Mạng",
		"Hòa Bình",
		"Chỉ Huy",
		"Phép",
		"Bất Tử",
		"Hủy Diệt",
		"Tình Bạn",
		"Song Hành"
	};

	private static string GetHeroDisplayLabel(string heroId)
	{
		for (int i = 0; i < kEnemyHeroIds.Length; i++)
		{
			if (kEnemyHeroIds[i] == heroId)
			{
				return kEnemyHeroNames[i];
			}
		}
		return "Không";
	}

	private static string GetCharmDisplayLabel(string charmId)
	{
		for (int i = 0; i < kEnemyCharmIds.Length; i++)
		{
			if (kEnemyCharmIds[i] == charmId)
			{
				return kEnemyCharmNames[i];
			}
		}
		return "Không";
	}

	private static string GetCharmEffectHint(string charmId)
	{
		switch (charmId)
		{
		case "haste":
			return "Địch chạy & đánh nhanh x1.5";
		case "power":
			return "Địch +25% chí mạng (x1.5 DMG)";
		case "peace":
			return "Quân bạn bị giảm 50% sát thương";
		case "command":
			return "Giảm giá triệu hồi của tướng địch (-5)";
		case "magic":
			return "Tướng địch hồi chiêu nhanh hơn 20%";
		case "Invincibility":
			return "Tướng địch bật khiên bất tử khi giao tranh";
		case "Destruction":
			return "Tướng địch gọi mưa nổ hủy diệt phe bạn";
		case "friendship":
			return "Gọi thêm 1 đồng minh ngẫu nhiên cho địch";
		case "TagTeam":
			return "Tướng địch gọi thêm 1 tướng hỗ trợ song hành";
		default:
			return "Không dùng bùa lợi phe địch";
		}
	}

	private void DrawHeader(float x, float y, float fullW, float topH)
	{
		int mapIdx = Array.IndexOf(CustomWaveConfig.AvailableScenes, CustomWaveConfig.SelectedScene);
		if (mapIdx < 0) mapIdx = 0;
		string shortMap = CustomWaveConfig.SceneLabels[mapIdx];
		int total = CustomWaveConfig.GetTotalEnemies();
		string modeTag = CustomWaveConfig.IsReverseMode ? "ĐỐI NGƯỢC" : "THỦ CỔNG";
		string heroTag = string.IsNullOrEmpty(CustomWaveConfig.SelectedEnemyHeroId) ? string.Empty : (" | Tướng: " + GetHeroDisplayLabel(CustomWaveConfig.SelectedEnemyHeroId));
		string charmTag = string.IsNullOrEmpty(CustomWaveConfig.EnemyCharm) ? string.Empty : (" | Bùa: " + GetCharmDisplayLabel(CustomWaveConfig.EnemyCharm));

		string summary = isCollapsed
			? (modeTag + ": " + shortMap + " | " + total + " quái" + heroTag + charmTag)
			: ("CUSTOM WAVE (" + modeTag + " | " + total + " quái)");
		GUI.Label(new Rect(x, y, fullW * 0.44f, topH), summary, titleStyle);

		if (!isCollapsed)
		{
			float tabW = Mathf.Max(140f, fullW * 0.16f);
			float tabX = x + fullW * 0.44f;
			if (GUI.Button(new Rect(tabX, y + 2f, tabW, topH - 4f), "1. CHỌN MAP", currentStep == 0 ? stepActiveStyle : stepInactiveStyle))
			{
				currentStep = 0;
			}
			if (GUI.Button(new Rect(tabX + tabW + 8f, y + 2f, tabW, topH - 4f), "2. CHỌN QUÁI", currentStep == 1 ? stepActiveStyle : stepInactiveStyle))
			{
				currentStep = 1;
			}
		}

		float colW = Mathf.Max(150f, fullW * 0.15f);
		if (GUI.Button(new Rect(x + fullW - colW, y + 2f, colW, topH - 4f), isCollapsed ? "MỞ BẢNG CHỌN" : "THU GỌN", activeBtnStyle))
		{
			isCollapsed = !isCollapsed;
			if (isCollapsed)
			{
				ReloadShowcase();
			}
		}
	}

	private void DrawStep1Map(float x, float y, float w, float h)
	{
		float leftW = w * 0.57f;
		float rightX = x + leftW + 10f;
		float rightW = w - leftW - 10f;

		// Left: 3x3 grid (7 scenic Maps + 2 Game Mode cards)
		int cols = 3;
		int rows = 3;
		float gap = 8f;
		float cardW = (leftW - gap * (cols - 1)) / cols;
		float cardH = (h - gap * (rows - 1)) / rows;

		for (int i = 0; i < CustomWaveConfig.AvailableScenes.Length; i++)
		{
			int r = i / cols;
			int c = i % cols;
			float cx = x + c * (cardW + gap);
			float cy = y + r * (cardH + gap);
			string scene = CustomWaveConfig.AvailableScenes[i];
			string label = CustomWaveConfig.SceneLabels[i];
			bool selected = CustomWaveConfig.SelectedScene == scene;

			if (selected)
			{
				GUI.Box(new Rect(cx - 3f, cy - 3f, cardW + 6f, cardH + 6f), GUIContent.none, goldBorderStyle);
			}
			GUI.Box(new Rect(cx, cy, cardW, cardH), GUIContent.none, darkCardStyle);
			if (mapPreviews != null && i < mapPreviews.Length && mapPreviews[i] != null)
			{
				GUI.DrawTexture(new Rect(cx + 3f, cy + 3f, cardW - 6f, cardH - 26f), mapPreviews[i], ScaleMode.StretchToFill);
			}
			GUI.Label(new Rect(cx + 3f, cy + cardH - 24f, cardW - 6f, 22f), (selected ? "[✓] " : "") + label, lightLabelStyle);

			if (GUI.Button(new Rect(cx, cy, cardW, cardH), GUIContent.none, GUIStyle.none))
			{
				CustomWaveConfig.SelectedScene = scene;
				CustomWaveConfig.Version++;
			}
		}

		// Slots 7 & 8: Mode cards (Defend Gate vs Reverse / Attack Enemy Gate)
		for (int m = 0; m < 2; m++)
		{
			int slot = 7 + m;
			int r = slot / cols;
			int c = slot % cols;
			float cx = x + c * (cardW + gap);
			float cy = y + r * (cardH + gap);
			bool isRevCard = (m == 1);
			bool selected = CustomWaveConfig.IsReverseMode == isRevCard;

			if (selected)
			{
				GUI.Box(new Rect(cx - 3f, cy - 3f, cardW + 6f, cardH + 6f), GUIContent.none, goldBorderStyle);
			}
			GUI.Box(new Rect(cx, cy, cardW, cardH), GUIContent.none, selected ? activeBtnStyle : darkCardStyle);
			string modeTitle = isRevCard ? ((selected ? "[✓] " : "") + "ĐỐI NGƯỢC") : ((selected ? "[✓] " : "") + "THỦ CỔNG");
			string modeSub = isRevCard ? "Bạn đi công cổng địch\nChuông/Cầu/Tháp của địch" : "Bạn thủ cổng mình\nQuái & Tướng địch tấn công";
			GUI.Label(new Rect(cx + 4f, cy + 4f, cardW - 8f, 24f), modeTitle, lightLabelStyle);
			GUI.Label(new Rect(cx + 4f, cy + 28f, cardW - 8f, cardH - 32f), modeSub, smallSubStyle);
			if (GUI.Button(new Rect(cx, cy, cardW, cardH), GUIContent.none, GUIStyle.none))
			{
				CustomWaveConfig.IsReverseMode = isRevCard;
				CustomWaveConfig.Version++;
			}
		}

		// Right: Enemy Commander, Enemy Charm, Multipliers, Ally Strength, Drop Rates & Spawn speed
		GUI.Box(new Rect(rightX, y, rightW, h), GUIContent.none, rowBgStyle);
		float nextH = Mathf.Max(36f, h * 0.13f);
		float nextY = y + h - nextH - 6f;
		float scrollAreaH = Mathf.Max(40f, nextY - (y + 10f));
		float scrollBarW = (vScrollBarStyle != null) ? vScrollBarStyle.fixedWidth : 40f;
		Rect sViewRect = new Rect(rightX + 6f, y + 6f, rightW - 12f, scrollAreaH);

		float rowBtnH = Mathf.Max(28f, h * 0.11f);
		float labelH = 22f;
		float rowStep = labelH + rowBtnH + 10f;
		float smallGap = 4f;
		float heroSectionH = (labelH + 2f) + (rowBtnH * 2f + smallGap) + (labelH + 6f);
		float skinSectionH = (labelH + 2f + rowBtnH + 6f) * 2f;
		float lsSectionH = labelH + 2f + rowBtnH + 6f;
		float charmSectionH = (labelH + 2f) + (rowBtnH * 2f + smallGap) + (labelH + 8f);
		float commanderSliderY = 2f + heroSectionH;
		float slidersStartY = commanderSliderY + rowStep + skinSectionH + lsSectionH + charmSectionH;
		float contentH = slidersStartY + rowStep * 7f + 6f;
		float innerW = sViewRect.width - scrollBarW - 8f;

		float defW = Mathf.Max(52f, innerW * 0.16f);
		float trackW = innerW - defW - 6f;
		for (int i = 0; i < sliderScreenRects.Length; i++)
		{
			float sliderY = i == 6 ? commanderSliderY : slidersStartY + rowStep * i;
			float sy = sViewRect.y - settingsScrollPos.y + sliderY + labelH + 2f;
			sliderScreenRects[i] = new Rect(sViewRect.x, sy, trackW, rowBtnH);
		}

		Rect sDragRect = new Rect(sViewRect.x, sViewRect.y, sViewRect.width - scrollBarW - 4f, sViewRect.height);
		HandleTouchDragScroll(sDragRect, contentH - sViewRect.height, ref settingsScrollPos);

		GUIStyle prevSThumb = GUI.skin.verticalScrollbarThumb;
		GUIStyle prevSUp = GUI.skin.verticalScrollbarUpButton;
		GUIStyle prevSDown = GUI.skin.verticalScrollbarDownButton;
		GUI.skin.verticalScrollbarThumb = vScrollThumbStyle;
		GUI.skin.verticalScrollbarUpButton = GUIStyle.none;
		GUI.skin.verticalScrollbarDownButton = GUIStyle.none;

		settingsScrollPos = GUI.BeginScrollView(sViewRect, settingsScrollPos, new Rect(0f, 0f, innerW, contentH), false, true, GUIStyle.none, vScrollBarStyle);
		float cyRight = 2f;

		// Enemy Commander Hero selector (2 rows x 4 buttons)
		GUI.Label(new Rect(0f, cyRight, innerW, labelH), "Chủ Tướng Đội Địch:", sectionStyle);
		cyRight += labelH + 2f;
		float hw = (innerW - 12f) / 4f;
		for (int i = 0; i < kEnemyHeroIds.Length; i++)
		{
			int hr = i / 4;
			int hc = i % 4;
			bool sel = CustomWaveConfig.SelectedEnemyHeroId == kEnemyHeroIds[i];
			Rect bRect = new Rect(hc * (hw + 4f), cyRight + hr * (rowBtnH + smallGap), hw, rowBtnH);
			if (GUI.Button(bRect, kEnemyHeroNames[i], sel ? activeBtnStyle : btnStyle) && dragTotalMoved <= 12f)
			{
				CustomWaveConfig.SelectedEnemyHeroId = kEnemyHeroIds[i];
				CustomWaveConfig.Version++;
			}
		}
		cyRight += rowBtnH * 2f + smallGap;
		string heroInfo;
		if (string.IsNullOrEmpty(CustomWaveConfig.SelectedEnemyHeroId) || !Singleton<Profile>.Exists)
		{
			heroInfo = CustomWaveConfig.HasEnemyMount
				? "Samurai cơ bản cưỡi Heroic Mount"
				: "Không có chủ tướng (chỉ quái wave" + (CustomWaveConfig.IsReverseMode ? " + triệu hồi + công trình)" : ")");
		}
		else
		{
			Profile prof = Singleton<Profile>.Instance;
			string eh = CustomWaveConfig.SelectedEnemyHeroId;
			int abCnt = Mathf.Min(prof.GetMaxSelectedAbilities(eh), MultiplayerProfileLoadout.kMaxAbilities);
			heroInfo = string.Format("Lv.{0} | Kiếm {1} | Cung {2} | {3} ô kỹ năng ngẫu nhiên",
				prof.GetHeroLevel(eh), prof.GetMeleeWeaponLevel(eh), prof.GetRangedWeaponLevel(eh), abCnt);
		}
		GUI.Label(new Rect(0f, cyRight, innerW, labelH), heroInfo, smallHintStyle);
		cyRight += labelH + 6f;

		DrawSliderRow(6, ref cyRight, innerW, labelH, rowBtnH, "Sức Mạnh Chủ Tướng Địch:", 5f, 0.1f, 1f, "1x", false, ref CustomWaveConfig.EnemyCommanderStrengthMultiplier, 0.1f);

		// Player Hero Skin & Enemy Commander Skin selectors (3 buttons each)
		string[] skinLabels = new string[3] { "Mặc Định", "Biến Thể / Zombie", "Vàng / Tím" };
		float skW = (innerW - 8f) / 3f;
		GUI.Label(new Rect(0f, cyRight, innerW, labelH), "Skin Hero Phe Ta:", sectionStyle);
		cyRight += labelH + 2f;
		for (int s = 0; s < 3; s++)
		{
			bool sSel = CustomWaveConfig.PlayerHeroSkin == s;
			if (GUI.Button(new Rect(s * (skW + 4f), cyRight, skW, rowBtnH), skinLabels[s], sSel ? activeBtnStyle : btnStyle) && dragTotalMoved <= 12f)
			{
				CustomWaveConfig.PlayerHeroSkin = s;
			}
		}
		cyRight += rowBtnH + 6f;

		GUI.Label(new Rect(0f, cyRight, innerW, labelH), "Skin Chủ Tướng Địch:", sectionStyle);
		cyRight += labelH + 2f;
		for (int s = 0; s < 3; s++)
		{
			bool sSel = CustomWaveConfig.EnemyHeroSkin == s;
			if (GUI.Button(new Rect(s * (skW + 4f), cyRight, skW, rowBtnH), skinLabels[s], sSel ? activeBtnStyle : btnStyle) && dragTotalMoved <= 12f)
			{
				CustomWaveConfig.EnemyHeroSkin = s;
			}
		}
		cyRight += rowBtnH + 6f;

		// Legendary Strike toggles (Player & Enemy AI)
		GUI.Label(new Rect(0f, cyRight, innerW, labelH), "Legendary Strike (Đòn Huyền Thoại):", sectionStyle);
		cyRight += labelH + 2f;
		float lsW = (innerW - 6f) / 2f;
		string playerLsLabel = CustomWaveConfig.EnablePlayerLegendaryStrike ? "Phe Ta: BẬT" : "Phe Ta: TẮT";
		if (GUI.Button(new Rect(0f, cyRight, lsW, rowBtnH), playerLsLabel, CustomWaveConfig.EnablePlayerLegendaryStrike ? activeBtnStyle : btnStyle) && dragTotalMoved <= 12f)
		{
			CustomWaveConfig.EnablePlayerLegendaryStrike = !CustomWaveConfig.EnablePlayerLegendaryStrike;
		}
		string enemyLsLabel = CustomWaveConfig.EnableEnemyLegendaryStrike ? "Phe Địch (AI): BẬT" : "Phe Địch (AI): TẮT";
		if (GUI.Button(new Rect(lsW + 6f, cyRight, lsW, rowBtnH), enemyLsLabel, CustomWaveConfig.EnableEnemyLegendaryStrike ? activeBtnStyle : btnStyle) && dragTotalMoved <= 12f)
		{
			CustomWaveConfig.EnableEnemyLegendaryStrike = !CustomWaveConfig.EnableEnemyLegendaryStrike;
		}
		cyRight += rowBtnH + 6f;

		// Enemy Charm selector (2 rows x 5 buttons)
		GUI.Label(new Rect(0f, cyRight, innerW, labelH), "Bùa Lợi Đội Địch:", sectionStyle);
		cyRight += labelH + 2f;
		float cw = (innerW - 16f) / 5f;
		for (int i = 0; i < kEnemyCharmIds.Length; i++)
		{
			int cr = i / 5;
			int cc = i % 5;
			bool sel = CustomWaveConfig.EnemyCharm == kEnemyCharmIds[i];
			Rect cRect = new Rect(cc * (cw + 4f), cyRight + cr * (rowBtnH + smallGap), cw, rowBtnH);
			if (GUI.Button(cRect, kEnemyCharmNames[i], sel ? activeBtnStyle : btnStyle) && dragTotalMoved <= 12f)
			{
				CustomWaveConfig.EnemyCharm = kEnemyCharmIds[i];
			}
		}
		cyRight += rowBtnH * 2f + smallGap;
		GUI.Label(new Rect(0f, cyRight, innerW, labelH), GetCharmEffectHint(CustomWaveConfig.EnemyCharm), smallHintStyle);
		cyRight += labelH + 8f;

		DrawSliderRow(0, ref cyRight, innerW, labelH, rowBtnH, "Máu Quái (HP):", 5f, 0.1f, 1f, "1x", false, ref CustomWaveConfig.HealthMultiplier);
		DrawSliderRow(1, ref cyRight, innerW, labelH, rowBtnH, "Sát Thương Quái (DMG):", 5f, 0.1f, 1f, "1x", false, ref CustomWaveConfig.DamageMultiplier);
		DrawSliderRow(2, ref cyRight, innerW, labelH, rowBtnH, "Sức Mạnh Quân Phe Ta:", 5f, 0.1f, 1f, "1x", false, ref CustomWaveConfig.AllyStrengthMultiplier);
		DrawSliderRow(3, ref cyRight, innerW, labelH, rowBtnH, "Tỷ Lệ Rớt Xu Vàng (Boss/Hero):", 1f, 0.01f, -1f, "M.Đ", true, ref CustomWaveConfig.BossGemDropRate);
		DrawSliderRow(4, ref cyRight, innerW, labelH, rowBtnH, "Tỷ Lệ Rớt Hộp Quà (Boss/Hero):", 1f, 0.01f, -1f, "M.Đ", true, ref CustomWaveConfig.BossPresentDropRate);
		DrawSliderRow(5, ref cyRight, innerW, labelH, rowBtnH, "Sức Mạnh Legendary Strike:", 5f, 0.1f, 1f, "1x", false, ref CustomWaveConfig.LegendaryStrikePowerMultiplier);

		GUI.Label(new Rect(0f, cyRight, innerW, labelH), "Tốc Độ Ra Quái:", sectionStyle);
		cyRight += labelH + 2f;
		float sw = (innerW - 8f) / 3f;
		bool fastSel = Mathf.Approximately(CustomWaveConfig.SpawnDelayMin, 0.5f);
		bool normSel = Mathf.Approximately(CustomWaveConfig.SpawnDelayMin, 1.5f);
		bool slowSel = Mathf.Approximately(CustomWaveConfig.SpawnDelayMin, 3.0f);
		if (GUI.Button(new Rect(0f, cyRight, sw, rowBtnH), "Nhanh", fastSel ? activeBtnStyle : btnStyle) && dragTotalMoved <= 12f)
		{
			CustomWaveConfig.SpawnDelayMin = 0.5f;
			CustomWaveConfig.SpawnDelayMax = 1.2f;
		}
		if (GUI.Button(new Rect(sw + 4f, cyRight, sw, rowBtnH), "Vừa", normSel ? activeBtnStyle : btnStyle) && dragTotalMoved <= 12f)
		{
			CustomWaveConfig.SpawnDelayMin = 1.5f;
			CustomWaveConfig.SpawnDelayMax = 3.0f;
		}
		if (GUI.Button(new Rect((sw + 4f) * 2f, cyRight, sw, rowBtnH), "Chậm", slowSel ? activeBtnStyle : btnStyle) && dragTotalMoved <= 12f)
		{
			CustomWaveConfig.SpawnDelayMin = 3.0f;
			CustomWaveConfig.SpawnDelayMax = 5.0f;
		}

		GUI.EndScrollView();
		GUI.skin.verticalScrollbarThumb = prevSThumb;
		GUI.skin.verticalScrollbarUpButton = prevSUp;
		GUI.skin.verticalScrollbarDownButton = prevSDown;

		if (GUI.Button(new Rect(rightX + 10f, nextY, rightW - 20f, nextH), "TIẾP: CHỌN QUÁI >>", activeBtnStyle))
		{
			currentStep = 1;
		}
	}

	private void DrawSliderRow(int sliderIndex, ref float cyRight, float innerW, float labelH, float rowBtnH, string label, float maxVal, float step, float resetVal, string resetLabel, bool isPercent, ref float target, float minVal = 0f)
	{
		bool isDefault = isPercent && target < 0f;
		string valText = isDefault ? "M.Định" : (isPercent ? (Mathf.RoundToInt(target * 100f) + "%") : (target.ToString("0.0") + "x"));
		GUI.Label(new Rect(0f, cyRight, innerW, labelH), label + "  " + valText, sectionStyle);
		cyRight += labelH + 2f;

		float defW = Mathf.Max(52f, innerW * 0.16f);
		float trackW = innerW - defW - 6f;
		Rect trackRect = new Rect(0f, cyRight, trackW, rowBtnH);

		GUI.Box(trackRect, GUIContent.none, darkCardStyle);
		float fillRatio = isDefault ? 0f : Mathf.Clamp01(target / Mathf.Max(0.001f, maxVal));
		if (fillRatio > 0f)
		{
			GUI.Box(new Rect(trackRect.x + 2f, trackRect.y + 2f, Mathf.Max(4f, (trackRect.width - 4f) * fillRatio), trackRect.height - 4f), GUIContent.none, goldBorderStyle);
		}
		if (!isDefault)
		{
			float knobW = 10f;
			float knobX = trackRect.x + Mathf.Clamp((trackRect.width - knobW) * fillRatio, 0f, trackRect.width - knobW);
			GUI.Box(new Rect(knobX, trackRect.y, knobW, trackRect.height), GUIContent.none, activeBtnStyle);
		}
		string trackHint = isDefault ? "Kéo để chỉnh (0% - 100%)" : (isPercent ? valText : (valText + "  (" + minVal.ToString("0.#") + " - " + maxVal.ToString("0") + ")"));
		GUI.Label(trackRect, trackHint, lightLabelStyle);

		Event e = Event.current;
		if (e != null)
		{
			if (e.type == EventType.MouseDown && trackRect.Contains(e.mousePosition))
			{
				activeSliderIndex = sliderIndex;
				float p = Mathf.Clamp01((e.mousePosition.x - trackRect.x) / Mathf.Max(1f, trackRect.width));
				target = Mathf.Clamp(Mathf.Round((p * maxVal) / step) * step, minVal, maxVal);
				e.Use();
			}
			else if (e.type == EventType.MouseDrag && activeSliderIndex == sliderIndex)
			{
				float p = Mathf.Clamp01((e.mousePosition.x - trackRect.x) / Mathf.Max(1f, trackRect.width));
				target = Mathf.Clamp(Mathf.Round((p * maxVal) / step) * step, minVal, maxVal);
				e.Use();
			}
			else if (e.type == EventType.MouseUp && activeSliderIndex == sliderIndex)
			{
				activeSliderIndex = -1;
				e.Use();
			}
		}

		bool resetSelected = isPercent ? isDefault : Mathf.Approximately(target, resetVal);
		if (GUI.Button(new Rect(trackW + 6f, cyRight, defW, rowBtnH), resetLabel, resetSelected ? activeBtnStyle : btnStyle) && dragTotalMoved <= 12f)
		{
			target = resetVal;
		}
		cyRight += rowBtnH + 8f;
	}

	private void DrawStep2Enemies(float x, float y, float w, float h)
	{
		float topBarH = 30f;
		GUI.Label(new Rect(x, y, w * 0.78f, topBarH), "Vuốt lên/xuống trên danh sách để cuộn  |  Bấm - / + để chỉnh số lượng", sectionStyle);
		if (GUI.Button(new Rect(x + w - 120f, y, 120f, topBarH), "XÓA HẾT", btnStyle))
		{
			CustomWaveConfig.EnemyCounts.Clear();
			CustomWaveConfig.Version++;
			ReloadShowcase();
		}

		Rect viewRect = new Rect(x, y + topBarH + 6f, w, h - topBarH - 6f);
		float scrollBarW = (vScrollBarStyle != null) ? vScrollBarStyle.fixedWidth : 40f;
		float rowH = Mathf.Max(58f, Screen.height * 0.088f);
		int eCount = (cachedEnemyIds != null) ? cachedEnemyIds.Count : 0;
		float contentH = eCount * (rowH + 6f);

		Rect dragRect = new Rect(viewRect.x, viewRect.y, viewRect.width - scrollBarW - 6f, viewRect.height);
		HandleTouchDragScroll(dragRect, contentH - viewRect.height, ref enemyScrollPos);

		GUIStyle prevThumb = GUI.skin.verticalScrollbarThumb;
		GUIStyle prevUp = GUI.skin.verticalScrollbarUpButton;
		GUIStyle prevDown = GUI.skin.verticalScrollbarDownButton;
		GUI.skin.verticalScrollbarThumb = vScrollThumbStyle;
		GUI.skin.verticalScrollbarUpButton = GUIStyle.none;
		GUI.skin.verticalScrollbarDownButton = GUIStyle.none;

		float ew = w - scrollBarW - 10f;
		enemyScrollPos = GUI.BeginScrollView(viewRect, enemyScrollPos, new Rect(0f, 0f, ew, contentH), false, true, GUIStyle.none, vScrollBarStyle);
		float iconSz = rowH - 8f;
		float pmW = Mathf.Max(70f, ew * 0.085f);
		float cntW = Mathf.Max(60f, ew * 0.07f);
		float nameX = iconSz + 14f;
		float nameW = ew - nameX - (pmW * 2f + cntW + 24f);

		for (int i = 0; i < eCount; i++)
		{
			float ey = i * (rowH + 6f);
			if (ey + rowH < enemyScrollPos.y - 40f || ey > enemyScrollPos.y + viewRect.height + 40f)
			{
				continue;
			}

			string id = cachedEnemyIds[i];
			string name = cachedEnemyNames[id];
			bool isBoss = cachedEnemyBoss[id];
			int cnt = CustomWaveConfig.GetCount(id);

			GUI.Box(new Rect(0f, ey, ew, rowH), GUIContent.none, cnt > 0 ? rowSelBgStyle : rowBgStyle);

			Texture2D thumb = EnemyPortraitCache.GetPortrait(id);
			if (thumb != null)
			{
				GUI.DrawTexture(new Rect(6f, ey + 4f, iconSz, iconSz), thumb, ScaleMode.ScaleToFit);
			}
			else
			{
				GUI.Box(new Rect(6f, ey + 4f, iconSz, iconSz), "...", darkCardStyle);
			}

			int group = GetEnemyGroup(id);
			string prefix = group == 0 ? "[LÍNH PHE TA] " : (group == 1 ? "[RISING PHE TA] " : (id.StartsWith("EnemyHero_") ? "[HERO] " : (isBoss ? "[BOSS] " : "")));
			string display = prefix + name;
			GUI.Label(new Rect(nameX, ey, nameW, rowH), display, darkLabelStyle);

			float bx = nameX + nameW + 6f;
			if (GUI.Button(new Rect(bx, ey + 5f, pmW, rowH - 10f), "-", pmBtnStyle) && dragTotalMoved <= 12f)
			{
				CustomWaveConfig.SetCount(id, cnt - 1);
				ReloadShowcase();
			}
			bx += pmW + 4f;
			GUI.Label(new Rect(bx, ey, cntW, rowH), cnt.ToString(), countStyle);
			bx += cntW + 4f;
			if (GUI.Button(new Rect(bx, ey + 5f, pmW, rowH - 10f), "+", cnt > 0 ? pmActiveBtnStyle : pmBtnStyle) && dragTotalMoved <= 12f)
			{
				CustomWaveConfig.SetCount(id, cnt + 1);
				ReloadShowcase();
			}
		}
		GUI.EndScrollView();

		GUI.skin.verticalScrollbarThumb = prevThumb;
		GUI.skin.verticalScrollbarUpButton = prevUp;
		GUI.skin.verticalScrollbarDownButton = prevDown;
	}
}
