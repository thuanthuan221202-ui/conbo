using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class KayKitPreviewBuild
{
	public static void Build()
	{
		string knightPath = "Assets/Resources/characters/kaykit_knight/Knight.fbx";
		ModelImporter importer = AssetImporter.GetAtPath(knightPath) as ModelImporter;
		if (importer != null)
		{
			bool changed = false;
			if (importer.animationType != ModelImporterAnimationType.Legacy)
			{
				importer.animationType = ModelImporterAnimationType.Legacy;
				changed = true;
			}
			if (!importer.importAnimation)
			{
				importer.importAnimation = true;
				changed = true;
			}
			if (changed)
			{
				importer.SaveAndReimport();
			}
		}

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
		}, "build/KayKitPreview/Game.x86_64", BuildTarget.StandaloneLinux64, BuildOptions.None);
		if (report.summary.result != BuildResult.Succeeded)
		{
			throw new InvalidOperationException("Linux preview build failed: " + report.summary.result);
		}
	}
}
