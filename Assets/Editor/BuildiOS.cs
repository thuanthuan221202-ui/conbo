using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
#if UNITY_2018_1_OR_NEWER
using UnityEditor.Build.Reporting;
#endif

public static class BuildiOS
{
    private sealed class DataBundleEditorBinder : SerializationBinder
    {
        private readonly Assembly gameAssembly = typeof(DesignerVariables).Assembly;

        public override Type BindToType(string assemblyName, string typeName)
        {
            if (!string.IsNullOrEmpty(assemblyName) && assemblyName.StartsWith("Assembly-CSharp", StringComparison.Ordinal))
            {
                Type t = gameAssembly.GetType(typeName, false);
                if (t != null)
                {
                    return t;
                }
            }
            return null;
        }
    }

    private static void ConvertDataBundlesToAOTBinary()
    {
        string root = Application.streamingAssetsPath;
        if (!Directory.Exists(root))
        {
            Debug.LogError("[BuildiOS] StreamingAssets directory not found: " + root);
            EditorApplication.Exit(1);
            return;
        }

        string[] langDirs = Directory.GetDirectories(root);
        int convertedLangs = 0;
        foreach (string dir in langDirs)
        {
            string htPath = Path.Combine(dir, AssetBundleConfig.DataBundleName);
            string slPath = Path.Combine(dir, AssetBundleConfig.DataBundleStringList);
            string alPath = Path.Combine(dir, AssetBundleConfig.BundleAssetList);
            string aiPath = Path.Combine(dir, AssetBundleConfig.BundleAssetInfoName);

            if (!File.Exists(htPath) || !File.Exists(slPath) || !File.Exists(alPath))
            {
                continue;
            }

            string langName = Path.GetFileName(dir);
            try
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Binder = new DataBundleEditorBinder();

                // 1. DataBundle.stringlist -> .bin
                List<string> stringList;
                using (FileStream fs = File.OpenRead(slPath))
                {
                    stringList = (List<string>)bf.Deserialize(fs);
                }
                string slBinPath = DataBundleBinaryIO.GetBinaryPath(slPath);
                DataBundleBinaryIO.WriteStringList(slBinPath, stringList);
                List<string> slVerify = DataBundleBinaryIO.ReadStringList(File.ReadAllBytes(slBinPath));
                if (slVerify == null || slVerify.Count != stringList.Count || slVerify.Count == 0)
                {
                    throw new Exception("StringList round-trip verification failed for " + langName);
                }

                // 2. BundleAssetInfo.assetlist -> .bin
                List<string> assetList;
                using (FileStream fs = File.OpenRead(alPath))
                {
                    assetList = (List<string>)bf.Deserialize(fs);
                }
                string alBinPath = DataBundleBinaryIO.GetBinaryPath(alPath);
                DataBundleBinaryIO.WriteStringList(alBinPath, assetList);
                List<string> alVerify = DataBundleBinaryIO.ReadStringList(File.ReadAllBytes(alBinPath));
                if (alVerify == null || alVerify.Count != assetList.Count || alVerify.Count == 0)
                {
                    throw new Exception("AssetList round-trip verification failed for " + langName);
                }

                // 3. BundleAssetInfo.hashtable -> .bin (often empty legacy .NET 2.0 Dictionary)
                Dictionary<short, List<short>> a2b = new Dictionary<short, List<short>>();
                Dictionary<short, List<short>> dep = new Dictionary<short, List<short>>();
                if (File.Exists(aiPath))
                {
                    try
                    {
                        using (FileStream fs = File.OpenRead(aiPath))
                        {
                            Dictionary<short, List<short>> d1 = (Dictionary<short, List<short>>)bf.Deserialize(fs);
                            Dictionary<short, List<short>> d2 = (Dictionary<short, List<short>>)bf.Deserialize(fs);
                            if (d1 != null) a2b = d1;
                            if (d2 != null) dep = d2;
                        }
                    }
                    catch (Exception)
                    {
                        // Legacy Mono 2.0 empty Dictionary<short, List<short>> fails on .NET 4.x; safe to write empty dicts
                        a2b = new Dictionary<short, List<short>>();
                        dep = new Dictionary<short, List<short>>();
                    }
                }
                string aiBinPath = DataBundleBinaryIO.GetBinaryPath(aiPath);
                DataBundleBinaryIO.WriteBundleAssetInfo(aiBinPath, a2b, dep);
                Dictionary<short, List<short>> a2bVerify;
                Dictionary<short, List<short>> depVerify;
                DataBundleBinaryIO.ReadBundleAssetInfo(File.ReadAllBytes(aiBinPath), out a2bVerify, out depVerify);

                // 4. DataBundle.hashtable -> .bin
                Hashtable ht;
                using (FileStream fs = File.OpenRead(htPath))
                {
                    ht = (Hashtable)bf.Deserialize(fs);
                }
                string htBinPath = DataBundleBinaryIO.GetBinaryPath(htPath);
                DataBundleBinaryIO.WriteHashtable(htBinPath, ht);
                Hashtable htVerify = DataBundleBinaryIO.ReadHashtable(File.ReadAllBytes(htBinPath));
                if (htVerify == null || htVerify.Count != ht.Count || !htVerify.ContainsKey(AssetBundleConfig.VersionKey))
                {
                    throw new Exception("DataBundle hashtable round-trip verification failed for " + langName);
                }

                convertedLangs++;
                Debug.Log("[BuildiOS] Converted DataBundles for " + langName + ": strings=" + slVerify.Count + ", assets=" + alVerify.Count + ", entries=" + htVerify.Count);
            }
            catch (Exception ex)
            {
                Debug.LogError("[BuildiOS] Failed converting DataBundles for " + langName + ": " + ex);
                EditorApplication.Exit(1);
                return;
            }
        }

        if (convertedLangs == 0)
        {
            Debug.LogError("[BuildiOS] No DataBundle language directories were converted!");
            EditorApplication.Exit(1);
            return;
        }

        AssetDatabase.Refresh();
        Debug.Log("[BuildiOS] Successfully converted and verified AOT-safe DataBundles for " + convertedLangs + " languages.");
    }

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
        ConvertDataBundlesToAOTBinary();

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
#if UNITY_2018_3_OR_NEWER
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.iOS, ManagedStrippingLevel.Disabled);
#endif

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
