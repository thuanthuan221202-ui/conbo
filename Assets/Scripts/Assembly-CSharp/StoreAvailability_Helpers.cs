using System.Collections.Generic;

public class StoreAvailability_Helpers
{
	private static readonly string[] kZombieHelperUpgradeAchievementIds = new string[3] { "ZombieHelpersUpgrade5", "ZombieHelpersUpgrade15", "ZombieHelpersUpgrade25" };

	private static readonly int[] kZombieHelperUpgradeAchievementCounts = new int[3] { 5, 15, 25 };

	public static void Get(List<StoreData.Item> items)
	{
		HelperSchema[] classicHelpers = Singleton<HelpersDatabase>.Instance.GetClassicHelpers();
		HelperSchema[] array = classicHelpers;
		foreach (HelperSchema helper in array)
		{
			Get(helper, false, items);
		}
	}

	public static void GetZombie(List<StoreData.Item> items)
	{
		UpdateZombieHelperUpgradeAchievements();
		HelperSchema[] zombieOnlyHelpers = Singleton<HelpersDatabase>.Instance.GetZombieOnlyHelpers();
		HelperSchema[] array = zombieOnlyHelpers;
		foreach (HelperSchema helper in array)
		{
			Get(helper, false, items);
		}
	}

	public static bool HasZombieHelpers()
	{
		return Singleton<HelpersDatabase>.Instance.GetZombieOnlyHelpers().Length > 0;
	}

	public static void Get(string helperID, bool force, List<StoreData.Item> items)
	{
		Get(Singleton<HelpersDatabase>.Instance.GetAnyMode(helperID), force, items);
	}

	public static void Get(HelperSchema helper, bool force, List<StoreData.Item> items)
	{
		if (helper == null || !string.IsNullOrEmpty(helper.monsterEnemyId) || helper.Levels == null || helper.Levels.Length == 0 || (helper.hideInStore && !force))
		{
			return;
		}
		string id = helper.id;
		bool flag = false;
		int storeUnlockProgressHighestWaveForHelper = Singleton<Profile>.Instance.GetStoreUnlockProgressHighestWaveForHelper(id);
		int num = Singleton<Profile>.Instance.GetHelperLevel(id);
		int num2 = helper.Levels.Length;
		bool flag2 = ModeAvailabilityRules.IsPresentOnlyHelper(helper);
		if (Singleton<Profile>.Instance.GetRawHelperLevel(id) != 0 || (!flag2 && storeUnlockProgressHighestWaveForHelper >= helper.waveToUnlock))
		{
			num = ((Singleton<Profile>.Instance.GetRawHelperLevel(id) != 0) ? Singleton<Profile>.Instance.GetRawHelperLevel(id) : Singleton<HelpersDatabase>.Instance.EnsureProperInitialHelperLevel(id));
		}
		else
		{
			flag = true;
		}
		int num3 = ((num < num2) ? (num + 1) : num);
		HelperLevelSchema curLevel = helper.CurLevel;
		HelperLevelSchema nextLevel = helper.NextLevel;
		string text = nextLevel.health.ToString();
		string text2 = ((nextLevel.meleeDamage > nextLevel.bowDamage) ? nextLevel.meleeDamage.ToString() : nextLevel.bowDamage.ToString());
		float salePercentage = SaleItemSchema.FindActiveSaleForItem(id);
		Cost itemCost = new Cost(nextLevel.cost, salePercentage);
		string delegateArg = id;
		bool isLastUpgrade = num3 == num2;
		StoreData.Item item = new StoreData.Item(() =>
		{
			LevelUpHelper(itemCost, delegateArg, isLastUpgrade);
		});
		item.cost = itemCost;
		bool flag3 = string.Equals(id, "Mount_Balanced");
		if (num3 == 1)
		{
			item.details.AddStat("health_stats", text, text);
			item.details.AddStat("strength_stats", flag3 ? (text2 + "%") : text2, flag3 ? (text2 + "%") : text2);
			item.details.SetColumns(num3, num3);
		}
		else
		{
			string text3 = ((curLevel.meleeDamage > curLevel.bowDamage) ? curLevel.meleeDamage.ToString() : curLevel.bowDamage.ToString());
			item.details.AddStat("health_stats", curLevel.health.ToString(), text);
			item.details.AddStat("strength_stats", flag3 ? (text3 + "%") : text3, flag3 ? (text2 + "%") : text2);
			item.details.SetColumns(num, num3);
		}
		item.details.MaxLevel = num2;
		item.id = id;
		if (flag && !string.IsNullOrEmpty(helper.LockedIconPath))
		{
			item.LoadIcon(helper.LockedIconPath);
		}
		else if (Singleton<Profile>.Instance.GetHelperLevel(helper.id) >= Helper.kPlatinumLevel && !string.IsNullOrEmpty(helper.PlatinumIconPath))
		{
			item.LoadIcon(helper.PlatinumIconPath);
		}
		else
		{
			item.LoadIcon(helper.GetHUDIconPath());
		}
		item.locked = flag;
		item.unlockAtWave = helper.waveToUnlock;
		item.availableAtWave = helper.availableAtWave;
		item.isNew = !item.locked && (flag2 || storeUnlockProgressHighestWaveForHelper == helper.waveToUnlock) && (!SingletonMonoBehaviour<StoreMenuImpl>.Exists || !SingletonMonoBehaviour<StoreMenuImpl>.Instance.HasViewedNewItem(item.id));
		if (Singleton<Profile>.Instance.GetGoldenHelperUnlocked(id))
		{
			item.secondIcon = helper.TryGetChampionIcon();
		}
		string displayNameText = helper.GetDisplayNameText();
		if (flag)
		{
			if (!DataBundleRecordKey.IsNullOrEmpty(nextLevel.specialUnlockText))
			{
				item.unlockCondition = StringUtils.GetStringFromStringRef(nextLevel.specialUnlockText);
			}
			else
			{
				item.unlockCondition = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_unlockatwave"), item.unlockAtWave);
			}
		}
		if (num3 == 1)
		{
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_format_recruit"), displayNameText);
		}
		else if (num3 == num)
		{
			item.maxlevel = true;
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_upgrades_complete"), displayNameText);
		}
		else
		{
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_format_levelup"), displayNameText, num3);
		}
		item.unlockTitle = displayNameText;
		item.details.AddSmallDescription(StringUtils.GetStringFromStringRef(helper.desc));
		item.details.Name = displayNameText;
		item.analyticsEvent = "UpgradePurchased";
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = "Helper_" + item.id;
		item.analyticsParams["UpgradeLevel"] = num3;
		items.Add(item);
	}

	private static void FillInfinityPath(HelperSchema helper, List<StoreData.Item> items)
	{
	}

	public static bool IsAnyChampionForSale()
	{
		HelperSchema[] classicHelpers = Singleton<HelpersDatabase>.Instance.GetClassicHelpers();
		HelperSchema[] array = classicHelpers;
		foreach (HelperSchema helper in array)
		{
			if (ChampionAvailableForSale(helper))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsAnyZombieChampionForSale()
	{
		HelperSchema[] zombieOnlyHelpers = Singleton<HelpersDatabase>.Instance.GetZombieOnlyHelpers();
		HelperSchema[] array = zombieOnlyHelpers;
		foreach (HelperSchema helper in array)
		{
			if (ChampionAvailableForSale(helper))
			{
				return true;
			}
		}
		return false;
	}

	public static void GetChampions(List<StoreData.Item> items)
	{
		AddChampionItems(Singleton<HelpersDatabase>.Instance.GetClassicHelpers(), items);
	}

	public static void GetZombieChampions(List<StoreData.Item> items)
	{
		AddChampionItems(Singleton<HelpersDatabase>.Instance.GetZombieOnlyHelpers(), items);
	}

	private static void AddChampionItems(HelperSchema[] helpers, List<StoreData.Item> items)
	{
		foreach (HelperSchema helperSchema in helpers)
		{
			if (ChampionAvailableForSale(helperSchema))
			{
				string helperID = helperSchema.id;
				StoreData.Item item = new StoreData.Item(() =>
				{
					UnlockChampion(helperID);
				});
				item.id = helperID;
				item.cost = new Cost(helperSchema.goldenHelperCostToUnlock, SaleItemSchema.FindActiveSaleForItem(helperID + "_Champion"));
				item.icon = helperSchema.TryGetChampionIcon();
				item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "UnlockChampion_Title"), StringUtils.GetStringFromStringRef(helperSchema.displayName));
				item.details.AddDescription(string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "UnlockChampion_Desc"), StringUtils.GetStringFromStringRef(helperSchema.displayName)));
				item.locked = helperSchema.Locked;
				item.unlockAtWave = helperSchema.waveToUnlock;
				item.analyticsEvent = "ChampionPurchased";
				item.analyticsParams = new Dictionary<string, object>();
				item.analyticsParams["ItemName"] = "Golden_" + helperID;
				items.Add(item);
			}
		}
	}

	private static bool ChampionAvailableForSale(HelperSchema helper)
	{
		return helper != null && !helper.hideInStore && !string.IsNullOrEmpty(helper.goldenHelperCostToUnlock) && !Singleton<Profile>.Instance.GetGoldenHelperUnlocked(helper.id);
	}

	private static void LevelUpHelper(Cost cost, string helperID, bool isLastUpgrade)
	{
		int val = Singleton<Profile>.Instance.GetHelperLevel(helperID) + 1;
		Singleton<Profile>.Instance.SetHelperLevel(helperID, val, Singleton<HelpersDatabase>.Instance.IsHelperAvailableForCurrentMode(helperID));
		if (string.Equals(helperID, "Mount_Balanced"))
		{
			SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", "HeroBalanced", GluiAgentBase.Order.Redraw, null, null);
		}
		else
		{
			SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", "Allies", GluiAgentBase.Order.Redraw, null, null);
			SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", "ZombieHelpers", GluiAgentBase.Order.Redraw, null, null);
		}
		HelperSchema anyMode = Singleton<HelpersDatabase>.Instance.GetAnyMode(helperID);
		if (anyMode != null)
		{
			Singleton<Analytics>.Instance.LogEvent("AbilityUpgradePurchased", Analytics.Param("ItemName", helperID), Analytics.Param("UpgradeLevel", Singleton<Profile>.Instance.GetHelperLevel(helperID)), Analytics.Param("Cost", cost.price), Analytics.Param("Currency", cost.currencyAnalyticCode), Analytics.Param("PlayerLevel", Singleton<Profile>.Instance.playerLevel));
			if (isLastUpgrade && anyMode.upgradeAchievement != null && !string.IsNullOrEmpty(anyMode.upgradeAchievement.Key))
			{
				Singleton<Achievements>.Instance.SetAchievementCompletionCount(anyMode.upgradeAchievement.Key, 1);
				Singleton<Achievements>.Instance.CheckMetaAchievement("AllUpgrades");
			}
			if (isLastUpgrade)
			{
				UpdateZombieHelperUpgradeAchievements();
			}
		}
		Singleton<Profile>.Instance.Save();
	}

	private static void UpdateZombieHelperUpgradeAchievements()
	{
		if (!Singleton<Achievements>.Exists || !Singleton<HelpersDatabase>.Exists || !Singleton<Profile>.Exists)
		{
			return;
		}
		int num = CountCompletedZombieHelperUpgrades();
		for (int i = 0; i < kZombieHelperUpgradeAchievementIds.Length; i++)
		{
			int num2 = kZombieHelperUpgradeAchievementCounts[i];
			int num3 = num;
			if (num3 > num2)
			{
				num3 = num2;
			}
			Singleton<Achievements>.Instance.SetAchievementCompletionCount(kZombieHelperUpgradeAchievementIds[i], num3);
		}
	}

	private static int CountCompletedZombieHelperUpgrades()
	{
		int num = 0;
		HelperSchema[] zombieOnlyHelpers = Singleton<HelpersDatabase>.Instance.GetZombieOnlyHelpers();
		HelperSchema[] array = zombieOnlyHelpers;
		foreach (HelperSchema helperSchema in array)
		{
			if (helperSchema != null && !helperSchema.hideInStore && !helperSchema.hideInEquip)
			{
				int maxLevel = Singleton<HelpersDatabase>.Instance.GetMaxLevel(helperSchema.id);
				if (maxLevel > 0 && Singleton<Profile>.Instance.GetHelperLevel(helperSchema.id) >= maxLevel)
				{
					num++;
				}
			}
		}
		return num;
	}

	private static void UnlockChampion(string helperID)
	{
		Singleton<Profile>.Instance.SetGoldenHelperUnlocked(helperID, true);
		if (Singleton<Profile>.Instance.GetHelperLevel(helperID) == 0)
		{
			Singleton<Profile>.Instance.SetHelperLevel(helperID, 1, Singleton<HelpersDatabase>.Instance.IsHelperAvailableForCurrentMode(helperID));
		}
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", "Champions", GluiAgentBase.Order.Redraw, null, null);
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", "ZombieChampions", GluiAgentBase.Order.Redraw, null, null);
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", "Allies", GluiAgentBase.Order.Redraw, null, null);
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", "ZombieHelpers", GluiAgentBase.Order.Redraw, null, null);
		Singleton<Profile>.Instance.Save();
	}
}
