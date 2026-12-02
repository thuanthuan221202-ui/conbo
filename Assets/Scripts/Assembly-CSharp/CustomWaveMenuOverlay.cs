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

	// Touch-drag scroll state
	private Vector2 enemyScrollPos;
	private bool isDraggingScroll;
	private float dragStartY;
	private float dragLastY;
	private float dragTotalMoved;

	// Enemy data & lazy 3D thumbnails
	private List<string> cachedEnemyIds;
	private Dictionary<string, string> cachedEnemyNames = new Dictionary<string, string>();
	private Dictionary<string, bool> cachedEnemyBoss = new Dictionary<string, bool>();
	private Dictionary<string, Texture2D> enemyThumbs = new Dictionary<string, Texture2D>();
	private int thumbBuildCursor;

	// Offscreen 3D thumbnail renderer
	private Camera thumbCam;
	private Light thumbLight;
	private RenderTexture thumbRT;
	private const int ThumbLayer = 30;

	// Scenic map preview textures
	private Texture2D[] mapPreviews;

	// UI Styles & Textures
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
	private GUIStyle playBtnStyle;
	private GUIStyle backBtnStyle;
	private GUIStyle pmBtnStyle;
	private GUIStyle pmActiveBtnStyle;
	private GUIStyle rowBgStyle;
	private GUIStyle rowSelBgStyle;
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
		if (SingletonMonoBehaviour<InputManager>.Exists)
		{
			SingletonMonoBehaviour<InputManager>.Instance.InputEnabled = false;
		}
	}

	public static void Close(bool restoreInput = true)
	{
		isOpen = false;
		if (restoreInput && SingletonMonoBehaviour<InputManager>.Exists)
		{
			SingletonMonoBehaviour<InputManager>.Instance.InputEnabled = true;
		}
	}

	private void RefreshEnemyList()
	{
		if (cachedEnemyIds != null && cachedEnemyIds.Count > 0)
		{
			return;
		}
		cachedEnemyIds = new List<string>();
		cachedEnemyNames.Clear();
		cachedEnemyBoss.Clear();
		thumbBuildCursor = 0;
		if (!Singleton<EnemiesDatabase>.Exists || Singleton<EnemiesDatabase>.Instance.allIDs == null)
		{
			return;
		}
		string[] ids = Singleton<EnemiesDatabase>.Instance.allIDs;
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
		// Render 1 enemy 3D thumbnail per frame so UI stays 60fps
		string id = cachedEnemyIds[thumbBuildCursor++];
		if (!enemyThumbs.ContainsKey(id))
		{
			Texture2D tex = CaptureEnemyThumbnail(id);
			if (tex != null)
			{
				enemyThumbs[id] = tex;
			}
		}
	}

	private void EnsureThumbRenderer()
	{
		if (thumbCam != null)
		{
			return;
		}
		thumbRT = new RenderTexture(96, 96, 16, RenderTextureFormat.ARGB32);
		thumbRT.Create();

		GameObject camGo = new GameObject("CustomWaveThumbCam");
		camGo.transform.SetParent(transform, false);
		camGo.transform.position = new Vector3(0f, 5000f, -6f);
		camGo.transform.rotation = Quaternion.identity;
		thumbCam = camGo.AddComponent<Camera>();
		thumbCam.clearFlags = CameraClearFlags.SolidColor;
		thumbCam.backgroundColor = new Color(0f, 0f, 0f, 0f);
		thumbCam.cullingMask = 1 << ThumbLayer;
		thumbCam.orthographic = true;
		thumbCam.orthographicSize = 1.2f;
		thumbCam.nearClipPlane = 0.1f;
		thumbCam.farClipPlane = 30f;
		thumbCam.targetTexture = thumbRT;
		thumbCam.enabled = false;

		GameObject lightGo = new GameObject("CustomWaveThumbLight");
		lightGo.transform.SetParent(transform, false);
		lightGo.transform.rotation = Quaternion.Euler(30f, -35f, 0f);
		thumbLight = lightGo.AddComponent<Light>();
		thumbLight.type = LightType.Directional;
		thumbLight.intensity = 1.25f;
		thumbLight.cullingMask = 1 << ThumbLayer;
		thumbLight.enabled = false;
	}

	private static void SetLayerRecursive(GameObject go, int layer)
	{
		go.layer = layer;
		for (int i = 0; i < go.transform.childCount; i++)
		{
			SetLayerRecursive(go.transform.GetChild(i).gameObject, layer);
		}
	}

	private Texture2D CaptureEnemyThumbnail(string enemyId)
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
				return null;
			}
			Singleton<EnemiesDatabase>.Instance.LoadInGameData(enemyId);
			GameObject model = CharacterSchema.Deserialize(schema.resources);
			if (model == null)
			{
				return null;
			}

			EnsureThumbRenderer();
			model.SetActive(true);
			model.transform.position = new Vector3(0f, 5000f, 0f);
			model.transform.rotation = Quaternion.Euler(0f, 155f, 0f);
			SetLayerRecursive(model, ThumbLayer);

			Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
			if (renderers == null || renderers.Length == 0)
			{
				Destroy(model);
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

			float maxExtent = Mathf.Max(bounds.extents.x, bounds.extents.y, 0.4f);
			thumbCam.transform.position = new Vector3(bounds.center.x, bounds.center.y, bounds.center.z - 8f);
			thumbCam.orthographicSize = maxExtent * 1.18f;

			thumbLight.enabled = true;
			RenderTexture prev = RenderTexture.active;
			RenderTexture.active = thumbRT;
			thumbCam.Render();
			Texture2D tex = new Texture2D(96, 96, TextureFormat.RGBA32, false);
			tex.ReadPixels(new Rect(0, 0, 96, 96), 0, 0);
			tex.Apply();
			RenderTexture.active = prev;
			thumbLight.enabled = false;

			Destroy(model);
			return tex;
		}
		catch
		{
			return null;
		}
	}

	private void BuildMapPreviews()
	{
		if (mapPreviews != null)
		{
			return;
		}
		mapPreviews = new Texture2D[CustomWaveConfig.AvailableScenes.Length];
		Color[] skyTops = new Color[]
		{
			new Color(0.24f, 0.56f, 0.85f), // MountainOutlook
			new Color(0.06f, 0.08f, 0.22f), // MountainOutlook_Night
			new Color(0.32f, 0.68f, 0.88f), // ZenGarden_day
			new Color(0.08f, 0.12f, 0.28f), // ZenGarden_night
			new Color(0.75f, 0.48f, 0.24f), // WalledFortress
			new Color(0.14f, 0.09f, 0.26f), // WalledFortress_Night
			new Color(0.28f, 0.60f, 0.82f), // MountainLookout
			new Color(0.05f, 0.09f, 0.20f), // MountainLookout_Night
			new Color(0.45f, 0.18f, 0.14f)  // Battlefield
		};
		Color[] skyBots = new Color[]
		{
			new Color(0.75f, 0.88f, 0.96f),
			new Color(0.18f, 0.22f, 0.42f),
			new Color(0.84f, 0.92f, 0.85f),
			new Color(0.15f, 0.24f, 0.40f),
			new Color(0.95f, 0.78f, 0.52f),
			new Color(0.26f, 0.18f, 0.42f),
			new Color(0.80f, 0.90f, 0.95f),
			new Color(0.12f, 0.20f, 0.35f),
			new Color(0.78f, 0.42f, 0.22f)
		};
		Color[] groundCols = new Color[]
		{
			new Color(0.26f, 0.42f, 0.20f),
			new Color(0.10f, 0.16f, 0.14f),
			new Color(0.36f, 0.54f, 0.24f),
			new Color(0.12f, 0.22f, 0.18f),
			new Color(0.38f, 0.32f, 0.26f),
			new Color(0.16f, 0.14f, 0.22f),
			new Color(0.32f, 0.40f, 0.24f),
			new Color(0.12f, 0.16f, 0.20f),
			new Color(0.30f, 0.20f, 0.15f)
		};

		int w = 128;
		int h = 64;
		for (int i = 0; i < mapPreviews.Length; i++)
		{
			Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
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
		t.SetPixel(0, 0, col);
		t.Apply();
		return t;
	}

	private void EnsureStyles()
	{
		BuildMapPreviews();
		if (bgBoxStyle != null && lastScreenH == Screen.height)
		{
			return;
		}
		lastScreenH = Screen.height;
		int baseFont = Mathf.Max(18, Screen.height / 36);

		bgBoxStyle = new GUIStyle(GUI.skin.box);
		bgBoxStyle.normal.background = MakeTex(new Color(0.08f, 0.03f, 0.03f, 0.96f));

		parchmentStyle = new GUIStyle(GUI.skin.box);
		parchmentStyle.normal.background = MakeTex(new Color(0.90f, 0.80f, 0.58f, 0.97f));

		darkCardStyle = new GUIStyle(GUI.skin.box);
		darkCardStyle.normal.background = MakeTex(new Color(0.18f, 0.10f, 0.07f, 0.95f));

		goldBorderStyle = new GUIStyle(GUI.skin.box);
		goldBorderStyle.normal.background = MakeTex(new Color(0.86f, 0.65f, 0.15f, 1f));

		titleStyle = new GUIStyle(GUI.skin.label);
		titleStyle.fontSize = Mathf.Max(22, Screen.height / 26);
		titleStyle.fontStyle = FontStyle.Bold;
		titleStyle.normal.textColor = new Color(1f, 0.86f, 0.35f);
		titleStyle.alignment = TextAnchor.MiddleLeft;

		stepActiveStyle = new GUIStyle(GUI.skin.button);
		stepActiveStyle.fontSize = baseFont;
		stepActiveStyle.fontStyle = FontStyle.Bold;
		stepActiveStyle.normal.background = MakeTex(new Color(0.76f, 0.52f, 0.10f, 1f));
		stepActiveStyle.hover.background = stepActiveStyle.normal.background;
		stepActiveStyle.normal.textColor = Color.white;

		stepInactiveStyle = new GUIStyle(GUI.skin.button);
		stepInactiveStyle.fontSize = baseFont;
		stepInactiveStyle.normal.background = MakeTex(new Color(0.24f, 0.14f, 0.10f, 1f));
		stepInactiveStyle.hover.background = stepInactiveStyle.normal.background;
		stepInactiveStyle.normal.textColor = new Color(0.8f, 0.75f, 0.65f);

		sectionStyle = new GUIStyle(GUI.skin.label);
		sectionStyle.fontSize = Mathf.Max(19, Screen.height / 32);
		sectionStyle.fontStyle = FontStyle.Bold;
		sectionStyle.normal.textColor = new Color(0.32f, 0.12f, 0.06f);
		sectionStyle.alignment = TextAnchor.MiddleLeft;

		darkLabelStyle = new GUIStyle(GUI.skin.label);
		darkLabelStyle.fontSize = baseFont;
		darkLabelStyle.fontStyle = FontStyle.Bold;
		darkLabelStyle.normal.textColor = new Color(0.20f, 0.08f, 0.04f);
		darkLabelStyle.alignment = TextAnchor.MiddleLeft;

		lightLabelStyle = new GUIStyle(GUI.skin.label);
		lightLabelStyle.fontSize = baseFont;
		lightLabelStyle.fontStyle = FontStyle.Bold;
		lightLabelStyle.normal.textColor = Color.white;
		lightLabelStyle.alignment = TextAnchor.MiddleCenter;

		countStyle = new GUIStyle(GUI.skin.label);
		countStyle.fontSize = Mathf.Max(22, Screen.height / 28);
		countStyle.fontStyle = FontStyle.Bold;
		countStyle.normal.textColor = new Color(0.55f, 0.08f, 0.04f);
		countStyle.alignment = TextAnchor.MiddleCenter;

		btnStyle = new GUIStyle(GUI.skin.button);
		btnStyle.fontSize = baseFont;
		btnStyle.normal.background = MakeTex(new Color(0.26f, 0.16f, 0.11f, 1f));
		btnStyle.hover.background = btnStyle.normal.background;
		btnStyle.active.background = MakeTex(new Color(0.68f, 0.45f, 0.10f, 1f));
		btnStyle.normal.textColor = Color.white;

		activeBtnStyle = new GUIStyle(btnStyle);
		activeBtnStyle.normal.background = MakeTex(new Color(0.75f, 0.48f, 0.08f, 1f));
		activeBtnStyle.hover.background = activeBtnStyle.normal.background;
		activeBtnStyle.fontStyle = FontStyle.Bold;

		playBtnStyle = new GUIStyle(btnStyle);
		playBtnStyle.normal.background = MakeTex(new Color(0.14f, 0.56f, 0.18f, 1f));
		playBtnStyle.hover.background = playBtnStyle.normal.background;
		playBtnStyle.fontStyle = FontStyle.Bold;
		playBtnStyle.fontSize = Mathf.Max(20, Screen.height / 30);

		backBtnStyle = new GUIStyle(btnStyle);
		backBtnStyle.normal.background = MakeTex(new Color(0.62f, 0.13f, 0.11f, 1f));
		backBtnStyle.hover.background = backBtnStyle.normal.background;
		backBtnStyle.fontStyle = FontStyle.Bold;
		backBtnStyle.fontSize = Mathf.Max(20, Screen.height / 30);

		pmBtnStyle = new GUIStyle(btnStyle);
		pmBtnStyle.fontSize = Mathf.Max(24, Screen.height / 24);
		pmBtnStyle.fontStyle = FontStyle.Bold;
		pmBtnStyle.normal.background = MakeTex(new Color(0.38f, 0.22f, 0.12f, 1f));
		pmBtnStyle.hover.background = pmBtnStyle.normal.background;

		pmActiveBtnStyle = new GUIStyle(pmBtnStyle);
		pmActiveBtnStyle.normal.background = MakeTex(new Color(0.76f, 0.48f, 0.08f, 1f));
		pmActiveBtnStyle.hover.background = pmActiveBtnStyle.normal.background;

		rowBgStyle = new GUIStyle(GUI.skin.box);
		rowBgStyle.normal.background = MakeTex(new Color(0.84f, 0.73f, 0.50f, 1f));

		rowSelBgStyle = new GUIStyle(GUI.skin.box);
		rowSelBgStyle.normal.background = MakeTex(new Color(0.96f, 0.84f, 0.50f, 1f));
	}

	private void HandleTouchDragScroll(Rect viewRect, float maxScrollY)
	{
		Event e = Event.current;
		if (e == null)
		{
			return;
		}
		if (e.type == EventType.MouseDown && viewRect.Contains(e.mousePosition))
		{
			isDraggingScroll = true;
			dragStartY = e.mousePosition.y;
			dragLastY = e.mousePosition.y;
			dragTotalMoved = 0f;
		}
		else if (e.type == EventType.MouseDrag && isDraggingScroll)
		{
			float dy = e.mousePosition.y - dragLastY;
			dragLastY = e.mousePosition.y;
			dragTotalMoved += Mathf.Abs(dy);
			enemyScrollPos.y = Mathf.Clamp(enemyScrollPos.y - dy, 0f, Mathf.Max(0f, maxScrollY));
			if (dragTotalMoved > 10f)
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
			return;
		}
		EnsureStyles();

		float pad = Mathf.Max(16f, Screen.width * 0.02f);
		float fullW = Screen.width - pad * 2f;
		float topH = Mathf.Max(52f, Screen.height * 0.085f);
		float botH = Mathf.Max(58f, Screen.height * 0.10f);
		float bodyY = pad + topH + 10f;
		float bodyH = Screen.height - bodyY - botH - pad - 10f;

		if (isCollapsed && currentStep == 1)
		{
			// Dimmer backdrop + collapsed showcase strip like SELECT A WAVE
			GUI.Box(new Rect(0f, 0f, Screen.width, Screen.height), GUIContent.none, bgBoxStyle);
			DrawHeader(pad, fullW, topH);
			DrawCollapsedShowcase(pad, bodyY, fullW, bodyH);
			DrawBottomBar(pad, fullW, botH);
			return;
		}

		GUI.Box(new Rect(0f, 0f, Screen.width, Screen.height), GUIContent.none, bgBoxStyle);
		DrawHeader(pad, fullW, topH);

		// Main parchment panel with gold border
		GUI.Box(new Rect(pad - 3f, bodyY - 3f, fullW + 6f, bodyH + 6f), GUIContent.none, goldBorderStyle);
		GUI.Box(new Rect(pad, bodyY, fullW, bodyH), GUIContent.none, parchmentStyle);

		if (currentStep == 0)
		{
			DrawStep1Map(pad + 14f, bodyY + 10f, fullW - 28f, bodyH - 20f);
		}
		else
		{
			DrawStep2Enemies(pad + 14f, bodyY + 10f, fullW - 28f, bodyH - 20f);
		}

		DrawBottomBar(pad, fullW, botH);
	}

	private void DrawHeader(float pad, float fullW, float topH)
	{
		int total = CustomWaveConfig.GetTotalEnemies();
		GUI.Label(new Rect(pad, pad, fullW * 0.40f, topH), "CUSTOM WAVE (" + total + " quái)", titleStyle);

		float tabW = Mathf.Max(180f, fullW * 0.20f);
		float tabX = pad + fullW * 0.42f;
		if (GUI.Button(new Rect(tabX, pad + 4f, tabW, topH - 8f), "1. CHỌN MAP", currentStep == 0 ? stepActiveStyle : stepInactiveStyle))
		{
			currentStep = 0;
			isCollapsed = false;
		}
		if (GUI.Button(new Rect(tabX + tabW + 8f, pad + 4f, tabW, topH - 8f), "2. CHỌN QUÁI", currentStep == 1 ? stepActiveStyle : stepInactiveStyle))
		{
			currentStep = 1;
		}

		if (currentStep == 1)
		{
			float colW = Mathf.Max(140f, fullW * 0.14f);
			if (GUI.Button(new Rect(pad + fullW - colW, pad + 4f, colW, topH - 8f), isCollapsed ? "MỞ BẢNG CHỌN" : "THU GỌN", activeBtnStyle))
			{
				isCollapsed = !isCollapsed;
			}
		}
	}

	private void DrawStep1Map(float x, float y, float w, float h)
	{
		float settingsH = Mathf.Max(105f, h * 0.25f);
		float gridH = h - settingsH - 10f;

		// 3x3 grid of scenic Map cards
		int cols = 3;
		int rows = 3;
		float gap = 10f;
		float cardW = (w - gap * (cols - 1)) / cols;
		float cardH = (gridH - gap * (rows - 1)) / rows;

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
				GUI.Box(new Rect(cx - 4f, cy - 4f, cardW + 8f, cardH + 8f), GUIContent.none, goldBorderStyle);
			}
			GUI.Box(new Rect(cx, cy, cardW, cardH), GUIContent.none, darkCardStyle);

			// Scenic preview
			if (mapPreviews != null && i < mapPreviews.Length && mapPreviews[i] != null)
			{
				GUI.DrawTexture(new Rect(cx + 4f, cy + 4f, cardW - 8f, cardH - 36f), mapPreviews[i], ScaleMode.StretchToFill);
			}
			// Label bar at bottom of card
			GUI.Label(new Rect(cx + 4f, cy + cardH - 32f, cardW - 8f, 28f), (selected ? "[✓] " : "") + label, lightLabelStyle);

			if (GUI.Button(new Rect(cx, cy, cardW, cardH), GUIContent.none, GUIStyle.none))
			{
				CustomWaveConfig.SelectedScene = scene;
			}
		}

		// Settings row below map grid
		float sy = y + gridH + 10f;
		GUI.Box(new Rect(x, sy, w, settingsH), GUIContent.none, rowBgStyle);
		float colW = (w - 32f) / 3f;
		float btnH = Mathf.Max(36f, settingsH * 0.44f);

		// HP Multiplier
		float[] mults = new float[5] { 0.5f, 1f, 2f, 3f, 5f };
		GUI.Label(new Rect(x + 10f, sy + 6f, colW, 28f), "Máu Quái (HP):", sectionStyle);
		float mw = (colW - 16f) / 5f;
		for (int i = 0; i < mults.Length; i++)
		{
			bool sel = Mathf.Approximately(CustomWaveConfig.HealthMultiplier, mults[i]);
			if (GUI.Button(new Rect(x + 10f + i * (mw + 4f), sy + 38f, mw, btnH), mults[i].ToString("0.#") + "x", sel ? activeBtnStyle : btnStyle))
			{
				CustomWaveConfig.HealthMultiplier = mults[i];
			}
		}

		// DMG Multiplier
		float dx = x + colW + 16f;
		GUI.Label(new Rect(dx, sy + 6f, colW, 28f), "Sát Thương (DMG):", sectionStyle);
		for (int i = 0; i < mults.Length; i++)
		{
			bool sel = Mathf.Approximately(CustomWaveConfig.DamageMultiplier, mults[i]);
			if (GUI.Button(new Rect(dx + i * (mw + 4f), sy + 38f, mw, btnH), mults[i].ToString("0.#") + "x", sel ? activeBtnStyle : btnStyle))
			{
				CustomWaveConfig.DamageMultiplier = mults[i];
			}
		}

		// Spawn Speed
		float sx = x + (colW + 16f) * 2f;
		GUI.Label(new Rect(sx, sy + 6f, colW, 28f), "Tốc Độ Ra Quái:", sectionStyle);
		float sw = (colW - 8f) / 3f;
		bool fastSel = Mathf.Approximately(CustomWaveConfig.SpawnDelayMin, 0.5f);
		bool normSel = Mathf.Approximately(CustomWaveConfig.SpawnDelayMin, 1.5f);
		bool slowSel = Mathf.Approximately(CustomWaveConfig.SpawnDelayMin, 3.0f);
		if (GUI.Button(new Rect(sx, sy + 38f, sw, btnH), "Nhanh", fastSel ? activeBtnStyle : btnStyle))
		{
			CustomWaveConfig.SpawnDelayMin = 0.5f;
			CustomWaveConfig.SpawnDelayMax = 1.2f;
		}
		if (GUI.Button(new Rect(sx + sw + 4f, sy + 38f, sw, btnH), "Vừa", normSel ? activeBtnStyle : btnStyle))
		{
			CustomWaveConfig.SpawnDelayMin = 1.5f;
			CustomWaveConfig.SpawnDelayMax = 3.0f;
		}
		if (GUI.Button(new Rect(sx + (sw + 4f) * 2f, sy + 38f, sw, btnH), "Chậm", slowSel ? activeBtnStyle : btnStyle))
		{
			CustomWaveConfig.SpawnDelayMin = 3.0f;
			CustomWaveConfig.SpawnDelayMax = 5.0f;
		}
	}

	private void DrawStep2Enemies(float x, float y, float w, float h)
	{
		float headerH = 34f;
		GUI.Label(new Rect(x, y, w, headerH), "KÉO TRƯỢT TRỰC TIẾP LÊN/XUỐNG ĐỂ CHỌN QUÁI  (Chỉ cần bấm - hoặc +)", sectionStyle);

		Rect viewRect = new Rect(x, y + headerH + 4f, w, h - headerH - 4f);
		float rowH = Mathf.Max(68f, Screen.height * 0.105f);
		int eCount = (cachedEnemyIds != null) ? cachedEnemyIds.Count : 0;
		float contentH = eCount * (rowH + 6f);

		HandleTouchDragScroll(viewRect, contentH - viewRect.height);

		enemyScrollPos = GUI.BeginScrollView(viewRect, enemyScrollPos, new Rect(0f, 0f, w - 22f, contentH));
		float ew = w - 24f;
		float iconSz = rowH - 8f;
		float pmW = Mathf.Max(74f, ew * 0.085f);
		float cntW = Mathf.Max(66f, ew * 0.075f);
		float nameX = iconSz + 14f;
		float nameW = ew - nameX - (pmW * 2f + cntW + 24f);

		for (int i = 0; i < eCount; i++)
		{
			float ey = i * (rowH + 6f);
			// Virtualize off-screen rows for smooth 60fps scrolling
			if (ey + rowH < enemyScrollPos.y - 40f || ey > enemyScrollPos.y + viewRect.height + 40f)
			{
				continue;
			}

			string id = cachedEnemyIds[i];
			string name = cachedEnemyNames[id];
			bool isBoss = cachedEnemyBoss[id];
			int cnt = CustomWaveConfig.GetCount(id);

			GUI.Box(new Rect(0f, ey, ew, rowH), GUIContent.none, cnt > 0 ? rowSelBgStyle : rowBgStyle);

			// 3D portrait icon
			Texture2D thumb;
			if (enemyThumbs.TryGetValue(id, out thumb) && thumb != null)
			{
				GUI.DrawTexture(new Rect(6f, ey + 4f, iconSz, iconSz), thumb, ScaleMode.ScaleToFit);
			}
			else
			{
				GUI.Box(new Rect(6f, ey + 4f, iconSz, iconSz), "...", darkCardStyle);
			}

			string display = (isBoss ? "[BOSS] " : "") + name;
			GUI.Label(new Rect(nameX, ey, nameW, rowH), display, darkLabelStyle);

			float bx = nameX + nameW + 6f;
			if (GUI.Button(new Rect(bx, ey + 6f, pmW, rowH - 12f), "-", pmBtnStyle) && dragTotalMoved <= 10f)
			{
				CustomWaveConfig.SetCount(id, cnt - 1);
			}
			bx += pmW + 4f;
			GUI.Label(new Rect(bx, ey, cntW, rowH), cnt.ToString(), countStyle);
			bx += cntW + 4f;
			if (GUI.Button(new Rect(bx, ey + 6f, pmW, rowH - 12f), "+", cnt > 0 ? pmActiveBtnStyle : pmBtnStyle) && dragTotalMoved <= 10f)
			{
				CustomWaveConfig.SetCount(id, cnt + 1);
			}
		}
		GUI.EndScrollView();
	}

	private void DrawCollapsedShowcase(float x, float y, float w, float h)
	{
		// Top parchment card: Selected Map summary
		float topCardH = Mathf.Max(110f, h * 0.26f);
		GUI.Box(new Rect(x - 3f, y - 3f, w + 6f, topCardH + 6f), GUIContent.none, goldBorderStyle);
		GUI.Box(new Rect(x, y, w, topCardH), GUIContent.none, parchmentStyle);

		int mapIdx = Array.IndexOf(CustomWaveConfig.AvailableScenes, CustomWaveConfig.SelectedScene);
		if (mapIdx < 0) mapIdx = 0;
		if (mapPreviews != null && mapIdx < mapPreviews.Length && mapPreviews[mapIdx] != null)
		{
			GUI.DrawTexture(new Rect(x + 12f, y + 10f, topCardH * 1.8f, topCardH - 20f), mapPreviews[mapIdx], ScaleMode.StretchToFill);
		}
		float infoX = x + topCardH * 1.8f + 24f;
		GUI.Label(new Rect(infoX, y + 12f, w - infoX, 36f), "MAP: " + CustomWaveConfig.SceneLabels[mapIdx], sectionStyle);
		GUI.Label(new Rect(infoX, y + 52f, w - infoX, 34f),
			"Tổng quái: " + CustomWaveConfig.GetTotalEnemies()
			+ "   |   HP: " + CustomWaveConfig.HealthMultiplier.ToString("0.#") + "x"
			+ "   |   DMG: " + CustomWaveConfig.DamageMultiplier.ToString("0.#") + "x",
			darkLabelStyle);

		// Bottom strip: Selected enemies lineup just like SELECT A WAVE (Image 3)
		float stripY = y + topCardH + 16f;
		float stripH = h - topCardH - 16f;
		GUI.Box(new Rect(x - 3f, stripY - 3f, w + 6f, stripH + 6f), GUIContent.none, goldBorderStyle);
		GUI.Box(new Rect(x, stripY, w, stripH), GUIContent.none, darkCardStyle);

		List<string> selected = new List<string>();
		if (cachedEnemyIds != null)
		{
			for (int i = 0; i < cachedEnemyIds.Count; i++)
			{
				if (CustomWaveConfig.GetCount(cachedEnemyIds[i]) > 0)
				{
					selected.Add(cachedEnemyIds[i]);
				}
			}
		}

		if (selected.Count == 0)
		{
			GUI.Label(new Rect(x, stripY, w, stripH), "Chưa chọn quái nào — bấm MỞ BẢNG CHỌN để thêm quái", lightLabelStyle);
			return;
		}

		float itemW = Mathf.Min(130f, (w - 24f) / Mathf.Max(1, selected.Count));
		float startX = x + (w - itemW * selected.Count) * 0.5f;
		float iconSz = Mathf.Min(itemW - 10f, stripH - 54f);
		for (int i = 0; i < selected.Count; i++)
		{
			string id = selected[i];
			float ix = startX + i * itemW;
			float iy = stripY + (stripH - iconSz - 36f) * 0.5f;
			Texture2D thumb;
			if (enemyThumbs.TryGetValue(id, out thumb) && thumb != null)
			{
				GUI.DrawTexture(new Rect(ix + (itemW - iconSz) * 0.5f, iy, iconSz, iconSz), thumb, ScaleMode.ScaleToFit);
			}
			GUI.Label(new Rect(ix, iy + iconSz + 2f, itemW, 30f), "x" + CustomWaveConfig.GetCount(id), lightLabelStyle);
		}
	}

	private void DrawBottomBar(float pad, float fullW, float botH)
	{
		float botY = Screen.height - pad - botH;
		float btnW = Mathf.Max(175f, fullW * 0.20f);

		if (currentStep == 0)
		{
			if (GUI.Button(new Rect(pad, botY, btnW, botH), "QUAY LẠI", backBtnStyle))
			{
				CustomWaveConfig.IsCustomWaveActive = false;
				Close(true);
			}
			if (GUI.Button(new Rect(pad + fullW - btnW * 1.35f, botY, btnW * 1.35f, botH), "TIẾP: CHỌN QUÁI >>", playBtnStyle))
			{
				currentStep = 1;
				isCollapsed = false;
			}
		}
		else
		{
			if (GUI.Button(new Rect(pad, botY, btnW, botH), "<< CHỌN MAP", backBtnStyle))
			{
				currentStep = 0;
				isCollapsed = false;
			}
			if (GUI.Button(new Rect(pad + btnW + 12f, botY, btnW * 0.85f, botH), "XÓA HẾT", btnStyle))
			{
				CustomWaveConfig.EnemyCounts.Clear();
			}
			if (GUI.Button(new Rect(pad + fullW - btnW * 1.4f, botY, btnW * 1.4f, botH), "TRANG BỊ & CHƠI >>", playBtnStyle))
			{
				CustomWaveConfig.IsCustomWaveActive = true;
				Close(true);
				GlobalActions.ClearMultiplayerGameSession();
				GluiActionSender.SendGluiAction("MENU_MAIN_EQUIP", base.gameObject, null);
				FrontEnd_HUD.SetDefenseRatingMode(false);
			}
		}
	}
}
