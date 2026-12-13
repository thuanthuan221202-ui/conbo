using System.Collections.Generic;
using UnityEngine;

public class EnemiesDatabase : Singleton<EnemiesDatabase>
{
	private Dictionary<string, DataBundleRecordHandle<EnemySchema>> mData = new Dictionary<string, DataBundleRecordHandle<EnemySchema>>();

	private string[] mAllIDs;

	private Dictionary<string, GameObject> characterObjects = new Dictionary<string, GameObject>();

	private Dictionary<string, EnemySchema> mHeroEnemies = new Dictionary<string, EnemySchema>();

	private Dictionary<string, DataBundleRecordHandle<CharacterSchema>> mCustomCharHandles = new Dictionary<string, DataBundleRecordHandle<CharacterSchema>>();

	private bool mHeroEnemiesBuilt;

	private bool mAllyEnemiesBuilt;

	private Dictionary<string, int[]> mBaseEnemyStats = new Dictionary<string, int[]>();

	public const string ZombieTableName = "Enemies_Zombie";

	public static string UdamanTableName
	{
		get
		{
			if (!Singleton<PlayModesManager>.Exists)
			{
				return "Enemies";
			}
			return Singleton<PlayModesManager>.Instance.enemiesTableName;
		}
	}

	public string[] allIDs
	{
		get
		{
			EnsureHeroEnemiesBuilt();
			return mAllIDs;
		}
	}

	public EnemySchema this[string id]
	{
		get
		{
			EnsureHeroEnemiesBuilt();
			DataBundleRecordHandle<EnemySchema> value;
			if (mData.TryGetValue(id, out value))
			{
				return value.Data;
			}
			EnemySchema heroEs;
			if (mHeroEnemies.TryGetValue(id, out heroEs))
			{
				return heroEs;
			}
			return null;
		}
	}

	public EnemiesDatabase()
	{
		ResetCachedData();
		CacheSimpleIDList();
	}

	public void ResetCachedData()
	{
		mData.Clear();
		mHeroEnemies.Clear();
		mCustomCharHandles.Clear();
		mBaseEnemyStats.Clear();
		mHeroEnemiesBuilt = false;
		mAllyEnemiesBuilt = false;
		if (DataBundleRuntime.Instance == null || !DataBundleRuntime.Instance.Initialized)
		{
			return;
		}
		string primaryTable = UdamanTableName;
		foreach (string item in DataBundleRuntime.Instance.EnumerateRecordKeys(typeof(EnemySchema), primaryTable))
		{
			DataBundleRecordHandle<EnemySchema> dataBundleRecordHandle = new DataBundleRecordHandle<EnemySchema>(primaryTable, item);
			if (dataBundleRecordHandle.Data != null)
			{
				mData[dataBundleRecordHandle.Data.id] = dataBundleRecordHandle;
				mBaseEnemyStats[dataBundleRecordHandle.Data.id] = new int[] { dataBundleRecordHandle.Data.health, dataBundleRecordHandle.Data.meleeDamage, dataBundleRecordHandle.Data.bowDamage };
			}
		}
		string secondaryTable = string.Equals(primaryTable, ZombieTableName, System.StringComparison.OrdinalIgnoreCase) ? "Enemies" : ZombieTableName;
		foreach (string item2 in DataBundleRuntime.Instance.EnumerateRecordKeys(typeof(EnemySchema), secondaryTable))
		{
			DataBundleRecordHandle<EnemySchema> handle2 = new DataBundleRecordHandle<EnemySchema>(secondaryTable, item2);
			if (handle2.Data != null && !mData.ContainsKey(handle2.Data.id))
			{
				mData[handle2.Data.id] = handle2;
				mBaseEnemyStats[handle2.Data.id] = new int[] { handle2.Data.health, handle2.Data.meleeDamage, handle2.Data.bowDamage };
			}
		}
		CacheSimpleIDList();
	}

	public void AddTableRecords(string tableName, IEnumerable<string> ids)
	{
		if (DataBundleRuntime.Instance == null || !DataBundleRuntime.Instance.Initialized || string.IsNullOrEmpty(tableName) || ids == null)
		{
			return;
		}
		bool flag = false;
		foreach (string id in ids)
		{
			if (!string.IsNullOrEmpty(id) && !mData.ContainsKey(id))
			{
				DataBundleRecordHandle<EnemySchema> dataBundleRecordHandle = new DataBundleRecordHandle<EnemySchema>(tableName, id);
				if (dataBundleRecordHandle.Data != null)
				{
					mData[dataBundleRecordHandle.Data.id] = dataBundleRecordHandle;
					mBaseEnemyStats[dataBundleRecordHandle.Data.id] = new int[] { dataBundleRecordHandle.Data.health, dataBundleRecordHandle.Data.meleeDamage, dataBundleRecordHandle.Data.bowDamage };
					flag = true;
				}
			}
		}
		if (flag)
		{
			CacheSimpleIDList();
		}
	}

	private void EnsureHeroEnemiesBuilt()
	{
		if (!mHeroEnemiesBuilt || !mAllyEnemiesBuilt)
		{
			RefreshCustomEnemyStats();
		}
	}

	private static float GetCollectionBonusMultiplier(string collectionKey)
	{
		if (!Singleton<Profile>.Exists || Singleton<Profile>.Instance.MultiplayerData == null)
		{
			return 1f;
		}
		switch (Singleton<Profile>.Instance.MultiplayerData.CollectionLevel(collectionKey))
		{
		case 1:
			return 1.05f;
		case 2:
			return 1.1f;
		case 3:
			return 1.2f;
		default:
			return 1f;
		}
	}

	public void RefreshCustomEnemyStats()
	{
		bool addedAny = false;
		if (Singleton<HeroesDatabase>.Exists && Singleton<HeroesDatabase>.Instance.AllHeroes != null && Singleton<HeroesDatabase>.Instance.AllHeroes.Count > 0)
		{
			mHeroEnemiesBuilt = true;
			float swordColMult = GetCollectionBonusMultiplier("Sword");
			float bowColMult = GetCollectionBonusMultiplier("bow");
			float defCritChance = Singleton<Config>.Exists ? Singleton<Config>.Instance.data.GetFloat(TextDBSchema.ChildKey("DefaultCriticals", "chance")) : 0f;
			float defCritMult = Singleton<Config>.Exists ? Singleton<Config>.Instance.data.GetFloat(TextDBSchema.ChildKey("DefaultCriticals", "multiplier")) : 1f;
			List<DataBundleRecordHandle<HeroSchema>> heroes = Singleton<HeroesDatabase>.Instance.AllHeroes;
			for (int i = 0; i < heroes.Count; i++)
			{
				HeroSchema hs = (heroes[i] != null) ? heroes[i].Data : null;
				if (hs == null || hs.disabled || DataBundleRecordKey.IsNullOrEmpty(hs.resources))
				{
					continue;
				}
				int hLvl = Singleton<Profile>.Exists ? Mathf.Max(1, Singleton<Profile>.Instance.GetHeroLevel(hs.id)) : 1;
				int wLvl = Singleton<Profile>.Exists ? Mathf.Max(1, Singleton<Profile>.Instance.GetMeleeWeaponLevel(hs.id)) : 1;
				int bLvl = Singleton<Profile>.Exists ? Mathf.Max(1, Singleton<Profile>.Instance.GetRangedWeaponLevel(hs.id)) : 1;
				hs.LoadCachedResources(wLvl, bLvl, 1, true);

				string esId = "EnemyHero_" + hs.id;
				EnemySchema es;
				if (!mHeroEnemies.TryGetValue(esId, out es) || es == null)
				{
					es = new EnemySchema();
					es.id = esId;
					mHeroEnemies[esId] = es;
					addedAny = true;
				}
				es.enemyHeroId = hs.id;
				es.displayName = hs.displayName;
				es.resources = hs.resources;
				es.boss = true;
				es.health = Mathf.Max(1, Mathf.RoundToInt(hs.MaxHealth(hLvl)));
				es.customAutoHealthRecovery = hs.HealthRecovery(hLvl);
				es.customCriticalChance = defCritChance;
				es.customCriticalMultiplier = defCritMult;
				HeroLevelSchema hl = (hs.Levels != null && hs.Levels.Length > 0) ? hs.GetLevel(hLvl) : null;
				es.speedMin = (hl != null && hl.speed > 0f) ? hl.speed : 2.5f;
				es.speedMax = es.speedMin;
				es.canMeleeFliers = hs.canMeleeFliers;
				es.blocksHeroMovement = true;
				es.previewScale = 1f;
				es.award = Mathf.Clamp(Mathf.RoundToInt(es.health * 0.08f), 60, 250);
				es.resourceDropMin = 4;
				es.resourceDropMax = 7;
				es.lane = new DataBundleRecordKey("Lane.any");
				if (hs.MeleeWeapon != null && hs.MeleeWeapon.Levels != null && hs.MeleeWeapon.Levels.Length > 0)
				{
					WeaponLevelSchema ml = hs.MeleeWeapon.GetLevel(wLvl);
					es.meleeRange = ml.attackRange;
					es.meleeDamage = Mathf.RoundToInt(hs.MeleeWeapon.Damage(wLvl) * swordColMult);
					es.attackFrequency = (ml.attackFrequency > 0.1f) ? ml.attackFrequency : 1.0f;
					es.knockbackPower = ml.knockbackPower;
					es.usesBladeWeapon = hs.MeleeWeapon.isBladeWeapon;
					es.meleeWeaponPrefab = ml.prefab;
				}
				else
				{
					es.meleeRange = 1.5f;
					es.meleeDamage = 40;
					es.attackFrequency = 1.0f;
				}
				if (hs.RangedWeapon != null && hs.RangedWeapon.Levels != null && hs.RangedWeapon.Levels.Length > 0)
				{
					WeaponLevelSchema rl = hs.RangedWeapon.GetLevel(bLvl);
					es.bowRange = rl.attackRange;
					es.bowDamage = Mathf.RoundToInt(hs.RangedWeapon.Damage(bLvl) * bowColMult);
					es.rangedWeaponPrefab = rl.prefab;
					es.projectile = rl.projectile;
					DOTInfo d = default(DOTInfo);
					d.ratio = rl.DOTDamageRatio;
					d.duration = rl.DOTDuration;
					d.interval = rl.DOTInterval;
					es.customDotInfo = d;
				}
			}
		}

		if (Singleton<HelpersDatabase>.Exists)
		{
			List<HelperSchema> allHelperSources = new List<HelperSchema>();
			HelperSchema[] classicH = Singleton<HelpersDatabase>.Instance.GetClassicHelpers();
			if (classicH != null) allHelperSources.AddRange(classicH);
			HelperSchema[] zombieH = Singleton<HelpersDatabase>.Instance.GetZombieOnlyHelpers();
			if (zombieH != null) allHelperSources.AddRange(zombieH);

			if (allHelperSources.Count > 0)
			{
				mAllyEnemiesBuilt = true;
				float horseMult = GetCollectionBonusMultiplier("Horse");
				for (int i = 0; i < allHelperSources.Count; i++)
				{
					HelperSchema h = allHelperSources[i];
					if (h == null || (h.isMount && h.id != HelpersDatabase.HeroicMountHelperId) || !string.IsNullOrEmpty(h.monsterEnemyId) ||
						string.Equals(h.id, "CartOfDoom", System.StringComparison.OrdinalIgnoreCase) ||
						string.Equals(h.id, "DragonDamageHelper", System.StringComparison.OrdinalIgnoreCase) ||
						h.id.StartsWith("Charm", System.StringComparison.OrdinalIgnoreCase) ||
						DataBundleRecordKey.IsNullOrEmpty(h.resources) || h.Levels == null || h.Levels.Length == 0)
					{
						continue;
					}
					int lvl = Singleton<Profile>.Exists ? Mathf.Max(1, Singleton<Profile>.Instance.GetHelperLevel(h.id)) : 1;
					HelperLevelSchema hl = h.GetLevel(lvl);
					if (hl == null || hl.health <= 0)
					{
						continue;
					}
					bool isGolden = Singleton<Profile>.Exists && Singleton<Profile>.Instance.GetGoldenHelperUnlocked(h.id);
					float hpScale = 1f;
					float dmgScale = 1f;
					if (h.isMounted && horseMult > 1f)
					{
						hpScale *= horseMult;
						dmgScale *= horseMult;
					}
					if (isGolden)
					{
						if (h.goldenHelperHealthMultiplier != 0f) hpScale *= h.goldenHelperHealthMultiplier;
						if (h.goldenHelperDamageMultiplier != 0f) dmgScale *= h.goldenHelperDamageMultiplier;
					}
					string esId = "EnemyAlly_" + h.id;
					EnemySchema es;
					if (!mHeroEnemies.TryGetValue(esId, out es) || es == null)
					{
						es = new EnemySchema();
						es.id = esId;
						mHeroEnemies[esId] = es;
						addedAny = true;
					}
					es.enemyAllyId = h.id;
					es.enemyAllyFromRising = h.UsesZombieHelperTable();
					es.displayName = h.displayName;
					es.resources = h.GetVisualResourcesForLevel(lvl);
					es.boss = h.unique;
					es.health = Mathf.Max(1, Mathf.RoundToInt(hl.health * hpScale));
					es.speedMin = (hl.speedMin > 0f) ? hl.speedMin : 2.0f;
					es.speedMax = (hl.speedMax > 0f) ? hl.speedMax : es.speedMin;
					es.meleeRange = hl.meleeRange;
					es.meleeDamage = Mathf.RoundToInt(hl.meleeDamage * dmgScale);
					es.bowRange = hl.bowRange;
					es.bowDamage = Mathf.RoundToInt(hl.bowDamage * dmgScale);
					es.attackFrequency = hl.attackFrequency > 0f ? hl.attackFrequency : ((h.attackFrequency > 0.1f) ? h.attackFrequency : 1.2f);
					es.knockbackPower = hl.knockbackPower;
					es.knockbackResistance = hl.knockbackResistance;
					es.usesBladeWeapon = h.usesBladeWeapon;
					es.exploseOnMelee = h.exploseOnMelee;
					es.canMeleeFliers = h.canMeleeFliers;
					es.blocksHeroMovement = h.blocksHeroMovement;
					es.flying = h.flying;
					es.canMeleeProjectiles = h.canMeleeProjectiles;
					es.canBeEaten = h.canBeEaten;
					es.eatCooldown = h.eatCooldown;
					es.meleeFreeze = hl.meleeFreeze;
					es.enemyIgnoresMe = h.enemyIgnoresMe;
					es.customAutoHealthRecovery = h.autoHealthRecovery;
					es.meleeWeaponPrefab = h.meleeWeaponPrefab;
					es.rangedWeaponPrefab = h.rangedWeaponPrefab;
					es.projectile = hl.projectile;
					es.lane = !DataBundleRecordKey.IsNullOrEmpty(h.lane) ? h.lane : new DataBundleRecordKey("Lane.any");
					es.previewScale = 1f;
					es.award = (h.award > 0) ? h.award : Mathf.Clamp(Mathf.RoundToInt(h.resourcesCost * 0.8f) + (h.unique ? 30 : 0), 5, 100);
					int minDrop = (h.resourceDropMin > 0) ? h.resourceDropMin : (h.unique ? 2 : (h.resourcesCost >= 35f ? 1 : 0));
					int maxDrop = (h.resourceDropMax > 0) ? h.resourceDropMax : (h.unique ? 4 : (h.resourcesCost >= 35f ? 3 : 2));
					es.resourceDropMin = minDrop;
					es.resourceDropMax = Mathf.Max(Mathf.Max(1, minDrop), maxDrop);
				}
			}
		}

		SyncUpgradeableZombieEnemyStats();
		// Onmoraki is the strongest native flying boss in the base roster.
		if (!mHeroEnemies.ContainsKey(WaterWyvern.Id) && mData.TryGetValue("Onmoraki_Boss", out var flyingBoss))
		{
			mHeroEnemies.Add(WaterWyvern.Id, flyingBoss.Data.CreateWaterWyvern(mBaseEnemyStats["Onmoraki_Boss"]));
			addedAny = true;
		}
		DataBundleRecordHandle<EnemySchema> shuten;
		if (!mHeroEnemies.ContainsKey(BossRoomActor.BossId) && mData.TryGetValue("ShutenDoji", out shuten))
		{
			EnemySchema imp = shuten.Data.CreateImpBoss();
			int[] original = mBaseEnemyStats["ShutenDoji"];
			imp.health = original[0];
			imp.meleeDamage = original[1];
			imp.bowDamage = original[2];
			mHeroEnemies.Add(imp.id, imp);
			addedAny = true;
		}

		if (addedAny)
		{
			CacheSimpleIDList();
		}
	}

	private HelperSchema FindMatchingUpgradeableHelper(string enemyId)
	{
		if (string.IsNullOrEmpty(enemyId) || !Singleton<HelpersDatabase>.Exists)
		{
			return null;
		}
		string low = enemyId.ToLowerInvariant();
		string stripped = low;
		if (stripped.StartsWith("evil_")) stripped = stripped.Substring(5);
		if (stripped.StartsWith("zm_")) stripped = stripped.Substring(3);
		if (stripped.EndsWith("_zm")) stripped = stripped.Substring(0, stripped.Length - 3);
		string noUnderscore = stripped.Replace("_", string.Empty);

		HelperSchema[] zombieHelpers = Singleton<HelpersDatabase>.Instance.GetZombieOnlyHelpers();
		if (zombieHelpers != null)
		{
			for (int i = 0; i < zombieHelpers.Length; i++)
			{
				HelperSchema h = zombieHelpers[i];
				if (h == null || h.hideInStore || h.Levels == null || h.Levels.Length == 0) continue;
				string hid = h.id.ToLowerInvariant();
				if (hid == low || hid == stripped || hid == noUnderscore)
				{
					return h;
				}
			}
		}
		return null;
	}

	private void SyncUpgradeableZombieEnemyStats()
	{
		if (!Singleton<Profile>.Exists || !Singleton<HelpersDatabase>.Exists)
		{
			return;
		}
		foreach (KeyValuePair<string, DataBundleRecordHandle<EnemySchema>> kv in mData)
		{
			EnemySchema es = (kv.Value != null) ? kv.Value.Data : null;
			if (es == null) continue;
			int[] baseStats;
			if (!mBaseEnemyStats.TryGetValue(es.id, out baseStats) || baseStats == null || baseStats.Length < 3) continue;
			HelperSchema mh = CustomWaveConfig.IsCustomWaveActive ? null : FindMatchingUpgradeableHelper(es.id);
			if (mh == null)
			{
				es.health = baseStats[0];
				es.meleeDamage = baseStats[1];
				es.bowDamage = baseStats[2];
				continue;
			}
			int lvl = Mathf.Max(1, Singleton<Profile>.Instance.GetHelperLevel(mh.id));
			HelperLevelSchema baseHl = mh.GetLevel(1);
			HelperLevelSchema curHl = mh.GetLevel(lvl);
			if (baseHl == null || curHl == null) continue;
			float hpRatio = (baseHl.health > 0) ? ((float)curHl.health / (float)baseHl.health) : 1f;
			float meleeRatio = (baseHl.meleeDamage > 0) ? ((float)curHl.meleeDamage / (float)baseHl.meleeDamage) : 1f;
			float bowRatio = (baseHl.bowDamage > 0) ? ((float)curHl.bowDamage / (float)baseHl.bowDamage) : 1f;
			if (Singleton<Profile>.Instance.GetGoldenHelperUnlocked(mh.id))
			{
				if (mh.goldenHelperHealthMultiplier > 0f) hpRatio *= mh.goldenHelperHealthMultiplier;
				if (mh.goldenHelperDamageMultiplier > 0f)
				{
					meleeRatio *= mh.goldenHelperDamageMultiplier;
					bowRatio *= mh.goldenHelperDamageMultiplier;
				}
			}
			es.health = Mathf.Max(1, Mathf.RoundToInt(baseStats[0] * hpRatio));
			es.meleeDamage = Mathf.RoundToInt(baseStats[1] * meleeRatio);
			es.bowDamage = Mathf.RoundToInt(baseStats[2] * bowRatio);
		}
	}

	private void EnsureCustomCharLoaded(EnemySchema es, DataBundleResourceGroup groupToLoad)
	{
		if (es == null || DataBundleRecordKey.IsNullOrEmpty(es.resources))
		{
			return;
		}
		DataBundleRecordHandle<CharacterSchema> handle;
		if (!mCustomCharHandles.TryGetValue(es.id, out handle) || handle == null)
		{
			handle = new DataBundleRecordHandle<CharacterSchema>(es.resources);
			mCustomCharHandles[es.id] = handle;
		}
		if ((handle.LoadedGroup & groupToLoad) == 0)
		{
			handle.Load(groupToLoad, true, null);
		}
	}

	private void SyncHeroEnemyWeapons(EnemySchema es, DataBundleResourceGroup groupToLoad)
	{
		if (es == null)
		{
			return;
		}
		if (es.id == BossRoomActor.BossId || es.id == WaterWyvern.Id)
		{
			EnsureCustomCharLoaded(es, groupToLoad);
			return;
		}
		if (!string.IsNullOrEmpty(es.enemyHeroId) && Singleton<HeroesDatabase>.Exists)
		{
			HeroSchema hs = Singleton<HeroesDatabase>.Instance[es.enemyHeroId];
			if (hs != null)
			{
				int wLvl = Singleton<Profile>.Exists ? Mathf.Max(1, Singleton<Profile>.Instance.GetMeleeWeaponLevel(hs.id)) : 1;
				int bLvl = Singleton<Profile>.Exists ? Mathf.Max(1, Singleton<Profile>.Instance.GetRangedWeaponLevel(hs.id)) : 1;
				Singleton<HeroesDatabase>.Instance.LoadInGameData(hs.id, 0);
				if (hs.MeleeWeapon != null && hs.MeleeWeapon.Levels != null && hs.MeleeWeapon.Levels.Length > 0)
				{
					es.meleeWeaponPrefab = hs.MeleeWeapon.GetLevel(wLvl).prefab;
				}
				if (hs.RangedWeapon != null && hs.RangedWeapon.Levels != null && hs.RangedWeapon.Levels.Length > 0)
				{
					es.rangedWeaponPrefab = hs.RangedWeapon.GetLevel(bLvl).prefab;
				}
			}
			EnsureCustomCharLoaded(es, groupToLoad);
		}
		else if (!string.IsNullOrEmpty(es.enemyAllyId) && Singleton<HelpersDatabase>.Exists)
		{
			Singleton<HelpersDatabase>.Instance.LoadInGameData(es.enemyAllyId);
			HelperSchema helper = Singleton<HelpersDatabase>.Instance.GetAnyMode(es.enemyAllyId);
			if (helper != null)
			{
				int level = Singleton<Profile>.Exists ? Mathf.Max(1, Singleton<Profile>.Instance.GetHelperLevel(helper.id)) : 1;
				HelperLevelSchema visualLevel = helper.ResolveVisualLevelData(level) ?? helper.GetLevel(level);
				es.meleeWeaponPrefab = CharacterData.ResolveHelperMeleeWeapon(helper, visualLevel);
				es.rangedWeaponPrefab = helper.rangedWeaponPrefab;
			}
			EnsureCustomCharLoaded(es, groupToLoad);
		}
	}

	public void LoadFrontEndData()
	{
		foreach (DataBundleRecordHandle<EnemySchema> value in mData.Values)
		{
			value.Load(DataBundleResourceGroup.FrontEnd, false, null);
		}
		EnsureHeroEnemiesBuilt();
	}

	public void LoadInGameData(string id)
	{
		EnsureHeroEnemiesBuilt();
		DataBundleResourceGroup dataBundleResourceGroup = ((!WeakGlobalMonoBehavior<InGameImpl>.Exists) ? DataBundleResourceGroup.Preview : DataBundleResourceGroup.InGame);
		EnemySchema heroEs;
		if (mHeroEnemies.TryGetValue(id, out heroEs))
		{
			SyncHeroEnemyWeapons(heroEs, dataBundleResourceGroup);
			if (WeakGlobalMonoBehavior<InGameImpl>.Exists && !characterObjects.ContainsKey(id))
			{
				GameObject go = CharacterSchema.Deserialize(heroEs.resources);
				go.SetActive(false);
				characterObjects[id] = go;
			}
			return;
		}
		if ((mData[id].LoadedGroup & dataBundleResourceGroup) == 0)
		{
			mData[id].Load(dataBundleResourceGroup, true, null);
		}
		if (WeakGlobalMonoBehavior<InGameImpl>.Exists && !characterObjects.ContainsKey(id))
		{
			GameObject gameObject = CharacterSchema.Deserialize(mData[id].Data.resources);
			gameObject.SetActive(false);
			characterObjects[id] = gameObject;
		}
	}

	public void LoadInGameData(List<string> ids)
	{
		EnsureHeroEnemiesBuilt();
		DataBundleResourceGroup groupToLoad = ((!WeakGlobalMonoBehavior<InGameImpl>.Exists) ? DataBundleResourceGroup.Preview : DataBundleResourceGroup.InGame);
		foreach (DataBundleRecordHandle<EnemySchema> value in mData.Values)
		{
			if (ids.Contains(value.Data.id))
			{
				value.Load(groupToLoad, true, null);
			}
			else
			{
				value.UnloadExcept(DataBundleResourceGroup.FrontEnd);
			}
		}
		foreach (string id in ids)
		{
			EnemySchema heroEs;
			if (mHeroEnemies.TryGetValue(id, out heroEs))
			{
				SyncHeroEnemyWeapons(heroEs, groupToLoad);
			}
		}
		if (!WeakGlobalMonoBehavior<InGameImpl>.Exists)
		{
			return;
		}
		foreach (string id in ids)
		{
			EnemySchema heroEs;
			if (mHeroEnemies.TryGetValue(id, out heroEs))
			{
				GameObject hGo = CharacterSchema.Deserialize(heroEs.resources);
				hGo.SetActive(false);
				characterObjects[id] = hGo;
				continue;
			}
			if (mData.ContainsKey(id))
			{
				GameObject gameObject = CharacterSchema.Deserialize(mData[id].Data.resources);
				gameObject.SetActive(false);
				characterObjects[id] = gameObject;
			}
		}
	}

	public void UnloadData()
	{
		foreach (DataBundleRecordHandle<EnemySchema> value in mData.Values)
		{
			CharacterSchema characterSchema = CharacterSchema.Initialize(value.Data.resources);
			if (characterSchema != null)
			{
				SingletonSpawningMonoBehaviour<USoundThemeManager>.Instance.UnloadSoundTheme(characterSchema.soundTheme);
			}
			value.Unload();
		}
		characterObjects.Clear();
		foreach (DataBundleRecordHandle<CharacterSchema> h in mCustomCharHandles.Values)
		{
			if (h != null)
			{
				h.Unload();
			}
		}
		mCustomCharHandles.Clear();
	}

	public bool Contains(string id)
	{
		EnsureHeroEnemiesBuilt();
		return mData.ContainsKey(id) || mHeroEnemies.ContainsKey(id);
	}

	public GameObject GetCharacterObject(string id)
	{
		if (id != null && id.StartsWith("MonsterAlly_"))
		{
			id = id.Substring("MonsterAlly_".Length);
		}
		GameObject value = null;
		characterObjects.TryGetValue(id, out value);
		return value;
	}

	public string ModelName(string id)
	{
		if (id != null && id.StartsWith("MonsterAlly_"))
		{
			id = id.Substring("MonsterAlly_".Length);
		}
		GameObject characterObject = GetCharacterObject(id);
		if (characterObject != null)
		{
			return characterObject.transform.GetChild(0).name;
		}
		return null;
	}

	private void CacheSimpleIDList()
	{
		mAllIDs = new string[mData.Count + mHeroEnemies.Count];
		mData.Keys.CopyTo(mAllIDs, 0);
		if (mHeroEnemies.Count > 0)
		{
			mHeroEnemies.Keys.CopyTo(mAllIDs, mData.Count);
		}
	}
}
