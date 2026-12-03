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
	private Rect slider1ScreenRect;
	private Rect slider2ScreenRect;

	// Enemy data
	private List<string> cachedEnemyIds;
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
		if (cachedEnemyIds != null && cachedEnemyIds.Count >= ids.Length)
		{
			return;
		}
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
			EnemySchema schema = Singleton<EnemiesDatabase>.Instance[id];
			if (schema == null)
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
			cachedEnemyNames[id] = disp;
			cachedEnemyBoss[id] = schema.boss;
		}
		cachedEnemyIds.Sort((string a, string b) => string.Compare(cachedEnemyNames[a], cachedEnemyNames[b], StringComparison.OrdinalIgnoreCase));
	}

	private void Update()
	{
		if (!isOpen || cachedEnemyIds == null || thumbBuildCursor >= cachedEnemyIds.Count)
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

		float scrollBarW = Mathf.Max(40f, Screen.width * 0.038f);
		vScrollBarStyle = new GUIStyle(GUI.skin.verticalScrollbar);
		vScrollBarStyle.fixedWidth = scrollBarW;
		vScrollBarStyle.normal.background = MakeTex(new Color(0.24f, 0.12f, 0.07f, 0.92f));

		vScrollThumbStyle = new GUIStyle(GUI.skin.verticalScrollbarThumb);
		vScrollThumbStyle.fixedWidth = scrollBarW;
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

	private void HandleTouchDragScroll(Rect viewRect, float maxScrollY, ref Vector2 scrollPos)
	{
		Event e = Event.current;
		if (e == null)
		{
			return;
		}
		if (e.type == EventType.MouseDown && viewRect.Contains(e.mousePosition))
		{
			if (currentStep == 0 && !isCollapsed && (slider1ScreenRect.Contains(e.mousePosition) || slider2ScreenRect.Contains(e.mousePosition)))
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
		}
	}

	private void OnGUI()
	{
		if (!isOpen)
		{
			activeOverlayRect = Rect.zero;
			return;
		}
		if (WeakGlobalMonoBehavior<EquipMenuImpl>.Exists && WeakGlobalMonoBehavior<EquipMenuImpl>.Instance.IsShowingEnemyInfo)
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

	private void DrawHeader(float x, float y, float fullW, float topH)
	{
		int mapIdx = Array.IndexOf(CustomWaveConfig.AvailableScenes, CustomWaveConfig.SelectedScene);
		if (mapIdx < 0) mapIdx = 0;
		string shortMap = CustomWaveConfig.SceneLabels[mapIdx];
		int total = CustomWaveConfig.GetTotalEnemies();

		string summary = isCollapsed
			? ("CUSTOM WAVE: " + shortMap + "  |  " + total + " quái  (Chạm quái ở dưới để xem chỉ số)")
			: ("CUSTOM WAVE  (" + total + " quái)");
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
		float leftW = w * 0.63f;
		float rightX = x + leftW + 12f;
		float rightW = w - leftW - 12f;

		// Left: 3x3 scenic Map cards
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

		// Right: Multipliers, Ally Strength, Boss/Hero Drop Rates & Spawn speed
		GUI.Box(new Rect(rightX, y, rightW, h), GUIContent.none, rowBgStyle);
		float nextH = Mathf.Max(36f, h * 0.13f);
		float nextY = y + h - nextH - 6f;
		float scrollAreaH = Mathf.Max(40f, nextY - (y + 10f));
		float scrollBarW = (vScrollBarStyle != null) ? vScrollBarStyle.fixedWidth : 40f;
		Rect sViewRect = new Rect(rightX + 6f, y + 6f, rightW - 12f, scrollAreaH);

		float rowBtnH = Mathf.Max(30f, h * 0.115f);
		float labelH = 22f;
		float rowStep = labelH + rowBtnH + 10f;
		float contentH = rowStep * 6f + 6f;
		float innerW = sViewRect.width - scrollBarW - 8f;

		float defW = Mathf.Max(52f, innerW * 0.16f);
		float trackW = innerW - defW - 6f;
		float s1Y = sViewRect.y - settingsScrollPos.y + 2f + rowStep * 3f + labelH + 2f;
		float s2Y = sViewRect.y - settingsScrollPos.y + 2f + rowStep * 4f + labelH + 2f;
		slider1ScreenRect = new Rect(sViewRect.x, s1Y, trackW, rowBtnH);
		slider2ScreenRect = new Rect(sViewRect.x, s2Y, trackW, rowBtnH);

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

		float[] mults = new float[5] { 0.5f, 1f, 2f, 3f, 5f };
		string[] multLabels = new string[5] { "0.5x", "1x", "2x", "3x", "5x" };

		DrawOptionRow(ref cyRight, innerW, labelH, rowBtnH, "Máu Quái (HP):", mults, multLabels, ref CustomWaveConfig.HealthMultiplier);
		DrawOptionRow(ref cyRight, innerW, labelH, rowBtnH, "Sát Thương Quái (DMG):", mults, multLabels, ref CustomWaveConfig.DamageMultiplier);
		DrawOptionRow(ref cyRight, innerW, labelH, rowBtnH, "Sức Mạnh Quân Phe Ta:", mults, multLabels, ref CustomWaveConfig.AllyStrengthMultiplier);
		DrawPercentSliderRow(0, ref cyRight, innerW, labelH, rowBtnH, "Tỷ Lệ Rớt Xu Vàng (Boss/Hero):", ref CustomWaveConfig.BossGemDropRate);
		DrawPercentSliderRow(1, ref cyRight, innerW, labelH, rowBtnH, "Tỷ Lệ Rớt Hộp Quà (Boss/Hero):", ref CustomWaveConfig.BossPresentDropRate);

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

	private void DrawOptionRow(ref float cyRight, float innerW, float labelH, float rowBtnH, string label, float[] values, string[] labels, ref float target)
	{
		float mw = (innerW - 4f * (values.Length - 1)) / values.Length;
		GUI.Label(new Rect(0f, cyRight, innerW, labelH), label, sectionStyle);
		cyRight += labelH + 2f;
		for (int i = 0; i < values.Length; i++)
		{
			bool sel = Mathf.Approximately(target, values[i]);
			if (GUI.Button(new Rect(i * (mw + 4f), cyRight, mw, rowBtnH), labels[i], sel ? activeBtnStyle : btnStyle) && dragTotalMoved <= 12f)
			{
				target = values[i];
			}
		}
		cyRight += rowBtnH + 8f;
	}

	private void DrawPercentSliderRow(int sliderIndex, ref float cyRight, float innerW, float labelH, float rowBtnH, string label, ref float target)
	{
		bool isDefault = target < 0f;
		string valText = isDefault ? "M.Định" : (Mathf.RoundToInt(target * 100f) + "%");
		GUI.Label(new Rect(0f, cyRight, innerW, labelH), label + "  " + valText, sectionStyle);
		cyRight += labelH + 2f;

		float defW = Mathf.Max(52f, innerW * 0.16f);
		float trackW = innerW - defW - 6f;
		Rect trackRect = new Rect(0f, cyRight, trackW, rowBtnH);

		GUI.Box(trackRect, GUIContent.none, darkCardStyle);
		float fillRatio = isDefault ? 0f : Mathf.Clamp01(target);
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
		GUI.Label(trackRect, isDefault ? "Kéo để chỉnh (0% - 100%)" : (Mathf.RoundToInt(fillRatio * 100f) + "%"), lightLabelStyle);

		Event e = Event.current;
		if (e != null)
		{
			if (e.type == EventType.MouseDown && trackRect.Contains(e.mousePosition))
			{
				activeSliderIndex = sliderIndex;
				float p = Mathf.Clamp01((e.mousePosition.x - trackRect.x) / Mathf.Max(1f, trackRect.width));
				target = Mathf.Round(p * 100f) / 100f;
				e.Use();
			}
			else if (e.type == EventType.MouseDrag && activeSliderIndex == sliderIndex)
			{
				float p = Mathf.Clamp01((e.mousePosition.x - trackRect.x) / Mathf.Max(1f, trackRect.width));
				target = Mathf.Round(p * 100f) / 100f;
				e.Use();
			}
			else if (e.type == EventType.MouseUp && activeSliderIndex == sliderIndex)
			{
				activeSliderIndex = -1;
				e.Use();
			}
		}

		if (GUI.Button(new Rect(trackW + 6f, cyRight, defW, rowBtnH), "M.Đ", isDefault ? activeBtnStyle : btnStyle) && dragTotalMoved <= 12f)
		{
			target = -1f;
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

			string prefix = id.StartsWith("EnemyHero_") ? "[HERO] " : (id.StartsWith("EnemyAlly_") ? "[PHE TA] " : (isBoss ? "[BOSS] " : ""));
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
