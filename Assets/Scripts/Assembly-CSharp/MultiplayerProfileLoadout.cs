using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class MultiplayerProfileLoadout
{
	public static readonly int kMaxHelpers = 6;

	public static readonly int kMaxAbilities = 5;

	public const string kClassicGateDataTable = "Gate";

	public const string kZombieGateDataTable = "ZombieGate";

	private const int kHeroDefenseMaxArmorLevel = 11;

	private const string kRiflemanHelperId = "Rifleman";

	private const string kRiflemanRequiredHelperId = "SamuraiArcher";

	private const string kSwordsmithHelperId = "Swordsmith";

	private const string kSwordsmithRequiredHelperId = "Farmer";

	private static readonly string[] kPlatinumDefenseVisualHelperIds = new string[4] { "Farmer", "SamuraiArcher", "IceArcher", "Rocket_Farmer" };

	private int mVersion;

	public string heroId = string.Empty;

	public int heroLevel;

	public int leadershipLevel;

	public int meleeLevel;

	public int bowLevel;

	public int armorLevel;

	public int baseLevel;

	public bool useZombieGate;

	public int archerLevel;

	public int bellLevel;

	public int pitLevel;

	public int flowersCollected;

	public int bannersCollected;

	public int swordsCollected;

	public int bowsCollected;

	public int armorCollected;

	public int horsesCollected;

	public string playerName = string.Empty;

	public HelperSelectionInfo[] selectedHelpers = new HelperSelectionInfo[kMaxHelpers];

	public List<string> abilityIdList = new List<string>();

	public int[] abilityLevel = new int[kMaxAbilities];

	public bool isDirty;

	public int defenseRating;

	public int heroRating;

	public int helperRating;

	public int abilityRating;

	public int gateRating;

	public int archerRating;

	public int bellRating;

	public int pitRating;

	private Dictionary<string, int> additionalHelperLevels = new Dictionary<string, int>();

	public string GateDataTable
	{
		get
		{
			return useZombieGate ? "ZombieGate" : "Gate";
		}
	}

	public MultiplayerProfileLoadout()
	{
		isDirty = false;
		Unpack(null);
	}

	public MultiplayerProfileLoadout(byte[] bytes)
	{
		isDirty = false;
		Unpack(bytes);
	}

	private static string NormalizeHeroIdForLoadout(string heroId)
	{
		heroId = ModeAvailabilityRules.GetMultiplayerSafeHeroId(heroId);
		if (ModeAvailabilityRules.IsZombieExclusiveHeroId(heroId))
		{
			return ModeAvailabilityRules.GetPrimaryZombieHeroId();
		}
		return heroId;
	}

	public void EnforceMultiplayerHeroRestrictions()
	{
		heroId = NormalizeHeroIdForLoadout(heroId);
	}

	public void UpdateLocalProfile()
	{
		if (!Singleton<Profile>.Instance.HasSetupDefenses)
		{
			Singleton<Profile>.Instance.SelectedDefendHero = Singleton<Profile>.Instance.heroID;
			Singleton<Profile>.Instance.SetSelectedDefendHelpers(Singleton<Profile>.Instance.GetSelectedHelpers());
			Singleton<Profile>.Instance.SetSelectedDefendAbilities(Singleton<Profile>.Instance.GetSelectedAbilities());
		}
		playerName = string.Empty;
		mVersion = CollectionStatusRecord.kCollectionVersion;
		UpdateString(ref heroId, NormalizeHeroIdForLoadout(Singleton<Profile>.Instance.SelectedDefendHero));
		UpdateInt(ref heroLevel, Singleton<Profile>.Instance.GetHeroLevel(heroId));
		UpdateInt(ref leadershipLevel, Singleton<Profile>.Instance.GetLeadershipLevel(heroId));
		UpdateInt(ref meleeLevel, Singleton<Profile>.Instance.GetMeleeWeaponLevel(heroId));
		UpdateInt(ref bowLevel, Singleton<Profile>.Instance.GetRangedWeaponLevel(heroId));
		UpdateInt(ref armorLevel, Singleton<Profile>.Instance.GetArmorLevel(heroId));
		UpdateBool(ref useZombieGate, Singleton<Profile>.Instance.SelectedDefendZombieGate);
		UpdateInt(ref baseLevel, Singleton<Profile>.Instance.SelectedDefendBaseLevel);
		UpdateInt(ref archerLevel, Singleton<Profile>.Instance.archerLevel);
		UpdateInt(ref bellLevel, Singleton<Profile>.Instance.bellLevel);
		UpdateInt(ref pitLevel, Singleton<Profile>.Instance.pitLevel);
		UpdateInt(ref flowersCollected, Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Flower"));
		UpdateInt(ref bannersCollected, Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Banner"));
		UpdateInt(ref swordsCollected, Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Sword"));
		UpdateInt(ref bowsCollected, Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Bow"));
		UpdateInt(ref armorCollected, Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Armor"));
		UpdateInt(ref horsesCollected, Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Horse"));
		UpdatePlatinumDefenseVisualHelperLevels();
		List<string> selectedDefendHelpers = Singleton<Profile>.Instance.GetSelectedDefendHelpers();
		HelperSelectionInfo[] array = selectedHelpers;
		selectedHelpers = new HelperSelectionInfo[kMaxHelpers];
		int num = 0;
		foreach (string item in selectedDefendHelpers)
		{
			if (num >= kMaxHelpers)
			{
				break;
			}
			HelperSchema multiplayerHelper = Singleton<HelpersDatabase>.Instance.GetMultiplayerHelper(item, heroId);
			if (multiplayerHelper != null && multiplayerHelper.summonIndex > 0)
			{
				HelperSelectionInfo helperSelectionInfo = new HelperSelectionInfo();
				helperSelectionInfo.helperId = multiplayerHelper.id;
				helperSelectionInfo.summonId = multiplayerHelper.summonIndex;
				helperSelectionInfo.level = Singleton<Profile>.Instance.GetMultiplayerDefenseHelperLevel(multiplayerHelper.id);
				helperSelectionInfo.golden = Singleton<Profile>.Instance.GetGoldenHelperUnlocked(multiplayerHelper.id);
				selectedHelpers[num] = helperSelectionInfo;
				num++;
			}
		}
		for (int i = 0; i < kMaxHelpers; i++)
		{
			if (selectedHelpers[i] != null || array[i] != null)
			{
				if ((selectedHelpers[i] == null && array[i] != null) || (selectedHelpers[i] != null && array[i] == null))
				{
					isDirty = true;
					break;
				}
				if (selectedHelpers[i].level != array[i].level || selectedHelpers[i].golden != array[i].golden || selectedHelpers[i].helperId != array[i].helperId)
				{
					isDirty = true;
					break;
				}
			}
		}
		List<string> selectedDefendAbilities = Singleton<Profile>.Instance.GetSelectedDefendAbilities();
		for (int j = 0; j < kMaxAbilities; j++)
		{
			if (j < selectedDefendAbilities.Count)
			{
				UpdateStringList(ref abilityIdList, j, selectedDefendAbilities[j]);
				UpdateInt(ref abilityLevel[j], Singleton<Profile>.Instance.GetAbilityLevel(selectedDefendAbilities[j]));
			}
			else
			{
				UpdateStringList(ref abilityIdList, j, string.Empty);
				UpdateInt(ref abilityLevel[j], 0);
			}
		}
		CalculateDefenseRating();
		if (defenseRating > Singleton<Profile>.Instance.MaxDefensiveRating)
		{
			Singleton<Profile>.Instance.MaxDefensiveRating = defenseRating;
		}
		SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("DEFENSE_RATING", StringUtils.FormatAmountString(defenseRating));
	}

	private void UpdateString(ref string target, string src)
	{
		if (target == null || target != src)
		{
			target = src;
			isDirty = true;
		}
	}

	private void UpdateStringList(ref List<string> stList, int index, string src)
	{
		if (index >= stList.Count)
		{
			stList.Add(src);
			isDirty = true;
		}
		else if (stList[index] != src)
		{
			stList[index] = src;
			isDirty = true;
		}
	}

	private void UpdateInt(ref int target, int src)
	{
		if (target != src)
		{
			target = src;
			isDirty = true;
		}
	}

	private void UpdateBool(ref bool target, bool src)
	{
		if (target != src)
		{
			target = src;
			isDirty = true;
		}
	}

	public void CalculateDefenseRating()
	{
		defenseRating = 0;
		heroRating = 0;
		HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance[heroId];
		if (heroSchema != null)
		{
			heroRating += heroSchema.defenseRating * heroLevel;
			WeaponSchema meleeWeapon = heroSchema.MeleeWeapon;
			if (meleeWeapon != null)
			{
				heroRating += meleeWeapon.defenseRating * meleeLevel;
			}
			meleeWeapon = heroSchema.RangedWeapon;
			if (meleeWeapon != null)
			{
				heroRating += meleeWeapon.defenseRating * bowLevel;
			}
			if (armorLevel > 0 && heroSchema.ArmorLevels != null)
			{
				int num = Mathf.Clamp(armorLevel - 1, 0, heroSchema.ArmorLevels.Length - 1);
				heroRating += heroSchema.ArmorLevels[num].defenseRating;
			}
		}
		abilityRating = 0;
		int num2 = 0;
		foreach (string abilityId in abilityIdList)
		{
			AbilitySchema abilitySchema = Singleton<AbilitiesDatabase>.Instance[abilityId];
			if (abilitySchema != null)
			{
				abilityRating += abilitySchema.defenseRating * abilityLevel[num2];
			}
			num2++;
		}
		helperRating = 0;
		for (int i = 0; i < kMaxHelpers; i++)
		{
			if (selectedHelpers[i] != null)
			{
				HelperSchema helperSchema = Singleton<HelpersDatabase>.Instance[selectedHelpers[i].helperId];
				if (helperSchema != null)
				{
					helperRating += helperSchema.defenseRating * selectedHelpers[i].level;
				}
			}
		}
		TextDBSchema[] data = DataBundleUtils.InitializeRecords<TextDBSchema>(GateDataTable);
		float num3 = data.GetFloat(TextDBSchema.LevelKey("health", baseLevel));
		gateRating = (int)(num3 / 10f);
		bellRating = bellLevel * 100;
		archerRating = archerLevel * 100;
		pitRating = pitLevel * 100;
		defenseRating = heroRating + abilityRating + helperRating + archerRating + bellRating + gateRating + pitRating;
	}

	private static int GetAIHelperSlotLimit(string loadoutHeroId)
	{
		if (ModeAvailabilityRules.IsZombieExclusiveHeroId(loadoutHeroId))
		{
			return 5;
		}
		switch (loadoutHeroId)
		{
		case "HeroBalanced":
			return 5;
		case "HeroAttack":
		case "HeroDefense":
			return 4;
		case "HeroAbility":
		case "HeroAbilities":
			return 3;
		case "HeroLeadership":
			return 6;
		default:
			return kMaxHelpers;
		}
	}

	private static int RandomizeAILevel(int maximumLevel, bool allowZero)
	{
		if (maximumLevel <= 0)
		{
			return 0;
		}
		return UnityEngine.Random.Range((!allowZero) ? 1 : 0, maximumLevel + 1);
	}

	private static int RandomizeOptionalAISetLevel(int maximumLevel)
	{
		if (maximumLevel <= 0 || UnityEngine.Random.Range(0, 2) == 0)
		{
			return 0;
		}
		return UnityEngine.Random.Range(1, maximumLevel + 1);
	}

	private static int RandomizeAILevelRange(int minimumLevel, int maximumLevel)
	{
		if (maximumLevel < minimumLevel)
		{
			return Mathf.Max(0, maximumLevel);
		}
		return UnityEngine.Random.Range(minimumLevel, maximumLevel + 1);
	}

	private static int RandomizeAILevelRangeRespectingMaximum(int minimumLevel, int requestedMaximumLevel, int actualMaximumLevel)
	{
		if (actualMaximumLevel <= 0)
		{
			return RandomizeAILevelRange(minimumLevel, requestedMaximumLevel);
		}
		return RandomizeAILevelRange(minimumLevel, Mathf.Min(requestedMaximumLevel, actualMaximumLevel));
	}

	private static bool IsEasyAIProfile(AIEnemySchema aiSchema)
	{
		return aiSchema != null && !string.IsNullOrEmpty(aiSchema.id) && aiSchema.id.StartsWith("Easy", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsMediumAIProfile(AIEnemySchema aiSchema)
	{
		if (aiSchema == null || string.IsNullOrEmpty(aiSchema.id))
		{
			return false;
		}
		if (aiSchema.id.StartsWith("Medium", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return string.Equals(aiSchema.id, "HeroZombie", StringComparison.OrdinalIgnoreCase) && aiSchema.heroLevel <= 2;
	}

	private static bool IsHardAIProfile(AIEnemySchema aiSchema)
	{
		return aiSchema != null && !string.IsNullOrEmpty(aiSchema.id) && aiSchema.id.StartsWith("Hard", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsVeryHardAIProfile(AIEnemySchema aiSchema)
	{
		if (aiSchema == null || string.IsNullOrEmpty(aiSchema.id))
		{
			return false;
		}
		if (aiSchema.id.StartsWith("VeryHard", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return string.Equals(aiSchema.id, "HeroZombie", StringComparison.OrdinalIgnoreCase) && aiSchema.heroLevel >= 4;
	}

	private static bool IsImpossibleAIProfile(AIEnemySchema aiSchema)
	{
		return aiSchema != null && !string.IsNullOrEmpty(aiSchema.id) && aiSchema.id.StartsWith("Impossible", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsNightmareAIProfile(AIEnemySchema aiSchema)
	{
		return aiSchema != null && !string.IsNullOrEmpty(aiSchema.id) && aiSchema.id.StartsWith("Nightmare", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsExcludedEasyAIAbility(string abilityId)
	{
		return string.Equals(abilityId, "GiantWave", StringComparison.OrdinalIgnoreCase) || string.Equals(abilityId, "DragonAttack", StringComparison.OrdinalIgnoreCase);
	}

	private static int GetAIAbilitySlotLimit(string loadoutHeroId)
	{
		if (string.Equals(loadoutHeroId, "HeroAbility", StringComparison.OrdinalIgnoreCase) || string.Equals(loadoutHeroId, "HeroAbilities", StringComparison.OrdinalIgnoreCase))
		{
			return 5;
		}
		if (ModeAvailabilityRules.IsZombieExclusiveHeroId(loadoutHeroId))
		{
			return 3;
		}
		switch (loadoutHeroId)
		{
		case "HeroBalanced":
		case "HeroAttack":
		case "HeroDefense":
		case "HeroLeadership":
			return 3;
		default:
			return kMaxAbilities;
		}
	}

	private static void AddEligibleAIHelperCandidates(List<HelperSchema> candidates, IEnumerable<HelperSchema> helpers, string loadoutHeroId)
	{
		if (helpers == null)
		{
			return;
		}
		HelpersDatabase instance = Singleton<HelpersDatabase>.Instance;
		foreach (HelperSchema helper in helpers)
		{
			if (helper == null || string.IsNullOrEmpty(helper.id) || helper.hideInEquip || helper.summonIndex <= 0 || helper.Levels == null || helper.Levels.Length == 0 || !instance.IsHelperAllowedForMultiplayerHero(helper.id, loadoutHeroId))
			{
				continue;
			}
			bool flag = false;
			foreach (HelperSchema candidate in candidates)
			{
				if (string.Equals(candidate.id, helper.id, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				candidates.Add(helper);
			}
		}
	}

	private static void ShuffleAIHelperCandidates(List<HelperSchema> candidates)
	{
		for (int num = candidates.Count - 1; num > 0; num--)
		{
			int index = UnityEngine.Random.Range(0, num + 1);
			HelperSchema value = candidates[num];
			candidates[num] = candidates[index];
			candidates[index] = value;
		}
	}

	private static HelperSchema FindAIHelperCandidate(IEnumerable<HelperSchema> candidates, string helperId)
	{
		foreach (HelperSchema candidate in candidates)
		{
			if (candidate != null && string.Equals(candidate.id, helperId, StringComparison.OrdinalIgnoreCase))
			{
				return candidate;
			}
		}
		return null;
	}

	private static bool ContainsAIHelperCandidate(IEnumerable<HelperSchema> candidates, string helperId)
	{
		return FindAIHelperCandidate(candidates, helperId) != null;
	}

	private static string GetRequiredAIHelperId(string helperId)
	{
		if (string.Equals(helperId, "Rifleman", StringComparison.OrdinalIgnoreCase))
		{
			return "SamuraiArcher";
		}
		if (string.Equals(helperId, "Swordsmith", StringComparison.OrdinalIgnoreCase))
		{
			return "Farmer";
		}
		return string.Empty;
	}

	private static void TryAddAIHelperCandidate(List<HelperSchema> selectedCandidates, List<HelperSchema> allCandidates, HelperSchema candidate, int targetCount)
	{
		if (candidate == null || selectedCandidates.Count >= targetCount || ContainsAIHelperCandidate(selectedCandidates, candidate.id))
		{
			return;
		}
		string requiredAIHelperId = GetRequiredAIHelperId(candidate.id);
		if (string.IsNullOrEmpty(requiredAIHelperId))
		{
			selectedCandidates.Add(candidate);
			return;
		}
		HelperSchema helperSchema = FindAIHelperCandidate(allCandidates, requiredAIHelperId);
		if (helperSchema == null)
		{
			return;
		}
		bool flag = ContainsAIHelperCandidate(selectedCandidates, requiredAIHelperId);
		int num = (flag ? 1 : 2);
		if (selectedCandidates.Count + num <= targetCount)
		{
			selectedCandidates.Add(candidate);
			if (!flag)
			{
				selectedCandidates.Add(helperSchema);
			}
		}
	}

	private static bool TryAddAIHelperPoolSeed(List<HelperSchema> selectedCandidates, List<HelperSchema> allCandidates, List<HelperSchema> poolCandidates, int targetCount)
	{
		foreach (HelperSchema poolCandidate in poolCandidates)
		{
			if (string.IsNullOrEmpty(GetRequiredAIHelperId(poolCandidate.id)))
			{
				int count = selectedCandidates.Count;
				TryAddAIHelperCandidate(selectedCandidates, allCandidates, poolCandidate, targetCount);
				if (selectedCandidates.Count > count)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void FillRandomAIHelpers(string[] configuredHelperIds, int[] configuredHelperLevels, int slotLimit, bool isMediumProfile, bool isHardProfile, bool isVeryHardProfile, bool isImpossibleProfile, bool isNightmareProfile)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < configuredHelperIds.Length && i < configuredHelperLevels.Length; i++)
		{
			if (list.Count >= slotLimit)
			{
				break;
			}
			if (!string.IsNullOrEmpty(configuredHelperIds[i]))
			{
				list.Add(isMediumProfile ? RandomizeAILevelRange(2, 3) : (isHardProfile ? RandomizeAILevelRange(3, 4) : (isVeryHardProfile ? RandomizeAILevelRange(4, 5) : (isImpossibleProfile ? RandomizeAILevelRange(5, 6) : ((!isNightmareProfile) ? RandomizeAILevel(Mathf.Max(1, configuredHelperLevels[i]), false) : RandomizeAILevelRange(6, 11))))));
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		HelpersDatabase instance = Singleton<HelpersDatabase>.Instance;
		List<HelperSchema> list2 = new List<HelperSchema>();
		List<HelperSchema> list3 = new List<HelperSchema>();
		AddEligibleAIHelperCandidates(list2, instance.GetClassicHelpers(), heroId);
		AddEligibleAIHelperCandidates(list3, instance.GetZombieOnlyHelpers(), heroId);
		ShuffleAIHelperCandidates(list2);
		ShuffleAIHelperCandidates(list3);
		int num = UnityEngine.Random.Range(0, 20);
		bool flag = num < 14;
		bool flag2 = num < 17;
		List<HelperSchema> list4 = new List<HelperSchema>();
		if (flag || flag2)
		{
			list4.AddRange(list2);
		}
		if (flag || !flag2)
		{
			list4.AddRange(list3);
		}
		if (!flag && list4.Count < list.Count)
		{
			flag = true;
			list4.Clear();
			list4.AddRange(list2);
			list4.AddRange(list3);
		}
		ShuffleAIHelperCandidates(list4);
		int num2 = Mathf.Min(list.Count, list4.Count);
		List<HelperSchema> list5 = new List<HelperSchema>();
		if (flag && num2 >= 2 && list2.Count > 0 && list3.Count > 0)
		{
			TryAddAIHelperPoolSeed(list5, list4, list2, num2);
			TryAddAIHelperPoolSeed(list5, list4, list3, num2);
		}
		foreach (HelperSchema item in list4)
		{
			TryAddAIHelperCandidate(list5, list4, item, num2);
			if (list5.Count >= num2)
			{
				break;
			}
		}
		for (int j = 0; j < list5.Count; j++)
		{
			HelperSchema helperSchema = list5[j];
			HelperSelectionInfo helperSelectionInfo = new HelperSelectionInfo();
			helperSelectionInfo.level = (isNightmareProfile ? RandomizeAILevelRangeRespectingMaximum(6, 11, helperSchema.Levels.Length) : Mathf.Clamp(list[j], 1, helperSchema.Levels.Length));
			helperSelectionInfo.helperId = helperSchema.id;
			helperSelectionInfo.summonId = helperSchema.summonIndex;
			helperSelectionInfo.golden = false;
			selectedHelpers[j] = helperSelectionInfo;
		}
	}

	private void RandomizeAIGoldenHelpers(bool isEasyProfile, bool isMediumProfile, bool isHardProfile)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < selectedHelpers.Length; i++)
		{
			if (selectedHelpers[i] != null)
			{
				selectedHelpers[i].golden = false;
				list.Add(i);
			}
		}
		int a = (isEasyProfile ? 1 : (isMediumProfile ? 2 : ((!isHardProfile) ? kMaxHelpers : 3)));
		int num = UnityEngine.Random.Range(0, Mathf.Min(a, list.Count) + 1);
		for (int j = 0; j < num; j++)
		{
			int index = UnityEngine.Random.Range(j, list.Count);
			int value = list[j];
			list[j] = list[index];
			list[index] = value;
			selectedHelpers[list[j]].golden = true;
		}
	}

	private void RandomizeAIMaxLevelHelpers(bool isImpossibleProfile, bool isNightmareProfile)
	{
		if ((!isImpossibleProfile && !isNightmareProfile) || UnityEngine.Random.Range(0, 4) != 0)
		{
			return;
		}
		for (int i = 0; i < selectedHelpers.Length; i++)
		{
			HelperSelectionInfo helperSelectionInfo = selectedHelpers[i];
			if (helperSelectionInfo != null)
			{
				HelperSchema helperSchema = Singleton<HelpersDatabase>.Instance[helperSelectionInfo.helperId];
				if (helperSchema != null && helperSchema.Levels != null && helperSchema.Levels.Length > 0)
				{
					helperSelectionInfo.level = helperSchema.Levels.Length;
				}
			}
		}
	}

	private void AddAIAbility(string abilityId, int level, int slotLimit)
	{
		if (string.IsNullOrEmpty(abilityId) || abilityIdList.Count >= slotLimit || abilityIdList.Count >= kMaxAbilities)
		{
			return;
		}
		foreach (string abilityId2 in abilityIdList)
		{
			if (string.Equals(abilityId2, abilityId, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
		}
		abilityLevel[abilityIdList.Count] = level;
		abilityIdList.Add(abilityId);
	}

	private static void AddEligibleAIAbilityCandidates(List<AbilitySchema> candidates, IEnumerable<AbilitySchema> abilities, string loadoutHeroId)
	{
		if (abilities == null)
		{
			return;
		}
		AbilitiesDatabase instance = Singleton<AbilitiesDatabase>.Instance;
		foreach (AbilitySchema ability in abilities)
		{
			if (ability == null || string.IsNullOrEmpty(ability.id) || !instance.CanHeroUseAbilityForMultiplayer(loadoutHeroId, ability.id))
			{
				continue;
			}
			bool flag = false;
			foreach (AbilitySchema candidate in candidates)
			{
				if (string.Equals(candidate.id, ability.id, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				candidates.Add(ability);
			}
		}
	}

	private static void ShuffleAIAbilityCandidates(List<AbilitySchema> candidates)
	{
		for (int num = candidates.Count - 1; num > 0; num--)
		{
			int index = UnityEngine.Random.Range(0, num + 1);
			AbilitySchema value = candidates[num];
			candidates[num] = candidates[index];
			candidates[index] = value;
		}
	}

	private void FillRandomAIAbilities(string[] configuredAbilityIds, int[] configuredAbilityLevels, int slotLimit, bool isEasyProfile, bool isMediumProfile, bool isHardProfile, bool isVeryHardProfile, bool isImpossibleProfile, bool isNightmareProfile)
	{
		List<int> list = new List<int>();
		int num = 1;
		for (int i = 0; i < configuredAbilityIds.Length && i < configuredAbilityLevels.Length; i++)
		{
			if (list.Count >= slotLimit)
			{
				break;
			}
			if (!string.IsNullOrEmpty(configuredAbilityIds[i]))
			{
				int num2 = (isEasyProfile ? 2 : (isMediumProfile ? 3 : (isHardProfile ? 4 : (isVeryHardProfile ? 5 : (isImpossibleProfile ? 6 : ((!isNightmareProfile) ? Mathf.Max(1, configuredAbilityLevels[i]) : 200))))));
				list.Add(isMediumProfile ? RandomizeAILevelRange(2, num2) : (isHardProfile ? RandomizeAILevelRange(3, num2) : (isVeryHardProfile ? RandomizeAILevelRange(4, num2) : (isImpossibleProfile ? RandomizeAILevelRange(5, num2) : ((!isNightmareProfile) ? RandomizeAILevel(num2, false) : RandomizeAILevelRange(6, num2))))));
				num = Mathf.Max(num, num2);
			}
		}
		if (string.Equals(heroId, "HeroAbility", StringComparison.OrdinalIgnoreCase) || string.Equals(heroId, "HeroAbilities", StringComparison.OrdinalIgnoreCase))
		{
			int num3 = Mathf.Min(slotLimit, (heroLevel >= 4) ? 5 : 4);
			while (list.Count < num3)
			{
				list.Add((!isMediumProfile) ? ((!isHardProfile) ? ((!isVeryHardProfile) ? ((!isImpossibleProfile) ? ((!isNightmareProfile) ? RandomizeAILevel(num, false) : RandomizeAILevelRange(6, num)) : RandomizeAILevelRange(5, num)) : RandomizeAILevelRange(4, num)) : RandomizeAILevelRange(3, num)) : RandomizeAILevelRange(2, num));
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		AbilitiesDatabase instance = Singleton<AbilitiesDatabase>.Instance;
		List<AbilitySchema> list2 = new List<AbilitySchema>();
		AddEligibleAIAbilityCandidates(list2, instance.GetAbilitiesForHeroInCurrentMode(heroId), heroId);
		List<AbilitySchema> list3 = new List<AbilitySchema>();
		foreach (string globalAbilityID in instance.GlobalAbilityIDs)
		{
			AbilitySchema abilitySchema = instance[globalAbilityID];
			if (abilitySchema != null)
			{
				list3.Add(abilitySchema);
			}
		}
		AddEligibleAIAbilityCandidates(list2, list3, heroId);
		if (isEasyProfile)
		{
			for (int num4 = list2.Count - 1; num4 >= 0; num4--)
			{
				if (IsExcludedEasyAIAbility(list2[num4].id))
				{
					list2.RemoveAt(num4);
				}
			}
		}
		ShuffleAIAbilityCandidates(list2);
		int num5 = Mathf.Min(list.Count, list2.Count);
		for (int j = 0; j < num5; j++)
		{
			int maxLevel = instance.GetMaxLevel(list2[j].id);
			int level = (isNightmareProfile ? RandomizeAILevelRangeRespectingMaximum(6, 200, maxLevel) : ((maxLevel <= 0) ? list[j] : Mathf.Clamp(list[j], 1, maxLevel)));
			AddAIAbility(list2[j].id, level, slotLimit);
		}
	}

	public void UpdateFromAISchema(AIEnemySchema aiSchema)
	{
		if (aiSchema != null)
		{
			mVersion = CollectionStatusRecord.kCollectionVersion;
			heroId = NormalizeHeroIdForLoadout(aiSchema.heroId.Key);
			bool flag = IsEasyAIProfile(aiSchema);
			bool flag2 = IsMediumAIProfile(aiSchema);
			bool flag3 = IsHardAIProfile(aiSchema);
			bool flag4 = IsVeryHardAIProfile(aiSchema);
			bool flag5 = IsImpossibleAIProfile(aiSchema);
			bool flag6 = IsNightmareAIProfile(aiSchema);
			heroLevel = (flag ? RandomizeAILevelRange(1, 3) : (flag2 ? RandomizeAILevelRange(2, 4) : (flag3 ? RandomizeAILevelRange(3, 5) : (flag4 ? RandomizeAILevelRange(4, 6) : (flag5 ? RandomizeAILevelRange(5, 10) : ((!flag6) ? RandomizeAILevel(aiSchema.heroLevel, false) : RandomizeAILevelRange(20, 200)))))));
			leadershipLevel = (flag ? RandomizeAILevelRange(1, 2) : (flag2 ? RandomizeAILevelRange(2, 3) : ((!flag3 && !flag4 && !flag5 && !flag6) ? RandomizeAILevel(aiSchema.leadershipLevel, false) : 3)));
			bowLevel = (flag ? RandomizeAILevelRange(1, 3) : (flag2 ? RandomizeAILevelRange(2, 4) : (flag3 ? RandomizeAILevelRange(3, 5) : (flag4 ? RandomizeAILevelRange(4, 6) : (flag5 ? RandomizeAILevelRange(5, 10) : ((!flag6) ? RandomizeAILevel(aiSchema.bowLevel, false) : RandomizeAILevelRange(20, 200)))))));
			bool flag7 = string.Equals(heroId, "HeroDefense", StringComparison.OrdinalIgnoreCase);
			armorLevel = ((flag7 && !flag) ? RandomizeAILevel(flag2 ? 1 : (flag3 ? 2 : ((!flag4) ? 11 : 5)), true) : 0);
			meleeLevel = (flag ? RandomizeAILevelRange(1, 3) : (flag2 ? RandomizeAILevelRange(2, 4) : (flag3 ? RandomizeAILevelRange(3, 5) : (flag4 ? RandomizeAILevelRange(4, 6) : (flag5 ? RandomizeAILevelRange(5, 10) : ((!flag6) ? RandomizeAILevel(aiSchema.swordLevel, false) : RandomizeAILevelRange(20, 200)))))));
			useZombieGate = UnityEngine.Random.Range(0, 2) == 1;
			baseLevel = (flag ? RandomizeAILevelRange(1, 2) : (flag2 ? RandomizeAILevelRange(2, 3) : ((!flag3 && !flag4) ? ((!flag5 && !flag6) ? RandomizeAILevel(aiSchema.gateLevel, false) : 4) : RandomizeAILevelRange(3, 4))));
			archerLevel = (flag ? RandomizeAILevelRange(0, 2) : (flag2 ? RandomizeAILevelRange(0, 3) : (flag3 ? RandomizeAILevelRange(0, 4) : (flag4 ? RandomizeAILevelRange(1, 5) : (flag5 ? RandomizeAILevelRange(2, 6) : ((!flag6) ? RandomizeAILevel(aiSchema.archerLevel, true) : RandomizeAILevelRange(0, 10)))))));
			bellLevel = (flag ? RandomizeAILevelRange(0, 1) : (flag2 ? RandomizeAILevelRange(0, 2) : (flag3 ? RandomizeAILevelRange(1, 3) : (flag4 ? RandomizeAILevelRange(2, 3) : (flag5 ? RandomizeAILevelRange(2, 5) : ((!flag6) ? RandomizeAILevel(aiSchema.bellLevel, true) : RandomizeAILevelRange(0, 5)))))));
			pitLevel = (flag ? RandomizeAILevelRange(0, 1) : (flag2 ? RandomizeAILevelRange(0, 2) : (flag3 ? RandomizeAILevelRange(1, 4) : (flag4 ? RandomizeAILevelRange(3, 6) : (flag5 ? RandomizeAILevelRange(4, 7) : ((!flag6) ? RandomizeAILevel(aiSchema.pitLevel, true) : RandomizeAILevelRange(0, 10)))))));
			int maximumLevel = ((flag || flag2) ? 1 : (flag3 ? 2 : ((!flag4 && !flag5 && !flag6) ? aiSchema.flowerSets : 3)));
			flowersCollected = RandomizeAILevel(maximumLevel, true);
			bannersCollected = RandomizeAILevel((flag || flag2) ? 1 : (flag3 ? 2 : ((!flag4 && !flag5 && !flag6) ? aiSchema.bannerSets : 3)), true);
			swordsCollected = RandomizeOptionalAISetLevel((flag || flag2) ? 1 : (flag3 ? 2 : ((!flag4 && !flag5 && !flag6) ? aiSchema.swordSets : 3)));
			bowsCollected = RandomizeOptionalAISetLevel((flag || flag2) ? 1 : (flag3 ? 2 : ((!flag4 && !flag5 && !flag6) ? aiSchema.bowSets : 3)));
			armorCollected = RandomizeAILevel((flag || flag2) ? 1 : (flag3 ? 2 : ((!flag4 && !flag5 && !flag6) ? aiSchema.armorSets : 3)), true);
			horsesCollected = RandomizeAILevel((flag || flag2) ? 1 : (flag3 ? 2 : ((!flag4 && !flag5 && !flag6) ? aiSchema.horseSets : 3)), true);
			selectedHelpers = new HelperSelectionInfo[kMaxHelpers];
			abilityIdList.Clear();
			abilityLevel = new int[kMaxAbilities];
			string[] configuredHelperIds = new string[6]
			{
				aiSchema.helper1.Key,
				aiSchema.helper2.Key,
				aiSchema.helper3.Key,
				aiSchema.helper4.Key,
				aiSchema.helper5.Key,
				aiSchema.helper6.Key
			};
			int[] configuredHelperLevels = new int[6] { aiSchema.helperLevel1, aiSchema.helperLevel2, aiSchema.helperLevel3, aiSchema.helperLevel4, aiSchema.helperLevel5, aiSchema.helperLevel6 };
			string[] configuredAbilityIds = new string[5]
			{
				aiSchema.ability1.Key,
				aiSchema.ability2.Key,
				aiSchema.ability3.Key,
				string.Empty,
				string.Empty
			};
			int[] configuredAbilityLevels = new int[5] { aiSchema.abilityLevel1, aiSchema.abilityLevel2, aiSchema.abilityLevel3, 0, 0 };
			int aIHelperSlotLimit = GetAIHelperSlotLimit(heroId);
			FillRandomAIHelpers(configuredHelperIds, configuredHelperLevels, aIHelperSlotLimit, flag2, flag3, flag4, flag5, flag6);
			RandomizeAIMaxLevelHelpers(flag5, flag6);
			RandomizeAIGoldenHelpers(flag, flag2, flag3);
			int aIAbilitySlotLimit = GetAIAbilitySlotLimit(heroId);
			FillRandomAIAbilities(configuredAbilityIds, configuredAbilityLevels, aIAbilitySlotLimit, flag, flag2, flag3, flag4, flag5, flag6);
			CalculateDefenseRating();
		}
	}

	private void SelectHelper(ref int selectionIndex, List<HelperSelectionInfo> availableHelpers, HelperSelectionInfo selection)
	{
		for (int i = 0; i < kMaxHelpers; i++)
		{
			if (selectedHelpers[i] == selection)
			{
				return;
			}
		}
		selectedHelpers[selectionIndex] = selection;
		selectionIndex++;
		HelperSchema helperSchema = Singleton<HelpersDatabase>.Instance[selection.helperId];
		if (string.IsNullOrEmpty(helperSchema.GetLevel(selection.level).upgradeAlliesFrom))
		{
			return;
		}
		string key = helperSchema.GetLevel(selection.level).upgradeAlliesFrom.Key;
		foreach (HelperSelectionInfo availableHelper in availableHelpers)
		{
			if (availableHelper.helperId == key)
			{
				SelectHelper(ref selectionIndex, availableHelpers, availableHelper);
			}
		}
	}

	public void Unpack(byte[] bytes)
	{
		useZombieGate = false;
		abilityIdList.Clear();
		additionalHelperLevels.Clear();
		if (bytes == null || bytes.Length < 8)
		{
			WaveSchema waveData = WaveManager.GetWaveData(Singleton<Profile>.Instance.waveToPlay, WaveManager.WaveType.Wave_Multiplayer);
			AIEnemySchema aIEnemySchema = null;
			if (waveData != null)
			{
				aIEnemySchema = waveData.VsModeAIOpponent.InitializeRecord<AIEnemySchema>();
			}
			if (aIEnemySchema != null)
			{
				UpdateFromAISchema(aIEnemySchema);
			}
			else
			{
				UpdateLocalProfile();
			}
		}
		else
		{
			MemoryStream input = new MemoryStream(bytes);
			BinaryReader binaryReader = new BinaryReader(input);
			mVersion = (int)binaryReader.ReadUInt64();
			if (mVersion == CollectionStatusRecord.kCollectionVersion)
			{
				heroId = NormalizeHeroIdForLoadout(binaryReader.ReadString());
				heroLevel = binaryReader.ReadByte();
				leadershipLevel = binaryReader.ReadByte();
				meleeLevel = binaryReader.ReadByte();
				bowLevel = binaryReader.ReadByte();
				armorLevel = binaryReader.ReadByte();
				baseLevel = binaryReader.ReadByte();
				archerLevel = binaryReader.ReadByte();
				bellLevel = binaryReader.ReadByte();
				pitLevel = binaryReader.ReadByte();
				flowersCollected = binaryReader.ReadByte();
				bannersCollected = binaryReader.ReadByte();
				int num = binaryReader.ReadByte();
				for (int i = 0; i < num; i++)
				{
					HelperSelectionInfo helperSelectionInfo = new HelperSelectionInfo();
					helperSelectionInfo.summonId = binaryReader.ReadByte();
					helperSelectionInfo.level = binaryReader.ReadByte();
					helperSelectionInfo.golden = binaryReader.ReadByte() != 0;
					selectedHelpers[i] = helperSelectionInfo;
				}
				for (int j = num; j < kMaxHelpers; j++)
				{
					selectedHelpers[j] = null;
				}
				List<HelperSchema> list = new List<HelperSchema>(Singleton<HelpersDatabase>.Instance.AllHelpers);
				HelperSchema[] zombieOnlyHelpers = Singleton<HelpersDatabase>.Instance.GetZombieOnlyHelpers();
				HelperSchema[] array = zombieOnlyHelpers;
				foreach (HelperSchema helperSchema in array)
				{
					if (helperSchema != null && !list.Exists((HelperSchema h) => string.Equals(h.id, helperSchema.id, StringComparison.OrdinalIgnoreCase)))
					{
						list.Add(helperSchema);
					}
				}
				HelperSchema[] array2 = list.ToArray();
				HelperSchema[] array3 = array2;
				foreach (HelperSchema helperSchema2 in array3)
				{
					if (helperSchema2 == null || helperSchema2.summonIndex <= 0)
					{
						continue;
					}
					HelperSelectionInfo[] array4 = selectedHelpers;
					HelperSelectionInfo[] array5 = array4;
					foreach (HelperSelectionInfo helperSelectionInfo2 in array5)
					{
						if (helperSelectionInfo2 != null && helperSelectionInfo2.summonId == helperSchema2.summonIndex && Singleton<HelpersDatabase>.Instance.IsHelperAllowedForMultiplayerHero(helperSchema2.id, heroId))
						{
							helperSelectionInfo2.helperId = helperSchema2.id;
						}
					}
				}
				for (int num4 = 0; num4 < kMaxAbilities; num4++)
				{
					string text = binaryReader.ReadString();
					abilityLevel[num4] = binaryReader.ReadByte();
					if (!string.IsNullOrEmpty(text))
					{
						abilityIdList.Add(text);
					}
				}
				if (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length - 4)
				{
					swordsCollected = binaryReader.ReadByte();
					bowsCollected = binaryReader.ReadByte();
					armorCollected = binaryReader.ReadByte();
					horsesCollected = binaryReader.ReadByte();
				}
				for (int num5 = 0; num5 < kMaxHelpers; num5++)
				{
					if (binaryReader.BaseStream.Position >= binaryReader.BaseStream.Length)
					{
						break;
					}
					string text2 = binaryReader.ReadString();
					if (!string.IsNullOrEmpty(text2) && selectedHelpers[num5] != null && Singleton<HelpersDatabase>.Instance.GetMultiplayerHelper(text2, heroId) != null)
					{
						selectedHelpers[num5].helperId = text2;
					}
				}
				if (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
				{
					useZombieGate = binaryReader.ReadByte() != 0;
				}
				for (int num6 = 0; num6 < kPlatinumDefenseVisualHelperIds.Length; num6++)
				{
					if (binaryReader.BaseStream.Position >= binaryReader.BaseStream.Length)
					{
						break;
					}
					additionalHelperLevels[kPlatinumDefenseVisualHelperIds[num6]] = binaryReader.ReadByte();
				}
			}
			else
			{
				WaveSchema waveData2 = WaveManager.GetWaveData(Singleton<Profile>.Instance.waveToPlay, WaveManager.WaveType.Wave_Multiplayer);
				AIEnemySchema aIEnemySchema2 = null;
				if (waveData2 != null)
				{
					aIEnemySchema2 = waveData2.VsModeAIOpponent.InitializeRecord<AIEnemySchema>();
				}
				if (aIEnemySchema2 != null)
				{
					UpdateFromAISchema(aIEnemySchema2);
				}
				else
				{
					UpdateLocalProfile();
				}
			}
		}
		RemoveHelpersNotAllowedForHero();
		CalculateDefenseRating();
	}

	private void RemoveHelpersNotAllowedForHero()
	{
		if (!Singleton<HelpersDatabase>.Exists)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < kMaxHelpers; i++)
		{
			HelperSelectionInfo helperSelectionInfo = selectedHelpers[i];
			if (helperSelectionInfo != null && !string.IsNullOrEmpty(helperSelectionInfo.helperId) && Singleton<HelpersDatabase>.Instance.IsHelperAllowedForMultiplayerHero(helperSelectionInfo.helperId, heroId))
			{
				selectedHelpers[num] = helperSelectionInfo;
				num++;
			}
		}
		for (int j = num; j < kMaxHelpers; j++)
		{
			selectedHelpers[j] = null;
		}
	}

	public byte[] Pack()
	{
		EnforceMultiplayerHeroRestrictions();
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write((ulong)mVersion);
		binaryWriter.Write(heroId);
		binaryWriter.Write((byte)heroLevel);
		binaryWriter.Write((byte)leadershipLevel);
		binaryWriter.Write((byte)meleeLevel);
		binaryWriter.Write((byte)bowLevel);
		binaryWriter.Write((byte)armorLevel);
		binaryWriter.Write((byte)baseLevel);
		binaryWriter.Write((byte)archerLevel);
		binaryWriter.Write((byte)bellLevel);
		binaryWriter.Write((byte)pitLevel);
		binaryWriter.Write((byte)flowersCollected);
		binaryWriter.Write((byte)bannersCollected);
		int num = 0;
		for (int i = 0; i < kMaxHelpers; i++)
		{
			if (selectedHelpers[i] != null)
			{
				num++;
			}
		}
		binaryWriter.Write((byte)num);
		for (int j = 0; j < num; j++)
		{
			if (selectedHelpers[j] != null)
			{
				binaryWriter.Write((byte)selectedHelpers[j].summonId);
				binaryWriter.Write((byte)selectedHelpers[j].level);
				binaryWriter.Write((byte)(selectedHelpers[j].golden ? 1u : 0u));
			}
		}
		for (int k = 0; k < kMaxAbilities; k++)
		{
			if (k < abilityIdList.Count)
			{
				binaryWriter.Write(abilityIdList[k]);
			}
			else
			{
				binaryWriter.Write(string.Empty);
			}
			binaryWriter.Write((byte)abilityLevel[k]);
		}
		binaryWriter.Write((byte)swordsCollected);
		binaryWriter.Write((byte)bowsCollected);
		binaryWriter.Write((byte)armorCollected);
		binaryWriter.Write((byte)horsesCollected);
		for (int l = 0; l < kMaxHelpers; l++)
		{
			binaryWriter.Write((selectedHelpers[l] != null && !string.IsNullOrEmpty(selectedHelpers[l].helperId)) ? selectedHelpers[l].helperId : string.Empty);
		}
		binaryWriter.Write((byte)(useZombieGate ? 1u : 0u));
		for (int m = 0; m < kPlatinumDefenseVisualHelperIds.Length; m++)
		{
			binaryWriter.Write((byte)GetHelperLevel(kPlatinumDefenseVisualHelperIds[m]));
		}
		return memoryStream.ToArray();
	}

	private void UpdatePlatinumDefenseVisualHelperLevels()
	{
		for (int i = 0; i < kPlatinumDefenseVisualHelperIds.Length; i++)
		{
			UpdateAdditionalHelperLevel(kPlatinumDefenseVisualHelperIds[i], Singleton<Profile>.Instance.GetHelperLevel(kPlatinumDefenseVisualHelperIds[i]));
		}
	}

	private void UpdateAdditionalHelperLevel(string helperId, int level)
	{
		int value = 0;
		additionalHelperLevels.TryGetValue(helperId, out value);
		if (value != level)
		{
			additionalHelperLevels[helperId] = level;
			isDirty = true;
		}
	}

	public int GetHelperLevel(string helper)
	{
		for (int i = 0; i < kMaxHelpers; i++)
		{
			if (selectedHelpers[i] != null && selectedHelpers[i].helperId != null && selectedHelpers[i].helperId == helper)
			{
				return selectedHelpers[i].level;
			}
		}
		int value = 1;
		additionalHelperLevels.TryGetValue(helper, out value);
		return value;
	}

	public void SetHelperLevel(string helper, int level)
	{
		for (int i = 0; i < kMaxHelpers; i++)
		{
			if (selectedHelpers[i] != null && selectedHelpers[i].helperId != null && selectedHelpers[i].helperId == helper)
			{
				selectedHelpers[i].level = level;
				return;
			}
		}
		additionalHelperLevels[helper] = level;
	}

	public bool IsGoldenHelperUnlocked(string helper)
	{
		for (int i = 0; i < kMaxHelpers; i++)
		{
			if (selectedHelpers[i] != null && selectedHelpers[i].helperId != null && selectedHelpers[i].helperId == helper)
			{
				return selectedHelpers[i].golden;
			}
		}
		return false;
	}

	public string[] GetSelectedHelperIDs()
	{
		List<string> list = new List<string>();
		HelperSelectionInfo[] array = selectedHelpers;
		HelperSelectionInfo[] array2 = array;
		foreach (HelperSelectionInfo helperSelectionInfo in array2)
		{
			if (helperSelectionInfo != null && !string.IsNullOrEmpty(helperSelectionInfo.helperId))
			{
				list.Add(helperSelectionInfo.helperId);
			}
		}
		return list.ToArray();
	}

	public int GetAbilityLevel(string ability)
	{
		for (int i = 0; i < Mathf.Min(kMaxAbilities, abilityIdList.Count); i++)
		{
			if (abilityIdList[i] != null && abilityIdList[i] == ability)
			{
				return abilityLevel[i];
			}
		}
		return 1;
	}

	public bool HasAbilitiy(string ability)
	{
		for (int i = 0; i < Mathf.Min(kMaxAbilities, abilityIdList.Count); i++)
		{
			if (abilityIdList[i] != null && abilityIdList[i] == ability)
			{
				return true;
			}
		}
		return false;
	}
}
