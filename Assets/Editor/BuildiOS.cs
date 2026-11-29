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
    private static void ConvertDesktopTexturesForIOS()
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D");
        int converted = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".asset", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex == null)
            {
                continue;
            }

            if (tex.format == TextureFormat.DXT1 ||
                tex.format == TextureFormat.DXT5 ||
                tex.format == TextureFormat.DXT1Crunched ||
                tex.format == TextureFormat.DXT5Crunched)
            {
                Debug.Log("[BuildiOS] Converting " + path + " from " + tex.format + " to RGBA32 for iOS...");
                Color32[] pixels = tex.GetPixels32();
                Texture2D newTex = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false);
                newTex.name = tex.name;
                newTex.wrapMode = tex.wrapMode;
                newTex.filterMode = tex.filterMode;
                newTex.anisoLevel = tex.anisoLevel;
                newTex.SetPixels32(pixels);
                newTex.Apply(false, false);

                EditorUtility.CopySerialized(newTex, tex);
                EditorUtility.SetDirty(tex);
                UnityEngine.Object.DestroyImmediate(newTex);
                converted++;
            }
        }

        if (converted > 0)
        {
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[BuildiOS] Converted " + converted + " DXT texture assets to RGBA32 for iOS.");
        }
    }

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

        ConvertDesktopTexturesForIOS();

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
    }
}
