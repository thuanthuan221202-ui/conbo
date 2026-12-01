using System;
using UnityEngine;

public class IosDiagnosticOverlay : MonoBehaviour
{
	private static IosDiagnosticOverlay instance;
	private static string lastError = string.Empty;
	private static string lastAction = string.Empty;
	private static bool visible;
	private static GUIStyle boxStyle;
	private static GUIStyle labelStyle;
	private static GUIStyle buttonStyle;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void AutoInit()
	{
		if (instance != null)
		{
			return;
		}
		GameObject go = new GameObject("IosDiagnosticOverlay");
		DontDestroyOnLoad(go);
		instance = go.AddComponent<IosDiagnosticOverlay>();
	}

	private void OnEnable()
	{
		Application.logMessageReceived += HandleLog;
	}

	private void OnDisable()
	{
		Application.logMessageReceived -= HandleLog;
	}

	private void HandleLog(string condition, string stackTrace, LogType type)
	{
		if (type == LogType.Exception)
		{
			string trace = string.Empty;
			if (!string.IsNullOrEmpty(stackTrace))
			{
				string[] lines = stackTrace.Split('\n');
				int take = Mathf.Min(3, lines.Length);
				trace = "\n" + string.Join("\n", lines, 0, take);
			}
			RecordError("EXC: " + condition + trace);
		}
	}

	public static void RecordLastAction(string action, string sender)
	{
		lastAction = action + " (" + sender + ")";
	}

	public static void RecordError(string message)
	{
		if (string.IsNullOrEmpty(message))
		{
			return;
		}
		lastError = "[LastAction: " + lastAction + "]\n" + message;
		visible = true;
		Debug.LogWarning("[IosDiagnosticOverlay] " + lastError);
	}

	private void OnGUI()
	{
		if (!visible || string.IsNullOrEmpty(lastError))
		{
			return;
		}
		if (boxStyle == null)
		{
			boxStyle = new GUIStyle(GUI.skin.box);
			labelStyle = new GUIStyle(GUI.skin.label);
			labelStyle.wordWrap = true;
			labelStyle.fontSize = Mathf.Max(18, Screen.height / 42);
			labelStyle.normal.textColor = Color.white;
			buttonStyle = new GUIStyle(GUI.skin.button);
			buttonStyle.fontSize = Mathf.Max(20, Screen.height / 36);
		}

		float w = Screen.width * 0.94f;
		float h = Screen.height * 0.30f;
		float x = (Screen.width - w) * 0.5f;
		float y = Screen.height * 0.04f;

		Color prev = GUI.color;
		GUI.color = new Color(0.65f, 0.05f, 0.05f, 0.92f);
		GUI.Box(new Rect(x, y, w, h), GUIContent.none, boxStyle);
		GUI.color = Color.white;

		float btnW = Mathf.Max(110f, w * 0.14f);
		float btnH = Mathf.Max(48f, h * 0.28f);
		if (GUI.Button(new Rect(x + w - btnW - 10f, y + 10f, btnW, btnH), "HIDE", buttonStyle))
		{
			visible = false;
		}

		GUI.Label(new Rect(x + 12f, y + 10f, w - btnW - 28f, h - 20f), lastError, labelStyle);
		GUI.color = prev;
	}
}
