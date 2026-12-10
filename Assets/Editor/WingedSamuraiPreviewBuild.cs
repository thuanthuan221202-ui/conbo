using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WingedSamuraiPreviewBuild
{
	public static void Build()
	{
		PlayerSettings.runInBackground = true;
		PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.Mono2x);
		PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneLinux64, false);
		PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneLinux64,
			new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLCore });
		BuildReport report = BuildPipeline.BuildPlayer(new[]
		{
			"Assets/Scenes/Menus/AllMenus.unity",
			"Assets/Scenes/LoadingScreen.unity",
			"Assets/Scenes/ZenGarden_day.unity"
		}, "build/WingedPreview/Game.x86_64", BuildTarget.StandaloneLinux64, BuildOptions.None);
		if (report.summary.result != BuildResult.Succeeded)
		{
			throw new InvalidOperationException("Linux preview build failed: " + report.summary.result);
		}
	}
}
