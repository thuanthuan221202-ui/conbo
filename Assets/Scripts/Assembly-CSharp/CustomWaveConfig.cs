using System.Collections.Generic;
using UnityEngine;

public static class CustomWaveConfig
{
	public static bool IsCustomWaveActive;

	public static int Version = 1;

	public static string SelectedScene = "Battlefield";

	public static float HealthMultiplier = 1f;

	public static float DamageMultiplier = 1f;

	public static float AllyStrengthMultiplier = 1f;

	public static float BossCoinDropRate = -1f;

	public static float BossPresentDropRate = -1f;

	public static float SpawnDelayMin = 1.5f;

	public static float SpawnDelayMax = 3.0f;

	public static readonly string[] AvailableScenes = new string[7]
	{
		"Battlefield",
		"ZenGarden_day",
		"ZenGarden_night",
		"WalledFortress",
		"WalledFortress_Night",
		"MountainLookout",
		"MountainLookout_Night"
	};

	public static readonly string[] SceneLabels = new string[7]
	{
		"Battlefield",
		"Zen Garden (Day)",
		"Zen Garden (Night)",
		"Walled Fortress (Day)",
		"Walled Fortress (Night)",
		"Mountain Lookout (Day)",
		"Mountain Lookout (Night)"
	};

	public static Dictionary<string, int> EnemyCounts = new Dictionary<string, int>();

	public static int GetCount(string enemyId)
	{
		int val;
		return EnemyCounts.TryGetValue(enemyId, out val) ? val : 0;
	}

	public static void SetCount(string enemyId, int count)
	{
		if (count <= 0)
		{
			EnemyCounts.Remove(enemyId);
		}
		else
		{
			EnemyCounts[enemyId] = Mathf.Min(count, 99);
		}
		Version++;
	}

	public static int GetTotalEnemies()
	{
		int total = 0;
		foreach (KeyValuePair<string, int> kv in EnemyCounts)
		{
			if (kv.Value > 0)
			{
				total += kv.Value;
			}
		}
		return total;
	}

	public static WaveSchema BuildWaveSchema()
	{
		WaveSchema baseWave = null;
		if (Singleton<PlayModesManager>.Exists && Singleton<PlayModesManager>.Instance.selectedModeData != null)
		{
			baseWave = WaveSchema.Initialize(DataBundleRuntime.TableRecordKey(Singleton<PlayModesManager>.Instance.selectedModeData.waves.RecordTable, "1"));
		}

		WaveSchema custom = new WaveSchema();
		custom.index = 1;
		custom.scene = string.IsNullOrEmpty(SelectedScene) ? "Battlefield" : SelectedScene;
		custom.tutorial = string.Empty;
		custom.bell = (baseWave != null) ? baseWave.bell : 0;
		custom.villageArchers = (baseWave != null) ? baseWave.villageArchers : 0;
		custom.music = (baseWave != null) ? baseWave.music : null;
		custom.rewards = null;
		custom.Rewards = null;
		custom.recommendedHero = null;
		custom.recommendedHeroIsRequired = false;
		custom.showRateMe = false;
		custom.awardMysteryBox = false;

		List<string> selectedIds = new List<string>();
		List<int> remaining = new List<int>();
		foreach (KeyValuePair<string, int> kv in EnemyCounts)
		{
			if (kv.Value > 0 && Singleton<EnemiesDatabase>.Exists && Singleton<EnemiesDatabase>.Instance.Contains(kv.Key))
			{
				selectedIds.Add(kv.Key);
				remaining.Add(kv.Value);
			}
		}

		if (selectedIds.Count == 0 && Singleton<EnemiesDatabase>.Exists && Singleton<EnemiesDatabase>.Instance.allIDs != null && Singleton<EnemiesDatabase>.Instance.allIDs.Length > 0)
		{
			selectedIds.Add(Singleton<EnemiesDatabase>.Instance.allIDs[0]);
			remaining.Add(5);
		}

		List<WaveCommandSchema> cmds = new List<WaveCommandSchema>();
		int cmdIndex = 0;
		string delayStr = SpawnDelayMin.ToString("0.0") + "," + SpawnDelayMax.ToString("0.0");

		bool anyLeft = true;
		while (anyLeft)
		{
			anyLeft = false;
			for (int i = 0; i < selectedIds.Count; i++)
			{
				if (remaining[i] > 0)
				{
					remaining[i]--;
					anyLeft = true;

					WaveCommandSchema spawnCmd = new WaveCommandSchema();
					spawnCmd.index = cmdIndex++;
					spawnCmd.enemy = new DataBundleRecordKey(DataBundleRuntime.TableRecordKey("Enemies", selectedIds[i]));
					spawnCmd.command = string.Empty;
					cmds.Add(spawnCmd);

					WaveCommandSchema delayCmd = new WaveCommandSchema();
					delayCmd.index = cmdIndex++;
					delayCmd.enemy = null;
					delayCmd.command = delayStr;
					cmds.Add(delayCmd);
				}
			}
		}

		custom.Commands = cmds.ToArray();
		return custom;
	}
}
