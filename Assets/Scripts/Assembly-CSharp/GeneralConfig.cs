using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GeneralConfig
{
	private static bool? iCloudSupportEnabled;

	private static bool? PlayHavenSupportEnabled;

	private static bool backendOverridesLoaded;

	private static Dictionary<string, string> backendOverrides;

	public static string[] SupportedLanguages = new string[11]
	{
		"English", "Chinese (Simplified)", "Chinese (Traditional)", "French", "German", "Italian", "Japanese", "Korean", "Portuguese", "Russian",
		"Spanish"
	};

	public static string GameName
	{
		get
		{
			return "samuzombie2";
		}
	}

	public static string Version
	{
		get
		{
			return "2.3.0";
		}
	}

	public static string DisplayVersion
	{
		get
		{
			return "2.3.5";
		}
	}

	public static string DataVersion
	{
		get
		{
			return ConfigSchema.Entry("DataVersion");
		}
	}

	public static bool iCloudEnabled
	{
		get
		{
			return false;
		}
	}

	public static string TapJoyAppID
	{
		get
		{
			return ConfigSchema.Entry("TapJoyAppID");
		}
	}

	public static string TapJoySecret
	{
		get
		{
			return ConfigSchema.Entry("TapJoySecret");
		}
	}

	public static string PlayHavenToken
	{
		get
		{
			return ConfigSchema.Entry("PlayHavenToken");
		}
	}

	public static string PlayHavenSecret
	{
		get
		{
			return ConfigSchema.Entry("PlayHavenSecret");
		}
	}

	public static bool PlayHavenEnabled
	{
		get
		{
			if (DataBundleRuntime.Instance == null)
			{
				return false;
			}
			if (!PlayHavenSupportEnabled.HasValue)
			{
				bool result = false;
				string text = ConfigSchema.Entry("PlayHavenEnabled");
				bool flag = false;
				if (text != null)
				{
					bool.TryParse(text, out result);
					flag = true;
				}
				if (!flag)
				{
					return false;
				}
				PlayHavenSupportEnabled = result;
			}
			return PlayHavenSupportEnabled.Value;
		}
	}

	public static string ChartBoostApplicationID
	{
		get
		{
			return ConfigSchema.Entry("ChartBoostApplicationID");
		}
	}

	public static string ChartBoostApplicationSignature
	{
		get
		{
			return ConfigSchema.Entry("ChartBoostApplicationSignature");
		}
	}

	public static string MobileAppTrackingAdvertiserId
	{
		get
		{
			return ConfigSchema.Entry("MobileAppTrackingAdvertiserId");
		}
	}

	public static string MobileAppTrackingAppKey
	{
		get
		{
			return ConfigSchema.Entry("MobileAppTrackingAppKey");
		}
	}

	public static string FlurryApiKey
	{
		get
		{
			if (!Debug.isDebugBuild && IsLive)
			{
				return ConfigSchema.Entry("FlurryAndroidLive");
			}
			return ConfigSchema.Entry("FlurryAndroidStaging");
		}
	}

	public static string FlurryAppVersion
	{
		get
		{
			return string.Format("{0}.{1}", Version, DataVersion);
		}
	}

	public static string KontagentApiKey
	{
		get
		{
			if (!Debug.isDebugBuild && IsLive)
			{
				return ConfigSchema.Entry("KontagentAndroidLive");
			}
			return ConfigSchema.Entry("KontagentAndroidStaging");
		}
	}

	public static string RateMeURL
	{
		get
		{
			return ConfigSchema.Entry("RateMeURL");
		}
	}

	public static string ForcedUpdateURL
	{
		get
		{
			return ConfigSchema.Entry("ForcedUpdateURL");
		}
	}

	public static int ScreenSleepTimeout
	{
		get
		{
			int result;
			if (int.TryParse(ConfigSchema.Entry("ScreenSleepTimeout"), out result))
			{
				return result;
			}
			return -1;
		}
	}

	public static int GameSpyID
	{
		get
		{
			int result = 0;
			if ((!Debug.isDebugBuild && IsLive) || EmulateLive)
			{
				int.TryParse(ConfigSchema.Entry("GameSpyID_Android"), out result);
			}
			else
			{
				int.TryParse(ConfigSchema.Entry("GameSpyID_Test"), out result);
			}
			return result;
		}
	}

	public static string GameSpyName
	{
		get
		{
			if ((!Debug.isDebugBuild && IsLive) || EmulateLive)
			{
				return ConfigSchema.Entry("GameSpyName_Android");
			}
			return ConfigSchema.Entry("GameSpyName_Test");
		}
	}

	public static string GameSpyAccessKey
	{
		get
		{
			if ((!Debug.isDebugBuild && IsLive) || EmulateLive)
			{
				return ConfigSchema.Entry("GameSpyAccessKey_Android");
			}
			return ConfigSchema.Entry("GameSpyAccessKey_Test");
		}
	}

	public static string GameSpySecretKey
	{
		get
		{
			if ((!Debug.isDebugBuild && IsLive) || EmulateLive)
			{
				return ConfigSchema.Entry("GameSpySecretKey_Android");
			}
			return ConfigSchema.Entry("GameSpySecretKey_Test");
		}
	}

	public static int GameSpyPartnerCode
	{
		get
		{
			int result;
			if (int.TryParse(ConfigSchema.Entry("GameSpyPartnerCode"), out result))
			{
				return result;
			}
			return 99;
		}
	}

	public static int GameSpyNamespaceID
	{
		get
		{
			int result;
			if (int.TryParse(ConfigSchema.Entry("GameSpyNamespaceID"), out result))
			{
				return result;
			}
			return 102;
		}
	}

	public static string UrbanAirshipKey
	{
		get
		{
			if (IsLive)
			{
				return ConfigSchema.Entry("UrbanAirshipKey_Live");
			}
			return ConfigSchema.Entry("UrbanAirshipKey_Test");
		}
	}

	public static string UrbanAirshipSecret
	{
		get
		{
			if (IsLive)
			{
				return ConfigSchema.Entry("UrbanAirshipSecret_Live");
			}
			return ConfigSchema.Entry("UrbanAirshipSecret_Test");
		}
	}

	public static string S3Bucket
	{
		get
		{
			return ConfigSchema.Entry("S3Bucket");
		}
	}

	public static bool IsLive
	{
		get
		{
			return !UnityEngine.Debug.isDebugBuild;
		}
	}

	public static bool EmulateLive { get; set; }

	public static string GameSpyBackendConfigUrl
	{
		get
		{
			string value;
			if (TryGetBackendOverride("GameSpyBackendConfigUrl", out value))
			{
				return value;
			}
			return ConfigSchema.Entry("GameSpyBackendConfigUrl");
		}
	}

	public static int GameSpyMatchmakingHostPort
	{
		get
		{
			return ConfigIntOrDefault("GameSpyMatchmakingHostPort", 27900);
		}
	}

	public static int GameSpyServerBrowserPort
	{
		get
		{
			return ConfigIntOrDefault("GameSpyServerBrowserPort", 28910);
		}
	}

	public static string GameSpyReachabilityHost
	{
		get
		{
			return ConfigStringOrDefault("GameSpyReachabilityHost", "api.gamespy.net");
		}
	}

	private static string ConfigStringOrDefault(string key, string defaultValue)
	{
		string value;
		if (TryGetBackendOverride(key, out value))
		{
			return value;
		}
		string text = ConfigSchema.Entry(key);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return defaultValue;
	}

	public static bool HasExternalBackendOverrides()
	{
		string value;
		return TryGetBackendOverride("GameSpyAuthServiceUrl", out value) || TryGetBackendOverride("GameSpyMatchmakingHost", out value) || TryGetBackendOverride("GameSpyServerBrowserHost", out value);
	}

	private static int ConfigIntOrDefault(string key, int defaultValue)
	{
		string value;
		int result;
		if (TryGetBackendOverride(key, out value) && int.TryParse(value, out result))
		{
			return result;
		}
		if (int.TryParse(ConfigSchema.Entry(key), out result))
		{
			return result;
		}
		return defaultValue;
	}

	private static void LoadBackendOverrides()
	{
		if (backendOverridesLoaded)
		{
			return;
		}
		backendOverridesLoaded = true;
		backendOverrides = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		List<string> list = new List<string>();
		bool flag = !Application.isEditor;
		string[] array = ((!flag) ? new string[2] { "svz2_backend_overrides.local.txt", "svz2_backend_overrides.txt" } : new string[2] { "svz2_backend_overrides.txt", "svz2_backend_overrides.local.txt" });
		string currentDirectory = Environment.CurrentDirectory;
		if (!string.IsNullOrEmpty(currentDirectory))
		{
			list.Add(currentDirectory);
		}
		try
		{
			string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
			if (!string.IsNullOrEmpty(fullPath) && !list.Contains(fullPath))
			{
				list.Add(fullPath);
			}
		}
		catch
		{
		}
		try
		{
			string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
			if (!string.IsNullOrEmpty(baseDirectory) && !list.Contains(baseDirectory))
			{
				list.Add(baseDirectory);
			}
		}
		catch
		{
		}
		try
		{
			string persistentDataPath = Application.persistentDataPath;
			if (!string.IsNullOrEmpty(persistentDataPath) && !list.Contains(persistentDataPath))
			{
				list.Add(persistentDataPath);
			}
		}
		catch
		{
		}
		for (int i = 0; i < array.Length; i++)
		{
			for (int j = 0; j < list.Count; j++)
			{
				string text = Path.Combine(list[j], array[i]);
				if (!File.Exists(text))
				{
					continue;
				}
				try
				{
					string[] array2 = File.ReadAllLines(text);
					for (int k = 0; k < array2.Length; k++)
					{
						string text2 = array2[k].Trim();
						if (string.IsNullOrEmpty(text2) || text2.StartsWith("#"))
						{
							continue;
						}
						int num = text2.IndexOf('=');
						if (num > 0)
						{
							string text3 = text2.Substring(0, num).Trim();
							string value = text2.Substring(num + 1).Trim();
							if (!string.IsNullOrEmpty(text3))
							{
								backendOverrides[text3] = value;
							}
						}
					}
					UnityEngine.Debug.Log("Loaded SvZ2 backend overrides from: " + text);
					if (flag && string.Equals(array[i], "svz2_backend_overrides.local.txt", StringComparison.OrdinalIgnoreCase))
					{
						UnityEngine.Debug.LogWarning("Loaded local SvZ2 backend overrides in a built player: " + text);
					}
					return;
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogWarning("Failed to load SvZ2 backend overrides from " + text + ": " + ex.Message);
				}
			}
		}
	}

	private static bool TryGetBackendOverride(string key, out string value)
	{
		LoadBackendOverrides();
		if (backendOverrides != null && backendOverrides.TryGetValue(key, out value) && !string.IsNullOrEmpty(value))
		{
			return true;
		}
		value = Environment.GetEnvironmentVariable("SVZ2_" + key);
		return !string.IsNullOrEmpty(value);
	}

	private static string BuildGameSpyUrl(string gameName, string hostSuffix, string path)
	{
		string text = ((Type.GetType("Mono.Runtime") == null || !Debug.isDebugBuild) ? "https" : "http");
		return string.Format("{0}://{1}{2}{3}", text, gameName, hostSuffix, path);
	}

	private static bool TryCreateBackendUri(string rawUrl, out Uri backendUri)
	{
		backendUri = null;
		if (string.IsNullOrEmpty(rawUrl))
		{
			return false;
		}
		if (!Uri.TryCreate(rawUrl.Trim(), UriKind.Absolute, out backendUri))
		{
			return false;
		}
		return backendUri.Scheme == Uri.UriSchemeHttp || backendUri.Scheme == Uri.UriSchemeHttps;
	}

	private static Dictionary<string, string> BuildBackendEntries(Uri backendUri)
	{
		string text = backendUri.AbsoluteUri.TrimEnd('/');
		int num = ((!backendUri.IsDefaultPort) ? backendUri.Port : ((!(backendUri.Scheme == Uri.UriSchemeHttps)) ? 80 : 443));
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		dictionary["GameSpyAuthServiceUrl"] = text + "/AuthService/AuthService.asmx";
		dictionary["GameSpySakeServiceUrl"] = text + "/SakeStorageServer/Public/StorageServer.asmx";
		dictionary["GameSpySakeLockServiceUrl"] = text + "/SakeStorageServer/Public/StorageServer.asmx";
		dictionary["GameSpySakeUploadUrl"] = text + "/sakefileserver/uploadstream.aspx";
		dictionary["GameSpySakeDownloadUrl"] = text + "/SakeFileServer/download.aspx";
		dictionary["GameSpyMatchmakingHost"] = backendUri.Host;
		dictionary["GameSpyMatchmakingHostPort"] = num.ToString();
		dictionary["GameSpyServerBrowserHost"] = backendUri.Host;
		dictionary["GameSpyServerBrowserPort"] = num.ToString();
		dictionary["GameSpyReachabilityHost"] = backendUri.Host;
		return dictionary;
	}

	private static void ApplyRuntimeBackendEntries(Dictionary<string, string> entries)
	{
		foreach (KeyValuePair<string, string> entry in entries)
		{
			ConfigSchema.SetEntry(entry.Key, entry.Value);
		}
	}

	public static bool TryApplyRemoteBackendConfigText(string configText, string sourceDescription, out string message)
	{
		message = "Remote backend config is empty.";
		if (string.IsNullOrEmpty(configText))
		{
			return false;
		}
		string text = configText.Trim();
		Uri backendUri;
		if (TryCreateBackendUri(text, out backendUri))
		{
			ApplyRuntimeBackendEntries(BuildBackendEntries(backendUri));
			message = "Applied remote backend base URL from " + sourceDescription + ": " + backendUri.AbsoluteUri.TrimEnd('/');
			return true;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		string[] array = text.Replace("\r\n", "\n").Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (string.IsNullOrEmpty(text2) || text2.StartsWith("#"))
			{
				continue;
			}
			int num = text2.IndexOf('=');
			if (num > 0)
			{
				string text3 = text2.Substring(0, num).Trim();
				string value = text2.Substring(num + 1).Trim();
				if (!string.IsNullOrEmpty(text3))
				{
					dictionary[text3] = value;
				}
			}
		}
		string value2;
		if (dictionary.TryGetValue("BackendBaseUrl", out value2) && TryCreateBackendUri(value2, out backendUri))
		{
			ApplyRuntimeBackendEntries(BuildBackendEntries(backendUri));
			message = "Applied remote backend base URL from " + sourceDescription + ": " + backendUri.AbsoluteUri.TrimEnd('/');
			return true;
		}
		if (dictionary.Count > 0)
		{
			ApplyRuntimeBackendEntries(dictionary);
			message = "Applied remote backend key overrides from " + sourceDescription + ".";
			return true;
		}
		message = "Remote backend config from " + sourceDescription + " did not contain a valid URL or key=value entries.";
		return false;
	}

	public static string ResolveGameSpyAuthServiceUrl(string gameName)
	{
		return ConfigStringOrDefault("GameSpyAuthServiceUrl", BuildGameSpyUrl(gameName, ".auth.pubsvs.gamespy.com", "/AuthService/AuthService.asmx"));
	}

	public static string ResolveGameSpySakeServiceUrl(string gameName)
	{
		return ConfigStringOrDefault("GameSpySakeServiceUrl", BuildGameSpyUrl(gameName, ".sake.gamespy.com", "/SakeStorageServer/Public/StorageServer.asmx"));
	}

	public static string ResolveGameSpySakeLockServiceUrl(string gameName)
	{
		return ConfigStringOrDefault("GameSpySakeLockServiceUrl", BuildGameSpyUrl(gameName, ".sake.gamespy.com", "/SakeStorageServer/Public/StorageServer.asmx"));
	}

	public static string ResolveGameSpySakeUploadUrl(string gameName)
	{
		return ConfigStringOrDefault("GameSpySakeUploadUrl", BuildGameSpyUrl(gameName, ".sake.gamespy.com", "/sakefileserver/uploadstream.aspx"));
	}

	public static string ResolveGameSpySakeDownloadUrl(string gameName)
	{
		return ConfigStringOrDefault("GameSpySakeDownloadUrl", BuildGameSpyUrl(gameName, ".sake.gamespy.com", "/SakeFileServer/download.aspx"));
	}

	public static string ResolveGameSpyMatchmakingHost(string gameName)
	{
		return ConfigStringOrDefault("GameSpyMatchmakingHost", gameName + ".master.gamespy.com");
	}

	public static string ResolveGameSpyServerBrowserHost(string gameName)
	{
		return ConfigStringOrDefault("GameSpyServerBrowserHost", gameName + ".ms0.gamespy.com");
	}
}
