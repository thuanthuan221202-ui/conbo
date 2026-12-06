using System;
using UnityEngine;

public class IosDiagnosticOverlay : MonoBehaviour
{
	private static IosDiagnosticOverlay instance;
	private static string lastError = string.Empty;
	private static string lastAction = string.Empty;
	private static string lastTrace = string.Empty;
	private static string lastActionTrace = string.Empty;
	private static bool visible;
	private static bool debugPanelOpen;
	private static GUIStyle boxStyle;
	private static GUIStyle labelStyle;
	private static GUIStyle buttonStyle;
	private static Texture2D darkBgTex;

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

	public static void RecordTrace(string msg)
	{
		if (!string.IsNullOrEmpty(msg))
		{
			lastTrace = msg;
		}
	}

	public static void RecordActionTrace(string msg)
	{
		if (!string.IsNullOrEmpty(msg))
		{
			if (string.IsNullOrEmpty(lastActionTrace))
			{
				lastActionTrace = msg;
			}
			else
			{
				lastActionTrace = msg + " | " + lastActionTrace;
				if (lastActionTrace.Length > 260)
				{
					lastActionTrace = lastActionTrace.Substring(0, 260);
				}
			}
		}
	}

	public static void RecordError(string message)
	{
		if (string.IsNullOrEmpty(message))
		{
			return;
		}
		lastError = "[LastAction: " + lastAction + "]\n" + message;
		visible = false;
		Debug.LogWarning("[IosDiagnosticOverlay] " + lastError);
	}

	private void EnsureStyles()
	{
		if (boxStyle == null)
		{
			darkBgTex = new Texture2D(1, 1);
			darkBgTex.SetPixel(0, 0, new Color(0.05f, 0.1f, 0.25f, 0.90f));
			darkBgTex.Apply();
			boxStyle = new GUIStyle(GUI.skin.box);
			boxStyle.normal.background = darkBgTex;
			labelStyle = new GUIStyle(GUI.skin.label);
			labelStyle.wordWrap = true;
			labelStyle.fontSize = Mathf.Max(18, Screen.height / 42);
			labelStyle.normal.textColor = Color.white;
			buttonStyle = new GUIStyle(GUI.skin.button);
			buttonStyle.fontSize = Mathf.Max(18, Screen.height / 40);
		}
	}

	private void OnGUI()
	{
		// Disabled per user request: never show diagnostic error banner overlay
		return;
	}
}
