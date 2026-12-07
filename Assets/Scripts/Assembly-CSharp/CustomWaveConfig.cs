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

	public static float EnemyCommanderStrengthMultiplier = 1f;

	public const string EnemyMountId = "EnemyAlly_" + HelpersDatabase.HeroicMountHelperId;

	public static bool HasEnemyMount
	{
		get { return IsCustomWaveActive && GetCount(EnemyMountId) > 0; }
	}

	public static string EnemyCombatHeroId
	{
		get { return HasEnemyHero ? SelectedEnemyHeroId : "HeroBalanced"; }
	}

	public static bool HasEnemyCombatHero
	{
		get { return HasEnemyHero || HasEnemyMount; }
	}

	public static float BossGemDropRate = -1f;

	public static float BossPresentDropRate = -1f;

	public static float SpawnDelayMin = 1.5f;

	public static float SpawnDelayMax = 3.0f;

	public static string SelectedEnemyHeroId = string.Empty;

	public static string EnemyCharm = string.Empty;

	public static int PlayerHeroSkin = 0;

	public static int EnemyHeroSkin = 0;

	public static bool IsReverseMode = false;

	public static bool EnablePlayerLegendaryStrike = false;

	public static bool EnableEnemyLegendaryStrike = false;

	public static float LegendaryStrikePowerMultiplier = 1f;

	public static string ActiveEnemyFriendshipHelperId = string.Empty;

	public static string ActiveEnemyTagHeroId = string.Empty;

	public static bool HasAnyCustomLegendaryStrike
	{
		get { return IsCustomWaveActive && (EnablePlayerLegendaryStrike || EnableEnemyLegendaryStrike); }
	}

	public static bool HasEnemyHero
	{
		get { return IsCustomWaveActive && !string.IsNullOrEmpty(SelectedEnemyHeroId); }
	}

	public static bool IsCustomReverseActive
	{
		get { return IsCustomWaveActive && IsReverseMode; }
	}

	public static bool HasEnemyLeadershipAI
	{
		get { return IsCustomWaveActive && (IsReverseMode || HasEnemyCombatHero); }
	}

	public static bool HasCustomOpponent
	{
		get { return IsCustomWaveActive && (HasEnemyLeadershipAI || !string.IsNullOrEmpty(EnemyCharm)); }
	}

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
		WaveManager.ResetPreparedWaveCache();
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

	private static List<string> GetPlayerCombatAbilities()
	{
		List<string> result = new List<string>();
		if (!Singleton<Profile>.Exists)
		{
			return result;
		}
		List<string> raw = Singleton<Profile>.Instance.GetSelectedAbilities();
		if (raw == null)
		{
			return result;
		}
		for (int i = 0; i < raw.Count; i++)
		{
			string ab = raw[i];
			if (string.IsNullOrEmpty(ab))
			{
				continue;
			}
			if (ab == "ActiveCharm" || ab == "Invincibility" || ab == "Destruction" || ab == "TagTeam" || ab == "Friendship")
			{
				continue;
			}
			if (!result.Contains(ab))
			{
				result.Add(ab);
			}
		}
		return result;
	}

	public static void PrepareCustomOpponent()
	{
		ActiveEnemyFriendshipHelperId = string.Empty;
		ActiveEnemyTagHeroId = string.Empty;
		if (Singleton<EnemiesDatabase>.Exists)
		{
			Singleton<EnemiesDatabase>.Instance.RefreshCustomEnemyStats();
		}
		if (!IsCustomWaveActive)
		{
			if (Singleton<PlayModesManager>.Exists && (!Singleton<Profile>.Exists || !Singleton<Profile>.Instance.inVSMultiplayerWave))
			{
				Singleton<PlayModesManager>.Instance.Attacking = false;
				Singleton<PlayModesManager>.Instance.DetermineGameDirection();
			}
			return;
		}
		if (Singleton<PlayModesManager>.Exists)
		{
			Singleton<PlayModesManager>.Instance.Attacking = IsCustomReverseActive;
			Singleton<PlayModesManager>.Instance.DetermineGameDirection();
		}
		if (!Singleton<Profile>.Exists || Singleton<Profile>.Instance.MultiplayerData == null)
		{
			return;
		}
		Singleton<Profile>.Instance.MultiplayerData.TweakValues = null;
		if (!HasCustomOpponent)
		{
			Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent = null;
			return;
		}

		Profile p = Singleton<Profile>.Instance;
		string heroId = HasEnemyCombatHero ? EnemyCombatHeroId : p.heroID;
		if (string.IsNullOrEmpty(heroId))
		{
			heroId = "HeroBalanced";
		}

		MultiplayerData.MultiplayerUserDataQueryResponse opp = new MultiplayerData.MultiplayerUserDataQueryResponse();
		opp.userID = 0;
		opp.userName = "CustomAI";
		MultiplayerProfileLoadout lo = new MultiplayerProfileLoadout();
		opp.loadout = lo;

		lo.heroId = heroId;
		lo.heroLevel = Mathf.Max(1, p.GetHeroLevel(heroId));
		lo.leadershipLevel = Mathf.Max(0, p.GetLeadershipLevel(heroId));
		lo.meleeLevel = Mathf.Max(1, p.GetMeleeWeaponLevel(heroId));
		lo.bowLevel = Mathf.Max(1, p.GetRangedWeaponLevel(heroId));
		// Note: Hero.cs reads armorLevel for Collection Armor and armorCollected for Hero character Armor
		lo.armorLevel = p.MultiplayerData.CollectionLevel("Armor");
		lo.armorCollected = Mathf.Max(1, p.GetArmorLevel(heroId));
		lo.swordsCollected = p.MultiplayerData.CollectionLevel("Sword");
		lo.bowsCollected = p.MultiplayerData.CollectionLevel("bow");
		lo.horsesCollected = p.MultiplayerData.CollectionLevel("Horse");
		lo.bannersCollected = p.MultiplayerData.CollectionLevel("Banner");
		lo.flowersCollected = p.MultiplayerData.CollectionLevel("Flower");
		lo.baseLevel = Mathf.Max(1, p.baseLevel);
		lo.bellLevel = Mathf.Max(1, p.bellLevel);
		lo.pitLevel = Mathf.Max(1, p.pitLevel);
		lo.archerLevel = Mathf.Max(1, p.archerLevel);

		// Fill the selected commander's ability slots from their eligible abilities.
		lo.abilityIdList.Clear();
		if (HasEnemyHero && Singleton<HeroesDatabase>.Exists)
		{
			List<string> playerAbilities = GetPlayerCombatAbilities();
			int targetCount = Mathf.Min(p.GetMaxSelectedAbilities(heroId), MultiplayerProfileLoadout.kMaxAbilities);
			if (targetCount > 0)
			{
				List<string> pool = new List<string>();
				AbilitySchema[] heroAbilities = Singleton<AbilitiesDatabase>.Exists
					? Singleton<AbilitiesDatabase>.Instance.GetAbilitiesForHero(heroId, true)
					: null;
				if (heroAbilities == null || heroAbilities.Length == 0)
				{
					HeroSchema hs = Singleton<HeroesDatabase>.Instance[heroId];
					heroAbilities = (hs != null) ? hs.Abilities : null;
				}
				if (heroAbilities != null)
				{
					for (int i = 0; i < heroAbilities.Length; i++)
					{
						AbilitySchema ab = heroAbilities[i];
						if (ab != null && !string.IsNullOrEmpty(ab.id) && !pool.Contains(ab.id))
						{
							pool.Add(ab.id);
						}
					}
				}
				for (int i = pool.Count - 1; i > 0; i--)
				{
					int j = UnityEngine.Random.Range(0, i + 1);
					string tmp = pool[i];
					pool[i] = pool[j];
					pool[j] = tmp;
				}
				int pickCount = Mathf.Min(targetCount, pool.Count);
				for (int i = 0; i < pickCount; i++)
				{
					string pickedAb = pool[i];
					lo.abilityIdList.Add(pickedAb);
					int ownUpgradedLvl = p.GetAbilityLevel(pickedAb);
					int playerSlotLvl = i < playerAbilities.Count ? p.GetAbilityLevel(playerAbilities[i]) : 0;
					lo.abilityLevel[i] = Mathf.Max(1, Mathf.Max(ownUpgradedLvl, playerSlotLvl));
				}
			}
		}

		// Populate helper loadout for Reverse Mode summoning (mirroring player helper levels)
		if (IsCustomReverseActive && Singleton<HelpersDatabase>.Exists)
		{
			List<string> helperDeck = new List<string>();
			foreach (KeyValuePair<string, int> kv in EnemyCounts)
			{
				if (kv.Value <= 0)
				{
					continue;
				}
				string hid = null;
				if (kv.Key.StartsWith("EnemyAlly_"))
				{
					hid = kv.Key.Substring("EnemyAlly_".Length);
				}
				else if (kv.Key.StartsWith("MonsterAlly_"))
				{
					hid = kv.Key.Substring("MonsterAlly_".Length);
				}
				if (!string.IsNullOrEmpty(hid) && !helperDeck.Contains(hid))
				{
					HelperSchema hs = Singleton<HelpersDatabase>.Instance.GetAnyMode(hid);
					if (hs != null && !hs.isMount)
					{
						helperDeck.Add(hid);
					}
				}
				if (helperDeck.Count >= MultiplayerProfileLoadout.kMaxHelpers)
				{
					break;
				}
			}
			List<string> playerHelpers = p.GetSelectedHelpers();
			if (playerHelpers != null)
			{
				for (int i = 0; i < playerHelpers.Count && helperDeck.Count < MultiplayerProfileLoadout.kMaxHelpers; i++)
				{
					string ph = playerHelpers[i];
					if (!string.IsNullOrEmpty(ph) && Singleton<HelpersDatabase>.Instance.Contains(ph) && !helperDeck.Contains(ph))
					{
						HelperSchema hs = Singleton<HelpersDatabase>.Instance[ph];
						if (hs != null && !hs.isMount)
						{
							helperDeck.Add(ph);
						}
					}
				}
			}
			if (helperDeck.Count == 0)
			{
				string[] defaults = new string[3] { "Farmer", "Samurai", "SamuraiArcher" };
				for (int i = 0; i < defaults.Length; i++)
				{
					if (Singleton<HelpersDatabase>.Instance.Contains(defaults[i]))
					{
						helperDeck.Add(defaults[i]);
					}
				}
			}
			for (int i = 0; i < MultiplayerProfileLoadout.kMaxHelpers; i++)
			{
				if (i < helperDeck.Count)
				{
					HelperSelectionInfo info = new HelperSelectionInfo();
					info.helperId = helperDeck[i];
					info.level = Mathf.Max(1, p.GetHelperLevel(helperDeck[i]));
					info.golden = p.GetGoldenHelperUnlocked(helperDeck[i]);
					lo.selectedHelpers[i] = info;
				}
				else
				{
					lo.selectedHelpers[i] = null;
				}
			}
		}
		lo.SetHelperLevel("Farmer", Mathf.Max(1, p.GetHelperLevel("Farmer")));
		if (HasEnemyMount)
		{
			lo.SetHelperLevel(HelpersDatabase.HeroicMountHelperId, Mathf.Max(1, p.GetHelperLevel(HelpersDatabase.HeroicMountHelperId)));
		}

		// Prepare Enemy Active Charm if selected
		if (!string.IsNullOrEmpty(EnemyCharm) && Singleton<CharmsDatabase>.Exists)
		{
			CharmSchema charm = Singleton<CharmsDatabase>.Instance[EnemyCharm];
			if (charm != null)
			{
				if (string.Equals(charm.id, "friendship", System.StringComparison.OrdinalIgnoreCase))
				{
					DataBundleRecordTable tbl = new DataBundleRecordTable("FriendshipCharmHelpers");
					HelperListSchema[] arr = tbl.InitializeRecords<HelperListSchema>();
					if (arr != null && arr.Length > 0)
					{
						int idx = UnityEngine.Random.Range(0, arr.Length);
						DataBundleRecordKey rk = new DataBundleRecordKey(arr[idx].ability);
						ActiveEnemyFriendshipHelperId = DataBundleRuntime.RecordKey(rk);
					}
				}
				else if (string.Equals(charm.id, "TagTeam", System.StringComparison.OrdinalIgnoreCase))
				{
					List<string> tags = new List<string>();
					string[] tagHeroes = new string[3] { "HeroBalanced", "HeroAttack", "HeroDefense" };
					for (int i = 0; i < tagHeroes.Length; i++)
					{
						if (tagHeroes[i] != heroId)
						{
							tags.Add(tagHeroes[i]);
						}
					}
					if (tags.Count > 0)
					{
						ActiveEnemyTagHeroId = tags[UnityEngine.Random.Range(0, tags.Count)];
					}
				}
			}
		}

		p.MultiplayerData.CurrentOpponent = opp;
	}

	public static void ClearCustomOpponent()
	{
		ActiveEnemyFriendshipHelperId = string.Empty;
		ActiveEnemyTagHeroId = string.Empty;
		if (Singleton<PlayModesManager>.Exists && (!Singleton<Profile>.Exists || !Singleton<Profile>.Instance.inVSMultiplayerWave))
		{
			Singleton<PlayModesManager>.Instance.Attacking = false;
			Singleton<PlayModesManager>.Instance.DetermineGameDirection();
		}
		if (Singleton<Profile>.Exists && !Singleton<Profile>.Instance.inMultiplayerWave && Singleton<Profile>.Instance.MultiplayerData != null)
		{
			Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent = null;
			Singleton<Profile>.Instance.MultiplayerData.TweakValues = null;
		}
	}
}
