using System;
using System.Collections.Generic;
using UnityEngine;

public class StoreAvailability
{
	private delegate void PostSortProcessing(List<StoreData.Item> items);

	private const string kStoreHeroModeId = "classic";

	private const string kLeadershipIconPath = "UI/Textures/DynamicIcons/Upgrades/Upgrade_Leadership";

	private const string kZombieLeadershipIconPath = "UI/Textures/DynamicIcons/Upgrades/Upgrade_Leadership_ZM";

	private const string kFallbackLeadershipHeroId = "HeroBalanced";

	private const string kCoinGemExchangeId = "coin_gem_exchange";

	private const int kCoinGemExchangeCostCoins = 50000;

	private const int kCoinGemExchangeRewardGems = 10;

	private const string kCoinGemExchangeIconPath = "UI/Textures/DynamicIcons/Misc/Loot_Gem";

	private const int kHeroMysteryBoxCostGems = 20;

	private const int kHeroMysteryBoxPackCostGems = 100;

	private const string kLegionOnTheLooseId = "LegionOnTheLoose";

	private const string kLegionOnTheLooseIconPath = "UI/Textures/DynamicIcons/Allies/Legion_On_The_Loose";

	private const int kLegionOnTheLooseCostCoins = 10000;

	private const int kLegionOnTheLooseUnlockWave = 13;

	private const string kCheatsDealPackId = "testpack";

	private const int kCheatsDealPackUnlockWave = 2;

	public const string kDealPackTable = "DealPacks";

	public static List<StoreData.Item> GetList(string g)
	{
		List<StoreData.Item> list = new List<StoreData.Item>();
		PostSortProcessing postSortProcessing = null;
		if (!Singleton<Profile>.Exists || !Singleton<Profile>.Instance.Initialized)
		{
			return list;
		}
		if (g == StringUtils.GetStringFromStringRef("MenuFixedStrings", "store_items_global"))
		{
			GetMysteryBox(list);
			GetUpgrades(list, true);
			EndSortedGroup(list, 1);
			GetGateUpgrade(list);
			GetVillageArchersUpgrade(list);
			GetBellUpgrade(list);
			GetPitUpgrade(list);
			EndSortedGroup(list, 2);
			StoreAvailability_Abilities.GetGlobalAbilities(list);
			EndSortedGroup(list, 3);
		}
		else if (string.Compare(g, "Helpers", true) == 0 || string.Compare(g, "Allies", true) == 0)
		{
			GetMysteryBox(list);
			StoreAvailability_Helpers.Get(list);
		}
		else if (string.Compare(g, "ZombieHelpers", true) == 0)
		{
			GetMysteryBox(list);
			StoreAvailability_Helpers.GetZombie(list);
		}
		else if (string.Compare(g, "Champions", true) == 0)
		{
			GetMysteryBox(list);
			StoreAvailability_Helpers.GetChampions(list);
			postSortProcessing = (List<StoreData.Item> all) =>
			{
				foreach (StoreData.Item item in all)
				{
					item.locked = false;
					item.unlockAtWave = 0;
				}
			};
		}
		else if (string.Compare(g, "ZombieChampions", true) == 0)
		{
			GetMysteryBox(list);
			StoreAvailability_Helpers.GetZombieChampions(list);
			postSortProcessing = (List<StoreData.Item> all) =>
			{
				foreach (StoreData.Item item2 in all)
				{
					item2.locked = false;
					item2.unlockAtWave = 0;
				}
			};
		}
		else if (string.Compare(g, "Consumables", true) == 0 || string.Compare(g, StringUtils.GetStringFromStringRef("MenuFixedStrings", "Boost_Consumables"), true) == 0)
		{
			GetMysteryBox(list);
			GetCoinGemExchange(list);
			GetDealPacks(list);
			GetPotions(list);
		}
		else if (string.Compare(g, "Upgrades", true) == 0 || string.Compare(g, StringUtils.GetStringFromStringRef("MenuFixedStrings", "Boost_Upgrades"), true) == 0)
		{
			GetUpgrades(list, false);
		}
		else if (string.Compare(g, "Charms", true) == 0 || string.Compare(g, StringUtils.GetStringFromStringRef("MenuFixedStrings", "Boost_Charms"), true) == 0)
		{
			GetCharms(list);
		}
		else
		{
			if (!Singleton<HeroesDatabase>.Instance.Contains(g))
			{
				return null;
			}
			HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance[g];
			if (heroSchema == null)
			{
				return null;
			}
			if (heroSchema != null && !IsHeroLockedForStore(heroSchema))
			{
				GetHeroMysteryBox(g, list);
			}
			GetHero(g, list);
		}
		int num = 0;
		foreach (StoreData.Item item3 in list)
		{
			item3._originalSortIndex = num++;
		}
		list.Sort(new StoreData.ItemsListSorter());
		PlaceZombieGateAfterLeadership(list);
		if (postSortProcessing != null)
		{
			postSortProcessing(list);
		}
		return list;
	}

	private static void PlaceZombieGateAfterLeadership(List<StoreData.Item> items)
	{
		int num = items.FindIndex((StoreData.Item item2) => string.Equals(item2.id, "Leadership", StringComparison.OrdinalIgnoreCase));
		int num2 = items.FindIndex((StoreData.Item item2) => string.Equals(item2.id, "ZombieGate", StringComparison.OrdinalIgnoreCase));
		if (num >= 0 && num2 >= 0 && num2 != num + 1)
		{
			StoreData.Item item = items[num2];
			items.RemoveAt(num2);
			if (num2 < num)
			{
				num--;
			}
			items.Insert(num + 1, item);
		}
	}

	private static void EndSortedGroup(List<StoreData.Item> items, int sortIndex)
	{
		foreach (StoreData.Item item in items)
		{
			if (item._sortGroup == 0)
			{
				item._sortGroup = sortIndex;
			}
		}
	}

	private static void GetHero(string heroID, List<StoreData.Item> items)
	{
		HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance[heroID];
		bool flag = IsHeroLockedForStore(heroSchema);
		int heroLevel = Singleton<Profile>.Instance.GetHeroLevel(heroID);
		int num = heroLevel + 1;
		int num2 = heroSchema.Levels.Length;
		bool isLastUpgrade = num == num2;
		StoreData.Item item = new StoreData.Item(() =>
		{
			LevelUpHero(heroID, isLastUpgrade);
		});
		bool purchased = heroSchema.Purchased;
		item.details.SetColumns(heroLevel, num);
		item.details.AddStat("health_stats", Mathf.RoundToInt(heroSchema.Extrapolate(heroLevel, (HeroLevelSchema ls) => ls.health, (HeroSchema s) => s.infiniteUpgradeHealth)).ToString(), Mathf.RoundToInt(heroSchema.Extrapolate(num, (HeroLevelSchema ls) => ls.health, (HeroSchema s) => s.infiniteUpgradeHealth)).ToString());
		float salePercentage = SaleItemSchema.FindActiveSaleForItem(heroID + ".Level");
		if (num <= num2)
		{
			item.cost = new Cost(heroSchema.Levels[num - 1].cost, salePercentage);
		}
		else
		{
			item.cost = new Cost(heroSchema.infiniteUpgradeCost, salePercentage);
		}
		item.id = heroID;
		bool guest = BossRoomActor.IsGuest(heroID);
		if (guest) item.icon = BossRoomActor.HeroBadge(heroID);
		else item.LoadIcon(heroSchema.GetDisplayIconPath());
		item.title = guest ? BossRoomActor.HeroName(heroID) + " Health Lv " + num : string.Format(StringUtils.GetStringFromStringRef(heroSchema.store_levelup), num);
		item.details.Name = item.title;
		item.details.AddSmallDescription(guest ? BossRoomActor.HeroDescription(heroID) : StringUtils.GetStringFromStringRef(heroSchema.desc));
		item.analyticsEvent = "UpgradePurchased";
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = heroID + ".HeroLevel";
		item.analyticsParams["UpgradeLevel"] = num;
		items.Add(item);
		GetLeadership(heroID, items);
		if (IsZombieHeroStoreSection(heroID))
		{
			GetZombieGateUpgrade(items, heroID);
		}
		if (heroID != BossRoomActor.HeroId) GetWeapon(heroSchema.MeleeWeapon, Singleton<Profile>.Instance.GetMeleeWeaponLevel(heroID), heroID, items);
		if (heroSchema.ArmorLevels != null)
		{
			GetArmor(heroSchema.ArmorLevels, Singleton<Profile>.Instance.GetArmorLevel(heroID), heroID, items);
		}
		else if (!DataBundleRecordKey.IsNullOrEmpty(heroSchema.rangedWeapon))
		{
			GetWeapon(heroSchema.RangedWeapon, Singleton<Profile>.Instance.GetRangedWeaponLevel(heroID), heroID, items);
		}
		if (heroID.Equals("HeroBalanced"))
		{
			StoreAvailability_Helpers.Get("Mount_Balanced", true, items);
		}
		if (IsZombieHeroStoreSection(heroID))
		{
			GetLegionOnTheLooseUpgrade(items, heroID);
		}
		if (!guest) StoreAvailability_Abilities.GetHeroAbilities(heroSchema, items);
		foreach (StoreData.Item item2 in items)
		{
			if (flag)
			{
				item2.locked = true;
				if (purchased)
				{
					item2.unlockAtWave = heroSchema.waveToUnlock;
					item2.unlockCondition = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_unlockatwave"), heroSchema.waveToUnlock);
				}
				else
				{
					item2.unlockAtWave = 0;
					item2.unlockCondition = StringUtils.GetStringFromStringRef("LocalizedStrings", "store_purchase_with_iap");
					item2.customButtonAction = () =>
					{
						SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("IAP_TAB", "LocalizedStrings.iap_special_tab");
						GluiActionSender.SendGluiAction("POPUP_IAP", null, null);
					};
				}
				item2.unlockTitle = item2.details.Name;
			}
			else if (heroSchema.waveToUnlock == GetUnlockProgressWaveForHero(heroSchema))
			{
				item2.isNew = !SingletonMonoBehaviour<StoreMenuImpl>.Exists || !SingletonMonoBehaviour<StoreMenuImpl>.Instance.HasViewedNewItem(item2.id);
			}
		}
	}

	public static bool IsHeroLockedForStore(HeroSchema heroSchema)
	{
		if (heroSchema == null)
		{
			return true;
		}
		return !heroSchema.Purchased || GetUnlockProgressWaveForHero(heroSchema) < heroSchema.waveToUnlock;
	}

	private static int GetUnlockProgressWaveForHero(HeroSchema heroSchema)
	{
		if (heroSchema == null)
		{
			return GetStoreHighestUnlockedWave();
		}
		return Singleton<Profile>.Instance.GetStoreUnlockProgressHighestWaveForHero(heroSchema.id);
	}

	public static int GetStoreHighestUnlockedWave()
	{
		string storeProfileSubSection = GetStoreProfileSubSection();
		for (int i = 1; i <= 999; i++)
		{
			if (Singleton<Profile>.Instance.GetWaveLevel(i, storeProfileSubSection) == 0)
			{
				return Mathf.Max(1, i - 1);
			}
		}
		return 999;
	}

	private static string GetStoreProfileSubSection()
	{
		if (!Singleton<PlayModesManager>.Exists)
		{
			return null;
		}
		PlayModeSchema modeData = Singleton<PlayModesManager>.Instance.GetModeData("classic");
		if (modeData != null && !string.IsNullOrEmpty(modeData.profileSubSection))
		{
			return modeData.profileSubSection;
		}
		return null;
	}

	private static void GetWeapon(WeaponSchema mainData, int curLevel, string heroID, List<StoreData.Item> items)
	{
		int num = curLevel + 1;
		int num2 = mainData.Levels.Length;
		bool isLastUpgrade = num == num2;
		bool isRanged = mainData.isRanged;
		StoreData.Item item = new StoreData.Item(() =>
		{
			if (isRanged)
			{
				LevelUpBow(heroID, isLastUpgrade);
			}
			else
			{
				LevelUpSword(heroID, isLastUpgrade);
			}
		});
		item.details.SetColumns(curLevel, num);
		item.details.AddStat("strength_stats", Mathf.RoundToInt(mainData.Extrapolate(curLevel, (WeaponLevelSchema ls) => ls.damage, (WeaponSchema s) => s.infiniteUpgradeDamage)).ToString(), Mathf.RoundToInt(mainData.Extrapolate(num, (WeaponLevelSchema ls) => ls.damage, (WeaponSchema s) => s.infiniteUpgradeDamage)).ToString());
		WeaponLevelSchema weaponLevelSchema = mainData.Levels[Mathf.Clamp(num - 1, 0, num2 - 1)];
		string iconPath = weaponLevelSchema.IconPath;
		if (heroID == BossRoomActor.RogueId && isRanged)
			item.icon = BossRoomActor.CrossbowBadge();
		else if (BossRoomActor.IsGuest(heroID))
			item.LoadIcon("UI/Textures/DynamicIcons/Upgrades/" + (isRanged ? "Sorceress_Staff_Electric" : "Kunoichi_Blades_Double"));
		else item.LoadIcon(iconPath);
		if (isRanged && BossRoomActor.IsGuest(heroID))
		{
			bool mage = heroID == BossRoomActor.HeroId;
			item.title = (mage ? "Thunder Strike Lv " : "Frostcrystal Dart Lv ") + num;
			item.details.AddSmallDescription(mage ? "Increase lightning damage." : "Lv 5+: ice burst deals 25% damage to nearby enemies.");
		}
		else
		{
			item.details.AddSmallDescription(StringUtils.GetStringFromStringRef(weaponLevelSchema.desc));
			item.title = string.Format(StringUtils.GetStringFromStringRef(weaponLevelSchema.title), num);
		}
		item.details.Name = item.title;
		float salePercentage = SaleItemSchema.FindActiveSaleForItem(heroID + (isRanged ? ".RangedWeapon" : ".MeleeWeapon"));
		if (num <= num2)
		{
			item.cost = new Cost(weaponLevelSchema.cost, salePercentage);
		}
		else
		{
			item.cost = new Cost(mainData.infiniteUpgradeCost, salePercentage);
		}
		item.id = mainData.id;
		item.analyticsEvent = "UpgradePurchased";
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = heroID + (isRanged ? ".RangedWeapon" : ".MeleeWeapon");
		item.analyticsParams["UpgradeLevel"] = num;
		items.Add(item);
	}

	private static void GetArmor(ArmorLevelSchema[] levelData, int curLevel, string heroID, List<StoreData.Item> items)
	{
		curLevel--;
		int num = levelData.Length - 1;
		curLevel = Mathf.Clamp(curLevel, 0, num);
		int num2 = ((curLevel < num) ? (curLevel + 1) : curLevel);
		bool isLastUpgrade = num2 == num;
		StoreData.Item item = new StoreData.Item(() =>
		{
			LevelUpArmor(heroID, isLastUpgrade);
		});
		item.details.SetColumns(curLevel + 1, num2 + 1);
		if (isLastUpgrade || levelData[curLevel].meleeDamageModifier != levelData[num2].meleeDamageModifier)
		{
			item.details.AddStat("armor_meleeDamageModifier", ArmorLevelSchema.ModifierString(levelData[curLevel].meleeDamageModifier, true), ArmorLevelSchema.ModifierString(levelData[num2].meleeDamageModifier, true));
		}
		if (isLastUpgrade || levelData[curLevel].meleeBlockRatio != levelData[num2].meleeBlockRatio)
		{
			item.details.AddStat("armor_meleeBlockRatio", ArmorLevelSchema.ModifierString(levelData[curLevel].meleeBlockRatio, false), ArmorLevelSchema.ModifierString(levelData[num2].meleeBlockRatio, false));
		}
		if (isLastUpgrade || levelData[curLevel].reflectDamageRatio != levelData[num2].reflectDamageRatio)
		{
			item.details.AddStat("armor_reflectDamageRatio", ArmorLevelSchema.ModifierString(levelData[curLevel].reflectDamageRatio, false), ArmorLevelSchema.ModifierString(levelData[num2].reflectDamageRatio, false));
		}
		item.LoadIcon(levelData[num2].IconPath);
		string stringFromStringRef = StringUtils.GetStringFromStringRef(levelData[num2].title);
		item.details.AddSmallDescription(StringUtils.GetStringFromStringRef(levelData[num2].desc));
		if (curLevel == num2)
		{
			item.maxlevel = true;
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_upgrades_complete"), stringFromStringRef);
		}
		else
		{
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_format_upgrade_tolevel"), stringFromStringRef, num2 + 1);
			float salePercentage = SaleItemSchema.FindActiveSaleForItem(heroID + ".Armor");
			item.cost = new Cost(levelData[num2].costCoins + "," + levelData[num2].costGems, salePercentage);
		}
		item.id = levelData[num2].level.ToString();
		item.details.Name = stringFromStringRef;
		item.analyticsEvent = "UpgradePurchased";
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = heroID + ".Armor";
		item.analyticsParams["UpgradeLevel"] = num2;
		items.Add(item);
	}

	private static void GetLeadership(string heroID, List<StoreData.Item> items)
	{
		LeadershipSchema leadershipSchema = ResolveLeadershipSchema(heroID);
		if (leadershipSchema == null)
		{
			return;
		}
		int leadershipLevel = Singleton<Profile>.Instance.GetLeadershipLevel(heroID);
		int num = leadershipLevel + 1;
		int maxLevel = leadershipSchema.maxLevel;
		bool flag = leadershipLevel >= leadershipSchema.hideInStoreLevel;
		bool isLastUpgrade = num == maxLevel - 1;
		StoreData.Item item = new StoreData.Item(() =>
		{
			LevelUpLeadership(heroID, isLastUpgrade);
		});
		bool flag2 = ShouldUseZombieLeadershipPresentation(heroID);
		item.id = "Leadership";
		item.LoadIcon(flag2 ? "UI/Textures/DynamicIcons/Upgrades/Upgrade_Leadership_ZM" : "UI/Textures/DynamicIcons/Upgrades/Upgrade_Leadership");
		string stringFromStringRef = StringUtils.GetStringFromStringRef("MenuFixedStrings", flag2 ? "Menu_Brains" : "Menu_Leadership");
		if (leadershipLevel == maxLevel || flag)
		{
			item.maxlevel = true;
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_upgrades_complete"), stringFromStringRef);
		}
		else
		{
			item.title = string.Format(flag2 ? StringUtils.GetStringFromStringRef("LocalizedStrings", "store_format_brains_levelup") : StringUtils.GetStringFromStringRef(leadershipSchema.purchaseText), num + 1);
			float salePercentage = SaleItemSchema.FindActiveSaleForItem(heroID + ".Leadership");
			switch (num)
			{
			case 0:
				item.cost = new Cost(leadershipSchema.storeCost0, salePercentage);
				break;
			case 1:
				item.cost = new Cost(leadershipSchema.storeCost1, salePercentage);
				break;
			case 2:
				item.cost = new Cost(leadershipSchema.storeCost2, salePercentage);
				break;
			case 3:
				item.cost = new Cost(leadershipSchema.storeCost3, salePercentage);
				break;
			}
		}
		item.details.AddSmallDescription(flag2 ? StringUtils.GetStringFromStringRef("LocalizedStrings", "ab_brains") : StringUtils.GetStringFromStringRef(leadershipSchema.descText));
		item.details.Name = stringFromStringRef;
		item.analyticsEvent = "UpgradePurchased";
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = heroID + "." + item.id;
		item.analyticsParams["UpgradeLevel"] = num;
		items.Add(item);
	}

	private static LeadershipSchema ResolveLeadershipSchema(string heroID)
	{
		LeadershipSchema leadershipSchema = DataBundleUtils.InitializeRecord<LeadershipSchema>(new DataBundleRecordKey(Leadership.UdamanTable, heroID));
		if (leadershipSchema != null)
		{
			return leadershipSchema;
		}
		string sharedHeroResourceId = ModeAvailabilityRules.GetSharedHeroResourceId(heroID);
		if (!string.Equals(sharedHeroResourceId, heroID, StringComparison.OrdinalIgnoreCase))
		{
			leadershipSchema = DataBundleUtils.InitializeRecord<LeadershipSchema>(new DataBundleRecordKey(Leadership.UdamanTable, sharedHeroResourceId));
			if (leadershipSchema != null)
			{
				return leadershipSchema;
			}
		}
		HeroSchema heroSchema = ((!Singleton<HeroesDatabase>.Exists) ? null : Singleton<HeroesDatabase>.Instance.ResolveSchemaForLoadout(heroID));
		if (heroSchema != null && !string.Equals(heroSchema.id, heroID, StringComparison.OrdinalIgnoreCase))
		{
			leadershipSchema = DataBundleUtils.InitializeRecord<LeadershipSchema>(new DataBundleRecordKey(Leadership.UdamanTable, heroSchema.id));
			if (leadershipSchema != null)
			{
				return leadershipSchema;
			}
		}
		if (!string.Equals(heroID, "HeroBalanced", StringComparison.OrdinalIgnoreCase))
		{
			return DataBundleUtils.InitializeRecord<LeadershipSchema>(new DataBundleRecordKey(Leadership.UdamanTable, "HeroBalanced"));
		}
		return null;
	}

	private static bool ShouldUseZombieLeadershipPresentation(string heroID)
	{
		return ModeAvailabilityRules.IsBaseZombieHeroId(ModeAvailabilityRules.GetSharedHeroResourceId(heroID));
	}

	private static void GetPitUpgrade(List<StoreData.Item> items)
	{
		PitSchema[] array = DataBundleUtils.InitializeRecords<PitSchema>("Pit");
		int storeHighestUnlockedWave = GetStoreHighestUnlockedWave();
		int pitLevel = Singleton<Profile>.Instance.pitLevel;
		int num = array.Length;
		int num2 = ((pitLevel < num) ? (pitLevel + 1) : pitLevel);
		PitSchema pitSchema = ((pitLevel == 0) ? null : array[pitLevel - 1]);
		PitSchema pitSchema2 = array[num2 - 1];
		int unlocksAtLevel = array[0].unlocksAtLevel;
		bool flag = storeHighestUnlockedWave < unlocksAtLevel;
		bool isLastUpgrade = num2 == num;
		StoreData.Item item = new StoreData.Item(() =>
		{
			LevelUpPit(isLastUpgrade);
		});
		item.details.Name = StringUtils.GetStringFromStringRef("MenuFixedStrings", "Menu_Pit");
		item.unlockTitle = item.details.Name;
		item.unlockAtWave = unlocksAtLevel;
		item.locked = flag;
		item.isNew = !item.locked && storeHighestUnlockedWave == unlocksAtLevel && (!SingletonMonoBehaviour<StoreMenuImpl>.Exists || !SingletonMonoBehaviour<StoreMenuImpl>.Instance.HasViewedNewItem(item.id));
		if (flag)
		{
			item.unlockCondition = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_unlockatwave"), item.unlockAtWave);
		}
		float salePercentage = SaleItemSchema.FindActiveSaleForItem("Pit");
		if (pitLevel == num2)
		{
			item.maxlevel = true;
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_upgrades_complete"), item.details.Name);
		}
		else
		{
			item.title = string.Format(StringUtils.GetStringFromStringRef(pitSchema2.displayName), num2);
			item.cost = new Cost(pitSchema2.cost, salePercentage);
		}
		if (pitSchema != null)
		{
			item.details.AddStat("strength_stats", (int)pitSchema.chanceToEnact + "%", (int)pitSchema2.chanceToEnact + "%");
			item.details.SetColumns(pitLevel, num2);
		}
		else
		{
			item.details.AddStat("strength_stats", (int)pitSchema2.chanceToEnact + "%", (int)pitSchema2.chanceToEnact + "%");
			item.details.SetColumns(num2, num2);
		}
		item.details.MaxLevel = num;
		item.id = "Pit";
		item.LoadIcon(DataBundleRuntime.Instance.GetValue<string>(typeof(PitSchema), "Pit", pitSchema2.level.ToString(), "icon", true));
		item.details.AddSmallDescription(StringUtils.GetStringFromStringRef(pitSchema2.upgradeDescription));
		item.analyticsEvent = "UpgradePurchased";
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = item.id;
		item.analyticsParams["UpgradeLevel"] = num2;
		items.Add(item);
	}

	private static void GetGateUpgrade(List<StoreData.Item> items)
	{
		TextDBSchema[] data = DataBundleUtils.InitializeRecords<TextDBSchema>("Gate");
		int classicBaseLevel = Singleton<Profile>.Instance.classicBaseLevel;
		int maxLevels = data.GetMaxLevels();
		int num = ((classicBaseLevel < maxLevels) ? (classicBaseLevel + 1) : classicBaseLevel);
		bool isLastUpgrade = num == maxLevels;
		StoreData.Item item = new StoreData.Item(() =>
		{
			LevelUpGate(isLastUpgrade);
		});
		item.details.Name = StringUtils.GetStringFromStringRef("MenuFixedStrings", "Menu_Gate");
		float salePercentage = SaleItemSchema.FindActiveSaleForItem("Gate");
		if (classicBaseLevel == num)
		{
			item.maxlevel = true;
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_upgrades_complete"), item.details.Name);
		}
		else
		{
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", data.GetString("storeTitle")), num);
			item.cost = new Cost(data.GetString(TextDBSchema.LevelKey("cost", num)), salePercentage);
		}
		item.details.AddStat("health_stats", data.GetString(TextDBSchema.LevelKey("health", classicBaseLevel)), data.GetString(TextDBSchema.LevelKey("health", num)));
		item.details.SetColumns(classicBaseLevel, num);
		item.details.MaxLevel = maxLevels;
		item.id = "Gate";
		string path = data.GetString(TextDBSchema.LevelKey("icon", num));
		item.LoadIcon(path);
		item.details.AddSmallDescription(StringUtils.GetStringFromStringRef("LocalizedStrings", data.GetString("desc")));
		item.analyticsEvent = "UpgradePurchased";
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = item.id;
		item.analyticsParams["UpgradeLevel"] = num;
		items.Add(item);
	}

	private static bool IsZombieHeroStoreSection(string heroID)
	{
		return ModeAvailabilityRules.IsBaseZombieHeroId(ModeAvailabilityRules.GetSharedHeroResourceId(heroID));
	}

	private static void GetZombieGateUpgrade(List<StoreData.Item> items, string heroID)
	{
		TextDBSchema[] data = DataBundleUtils.InitializeRecords<TextDBSchema>("ZombieGate");
		bool flag = !Singleton<Profile>.Instance.zombieModeUnlocked;
		int zombieBaseLevel = Singleton<Profile>.Instance.zombieBaseLevel;
		int maxLevels = data.GetMaxLevels();
		int num = ((zombieBaseLevel < maxLevels) ? (zombieBaseLevel + 1) : zombieBaseLevel);
		StoreData.Item item = new StoreData.Item(() =>
		{
			LevelUpZombieGate(heroID);
		});
		item.details.Name = StringUtils.GetStringFromStringRef("MenuFixedStrings", "Menu_ZombieGate");
		float salePercentage = SaleItemSchema.FindActiveSaleForItem("ZombieGate");
		if (zombieBaseLevel == num)
		{
			item.maxlevel = true;
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_upgrades_complete"), item.details.Name);
		}
		else
		{
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", data.GetString("storeTitle")), num);
			item.cost = new Cost(data.GetString(TextDBSchema.LevelKey("cost", num)), salePercentage);
		}
		item.unlockTitle = item.details.Name;
		item.unlockAtWave = 11;
		item.locked = flag;
		if (flag)
		{
			item.unlockCondition = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_unlockatwave"), item.unlockAtWave);
		}
		item.details.AddStat("health_stats_ZM", data.GetString(TextDBSchema.LevelKey("health", zombieBaseLevel)), data.GetString(TextDBSchema.LevelKey("health", num)));
		item.details.SetColumns(zombieBaseLevel, num);
		item.details.MaxLevel = maxLevels;
		item.id = "ZombieGate";
		string path = data.GetString(TextDBSchema.LevelKey("icon", num));
		item.LoadIcon(path);
		item.details.AddSmallDescription(StringUtils.GetStringFromStringRef("LocalizedStrings", data.GetString("desc")));
		item.analyticsEvent = "UpgradePurchased";
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = item.id;
		item.analyticsParams["HeroID"] = ModeAvailabilityRules.GetSharedHeroResourceId(heroID);
		item.analyticsParams["UpgradeLevel"] = num;
		items.Add(item);
	}

	private static void GetLegionOnTheLooseUpgrade(List<StoreData.Item> items, string heroID)
	{
		int legionOnTheLooseLevel = Singleton<Profile>.Instance.legionOnTheLooseLevel;
		int zombieModeStoreHighestUnlockedWave = Singleton<Profile>.Instance.GetZombieModeStoreHighestUnlockedWave();
		bool flag = zombieModeStoreHighestUnlockedWave < 13;
		bool flag2 = legionOnTheLooseLevel > 0;
		float salePercentage = SaleItemSchema.FindActiveSaleForItem("LegionOnTheLoose");
		Cost cost = new Cost(10000, Cost.Currency.Soft, salePercentage);
		StoreData.Item item = new StoreData.Item(() =>
		{
			BuyLegionOnTheLoose(heroID);
		});
		string stringFromStringRef = StringUtils.GetStringFromStringRef("LocalizedStrings", "legion_name");
		item.id = "LegionOnTheLoose";
		item.cost = cost;
		item.locked = flag;
		item.unlockAtWave = 13;
		item.unlockTitle = stringFromStringRef;
		item.details.Name = stringFromStringRef;
		item.LoadIcon("UI/Textures/DynamicIcons/Allies/Legion_On_The_Loose");
		item.details.AddSmallDescription(StringUtils.GetStringFromStringRef("LocalizedStrings", "legion_desc"));
		item.details.Count = legionOnTheLooseLevel;
		item.details.MaxLevel = 1;
		item.isNew = !item.locked && !flag2 && zombieModeStoreHighestUnlockedWave == 13 && (!SingletonMonoBehaviour<StoreMenuImpl>.Exists || !SingletonMonoBehaviour<StoreMenuImpl>.Instance.HasViewedNewItem(item.id));
		if (flag)
		{
			item.unlockCondition = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_unlockatwave"), item.unlockAtWave);
		}
		if (flag2)
		{
			item.maxlevel = true;
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_upgrades_complete"), stringFromStringRef);
		}
		else
		{
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_format_purchase"), stringFromStringRef);
		}
		item.analyticsEvent = "UpgradePurchased";
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = item.id;
		item.analyticsParams["HeroID"] = ModeAvailabilityRules.GetSharedHeroResourceId(heroID);
		item.analyticsParams["UpgradeLevel"] = Mathf.Max(1, legionOnTheLooseLevel + 1);
		items.Add(item);
	}

	private static void GetBellUpgrade(List<StoreData.Item> items)
	{
		bool flag = false;
		int storeHighestUnlockedWave = GetStoreHighestUnlockedWave();
		TextDBSchema[] data = DataBundleUtils.InitializeRecords<TextDBSchema>("Bell");
		int bellLevel = Singleton<Profile>.Instance.bellLevel;
		int maxLevels = data.GetMaxLevels();
		int num = ((bellLevel < maxLevels) ? (bellLevel + 1) : bellLevel);
		int num2 = data.GetInt("waveToUnlock");
		if (storeHighestUnlockedWave < num2)
		{
			flag = true;
		}
		bool isLastUpgrade = num == maxLevels;
		StoreData.Item item = new StoreData.Item(() =>
		{
			LevelUpBell(isLastUpgrade);
		});
		if (num == 1)
		{
			item.details.AddStat("strength_stats", data.GetString(TextDBSchema.LevelKey("damage", num)), data.GetString(TextDBSchema.LevelKey("damage", num)));
			item.details.SetColumns(num, num);
		}
		else
		{
			item.details.AddStat("strength_stats", data.GetString(TextDBSchema.LevelKey("damage", bellLevel)), data.GetString(TextDBSchema.LevelKey("damage", num)));
			item.details.SetColumns(bellLevel, num);
		}
		item.details.MaxLevel = maxLevels;
		item.id = "Bell";
		item.locked = flag;
		string path = data.GetString(TextDBSchema.LevelKey("icon", num));
		item.LoadIcon(path);
		item.unlockAtWave = num2;
		item.isNew = !item.locked && storeHighestUnlockedWave == num2 && (!SingletonMonoBehaviour<StoreMenuImpl>.Exists || !SingletonMonoBehaviour<StoreMenuImpl>.Instance.HasViewedNewItem(item.id));
		if (flag)
		{
			item.unlockCondition = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_unlockatwave"), item.unlockAtWave);
		}
		float salePercentage = SaleItemSchema.FindActiveSaleForItem("Bell");
		item.cost = new Cost(data.GetString(TextDBSchema.LevelKey("cost", num)), salePercentage);
		string stringFromStringRef = StringUtils.GetStringFromStringRef("LocalizedStrings", data.GetString("displayName"));
		if (bellLevel == 0)
		{
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_format_purchase_atlevel"), stringFromStringRef, num);
		}
		else if (bellLevel == num)
		{
			item.maxlevel = true;
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_upgrades_complete"), stringFromStringRef);
		}
		else
		{
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_format_upgrade_tolevel"), stringFromStringRef, num);
		}
		item.unlockTitle = stringFromStringRef;
		item.details.Name = stringFromStringRef;
		item.details.AddSmallDescription(StringUtils.GetStringFromStringRef("LocalizedStrings", data.GetString("desc")));
		item.analyticsEvent = "UpgradePurchased";
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = item.id;
		item.analyticsParams["UpgradeLevel"] = num;
		items.Add(item);
	}

	private static void GetVillageArchersUpgrade(List<StoreData.Item> items)
	{
		bool flag = false;
		int storeHighestUnlockedWave = GetStoreHighestUnlockedWave();
		int num = 7;
		if (storeHighestUnlockedWave < num)
		{
			flag = true;
		}
		int archerLevel = Singleton<Profile>.Instance.archerLevel;
		int recordTableLength = DataBundleRuntime.Instance.GetRecordTableLength(typeof(VillageArcherSchema), "VillageArchers");
		int num2 = ((archerLevel < recordTableLength) ? (archerLevel + 1) : archerLevel);
		bool isLastUpgrade = num2 == recordTableLength;
		StoreData.Item item = new StoreData.Item(() =>
		{
			LevelUpVillageArchers(isLastUpgrade);
		});
		DataBundleRecordHandle<VillageArcherSchema> dataBundleRecordHandle = new DataBundleRecordHandle<VillageArcherSchema>("VillageArchers", archerLevel.ToString());
		DataBundleRecordHandle<VillageArcherSchema> dataBundleRecordHandle2 = new DataBundleRecordHandle<VillageArcherSchema>("VillageArchers", num2.ToString());
		VillageArcherSchema data = dataBundleRecordHandle.Data;
		VillageArcherSchema data2 = dataBundleRecordHandle2.Data;
		if (data2.bowDamage_2 == 0f)
		{
			if (data == null || data.bowDamage_1 == 0f)
			{
				item.details.AddStat("strength_stats", string.Empty, data2.bowDamage_1.ToString());
			}
			else
			{
				item.details.AddStat("strength_stats", data.bowDamage_1.ToString(), data2.bowDamage_1.ToString());
			}
			item.details.SetColumns(num2, num2);
		}
		else
		{
			string val = data2.bowDamage_1 + "/" + data2.bowDamage_2;
			string val2 = data.bowDamage_1 + "/" + data.bowDamage_2;
			item.details.AddStat("strength_stats", val2, val);
			item.details.SetColumns(archerLevel, num2);
		}
		item.details.MaxLevel = recordTableLength;
		item.id = "VillageArchers";
		string value = DataBundleRuntime.Instance.GetValue<string>(typeof(VillageArcherSchema), "VillageArchers", num2.ToString(), "icon", true);
		item.LoadIcon(value);
		item.locked = flag;
		item.isNew = !item.locked && storeHighestUnlockedWave == num && (!SingletonMonoBehaviour<StoreMenuImpl>.Exists || !SingletonMonoBehaviour<StoreMenuImpl>.Instance.HasViewedNewItem(item.id));
		item.unlockAtWave = num;
		if (flag)
		{
			item.unlockCondition = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_unlockatwave"), item.unlockAtWave);
		}
		float salePercentage = SaleItemSchema.FindActiveSaleForItem("VillageArchers");
		int costCoins = data2.costCoins;
		if (costCoins > 0)
		{
			item.cost = new Cost(data2.costCoins, Cost.Currency.Soft, salePercentage);
		}
		else
		{
			item.cost = new Cost(data2.costGems, Cost.Currency.Hard, salePercentage);
		}
		string stringFromStringRef = StringUtils.GetStringFromStringRef("LocalizedStrings", "village_archers_name");
		if (Singleton<Profile>.Instance.archerLevel == 0)
		{
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_format_purchase_atlevel"), stringFromStringRef, num2);
		}
		else if (archerLevel == num2)
		{
			item.maxlevel = true;
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_upgrades_complete"), stringFromStringRef);
		}
		else
		{
			item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_format_upgrade_tolevel"), stringFromStringRef, num2);
		}
		item.unlockTitle = stringFromStringRef;
		item.details.AddSmallDescription(StringUtils.GetStringFromStringRef(data2.upgradeDescription));
		item.details.Name = stringFromStringRef;
		item.analyticsEvent = "UpgradePurchased";
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = item.id;
		item.analyticsParams["UpgradeLevel"] = num2;
		items.Add(item);
	}

	public static void GetPotions(List<StoreData.Item> items)
	{
		foreach (string item in Singleton<PotionsDatabase>.Instance.GetIDsForPlayMode("classic"))
		{
			switch (item)
			{
			case "revivePotion":
			{
				bool zombieTheme = ModeAvailabilityRules.IsZombiePotionThemeContext();
				StoreData.Item revive = GetPotion(item, zombieTheme, true);
				PotionSchema potion = Singleton<PotionsDatabase>.Instance[item];
				SharedResourceLoader.SharedResource alternate = ResourceCache.GetCachedResource(potion.GetIconPath(!zombieTheme), 1);
				revive.alternateIcon = alternate != null ? alternate.Resource as Texture2D : null;
				items.Add(revive);
				break;
			}
			case "healthPotion":
			case "leadershipPotion":
				items.Add(GetPotion(item, false, false));
				items.Add(GetPotion(item, true, false));
				break;
			default:
				items.Add(GetPotion(item));
				break;
			}
		}
	}

	public static StoreData.Item GetPotion(string id)
	{
		return GetPotion(id, ModeAvailabilityRules.IsZombiePotionThemeContext(), true);
	}

	public static StoreData.Item GetStorePotion(string id, bool useZombieTheme)
	{
		return GetPotion(id, useZombieTheme, false);
	}

	public static string GetPotionInventoryID(string id, bool useZombieTheme)
	{
		return PotionSchema.GetInventoryID(id, useZombieTheme);
	}

	private static StoreData.Item GetPotion(string id, bool useZombieTheme, bool useBasePotionId)
	{
		PotionSchema s = Singleton<PotionsDatabase>.Instance[id];
		string delegateArg = GetPotionInventoryID(s.id, useZombieTheme);
		string stringFromStringRef = StringUtils.GetStringFromStringRef(s.GetDisplayName(useZombieTheme));
		float salePercentage = SaleItemSchema.FindActiveSaleForItem(id);
		StoreData.Item item = new StoreData.Item(() =>
		{
			BuyPotions(delegateArg, s.amount);
		});
		if (useBasePotionId)
		{
			goto IL_00ba;
		}
		switch (id)
		{
		case "healthPotion":
		case "leadershipPotion":
		case "revivePotion":
			break;
		default:
			goto IL_00ba;
		}
		string id2 = s.id + ((!useZombieTheme) ? "_ClassicStore" : "_ZombieStore");
		goto IL_00c5;
		IL_00c5:
		item.id = id2;
		item.LoadIcon(s.GetIconPath(useZombieTheme));
		item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_format_purchase_atlevel"), stringFromStringRef);
		item.details.AddDescription(StringUtils.GetStringFromStringRef(s.GetStoreDesc(useZombieTheme)));
		item.amount = s.amount;
		item.cost = new Cost(s.cost, salePercentage);
		item.details.Count = Singleton<Profile>.Instance.GetNumPotions(delegateArg);
		int packAmount = s.storePack;
		if (id.Equals("souls"))
		{
			int maxSouls = Singleton<Profile>.Instance.GetMaxSouls();
			item.details.MaxLevel = maxSouls;
			packAmount = maxSouls - Singleton<Profile>.Instance.souls;
		}
		item.packAmount = packAmount;
		item.packCost = new Cost(s.storePackCost, salePercentage);
		item.packPurchaseFunc = () =>
		{
			BuyPotions(delegateArg, packAmount);
		};
		item.isConsumable = true;
		item.details.Name = stringFromStringRef;
		item.analyticsEvent = "ConsumablePurchased";
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = item.id;
		return item;
		IL_00ba:
		id2 = s.id;
		goto IL_00c5;
	}

	public static void GetCharms(List<StoreData.Item> items)
	{
		foreach (CharmSchema allStoreCharm in Singleton<CharmsDatabase>.Instance.AllStoreCharms)
		{
			if (allStoreCharm.store)
			{
				string delegateArg = allStoreCharm.id;
				float salePercentage = SaleItemSchema.FindActiveSaleForItem(allStoreCharm.id);
				StoreData.Item item = new StoreData.Item(() =>
				{
					BuyCharms(delegateArg, 1);
				});
				item.id = allStoreCharm.id;
				item.LoadIcon(allStoreCharm.IconPath);
				item.details.Name = StringUtils.GetStringFromStringRef(allStoreCharm.displayName);
				item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_format_purchase"), item.details.Name);
				item.details.AddDescription(StringUtils.GetStringFromStringRef(allStoreCharm.storeDesc));
				item.cost = new Cost(allStoreCharm.cost, salePercentage);
				int packAmount = allStoreCharm.storePack;
				item.packAmount = packAmount;
				item.packCost = new Cost(allStoreCharm.storePackCost, salePercentage);
				item.packPurchaseFunc = () =>
				{
					BuyCharms(delegateArg, packAmount);
				};
				item.isConsumable = true;
				item.analyticsEvent = "ConsumablePurchased";
				item.analyticsParams = new Dictionary<string, object>();
				item.analyticsParams["ItemName"] = item.id;
				item.details.Count = Singleton<Profile>.Instance.GetNumCharms(allStoreCharm.id);
				int num;
				for (num = 0; num < items.Count && item.cost.price < items[num].cost.price; num++)
				{
				}
				items.Insert(num, item);
			}
		}
	}

	private static void GetCoinGemExchange(List<StoreData.Item> items)
	{
		StoreData.Item item = new StoreData.Item(() =>
		{
			ExchangeCoinsForGems();
		});
		item.id = "coin_gem_exchange";
		item.amount = 10;
		item.cost = new Cost(50000, Cost.Currency.Soft, 0f);
		item.title = "Exchange Coins for Glu Credits";
		item.details.Name = item.title;
		item.details.AddDescription(string.Format("Exchange {0} Coins for {1} Glu Credits.", StringUtils.FormatAmountString(50000), StringUtils.FormatAmountString(10)));
		item.LoadIcon("UI/Textures/DynamicIcons/Misc/Loot_Gem");
		item.analyticsEvent = "CoinGemExchange";
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = item.id;
		if (!Singleton<Profile>.Instance.UnlockedCoinGemExchange())
		{
			item.locked = true;
			item.unlockAtWave = 50;
			item.unlockTitle = item.title;
			item.unlockCondition = "Unlock at Wave 50";
		}
		else if (!Singleton<Profile>.Instance.CanUseCoinGemExchange())
		{
			item.locked = true;
			item.keepUnlockedSortPosition = true;
			item.unlockTitle = item.title;
			item.unlockCondition = "Available tomorrow";
		}
		items.Add(item);
	}

	public static void GetMPShield(List<StoreData.Item> items)
	{
		TextDBSchema[] mainData = DataBundleUtils.InitializeRecords<TextDBSchema>("MPShield");
		StoreData.Item item = new StoreData.Item(() =>
		{
			BuyMPShield(mainData.GetInt("duration"));
		});
		float salePercentage = SaleItemSchema.FindActiveSaleForItem("MPShield");
		item.id = "mpshield";
		item.cost = new Cost(mainData.GetString("cost"), salePercentage);
		item.title = StringUtils.GetStringFromStringRef("LocalizedStrings", mainData.GetString("title"));
		item.packCost = new Cost(mainData.GetString("cost2"), salePercentage);
		item.cost3 = new Cost(mainData.GetString("cost3"), salePercentage);
		item.packOverrideFunc = () =>
		{
			BuyMPShield(mainData.GetInt("duration2"));
		};
		item.packPurchaseFunc = () =>
		{
			BuyMPShield(mainData.GetInt("duration3"));
		};
		item.details.Name = item.title;
		item.details.AddDescription(StringUtils.GetStringFromStringRef("LocalizedStrings", mainData.GetString("desc")));
		item.LoadIcon("UI/Textures/DynamicIcons/Misc/MPShield");
		item.amount = mainData.GetInt("duration");
		item.isConsumable = false;
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = item.id;
		items.Add(item);
	}

	public static void GetUpgrades(List<StoreData.Item> items, bool globalGroup)
	{
		UpgradesSchema[] allUpgrades = Singleton<Profile>.Instance.AllUpgrades;
		UpgradesSchema[] array = allUpgrades;
		foreach (UpgradesSchema upgradesSchema in array)
		{
			if (upgradesSchema.globalStoreGroup == globalGroup)
			{
				items.Add(GetUpgrade(upgradesSchema.id));
			}
		}
	}

	public static StoreData.Item GetUpgrade(string id)
	{
		UpgradesSchema upgradeData = Singleton<Profile>.Instance.GetUpgradeData(id);
		int upgradeLevel = Singleton<Profile>.Instance.GetUpgradeLevel(upgradeData.id);
		int numUpgradeLevels = upgradeData.numUpgradeLevels;
		int num = ((upgradeLevel < numUpgradeLevels) ? (upgradeLevel + 1) : upgradeLevel);
		string delegateArg = upgradeData.id;
		StoreData.Item item = new StoreData.Item(() =>
		{
			BuyUpgrade(delegateArg);
		});
		item.id = upgradeData.id;
		item.details.Name = StringUtils.GetStringFromStringRef(upgradeData.name);
		if (numUpgradeLevels == 1)
		{
			item.details.LevelA = upgradeLevel;
			item.details.LevelB = num;
			item.details.MaxLevel = numUpgradeLevels;
			if (upgradeLevel == num)
			{
				item.maxlevel = true;
				item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_upgrades_complete"), item.details.Name);
			}
			else
			{
				item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_format_purchase"), item.details.Name);
			}
		}
		else
		{
			item.details.LevelA = upgradeLevel + 1;
			item.details.LevelB = num + 1;
			item.details.MaxLevel = numUpgradeLevels + 1;
			if (upgradeLevel == num)
			{
				item.maxlevel = true;
				item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_upgrades_complete"), item.details.Name);
			}
			else
			{
				item.title = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "store_format_upgrade_tolevel"), item.details.Name, num + 1);
			}
		}
		string val = string.Empty;
		string val2 = string.Empty;
		float salePercentage = SaleItemSchema.FindActiveSaleForItem(id);
		switch (num)
		{
		case 1:
			item.cost = new Cost(upgradeData.costLevel1, salePercentage);
			item.details.AddDescription(StringUtils.GetStringFromStringRef(upgradeData.descLevel1));
			item.details.Count = Mathf.RoundToInt(upgradeData.amountLevel1);
			item.LoadIcon(DataBundleRuntime.Instance.GetValue<string>(typeof(UpgradesSchema), "Upgrades", upgradeData.id, "iconLevel1", true));
			val = upgradeData.startingAmount.ToString();
			val2 = upgradeData.amountLevel1.ToString();
			break;
		case 2:
			item.cost = new Cost(upgradeData.costLevel2, salePercentage);
			item.details.AddDescription(StringUtils.GetStringFromStringRef(upgradeData.descLevel2));
			item.details.Count = Mathf.RoundToInt(upgradeData.amountLevel2);
			item.LoadIcon(DataBundleRuntime.Instance.GetValue<string>(typeof(UpgradesSchema), "Upgrades", upgradeData.id, "iconLevel2", true));
			val = upgradeData.amountLevel1.ToString();
			val2 = upgradeData.amountLevel2.ToString();
			break;
		case 3:
			item.cost = new Cost(upgradeData.costLevel3, salePercentage);
			item.details.AddDescription(StringUtils.GetStringFromStringRef(upgradeData.descLevel3));
			item.details.Count = Mathf.RoundToInt(upgradeData.amountLevel3);
			item.LoadIcon(DataBundleRuntime.Instance.GetValue<string>(typeof(UpgradesSchema), "Upgrades", upgradeData.id, "iconLevel3", true));
			val = upgradeData.amountLevel2.ToString();
			val2 = upgradeData.amountLevel3.ToString();
			break;
		case 4:
			item.cost = new Cost(upgradeData.costLevel4, salePercentage);
			item.details.AddDescription(StringUtils.GetStringFromStringRef(upgradeData.descLevel4));
			item.details.Count = Mathf.RoundToInt(upgradeData.amountLevel4);
			item.LoadIcon(DataBundleRuntime.Instance.GetValue<string>(typeof(UpgradesSchema), "Upgrades", upgradeData.id, "iconLevel4", true));
			val = upgradeData.amountLevel3.ToString();
			val2 = upgradeData.amountLevel4.ToString();
			break;
		}
		if (!item.maxlevel && id == "SoulJar")
		{
			item.details.AddStat("icon", val, val2);
			item.details.SetColumns(upgradeLevel + 1, num + 1);
		}
		item.analyticsEvent = "UpgradePurchased";
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = item.id;
		item.analyticsParams["UpgradeLevel"] = num;
		return item;
	}

	public static void GetMysteryBox(List<StoreData.Item> items)
	{
		string mysteryBoxTable = MysteryBoxImpl.NormalBoxIDForCurrentMode;
		TextDBSchema[] data = DataBundleUtils.InitializeRecords<TextDBSchema>(mysteryBoxTable);
		StoreData.Item item = new StoreData.Item(() =>
		{
			MysteryBoxImpl.SetOverrideTexture(null);
			MysteryBoxImpl.BoxID = mysteryBoxTable;
			GenericTriggerAction("POPUP_MYSTERY_BOX");
		});
		float salePercentage = SaleItemSchema.FindActiveSaleForItem("MysteryBox");
		item.id = "mysterybox";
		item.cost = new Cost(data.GetString("cost"), salePercentage);
		item.title = StringUtils.GetStringFromStringRef("LocalizedStrings", data.GetString("title"));
		item.triggersOwnPopup = true;
		item.details.Name = item.title;
		item.details.AddDescription(StringUtils.GetStringFromStringRef("LocalizedStrings", data.GetString("desc")));
		item.LoadIcon("UI/Textures/DynamicIcons/Consumables/Consume_MysteryBox");
		item.packAmount = 5;
		float variable = SingletonSpawningMonoBehaviour<DesignerVariables>.Instance.GetVariable("MysteryBoxPackDiscount", 20f);
		int price = (int)((float)(item.cost.price * 5) * (1f - variable / 100f));
		item.packCost = new Cost(price, item.cost.currency, 0f);
		item.packShowBonus = true;
		item.packDiscount = (int)variable;
		item.packOverrideFunc = () =>
		{
			MysteryBoxImpl.SetOverrideTexture(null);
			MysteryBoxImpl.BoxID = mysteryBoxTable;
			GenericTriggerAction("POPUP_MYSTERY_BOX_5");
		};
		item.isConsumable = true;
		item.analyticsEvent = "MysteryBoxPurchased";
		item.analyticsParams = new Dictionary<string, object>();
		item.analyticsParams["ItemName"] = item.id;
		items.Add(item);
	}

	public static void GetHeroMysteryBox(string heroId, List<StoreData.Item> items)
	{
		if (SingletonSpawningMonoBehaviour<DesignerVariables>.Instance.GetVariable("HeroMysteryBox", false))
		{
			string sharedHeroResourceId = ModeAvailabilityRules.GetSharedHeroResourceId(heroId);
			string table = sharedHeroResourceId + "MysteryBox";
			TextDBSchema[] data = DataBundleUtils.InitializeRecords<TextDBSchema>(table);
			Texture2D overrideIcon = null;
			string path = "UI/Textures/DynamicIcons/Misc/Present_" + sharedHeroResourceId;
			SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource(path, 1);
			if (cachedResource != null)
			{
				overrideIcon = cachedResource.Resource as Texture2D;
			}
			StoreData.Item item = new StoreData.Item(() =>
			{
				MysteryBoxImpl.SetOverrideTexture(overrideIcon);
				MysteryBoxImpl.BoxID = table;
				GenericTriggerAction("POPUP_MYSTERY_BOX");
			});
			item.id = "mysterybox";
			item.cost = new Cost(20, Cost.Currency.Hard, 0f);
			item.title = StringUtils.GetStringFromStringRef("LocalizedStrings", data.GetString("title"));
			item.triggersOwnPopup = true;
			item.details.Name = item.title;
			item.details.AddDescription(StringUtils.GetStringFromStringRef("LocalizedStrings", data.GetString("desc")));
			item.LoadIcon(path);
			item.packAmount = 5;
			item.packCost = new Cost(100, Cost.Currency.Hard, 0f);
			item.packShowBonus = false;
			item.packDiscount = 0;
			item.packOverrideFunc = () =>
			{
				MysteryBoxImpl.SetOverrideTexture(overrideIcon);
				MysteryBoxImpl.BoxID = table;
				GenericTriggerAction("POPUP_MYSTERY_BOX_5");
			};
			item.isConsumable = true;
			item.analyticsEvent = "MysteryBoxPurchased";
			item.analyticsParams = new Dictionary<string, object>();
			item.analyticsParams["ItemName"] = item.id + heroId;
			item.analyticsParams["HeroID"] = sharedHeroResourceId;
			items.Add(item);
		}
	}

	private static void GetDealPacks(List<StoreData.Item> items)
	{
		DealPackSchema[] array = DataBundleUtils.InitializeRecords<DealPackSchema>("DealPacks");
		DealPackSchema[] array2 = array;
		DealPackSchema[] array3 = array2;
		foreach (DealPackSchema dealPackSchema in array3)
		{
			if (dealPackSchema.showInStore)
			{
				float salePercentage = SaleItemSchema.FindActiveSaleForItem(dealPackSchema.id);
				StoreData.Item item = new StoreData.Item(null);
				string[] array4 = dealPackSchema.items.Split(',');
				string[] array5 = array4;
				string[] array6 = array5;
				foreach (string item2 in array6)
				{
					item.bundleContent.Add(item2);
				}
				item.id = dealPackSchema.id;
				item.cost = new Cost(dealPackSchema.cost, salePercentage);
				item.title = StringUtils.GetStringFromStringRef(dealPackSchema.displayName);
				item.details.Name = item.title;
				item.details.AddDescription(StringUtils.GetStringFromStringRef(dealPackSchema.description));
				item.LoadIcon(DataBundleRuntime.Instance.GetValue<string>(typeof(DealPackSchema), "DealPacks", dealPackSchema.id, "icon", true));
				item.analyticsEvent = "DealPackPurchased";
				item.analyticsParams = new Dictionary<string, object>();
				item.analyticsParams["ItemName"] = item.id;
				item.dealPack = dealPackSchema;
				item.isNew = string.Equals(dealPackSchema.id, "testpack", StringComparison.OrdinalIgnoreCase) && GetStoreHighestUnlockedWave() == 2 && (!SingletonMonoBehaviour<StoreMenuImpl>.Exists || !SingletonMonoBehaviour<StoreMenuImpl>.Instance.HasViewedNewItem(item.id));
				items.Add(item);
			}
		}
	}

	private static void LevelUpHero(string heroID, bool isLastUpgrade)
	{
		Singleton<Profile>.Instance.SetHeroLevel(heroID, Singleton<Profile>.Instance.GetHeroLevel(heroID) + 1);
		Singleton<Profile>.Instance.Save();
		if (isLastUpgrade)
		{
			HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance[heroID];
			if (heroSchema != null && heroSchema.upgradeAchievement != null && !string.IsNullOrEmpty(heroSchema.upgradeAchievement.Key))
			{
				Singleton<Achievements>.Instance.SetAchievementCompletionCount(heroSchema.upgradeAchievement.Key, 1);
				Singleton<Achievements>.Instance.CheckMetaAchievement("AllUpgrades");
			}
		}
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", heroID, GluiAgentBase.Order.Redraw, null, null);
	}

	private static void LevelUpLeadership(string heroID, bool isLastUpgrade)
	{
		Singleton<Profile>.Instance.SetLeadershipLevel(heroID, Singleton<Profile>.Instance.GetLeadershipLevel(heroID) + 1);
		Singleton<Profile>.Instance.Save();
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", heroID, GluiAgentBase.Order.Redraw, null, null);
		if (isLastUpgrade)
		{
			HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance[heroID];
			if (heroSchema != null && heroSchema.leadershipAchievement != null && !string.IsNullOrEmpty(heroSchema.leadershipAchievement.Key))
			{
				Singleton<Achievements>.Instance.SetAchievementCompletionCount(heroSchema.leadershipAchievement.Key, 1);
				Singleton<Achievements>.Instance.CheckMetaAchievement("AllUpgrades");
			}
		}
	}

	private static void LevelUpSword(string heroID, bool isLastUpgrade)
	{
		Singleton<Profile>.Instance.SetMeleeWeaponLevel(heroID, Singleton<Profile>.Instance.GetMeleeWeaponLevel(heroID) + 1);
		Singleton<Profile>.Instance.Save();
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", heroID, GluiAgentBase.Order.Redraw, null, null);
		if (isLastUpgrade)
		{
			HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance[heroID];
			if (heroSchema != null && heroSchema.meleeAchievement != null && !string.IsNullOrEmpty(heroSchema.meleeAchievement.Key))
			{
				Singleton<Achievements>.Instance.SetAchievementCompletionCount(heroSchema.meleeAchievement.Key, 1);
				Singleton<Achievements>.Instance.CheckMetaAchievement("AllUpgrades");
			}
		}
	}

	private static void LevelUpBow(string heroID, bool isLastUpgrade)
	{
		Singleton<Profile>.Instance.SetRangedWeaponLevel(heroID, Singleton<Profile>.Instance.GetRangedWeaponLevel(heroID) + 1);
		Singleton<Profile>.Instance.Save();
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", heroID, GluiAgentBase.Order.Redraw, null, null);
		if (isLastUpgrade)
		{
			HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance[heroID];
			if (heroSchema != null && heroSchema.rangedAchievement != null && !string.IsNullOrEmpty(heroSchema.rangedAchievement.Key))
			{
				Singleton<Achievements>.Instance.SetAchievementCompletionCount(heroSchema.rangedAchievement.Key, 1);
				Singleton<Achievements>.Instance.CheckMetaAchievement("AllUpgrades");
			}
		}
	}

	private static void LevelUpArmor(string heroID, bool isLastUpgrade)
	{
		Singleton<Profile>.Instance.SetArmorLevel(heroID, Singleton<Profile>.Instance.GetArmorLevel(heroID) + 1);
		Singleton<Profile>.Instance.Save();
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", heroID, GluiAgentBase.Order.Redraw, null, null);
		if (isLastUpgrade)
		{
			HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance[heroID];
			if (heroSchema != null && heroSchema.rangedAchievement != null && !string.IsNullOrEmpty(heroSchema.rangedAchievement.Key))
			{
				Singleton<Achievements>.Instance.SetAchievementCompletionCount(heroSchema.rangedAchievement.Key, 1);
				Singleton<Achievements>.Instance.CheckMetaAchievement("AllUpgrades");
			}
		}
	}

	private static void LevelUpGate(bool isLastUpgrade)
	{
		Singleton<Profile>.Instance.classicBaseLevel++;
		Singleton<Profile>.Instance.Save();
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", StringUtils.GetStringFromStringRef("MenuFixedStrings", "store_items_global"), GluiAgentBase.Order.Redraw, null, null);
		if (isLastUpgrade)
		{
			Singleton<Achievements>.Instance.SetAchievementCompletionCount("GateUpgrade", 1);
			Singleton<Achievements>.Instance.CheckMetaAchievement("AllUpgrades");
		}
	}

	private static void LevelUpZombieGate(string heroID)
	{
		Singleton<Profile>.Instance.zombieBaseLevel++;
		Singleton<Profile>.Instance.Save();
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", heroID, GluiAgentBase.Order.Redraw, null, null);
	}

	private static void BuyLegionOnTheLoose(string heroID)
	{
		Singleton<Profile>.Instance.legionOnTheLooseLevel = 1;
		Singleton<Profile>.Instance.Save();
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", heroID, GluiAgentBase.Order.Redraw, null, null);
	}

	private static void LevelUpBell(bool isLastUpgrade)
	{
		Singleton<Profile>.Instance.bellLevel++;
		Singleton<Profile>.Instance.Save();
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", StringUtils.GetStringFromStringRef("MenuFixedStrings", "store_items_global"), GluiAgentBase.Order.Redraw, null, null);
		if (isLastUpgrade)
		{
			Singleton<Achievements>.Instance.SetAchievementCompletionCount("BellUpgrade", 1);
			Singleton<Achievements>.Instance.CheckMetaAchievement("AllUpgrades");
		}
	}

	private static void LevelUpPit(bool isLastUpgrade)
	{
		Singleton<Profile>.Instance.pitLevel++;
		Singleton<Profile>.Instance.Save();
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", StringUtils.GetStringFromStringRef("MenuFixedStrings", "store_items_global"), GluiAgentBase.Order.Redraw, null, null);
		if (isLastUpgrade)
		{
			Singleton<Achievements>.Instance.SetAchievementCompletionCount("PitUpgrade", 1);
			Singleton<Achievements>.Instance.CheckMetaAchievement("AllUpgrades");
		}
	}

	private static void LevelUpUndeath(bool isLastUpgrade)
	{
		Singleton<Profile>.Instance.undeathLevel++;
		Singleton<Profile>.Instance.Save();
	}

	private static void LevelUpVillageArchers(bool isLastUpgrade)
	{
		Singleton<Profile>.Instance.archerLevel++;
		Singleton<Profile>.Instance.Save();
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", StringUtils.GetStringFromStringRef("MenuFixedStrings", "store_items_global"), GluiAgentBase.Order.Redraw, null, null);
		if (isLastUpgrade)
		{
			Singleton<Achievements>.Instance.SetAchievementCompletionCount("VillageArchersUpgrade", 1);
			Singleton<Achievements>.Instance.CheckMetaAchievement("AllUpgrades");
		}
	}

	private static void BuyPotions(string potionID, int amount)
	{
		if (potionID.Equals("souls"))
		{
			int souls = Singleton<Profile>.Instance.souls;
			int maxSouls = Singleton<Profile>.Instance.GetMaxSouls();
			if (amount == 0)
			{
				amount = maxSouls - souls;
			}
		}
		Singleton<Profile>.Instance.SetNumPotions(potionID, Singleton<Profile>.Instance.GetNumPotions(potionID) + amount);
		Singleton<Profile>.Instance.Save();
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", "Consumables", GluiAgentBase.Order.Redraw, null, null);
	}

	private static void ExchangeCoinsForGems()
	{
		if (!Singleton<Profile>.Instance.CanUseCoinGemExchange())
		{
			SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", "Consumables", GluiAgentBase.Order.Redraw, null, null);
			return;
		}
		Singleton<Profile>.Instance.AddGems(10, "CoinExchange");
		Singleton<Profile>.Instance.RegisterCoinGemExchangeUse();
		Singleton<Profile>.Instance.Save();
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", "Consumables", GluiAgentBase.Order.Redraw, null, null);
	}

	private static void BuyCharms(string charmID, int count)
	{
		Singleton<Profile>.Instance.SetNumCharms(charmID, Singleton<Profile>.Instance.GetNumCharms(charmID) + count);
		Singleton<Profile>.Instance.Save();
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", "Charms", GluiAgentBase.Order.Redraw, null, null);
	}

	private static void BuyBalls(int num)
	{
		Singleton<Profile>.Instance.pachinkoBalls += num;
		Singleton<Profile>.Instance.Save();
	}

	private static void BuyUpgrade(string upgradeID)
	{
		Singleton<Profile>.Instance.SetUpgradeLevel(upgradeID, Singleton<Profile>.Instance.GetUpgradeLevel(upgradeID) + 1);
		if (upgradeID == "AbilitySlot")
		{
			SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", StringUtils.GetStringFromStringRef("MenuFixedStrings", "store_items_global"), GluiAgentBase.Order.Redraw, null, null);
		}
		else
		{
			SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", "Consumables", GluiAgentBase.Order.Redraw, null, null);
		}
		switch (upgradeID)
		{
		case "SoulJar":
			Singleton<Profile>.Instance.souls = Singleton<Profile>.Instance.souls;
			if (Singleton<Profile>.Instance.GetUpgradeLevel(upgradeID) == Singleton<Profile>.Instance.GetUpgradeData(upgradeID).numUpgradeLevels)
			{
				Singleton<Achievements>.Instance.SetAchievementCompletionCount("UpgradeSoulJar", 1);
				Singleton<Achievements>.Instance.CheckMetaAchievement("AllUpgrades");
			}
			break;
		case "SoulCollectionRate":
			if (Singleton<Profile>.Instance.GetUpgradeLevel(upgradeID) == Singleton<Profile>.Instance.GetUpgradeData(upgradeID).numUpgradeLevels)
			{
				Singleton<Achievements>.Instance.SetAchievementCompletionCount("UpgradeSoulRate", 1);
				Singleton<Achievements>.Instance.CheckMetaAchievement("AllUpgrades");
			}
			break;
		case "DefenseTimer":
			if (Singleton<Profile>.Instance.GetUpgradeLevel(upgradeID) == Singleton<Profile>.Instance.GetUpgradeData(upgradeID).numUpgradeLevels)
			{
				Singleton<Achievements>.Instance.SetAchievementCompletionCount("UpgradeDefenseTimer", 1);
				Singleton<Achievements>.Instance.CheckMetaAchievement("AllUpgrades");
			}
			break;
		case "SoulsDouble":
			if (Singleton<Profile>.Instance.GetUpgradeLevel(upgradeID) == Singleton<Profile>.Instance.GetUpgradeData(upgradeID).numUpgradeLevels)
			{
				Singleton<Achievements>.Instance.SetAchievementCompletionCount("SoulDouble", 1);
				Singleton<Achievements>.Instance.CheckMetaAchievement("AllUpgrades");
			}
			break;
		case "CoinDouble":
			if (Singleton<Profile>.Instance.GetUpgradeLevel(upgradeID) == Singleton<Profile>.Instance.GetUpgradeData(upgradeID).numUpgradeLevels)
			{
				Singleton<Achievements>.Instance.SetAchievementCompletionCount("CoinDoubler", 1);
				Singleton<Achievements>.Instance.CheckMetaAchievement("AllUpgrades");
			}
			break;
		}
		SingletonSpawningMonoBehaviour<GluiAgent_CentralDispatch>.Instance.SendSimpleOrder("Store", "Upgrades", GluiAgentBase.Order.Redraw, null, null);
		Singleton<Profile>.Instance.Save();
	}

	public static void BuyMPShield(int duration)
	{
		if (SingletonSpawningMonoBehaviour<ApplicationUtilities>.Instance.SNTPTime.SNTPSuccessful)
		{
			DateTime dateTime = Singleton<Profile>.Instance.MultiplayerShieldExpireTime;
			DateTime universalTime = SntpTime.UniversalTime;
			if (dateTime < universalTime)
			{
				dateTime = universalTime;
			}
			TimeSpan timeSpan = TimeSpan.FromHours(duration);
			dateTime += timeSpan;
			Singleton<Profile>.Instance.SetMultiplayerShieldTime(dateTime);
			Singleton<Profile>.Instance.Save();
		}
	}

	private static void GenericTriggerAction(string action)
	{
		GluiActionSender.SendGluiAction(action, null, null);
	}

	public static void CashInDealPack(DealPackSchema dp)
	{
		string[] array = dp.items.Split(',');
		string[] array2 = array;
		string[] array3 = array2;
		foreach (string id in array3)
		{
			CashIn.From(id, 1, "DEALPACK");
		}
		Singleton<Profile>.Instance.Save();
	}

	public static void CashInDealPackFromString(string dealpack, int quantity)
	{
		DataBundleRecordKey dataBundleRecordKey = new DataBundleRecordKey("DealPacks", dealpack);
		DealPackSchema dealPackSchema = DataBundleRuntime.Instance.InitializeRecord<DealPackSchema>(dataBundleRecordKey);
		if (dealPackSchema == null)
		{
			return;
		}
		string[] array = dealPackSchema.items.Split(',');
		string[] array2 = array;
		string[] array3 = array2;
		foreach (string id in array3)
		{
			for (int j = 0; j < quantity; j++)
			{
				CashIn.From(id, 1, "DEALPACK");
			}
		}
		Singleton<Profile>.Instance.Save();
	}
}
