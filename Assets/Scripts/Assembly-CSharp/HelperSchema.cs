using System;
using System.Collections.Generic;
using UnityEngine;

[DataBundleClass(Category = "Design")]
public class HelperSchema
{
	private const string kZombieChampionIconRoot = "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/";

	private const string kZombieChampionPortraitIcon = "Assets/Game/Resources/UI/Textures/DynamicIcons/Misc/Ally_Zombie_Gold.png";

	private const int kHorseNightmareVisualFormCount = 2;

	private const int kHorseNightmareDefaultVisualFormIndex = 1;

	[DataBundleKey]
	public string id;

	[DataBundleSchemaFilter(typeof(TaggedString), false)]
	[DataBundleRecordTableFilter("LocalizedStrings")]
	public DataBundleRecordKey displayName;

	[DataBundleRecordTableFilter("LocalizedStrings")]
	[DataBundleSchemaFilter(typeof(TaggedString), false)]
	public DataBundleRecordKey desc;

	[DataBundleRecordTableFilter("Character")]
	[DataBundleSchemaFilter(typeof(CharacterSchema), false, DontFollowRecordLink = true)]
	public DataBundleRecordKey resources;

	[DataBundleField(StaticResource = true, Group = (DataBundleResourceGroup.FrontEnd | DataBundleResourceGroup.Preview))]
	public Texture2D HUDIcon;

	[DataBundleField(StaticResource = true, Group = (DataBundleResourceGroup.FrontEnd | DataBundleResourceGroup.Preview))]
	public Texture2D championIcon;

	[DataBundleField(StaticResource = true, Group = (DataBundleResourceGroup.FrontEnd | DataBundleResourceGroup.Preview))]
	public Texture2D lockedIcon;

	[DataBundleField(StaticResource = true, Group = (DataBundleResourceGroup.FrontEnd | DataBundleResourceGroup.Preview))]
	public Texture2D platinumIcon;

	[DataBundleField(StaticResource = true, Group = (DataBundleResourceGroup.InGame | DataBundleResourceGroup.Preview))]
	public GameObject meleeWeaponPrefab;

	[DataBundleField(StaticResource = true, Group = (DataBundleResourceGroup.InGame | DataBundleResourceGroup.Preview))]
	public GameObject rangedWeaponPrefab;

	[DataBundleRecordTableFilter("Lane")]
	[DataBundleSchemaFilter(typeof(DynamicEnum), false)]
	public DataBundleRecordKey lane;

	public int waveToUnlock;

	public int availableAtWave;

	public float resourcesCost;

	public float cooldownTimer;

	public float attackFrequency;

	public bool usesBladeWeapon;

	public bool hideInStore;

	public bool hideInEquip;

	public bool unique;

	public bool flying;

	public float autoHealthRecovery;

	public bool exploseOnMelee;

	public bool enemyIgnoresMe;

	public bool canMeleeFliers;

	public bool canMeleeProjectiles;

	public bool isMount;

	public bool isMounted;

	public bool blocksHeroMovement;

	public bool canBeEaten;

	public float eatCooldown;

	public bool isCharger;

	public int award;

	public int resourceDropMin;

	public int resourceDropMax;

	public int valueInCoins;

	[DataBundleSchemaFilter(typeof(HelperSchema), false)]
	public DataBundleRecordKey levelMatchOtherHelper;

	[DataBundleSchemaFilter(typeof(HelperLevelSchema), false)]
	public DataBundleRecordTable levels;

	[DataBundleSchemaFilter(typeof(HeroSchema), false)]
	public DataBundleRecordKey requiredHero;

	public int goldenHelperProbability;

	public float goldenHelperHealthMultiplier;

	public float goldenHelperDamageMultiplier;

	public float goldenHelperSizeScale;

	public string goldenHelperCostToUnlock;

	[DataBundleSchemaFilter(typeof(AchievementSchema), false)]
	public DataBundleRecordKey upgradeAchievement;

	public string unlockPlayhavenRequest;

	public int summonIndex;

	public int defenseRating;

	private string mTableName;

	public HelperLevelSchema[] Levels { get; set; }

	public string monsterEnemyId { get; set; }

	public HelperLevelSchema CurLevel
	{
		get
		{
			return Singleton<HelpersDatabase>.Instance.GetHelperLevelData(this);
		}
	}

	public HelperLevelSchema NextLevel
	{
		get
		{
			int num = Mathf.Clamp(Singleton<Profile>.Instance.GetRawHelperLevel(id), 0, Levels.Length - 1);
			return Levels[num];
		}
	}

	public bool MeetsHeroRequirement(string heroId)
	{
		return string.Equals(id, HelpersDatabase.HeroicMountHelperId, StringComparison.OrdinalIgnoreCase)
			|| DataBundleRecordKey.IsNullOrEmpty(requiredHero)
			|| string.Equals(requiredHero.Key, heroId, StringComparison.OrdinalIgnoreCase);
	}

	public bool Locked
	{
		get
		{
			if (Singleton<Profile>.Instance.GetRawHelperLevel(id) == 0 && Singleton<Profile>.Instance.GetStoreUnlockProgressHighestWaveForHelper(id) < waveToUnlock)
			{
				return true;
			}
			return false;
		}
	}

	public string IconPath { get; private set; }

	public string LockedIconPath { get; private set; }

	public string PlatinumIconPath { get; private set; }

	public string ChampionIconPath { get; private set; }

	public HelperLevelSchema GetLevel(int level)
	{
		level = Mathf.Clamp(level - 1, 0, Levels.Length - 1);
		return Levels[level];
	}

	private int ResolveDisplayLevel(int level)
	{
		if (Levels == null || Levels.Length == 0)
		{
			return 0;
		}
		if (level <= 0)
		{
			string helperID = (DataBundleRecordKey.IsNullOrEmpty(levelMatchOtherHelper) ? id : levelMatchOtherHelper.Key);
			level = Singleton<Profile>.Instance.GetHelperLevel(helperID);
			if (level <= 0)
			{
				level = 1;
			}
		}
		return Mathf.Clamp(level, 1, Levels.Length);
	}

	private HelperLevelSchema ResolveDisplayLevelData(int level)
	{
		int num = ResolveDisplayLevel(level);
		if (num <= 0)
		{
			return null;
		}
		return Levels[num - 1];
	}

	private bool IsZombieHelperTable()
	{
		return string.Equals(mTableName, "Helpers_Zombie", StringComparison.OrdinalIgnoreCase);
	}

	public bool UsesZombieHelperTable()
	{
		return IsZombieHelperTable();
	}

	private bool IsHorseNightmareToggleHelper()
	{
		return string.Equals(id, "SpearHorseman", StringComparison.OrdinalIgnoreCase) || string.Equals(id, "Horse_Archer", StringComparison.OrdinalIgnoreCase) || string.Equals(id, "Horse_Master", StringComparison.OrdinalIgnoreCase) || string.Equals(id, "Takeda", StringComparison.OrdinalIgnoreCase) || string.Equals(id, "Mount_Balanced", StringComparison.OrdinalIgnoreCase) || string.Equals(id, "zombiehorseman", StringComparison.OrdinalIgnoreCase);
	}

	public bool HasHorseNightmareVisualToggle()
	{
		if (!Singleton<Profile>.Exists || !IsHorseNightmareToggleHelper() || Singleton<Profile>.Instance.MultiplayerData == null)
		{
			return false;
		}
		return Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Horse") > 0;
	}

	private bool IsStoreVisibleZombieHelper()
	{
		return IsZombieHelperTable() && !hideInStore;
	}

	private static bool IsMissingText(string value)
	{
		return string.IsNullOrEmpty(value) || string.Equals(value, "NULL", StringComparison.OrdinalIgnoreCase);
	}

	private string GetDefaultZombieChampionIconPath()
	{
		switch (string.IsNullOrEmpty(id) ? string.Empty : id.ToLowerInvariant())
		{
		case "crawlingtorso":
		case "crawlingbody":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Crawling_Torsos_Gold.png";
		case "chochinobake":
		case "chochinobake_red":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Chochinobakes_Gold.png";
		case "ghostronin":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Ghost_Ronin_Gold.png";
		case "nobusuma":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Nobusumas_Gold.png";
		case "zombie":
		case "zombiemelee":
		case "zombiearcher":
		case "zombiespearman":
		case "taikodrummer":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Zombies_Gold.png";
		case "hzombiearcher":
		case "heavyzombie":
		case "hzombiespear":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Heavy_Zombies_Gold.png";
		case "zombiehorseman":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Zombie_Horse_Gold.png";
		case "onismall":
		case "oni":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Oni_Gold.png";
		case "onibaba":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Onibaba_Gold.png";
		case "shogun":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Shogun_Gold.png";
		case "shutendoji_kin":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Dojies_Gold.png";
		case "komusou":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Komusou_Gold.png";
		case "tengu":
		case "tengu_air":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Tengus_Gold.png";
		case "onmoraki":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Onmorakies_Gold.png";
		case "wayundo":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Wayundos_Gold.png";
		case "akaname":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Akaname_Gold.png";
		case "harionago":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Harionago_Gold.png";
		case "nio_guardian":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Nio_guardian_Gold.png";
		case "amanojaku":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Amanojaku_Gold.png";
		case "necromancer":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Necromancer_Gold.png";
		case "jurogumo":
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Allies/Ally_Jurogumo_Gold.png";
		default:
			return "Assets/Game/Resources/UI/Textures/DynamicIcons/Misc/Ally_Zombie_Gold.png";
		}
	}

	private void ApplyDefaultZombieChampionSetup()
	{
		if (IsStoreVisibleZombieHelper())
		{
			if (goldenHelperProbability <= 0)
			{
				goldenHelperProbability = 1;
			}
			if (goldenHelperHealthMultiplier == 0f)
			{
				goldenHelperHealthMultiplier = 1.5f;
			}
			if (goldenHelperDamageMultiplier == 0f)
			{
				goldenHelperDamageMultiplier = 1.5f;
			}
			if (goldenHelperSizeScale == 0f)
			{
				goldenHelperSizeScale = 1.25f;
			}
			if (IsMissingText(goldenHelperCostToUnlock))
			{
				goldenHelperCostToUnlock = (string.Equals(id, "ShutenDoji_Kin", StringComparison.OrdinalIgnoreCase) ? "0,300" : (IsZombieGoldHelperCost200() ? "0,200" : ((waveToUnlock < 999) ? "0,50" : "0,100")));
			}
			if (IsMissingText(ChampionIconPath))
			{
				ChampionIconPath = GetDefaultZombieChampionIconPath();
			}
		}
	}

	private bool IsZombieGoldHelperCost200()
	{
		return string.Equals(id, "shogun", StringComparison.OrdinalIgnoreCase) || string.Equals(id, "jurogumo", StringComparison.OrdinalIgnoreCase);
	}

	private DataBundleRecordKey GetVisualResources(HelperLevelSchema levelData)
	{
		if (levelData != null && !DataBundleRecordKey.IsNullOrEmpty(levelData.resources))
		{
			return levelData.resources;
		}
		return resources;
	}

	private string GetVisualIconPath(HelperLevelSchema levelData)
	{
		if (levelData != null && !string.IsNullOrEmpty(levelData.IconPath))
		{
			return levelData.IconPath;
		}
		return IconPath;
	}

	private string GetVisualMeleeWeaponPath(HelperLevelSchema levelData)
	{
		if (levelData != null && !string.IsNullOrEmpty(levelData.MeleeWeaponPrefabPath))
		{
			return levelData.MeleeWeaponPrefabPath;
		}
		return string.Empty;
	}

	private string BuildVisualFormKey(HelperLevelSchema levelData)
	{
		DataBundleRecordKey visualResources = GetVisualResources(levelData);
		string text = (DataBundleRecordKey.IsNullOrEmpty(visualResources) ? string.Empty : visualResources.ToString());
		return text + "|" + GetVisualIconPath(levelData) + "|" + GetVisualMeleeWeaponPath(levelData);
	}

	private int CountUnlockedVisualForms(int level)
	{
		if (Levels == null || Levels.Length == 0)
		{
			return 0;
		}
		level = Mathf.Clamp(level, 1, Levels.Length);
		List<string> list = new List<string>();
		for (int i = 0; i < level; i++)
		{
			string item = BuildVisualFormKey(Levels[i]);
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		return list.Count;
	}

	private int GetVisualFormIndexForLevel(int level, int levelIndex)
	{
		if (Levels == null || Levels.Length == 0)
		{
			return 0;
		}
		level = Mathf.Clamp(level, 1, Levels.Length);
		levelIndex = Mathf.Clamp(levelIndex, 0, level - 1);
		string b = BuildVisualFormKey(Levels[levelIndex]);
		List<string> list = new List<string>();
		for (int i = 0; i < level; i++)
		{
			string text = BuildVisualFormKey(Levels[i]);
			if (!list.Contains(text))
			{
				if (string.Equals(text, b, StringComparison.Ordinal))
				{
					return list.Count;
				}
				list.Add(text);
			}
		}
		return 0;
	}

	private int FindLevelIndexForVisualForm(int level, int visualFormIndex)
	{
		if (Levels == null || Levels.Length == 0)
		{
			return -1;
		}
		level = Mathf.Clamp(level, 1, Levels.Length);
		List<string> list = new List<string>();
		for (int i = 0; i < level; i++)
		{
			string item = BuildVisualFormKey(Levels[i]);
			if (!list.Contains(item))
			{
				if (list.Count == visualFormIndex)
				{
					return i;
				}
				list.Add(item);
			}
		}
		return -1;
	}

	private bool UsesSelectableVisualForms(int level)
	{
		if (HasHorseNightmareVisualToggle())
		{
			return true;
		}
		if (!CanUseZombieHelperVisualForms())
		{
			return false;
		}
		return CountUnlockedVisualForms(level) > 1;
	}

	public int GetUnlockedVisualFormCount()
	{
		return GetUnlockedVisualFormCount(0);
	}

	public int GetUnlockedVisualFormCount(int level)
	{
		if (HasHorseNightmareVisualToggle())
		{
			return 2;
		}
		if (!CanUseZombieHelperVisualForms())
		{
			return 0;
		}
		return CountUnlockedVisualForms(ResolveDisplayLevel(level));
	}

	private bool CanUseZombieHelperVisualForms()
	{
		return Singleton<Profile>.Exists && IsZombieHelperTable() && (ModeAvailabilityRules.IsZombieSinglePlayerContext() || ModeAvailabilityRules.IsMultiplayerContext());
	}

	public bool HasUnlockedVisualForms()
	{
		return GetUnlockedVisualFormCount() > 1;
	}

	public int GetResolvedVisualFormIndex()
	{
		return GetResolvedVisualFormIndex(0);
	}

	public int GetResolvedVisualFormIndex(int level)
	{
		int num = ResolveDisplayLevel(level);
		if (num <= 0)
		{
			return 0;
		}
		if (HasHorseNightmareVisualToggle())
		{
			int helperVisualFormSelection = Singleton<Profile>.Instance.GetHelperVisualFormSelection(id);
			if (helperVisualFormSelection >= 0 && helperVisualFormSelection < 2)
			{
				return helperVisualFormSelection;
			}
			return 1;
		}
		int num2 = CountUnlockedVisualForms(num);
		if (num2 <= 0)
		{
			return 0;
		}
		if (UsesSelectableVisualForms(num))
		{
			int helperVisualFormSelection2 = Singleton<Profile>.Instance.GetHelperVisualFormSelection(id);
			if (helperVisualFormSelection2 >= 0 && helperVisualFormSelection2 < num2)
			{
				return helperVisualFormSelection2;
			}
		}
		return GetVisualFormIndexForLevel(num, num - 1);
	}

	public bool SelectNextVisualForm()
	{
		int level = ResolveDisplayLevel(0);
		if (!UsesSelectableVisualForms(level))
		{
			return false;
		}
		int unlockedVisualFormCount = GetUnlockedVisualFormCount(level);
		if (unlockedVisualFormCount <= 1)
		{
			return false;
		}
		int resolvedVisualFormIndex = GetResolvedVisualFormIndex(level);
		Singleton<Profile>.Instance.SetHelperVisualFormSelection(id, (resolvedVisualFormIndex + 1) % unlockedVisualFormCount);
		return true;
	}

	public bool UsesNightmareHorseVisualForm()
	{
		return HasHorseNightmareVisualToggle() && GetResolvedVisualFormIndex() == 1;
	}

	public HelperLevelSchema ResolveVisualLevelData(int level)
	{
		int num = ResolveDisplayLevel(level);
		if (num <= 0)
		{
			return null;
		}
		if (HasHorseNightmareVisualToggle())
		{
			return Levels[num - 1];
		}
		if (!UsesSelectableVisualForms(num))
		{
			return Levels[num - 1];
		}
		int resolvedVisualFormIndex = GetResolvedVisualFormIndex(num);
		int num2 = FindLevelIndexForVisualForm(num, resolvedVisualFormIndex);
		if (num2 < 0)
		{
			num2 = num - 1;
		}
		return Levels[num2];
	}

	public DataBundleRecordKey GetVisualResourcesForLevel(int level)
	{
		return GetVisualResources(ResolveVisualLevelData(level));
	}

	private Texture2D TryGetBaseHUDIcon(int level)
	{
		HelperLevelSchema helperLevelSchema = ResolveVisualLevelData(level);
		if (helperLevelSchema != null)
		{
			if (helperLevelSchema.HUDIcon != null)
			{
				return helperLevelSchema.HUDIcon;
			}
			if (!string.IsNullOrEmpty(helperLevelSchema.IconPath))
			{
				Texture2D texture2D = LoadIcon(helperLevelSchema.IconPath);
				if (texture2D != null)
				{
					return texture2D;
				}
			}
		}
		if (HUDIcon != null)
		{
			return HUDIcon;
		}
		if (!string.IsNullOrEmpty(IconPath))
		{
			return LoadIcon(IconPath);
		}
		return null;
	}

	public string GetHUDIconPath()
	{
		return GetHUDIconPath(0);
	}

	public DataBundleRecordKey GetDisplayName()
	{
		return GetDisplayName(0);
	}

	public DataBundleRecordKey GetDisplayName(int level)
	{
		HelperLevelSchema helperLevelSchema = ResolveVisualLevelData(level);
		if (helperLevelSchema != null && !DataBundleRecordKey.IsNullOrEmpty(helperLevelSchema.displayName))
		{
			return helperLevelSchema.displayName;
		}
		return displayName;
	}

	public string GetDisplayNameText()
	{
		return GetDisplayNameText(0);
	}

	public string GetDisplayNameText(int level)
	{
		return GetDisplayNameText(level, UsesNightmareHorseVisualForm());
	}

	public string GetDisplayNameTextForOwner(int ownerId)
	{
		return GetDisplayNameTextForOwner(0, ownerId);
	}

	public string GetDisplayNameTextForOwner(int level, int ownerId)
	{
		bool useNightmareHorseName = UsesNightmareHorseVisualForm();
		if (ownerId == 1 && Singleton<Profile>.Exists && Singleton<Profile>.Instance.MultiplayerData != null && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null && IsHorseNightmareToggleHelper())
		{
			useNightmareHorseName = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.horsesCollected > 0;
		}
		return GetDisplayNameText(level, useNightmareHorseName);
	}

	private string GetDisplayNameText(int level, bool useNightmareHorseName)
	{
		if (WaterWyvern.IsWyvern(monsterEnemyId)) return "WYVERN WATER [BOSS]";
		if (BossRoomActor.IsImp(monsterEnemyId)) return "IMP BOSS";
		if (monsterEnemyId == "Onmoraki_Boss") return "ONMORAKI [BOSS]";
		string stringFromStringRef = StringUtils.GetStringFromStringRef(GetDisplayName(level));
		if (!string.IsNullOrEmpty(monsterEnemyId))
		{
			if (string.Equals(monsterEnemyId, "evil_wayundo_wood_2", StringComparison.OrdinalIgnoreCase)) return "ZATO SWORDSMAN [ZM BOSS]";
			if (string.Equals(monsterEnemyId, "evil_wayundo_wood_3", StringComparison.OrdinalIgnoreCase)) return "NOBUNAGA [ZM BOSS]";
			if (string.Equals(monsterEnemyId, "evil_wayundo_wood_4", StringComparison.OrdinalIgnoreCase)) return "TAKEDA SHINGEN [ZM BOSS]";
			if (string.Equals(monsterEnemyId, "evil_panzer_charm", StringComparison.OrdinalIgnoreCase)) return "PANZER SAMURAI [ZM BOSS]";
			if (string.Equals(monsterEnemyId, "evil_farmer_charm", StringComparison.OrdinalIgnoreCase)) return "FARMER [ZM BOSS]";
			if (string.Equals(monsterEnemyId, "taiko_drummer_2", StringComparison.OrdinalIgnoreCase)) return "RIFLESMITH [ZM]";
			if (string.IsNullOrEmpty(stringFromStringRef))
			{
				stringFromStringRef = monsterEnemyId;
			}
			if (EnemyPortraitCache.IsCorruptedHumanVariant(monsterEnemyId))
			{
				if (monsterEnemyId.StartsWith("evil_", StringComparison.OrdinalIgnoreCase) && stringFromStringRef.IndexOf("[ZM]", StringComparison.OrdinalIgnoreCase) < 0)
				{
					return stringFromStringRef + " [ZM]";
				}
				if (monsterEnemyId.EndsWith("Big", StringComparison.OrdinalIgnoreCase) && stringFromStringRef.IndexOf("[BOSS]", StringComparison.OrdinalIgnoreCase) < 0)
				{
					return stringFromStringRef + " [BOSS]";
				}
				if (stringFromStringRef.IndexOf("[Z]", StringComparison.OrdinalIgnoreCase) < 0)
				{
					return stringFromStringRef + " [Z]";
				}
			}
			return stringFromStringRef;
		}
		if (useNightmareHorseName && !string.IsNullOrEmpty(stringFromStringRef) && stringFromStringRef.IndexOf("Nightmare", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return stringFromStringRef + " Nightmare";
		}
		return stringFromStringRef;
	}

	public string GetHUDIconPath(int level)
	{
		HelperLevelSchema helperLevelSchema = ResolveVisualLevelData(level);
		if (helperLevelSchema != null && !string.IsNullOrEmpty(helperLevelSchema.IconPath))
		{
			return helperLevelSchema.IconPath;
		}
		return IconPath;
	}

	public Texture2D TryGetChampionIcon()
	{
		if (championIcon != null)
		{
			return championIcon;
		}
		if (!string.IsNullOrEmpty(ChampionIconPath))
		{
			return LoadIcon(ChampionIconPath);
		}
		return null;
	}

	public Texture2D TryGetLockedIcon()
	{
		if (lockedIcon != null)
		{
			return lockedIcon;
		}
		if (!string.IsNullOrEmpty(LockedIconPath))
		{
			return LoadIcon(LockedIconPath);
		}
		return TryGetBaseHUDIcon(0);
	}

	public Texture2D TryGetPlatinumIcon()
	{
		if (platinumIcon != null)
		{
			return platinumIcon;
		}
		if (!string.IsNullOrEmpty(PlatinumIconPath))
		{
			return LoadIcon(PlatinumIconPath);
		}
		return TryGetBaseHUDIcon(0);
	}

	public Texture2D TryGetHUDIcon()
	{
		return TryGetHUDIcon(0);
	}

	internal bool IsOnmoraki => string.Equals(id, "onmoraki", StringComparison.OrdinalIgnoreCase) ||
		string.Equals(monsterEnemyId, "Onmoraki", StringComparison.OrdinalIgnoreCase);

	public Texture2D TryGetHUDIcon(int level)
	{
		if (IsOnmoraki) return HUDIcon = BossRoomActor.OnmorakiBadge();
		if (!string.IsNullOrEmpty(monsterEnemyId))
		{
			if (HUDIcon == null)
			{
				HUDIcon = EnemyPortraitCache.GetCircleBadge(monsterEnemyId, (int)resourcesCost);
			}
			return HUDIcon;
		}
		int num = ResolveDisplayLevel(level);
		if (num > Helper.kPlatinumLevel)
		{
			return TryGetPlatinumIcon();
		}
		return TryGetBaseHUDIcon(num);
	}

	public Texture2D LoadIcon(string path)
	{
		SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource(path, 1);
		if (cachedResource != null)
		{
			return cachedResource.Resource as Texture2D;
		}
		return null;
	}

	public void Initialize(string tableName)
	{
		mTableName = tableName;
		if (!DataBundleRecordTable.IsNullOrEmpty(levels))
		{
			Levels = levels.InitializeRecords<HelperLevelSchema>();
			HelperLevelSchema[] array = Levels;
			HelperLevelSchema[] array2 = array;
			foreach (HelperLevelSchema helperLevelSchema in array2)
			{
				helperLevelSchema.Initialize(levels.RecordTable);
			}
		}
		IconPath = DataBundleRuntime.Instance.GetValue<string>(typeof(HelperSchema), tableName, id, "HUDIcon", true);
		LockedIconPath = DataBundleRuntime.Instance.GetValue<string>(typeof(HelperSchema), tableName, id, "lockedIcon", true);
		PlatinumIconPath = DataBundleRuntime.Instance.GetValue<string>(typeof(HelperSchema), tableName, id, "platinumIcon", true);
		ChampionIconPath = DataBundleRuntime.Instance.GetValue<string>(typeof(HelperSchema), tableName, id, "championIcon", true);
		ApplyDefaultZombieChampionSetup();
	}
}
