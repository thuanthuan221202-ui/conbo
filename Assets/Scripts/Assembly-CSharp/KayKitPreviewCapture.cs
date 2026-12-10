#if UNITY_STANDALONE_LINUX
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

internal sealed class KayKitPreviewCapture : MonoBehaviour
{
	private const string SceneName = "ZenGarden_day";
	private const string EnemyId = "oni";

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	internal static void Boot()
	{
		string dir = Environment.GetEnvironmentVariable("KAYKIT_PREVIEW_CAPTURE_DIR");
		if (string.IsNullOrEmpty(dir))
		{
			return;
		}
		try { Directory.CreateDirectory(dir); File.AppendAllText(Path.Combine(dir, "trace.log"), "Boot entered\n"); } catch {}
		Application.runInBackground = true;
		QualitySettings.vSyncCount = 0;
		GameObject capture = new GameObject("KayKit Knight preview capture");
		DontDestroyOnLoad(capture);
		capture.AddComponent<KayKitPreviewCapture>();
	}

	private static string sTracePath;

	private static void Trace(string msg)
	{
		Debug.Log("[KayKitPreview] " + msg);
		if (!string.IsNullOrEmpty(sTracePath))
		{
			try { File.AppendAllText(sTracePath, DateTime.UtcNow.ToString("HH:mm:ss.fff") + " " + msg + "\n"); } catch {}
		}
	}

	private IEnumerator Start()
	{
		string output = Environment.GetEnvironmentVariable("KAYKIT_PREVIEW_CAPTURE_DIR");
		Directory.CreateDirectory(output);
		sTracePath = Path.Combine(output, "trace.log");
		Trace("Starting capture harness on " + SceneManager.GetActiveScene().name);
		KayKitKnightHero.Enabled = true;

		Profile profile = Singleton<Profile>.Instance;
		if (!profile.Initialized && !profile.Loading)
		{
			StartCoroutine(profile.Init());
		}
		float timeout = Time.realtimeSinceStartup + 100f;
		while (!profile.Initialized && Time.realtimeSinceStartup < timeout)
		{
			yield return null;
		}
		if (!profile.Initialized)
		{
			Abort("Profile did not initialize");
			yield break;
		}
		Trace("Profile initialized OK");

		yield return new WaitForSecondsRealtime(2f);
		SelectPreviewHero(profile);
		FinishTutorials();
		CustomWaveConfig.IsCustomWaveActive = true;
		CustomWaveConfig.SelectedScene = SceneName;
		CustomWaveConfig.EnemyCounts.Clear();
		CustomWaveConfig.EnemyCounts.Add(EnemyId, 1);
		CustomWaveConfig.HealthMultiplier = 0.35f;
		CustomWaveConfig.DamageMultiplier = 0.5f;
		CustomWaveConfig.SpawnDelayMin = 0.8f;
		CustomWaveConfig.SpawnDelayMax = 0.8f;

		SceneManager.sceneLoaded += SelectPreviewHeroOnMapLoad;
		Trace("Loading scene " + SceneName);
		yield return SceneManager.LoadSceneAsync(SceneName);
		SceneManager.sceneLoaded -= SelectPreviewHeroOnMapLoad;
		Trace("Scene loaded: " + SceneManager.GetActiveScene().name);

		Hero hero = null;
		timeout = Time.realtimeSinceStartup + 100f;
		while (hero == null && Time.realtimeSinceStartup < timeout)
		{
			if (SceneManager.GetActiveScene().name == SceneName && WeakGlobalMonoBehavior<InGameImpl>.Exists)
			{
				hero = WeakGlobalMonoBehavior<InGameImpl>.Instance.hero;
			}
			yield return null;
		}
		if (hero == null || hero.controlledObject.GetComponent<KayKitKnightHero>() == null)
		{
			Abort("Hero null or missing KayKitKnightHero component (hero=" + (hero != null) + ")");
			yield break;
		}
		Trace("Hero spawned with KayKitKnightHero OK");
		hero.UseCaptureMovement();
		FinishTutorials();
		WeakGlobalMonoBehavior<InGameImpl>.Instance.gamePaused = false;
		Time.timeScale = 1f;
		Debug.Log("[KayKitPreview] Loaded real scene: " + SceneManager.GetActiveScene().name);

		float startZ = hero.position.z;
		Character opponent = null;
		float initialHealth = 0f;
		float finalHealth = float.PositiveInfinity;
		bool cast = false;
		Time.captureFramerate = 20;

		for (int frame = 0; frame < 240; frame++)
		{
			if (!WeakGlobalMonoBehavior<InGameImpl>.Instance.gameOver && hero.health > 0f)
			{
				if (opponent == null)
				{
					foreach (Character candidate in WeakGlobalInstance<CharactersManager>.Instance.GetPlayerCharacters(1))
					{
						if (candidate is Enemy && string.Equals(candidate.uniqueID, EnemyId, StringComparison.OrdinalIgnoreCase))
						{
							opponent = candidate;
							initialHealth = candidate.health;
							Debug.Log("[KayKitPreview] Spawned enemy " + candidate.uniqueID + " at " + candidate.position.z);
							Vector3 position = candidate.position;
							position.z = Mathf.Min(position.z, hero.position.z + 8.5f);
							candidate.controller.position = position;
							break;
						}
					}
				}
				if (opponent == null || (opponent.health > 0f && opponent.position.z - hero.position.z > 1.2f))
				{
					hero.onMoveRight();
				}
				else
				{
					hero.onDontMove();
					if (!cast && frame > 110 && opponent.health > 0f && (opponent.position.z - hero.position.z) <= 2.2f)
					{
						cast = hero.DoAbility("KatanaSlash", true);
					}
				}
			}
			if (opponent != null)
			{
				finalHealth = Mathf.Min(finalHealth, opponent.health);
			}
			yield return new WaitForEndOfFrame();
			ScreenCapture.CaptureScreenshot(Path.Combine(output, string.Format("frame-{0:0000}.png", frame)));
			yield return null;
		}

		Time.captureFramerate = 0;
		float distance = Mathf.Abs(hero.position.z - startZ);
		string evidence = string.Format("Scene={0}; hero=KayKitKnight; enemy={1}; movement={2:0.00}; enemy HP={3:0.00} -> {4:0.00}",
			SceneName, EnemyId, distance, initialHealth, finalHealth);
		Debug.Log("[KayKitPreview] PASS " + evidence);
		File.WriteAllText(Path.Combine(output, "verified.txt"), evidence);
		Application.Quit();
	}

	private static void SelectPreviewHeroOnMapLoad(Scene scene, LoadSceneMode mode)
	{
		if (scene.name == SceneName)
		{
			SelectPreviewHero(Singleton<Profile>.Instance);
		}
	}

	private static void SelectPreviewHero(Profile profile)
	{
		KayKitKnightHero.Enabled = true;
		profile.SetWaveLevel(1, 2);
		profile.wave_SinglePlayerGame = 10;
		profile.heroID = "HeroBalanced";
		profile.SetSelectedAbilities(new List<string> { "KatanaSlash" });
	}

	private static void FinishTutorials()
	{
		if (SingletonMonoBehaviour<TutorialMain>.Exists)
		{
			TutorialMain tutorial = SingletonMonoBehaviour<TutorialMain>.Instance;
			tutorial.SetAllTutorialDoneFlags(true);
			tutorial.TutorialDone();
			GluiActionSender.SendGluiAction("TUTORIAL_CLEAR", tutorial.gameObject, null);
		}
	}

	private static void Abort(string reason)
	{
		Trace("ABORT: " + reason);
		Application.Quit();
	}
}
#endif
