using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
#if UNITY_2018_1_OR_NEWER
using UnityEditor.Build.Reporting;
#endif

public static class BuildiOS
{
    public static void PerformBuild()
    {
        string outputPath = "build/iOS";
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == "-buildOutput")
            {
                outputPath = args[i + 1];
                break;
            }
        }

        if (!Directory.Exists(outputPath))
        {
            Directory.CreateDirectory(outputPath);
        }

        Debug.Log("[BuildiOS] Configuring iOS PlayerSettings for ARM64 + Metal + IL2CPP...");
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.decomprecomp.svz2");
        PlayerSettings.bundleVersion = "2.1.0";
        PlayerSettings.iOS.buildNumber = "1";
        PlayerSettings.iOS.targetOSVersionString = "12.0";
        PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
        PlayerSettings.iOS.appleEnableAutomaticSigning = false;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);
        // 0 = ARMv7, 1 = ARM64, 2 = Universal
        PlayerSettings.SetArchitecture(BuildTargetGroup.iOS, 1);
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.iOS, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.iOS, new[] { GraphicsDeviceType.Metal });
        PlayerSettings.stripEngineCode = false;

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        Debug.Log("[BuildiOS] Building " + scenes.Length + " scenes to: " + outputPath);

#if UNITY_2018_1_OR_NEWER
        BuildReport report = BuildPipeline.BuildPlayer(scenes, outputPath, BuildTarget.iOS, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("[BuildiOS] Build failed: " + report.summary.result);
            EditorApplication.Exit(1);
            return;
        }
#else
        string error = BuildPipeline.BuildPlayer(scenes, outputPath, BuildTarget.iOS, BuildOptions.None);
        if (!string.IsNullOrEmpty(error))
        {
            Debug.LogError("[BuildiOS] Build failed: " + error);
            EditorApplication.Exit(1);
            return;
        }
#endif

        Debug.Log("[BuildiOS] Xcode project exported successfully to: " + outputPath);
        EditorApplication.Exit(0);
    }
}
