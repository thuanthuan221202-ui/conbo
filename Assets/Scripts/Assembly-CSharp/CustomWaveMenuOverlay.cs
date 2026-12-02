using System;
using System.Collections.Generic;
using UnityEngine;

public class CustomWaveMenuOverlay : MonoBehaviour
{
	private static CustomWaveMenuOverlay instance;
	private static bool isOpen;

	private Vector2 mapScrollPos;
	private Vector2 enemyScrollPos;
	private List<string> cachedEnemyIds;
	private Dictionary<string, string> cachedEnemyNames = new Dictionary<string, string>();
	private Dictionary<string, bool> cachedEnemyBoss = new Dictionary<string, bool>();

	private GUIStyle bgBoxStyle;
	private GUIStyle panelBoxStyle;
	private GUIStyle titleStyle;
	private GUIStyle sectionStyle;
	private GUIStyle labelStyle;
	private GUIStyle btnStyle;
	private GUIStyle activeBtnStyle;
	private GUIStyle playBtnStyle;
	private GUIStyle backBtnStyle;
	private Texture2D bgTex;
	private Texture2D panelTex;
	private Texture2D btnTex;
	private Texture2D activeBtnTex;
	private Texture2D playBtnTex;
	private Texture2D backBtnTex;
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
		cachedEnemyIds = new List<string>();
		cachedEnemyNames.Clear();
		cachedEnemyBoss.Clear();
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

	private Texture2D MakeTex(Color col)
	{
		Texture2D t = new Texture2D(1, 1);
		t.SetPixel(0, 0, col);
		t.Apply();
		return t;
	}

	private void EnsureStyles()
	{
		if (bgBoxStyle != null && lastScreenH == Screen.height)
		{
			return;
		}
		lastScreenH = Screen.height;
		int baseFont = Mathf.Max(18, Screen.height / 36);

		bgTex = MakeTex(new Color(0.06f, 0.04f, 0.03f, 0.96f));
		panelTex = MakeTex(new Color(0.14f, 0.09f, 0.06f, 0.95f));
		btnTex = MakeTex(new Color(0.24f, 0.17f, 0.12f, 1f));
		activeBtnTex = MakeTex(new Color(0.68f, 0.45f, 0.10f, 1f));
		playBtnTex = MakeTex(new Color(0.15f, 0.55f, 0.18f, 1f));
		backBtnTex = MakeTex(new Color(0.58f, 0.14f, 0.12f, 1f));

		bgBoxStyle = new GUIStyle(GUI.skin.box);
		bgBoxStyle.normal.background = bgTex;

		panelBoxStyle = new GUIStyle(GUI.skin.box);
		panelBoxStyle.normal.background = panelTex;

		titleStyle = new GUIStyle(GUI.skin.label);
		titleStyle.fontSize = Mathf.Max(24, Screen.height / 24);
		titleStyle.fontStyle = FontStyle.Bold;
		titleStyle.normal.textColor = new Color(1f, 0.85f, 0.35f);
		titleStyle.alignment = TextAnchor.MiddleLeft;

		sectionStyle = new GUIStyle(GUI.skin.label);
		sectionStyle.fontSize = Mathf.Max(20, Screen.height / 32);
		sectionStyle.fontStyle = FontStyle.Bold;
		sectionStyle.normal.textColor = new Color(1f, 0.80f, 0.30f);

		labelStyle = new GUIStyle(GUI.skin.label);
		labelStyle.fontSize = baseFont;
		labelStyle.normal.textColor = Color.white;
		labelStyle.alignment = TextAnchor.MiddleLeft;

		btnStyle = new GUIStyle(GUI.skin.button);
		btnStyle.fontSize = baseFont;
		btnStyle.normal.background = btnTex;
		btnStyle.hover.background = btnTex;
		btnStyle.active.background = activeBtnTex;
		btnStyle.normal.textColor = Color.white;

		activeBtnStyle = new GUIStyle(btnStyle);
		activeBtnStyle.normal.background = activeBtnTex;
		activeBtnStyle.hover.background = activeBtnTex;
		activeBtnStyle.fontStyle = FontStyle.Bold;
		activeBtnStyle.normal.textColor = Color.white;

		playBtnStyle = new GUIStyle(btnStyle);
		playBtnStyle.normal.background = playBtnTex;
		playBtnStyle.hover.background = playBtnTex;
		playBtnStyle.fontStyle = FontStyle.Bold;
		playBtnStyle.fontSize = Mathf.Max(20, Screen.height / 30);

		backBtnStyle = new GUIStyle(btnStyle);
		backBtnStyle.normal.background = backBtnTex;
		backBtnStyle.hover.background = backBtnTex;
		backBtnStyle.fontStyle = FontStyle.Bold;
		backBtnStyle.fontSize = Mathf.Max(20, Screen.height / 30);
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
		float fullH = Screen.height - pad * 2f;
		float topH = Mathf.Max(56f, Screen.height * 0.09f);
		float botH = Mathf.Max(64f, Screen.height * 0.11f);
		float bodyY = pad + topH + 8f;
		float bodyH = fullH - topH - botH - 16f;

		GUI.Box(new Rect(0f, 0f, Screen.width, Screen.height), GUIContent.none, bgBoxStyle);

		// Header
		int totalEnemies = CustomWaveConfig.GetTotalEnemies();
		GUI.Label(new Rect(pad, pad, fullW * 0.68f, topH), "CUSTOM WAVE BUILDER  (" + totalEnemies + " enemies)", titleStyle);
		if (GUI.Button(new Rect(pad + fullW - Mathf.Max(150f, fullW * 0.14f), pad + 6f, Mathf.Max(150f, fullW * 0.14f), topH - 12f), "CLEAR ALL", btnStyle))
		{
			CustomWaveConfig.EnemyCounts.Clear();
		}

		// Left panel: Map + Multipliers + Spawn Speed
		float leftW = fullW * 0.36f;
		float rightX = pad + leftW + 12f;
		float rightW = fullW - leftW - 12f;
		GUI.Box(new Rect(pad, bodyY, leftW, bodyH), GUIContent.none, panelBoxStyle);
		GUI.Box(new Rect(rightX, bodyY, rightW, bodyH), GUIContent.none, panelBoxStyle);

		float rowH = Mathf.Max(42f, Screen.height * 0.062f);
		float innerPad = 12f;

		// Map list + settings inside left panel
		GUI.Label(new Rect(pad + innerPad, bodyY + 8f, leftW - innerPad * 2f, 34f), "SELECT MAP & SETTINGS", sectionStyle);
		float mapViewY = bodyY + 46f;
		float mapViewH = bodyH - 54f;
		float mapContentH = CustomWaveConfig.AvailableScenes.Length * (rowH + 6f) + rowH * 4.5f + 40f;
		mapScrollPos = GUI.BeginScrollView(new Rect(pad + innerPad, mapViewY, leftW - innerPad * 2f, mapViewH), mapScrollPos, new Rect(0f, 0f, leftW - innerPad * 2f - 28f, mapContentH));
		float cw = leftW - innerPad * 2f - 30f;
		float cy = 0f;
		for (int i = 0; i < CustomWaveConfig.AvailableScenes.Length; i++)
		{
			string scene = CustomWaveConfig.AvailableScenes[i];
			string label = CustomWaveConfig.SceneLabels[i];
			bool selected = CustomWaveConfig.SelectedScene == scene;
			if (GUI.Button(new Rect(0f, cy, cw, rowH), (selected ? "[*] " : "") + label, selected ? activeBtnStyle : btnStyle))
			{
				CustomWaveConfig.SelectedScene = scene;
			}
			cy += rowH + 6f;
		}

		cy += 10f;
		GUI.Label(new Rect(0f, cy, cw, 32f), "Enemy HP Multiplier:", sectionStyle);
		cy += 34f;
		float[] mults = new float[5] { 0.5f, 1f, 2f, 3f, 5f };
		float mw = (cw - 16f) / 5f;
		for (int i = 0; i < mults.Length; i++)
		{
			bool sel = Mathf.Approximately(CustomWaveConfig.HealthMultiplier, mults[i]);
			if (GUI.Button(new Rect(i * (mw + 4f), cy, mw, rowH * 0.85f), mults[i].ToString("0.#") + "x", sel ? activeBtnStyle : btnStyle))
			{
				CustomWaveConfig.HealthMultiplier = mults[i];
			}
		}
		cy += rowH * 0.95f + 6f;

		GUI.Label(new Rect(0f, cy, cw, 32f), "Enemy DMG Multiplier:", sectionStyle);
		cy += 34f;
		for (int i = 0; i < mults.Length; i++)
		{
			bool sel = Mathf.Approximately(CustomWaveConfig.DamageMultiplier, mults[i]);
			if (GUI.Button(new Rect(i * (mw + 4f), cy, mw, rowH * 0.85f), mults[i].ToString("0.#") + "x", sel ? activeBtnStyle : btnStyle))
			{
				CustomWaveConfig.DamageMultiplier = mults[i];
			}
		}
		cy += rowH * 0.95f + 6f;

		GUI.Label(new Rect(0f, cy, cw, 32f), "Spawn Speed:", sectionStyle);
		cy += 34f;
		float sw = (cw - 8f) / 3f;
		bool fastSel = Mathf.Approximately(CustomWaveConfig.SpawnDelayMin, 0.5f);
		bool normSel = Mathf.Approximately(CustomWaveConfig.SpawnDelayMin, 1.5f);
		bool slowSel = Mathf.Approximately(CustomWaveConfig.SpawnDelayMin, 3.0f);
		if (GUI.Button(new Rect(0f, cy, sw, rowH * 0.85f), "Fast", fastSel ? activeBtnStyle : btnStyle))
		{
			CustomWaveConfig.SpawnDelayMin = 0.5f;
			CustomWaveConfig.SpawnDelayMax = 1.2f;
		}
		if (GUI.Button(new Rect(sw + 4f, cy, sw, rowH * 0.85f), "Normal", normSel ? activeBtnStyle : btnStyle))
		{
			CustomWaveConfig.SpawnDelayMin = 1.5f;
			CustomWaveConfig.SpawnDelayMax = 3.0f;
		}
		if (GUI.Button(new Rect((sw + 4f) * 2f, cy, sw, rowH * 0.85f), "Slow", slowSel ? activeBtnStyle : btnStyle))
		{
			CustomWaveConfig.SpawnDelayMin = 3.0f;
			CustomWaveConfig.SpawnDelayMax = 5.0f;
		}

		GUI.EndScrollView();

		// Right panel: Enemies list
		GUI.Label(new Rect(rightX + innerPad, bodyY + 8f, rightW - innerPad * 2f, 34f), "SELECT ENEMIES (TAP + / - TO ADD)", sectionStyle);
		float eViewY = bodyY + 46f;
		float eViewH = bodyH - 54f;
		int eCount = (cachedEnemyIds != null) ? cachedEnemyIds.Count : 0;
		float eContentH = eCount * (rowH + 6f);
		enemyScrollPos = GUI.BeginScrollView(new Rect(rightX + innerPad, eViewY, rightW - innerPad * 2f, eViewH), enemyScrollPos, new Rect(0f, 0f, rightW - innerPad * 2f - 28f, eContentH));
		float ew = rightW - innerPad * 2f - 30f;
		float btnUnit = Mathf.Max(58f, ew * 0.095f);
		float countW = Mathf.Max(52f, ew * 0.08f);
		float nameW = ew - (btnUnit * 4f + countW + 24f);

		for (int i = 0; i < eCount; i++)
		{
			string id = cachedEnemyIds[i];
			string name = cachedEnemyNames[id];
			bool isBoss = cachedEnemyBoss[id];
			int cnt = CustomWaveConfig.GetCount(id);
			float ey = i * (rowH + 6f);

			string display = (isBoss ? "[BOSS] " : "") + name;
			GUI.Label(new Rect(4f, ey, nameW, rowH), display, labelStyle);

			float bx = nameW + 6f;
			if (GUI.Button(new Rect(bx, ey + 2f, btnUnit, rowH - 4f), "-5", btnStyle))
			{
				CustomWaveConfig.SetCount(id, cnt - 5);
			}
			bx += btnUnit + 4f;
			if (GUI.Button(new Rect(bx, ey + 2f, btnUnit, rowH - 4f), "-1", btnStyle))
			{
				CustomWaveConfig.SetCount(id, cnt - 1);
			}
			bx += btnUnit + 4f;
			GUI.Label(new Rect(bx, ey, countW, rowH), cnt.ToString(), cnt > 0 ? sectionStyle : labelStyle);
			bx += countW + 4f;
			if (GUI.Button(new Rect(bx, ey + 2f, btnUnit, rowH - 4f), "+1", cnt > 0 ? activeBtnStyle : btnStyle))
			{
				CustomWaveConfig.SetCount(id, cnt + 1);
			}
			bx += btnUnit + 4f;
			if (GUI.Button(new Rect(bx, ey + 2f, btnUnit, rowH - 4f), "+5", cnt > 0 ? activeBtnStyle : btnStyle))
			{
				CustomWaveConfig.SetCount(id, cnt + 5);
			}
		}
		GUI.EndScrollView();

		// Bottom bar: BACK & NEXT
		float botY = Screen.height - pad - botH;
		float botBtnW = Mathf.Max(200f, fullW * 0.22f);
		if (GUI.Button(new Rect(pad, botY, botBtnW, botH), "BACK", backBtnStyle))
		{
			CustomWaveConfig.IsCustomWaveActive = false;
			Close(true);
		}
		if (GUI.Button(new Rect(pad + fullW - botBtnW * 1.35f, botY, botBtnW * 1.35f, botH), "EQUIP & PLAY >>", playBtnStyle))
		{
			CustomWaveConfig.IsCustomWaveActive = true;
			Close(true);
			GlobalActions.ClearMultiplayerGameSession();
			GluiActionSender.SendGluiAction("MENU_MAIN_EQUIP", base.gameObject, null);
			FrontEnd_HUD.SetDefenseRatingMode(false);
		}
	}
}
