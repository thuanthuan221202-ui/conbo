#if UNITY_STANDALONE_LINUX
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// Opt-in capture harness for the Linux preview build.
internal sealed class WingedSamuraiPreviewCapture : MonoBehaviour
{
	private const string SceneName = "ZenGarden_day";
	private const string EnemyId = "chochinobake";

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

		profile.wave_SinglePlayerGame = 10;
		CustomWaveConfig.IsCustomWaveActive = true;
		CustomWaveConfig.SelectedScene = SceneName;
		CustomWaveConfig.EnemyCounts.Clear();
		CustomWaveConfig.EnemyCounts.Add(EnemyId, 1);
		CustomWaveConfig.SpawnDelayMin = .9f;
		CustomWaveConfig.SpawnDelayMax = .9f;
		profile.heroID = WingedSamurai.HeroId;
		yield return SceneManager.LoadSceneAsync(SceneName);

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
		Debug.Log("[WingedPreview] Loaded real scene: " + SceneManager.GetActiveScene().name);
		float startZ = hero.position.z;
		Character opponent = null;
		float initialHealth = 0f;
		float finalHealth = 0f;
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
				}
			}
			if (opponent != null)
			{
				finalHealth = opponent.health;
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

	private static void Abort(string reason)
	{
		Debug.LogError("[WingedPreview] " + reason);
		Application.Quit(1);
	}
}
#endif
