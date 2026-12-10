#if UNITY_STANDALONE_LINUX
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// Opt-in capture harness for the Linux preview build.
internal sealed class WingedSamuraiPreviewCapture : MonoBehaviour
{
	private const string SceneName = "ZenGarden_day";
	private const string EnemyId = "l_zombie_melee";

	internal static void Boot()
	{
		if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("WINGED_PREVIEW_CAPTURE_DIR")))
		{
			return;
		}
		Application.runInBackground = true;
		QualitySettings.vSyncCount = 0;
		GameObject capture = new GameObject("Winged Samurai preview capture");
		DontDestroyOnLoad(capture);
		capture.AddComponent<WingedSamuraiPreviewCapture>();
	}

	private IEnumerator Start()
	{
		string output = Environment.GetEnvironmentVariable("WINGED_PREVIEW_CAPTURE_DIR");
		Directory.CreateDirectory(output);
		Debug.Log("[WingedPreview] Starting capture harness on " + SceneManager.GetActiveScene().name);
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

		// Let the offline profile callback complete before replacing the preview loadout.
		yield return new WaitForSecondsRealtime(2f);
		SelectPreviewHero(profile);
		FinishTutorials();
		CustomWaveConfig.IsCustomWaveActive = true;
		CustomWaveConfig.SelectedScene = SceneName;
		CustomWaveConfig.EnemyCounts.Clear();
		CustomWaveConfig.EnemyCounts.Add(EnemyId, 1);
		CustomWaveConfig.HealthMultiplier = 2f;
		CustomWaveConfig.SpawnDelayMin = .9f;
		CustomWaveConfig.SpawnDelayMax = .9f;
		SceneManager.sceneLoaded += SelectPreviewHeroOnMapLoad;
		yield return SceneManager.LoadSceneAsync(SceneName);
		SceneManager.sceneLoaded -= SelectPreviewHeroOnMapLoad;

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
		if (hero == null || hero.controlledObject.GetComponent<WingedSamurai>() == null)
		{
			Abort("The real map did not spawn the winged hero");
			yield break;
		}
		hero.UseCaptureMovement();
		FinishTutorials();
		WeakGlobalMonoBehavior<InGameImpl>.Instance.gamePaused = false;
		Time.timeScale = 1f;
		Debug.Log("[WingedPreview] Loaded real scene: " + SceneManager.GetActiveScene().name);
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
						if (candidate is Enemy && candidate.uniqueID == EnemyId)
						{
							opponent = candidate;
							initialHealth = candidate.health;
							Debug.Log("[WingedPreview] Real wave spawned " + candidate.uniqueID + " at " + candidate.position.z);
							Vector3 position = candidate.position;
							position.z = Mathf.Min(position.z, hero.position.z + 5.5f);
							candidate.controller.position = position;
							break;
						}
					}
				}
				if (opponent == null || (opponent.health > 0f && opponent.position.z - hero.position.z > 1.0f))
				{
					hero.onMoveRight();
				}
				else
				{
					hero.onDontMove();
					if (!cast && frame > 28 && opponent.health > 0f)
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
		if (distance < 1f || opponent == null || initialHealth <= finalHealth)
		{
			Abort(string.Format("Expected movement and combat; movement={0:0.00}, enemy health={1:0.00} -> {2:0.00}",
				distance, initialHealth, finalHealth));
			yield break;
		}
		string evidence = string.Format("Scene={0}; hero={1}; enemy={2}; movement={3:0.00}; enemy HP={4:0.00} -> {5:0.00}",
			SceneName, WingedSamurai.HeroId, EnemyId, distance, initialHealth, finalHealth);
		Debug.Log("[WingedPreview] PASS " + evidence);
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
		profile.SetWaveLevel(1, 2);
		profile.wave_SinglePlayerGame = 10;
		profile.heroID = WingedSamurai.HeroId;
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
		Debug.LogError("[WingedPreview] " + reason);
		Application.Quit(1);
	}
}
#endif
