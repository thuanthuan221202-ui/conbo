using System;
using System.Collections.Generic;
using UnityEngine;

public class CharacterData
{
	private const string kHealBoltProjectile = "HealBolt";

	private const string kEvilHealBoltProjectile = "EvilHealBolt";

	private const string kPriestHelperId = "Priest";

	private const string kOnibabaHelperId = "onibaba";

	private const string kOniHelperId = "onismall";

	private const string kOniCharacterId = "Oni";

	private const string kOniSmallCharacterId = "OniSmall";

	private const string kOnmorakiHelperId = "onmoraki";

	private const string kOnmorakiCharacterId = "Onmoraki";

	private const string kOnmorakiFireProjectileId = "Onmoraki_fire";

	public string id;

	public string displayName;

	public string prefabPath;

	public DataBundleRecordKey record;

	public Texture2D HUDIcon;

	public Texture2D championIcon;

	public bool unique;

	public Leadership.LeadershipCost leadershipCost;

	public float health;

	public float speedMin;

	public float speedMax;

	public float baseSpeedMin;

	public float baseSpeedMax;

	public bool isFlying;

	public bool canMeleeFliers;

	public bool canMeleeProjectiles;

	public bool exploseOnMelee;

	public bool enemyIgnoresMe;

	public bool canBeEaten;

	public float meleeFreeze;

	public float autoHealthRecovery;

	public float swordAttackRange;

	public float bowAttackRange;

	public float meleeDamage;

	public float bowDamage;

	public float attackFrequency;

	public float baseAttackFrequency;

	public float damageBuffPercent;

	public float eatCooldown;

	public int leadershipCostModifierBuff;

	public int knockbackPower;

	public int knockbackResistance;

	public string projectile;

	public CharactersManager.ELanePreference lanePref;

	public float totalCooldown;

	public float currentCooldown;

	public GameObject meleeWeaponPrefab;

	public GameObject rangedWeaponPrefab;

	public bool bladedWeapon;

	public string upgradeAlliesFrom;

	public string upgradeAlliesTo;

	public List<string> spawnOnDeathTypes;

	public int spawnOnDeathNum;

	public string spawnFriendID;

	public bool gateRusher;

	public bool isBoss;

	public float damageMultiplier = 1f;

	public int resourceDropMax;

	public int resourceDropMin;

	public int award;

	public string resourceDropAlways = string.Empty;

	public DOTInfo dotInfo;

	public float criticalChance;

	public float criticalMultiplier;

	public bool isEnemy;

	public bool usesHeroModelFacing;

	public bool isDualWieldMelee;

	public string enemyHeroId;

	public string enemyAllyId;

	internal int helperLevel = 1;

	public bool isMount;

	public bool isMounted;

	public bool blocksHeroMovement;

	public bool isCharger;

	public bool usesZombieHelperTable;

	public bool UsesZombieHelperTable()
	{
		return usesZombieHelperTable;
	}

	public CanBuffFunc canBuffFunc;

	public CanBuffFuncData canBuffFuncData;

	public int summonAchievementMask;

	public CharacterData(string id, int level)
	{
		Load(id, level, false);
	}

	public CharacterData(string id, int level, bool preferEnemyData)
	{
		Load(id, level, preferEnemyData);
	}

	private void Load(string id, int level, bool preferEnemyData)
	{
		if ((preferEnemyData && TryLoadEnemy(id)) || TryLoadHelper(id, level) || (!preferEnemyData && TryLoadEnemy(id)))
		{
			return;
		}
		throw new Exception("Unknown character ID (neither a helper nor an enemy)");
	}

	private bool TryLoadHelper(string id, int level)
	{
		HelperSchema helperSchema = Singleton<HelpersDatabase>.Instance[id];
		if (helperSchema != null)
		{
			Load(helperSchema, level);
			return true;
		}
		return false;
	}

	private bool TryLoadEnemy(string id)
	{
		EnemySchema enemySchema = Singleton<EnemiesDatabase>.Instance[id];
		if (enemySchema != null)
		{
			Load(enemySchema);
			return true;
		}
		return false;
	}

	public void Setup(Character c)
	{
		c.uniqueID = id;
		speedMax = baseSpeedMax;
		speedMin = baseSpeedMin;
		attackFrequency = baseAttackFrequency;
		if (c.ownerId != 0)
		{
			c.resourceDrops.amountDropped.max = resourceDropMax;
			c.resourceDrops.amountDropped.min = resourceDropMin;
			c.resourceDrops.guaranteedCoinsAward = award;
			if (CustomWaveConfig.IsCustomWaveActive && WeakGlobalMonoBehavior<InGameImpl>.Exists && WeakGlobalMonoBehavior<InGameImpl>.Instance != null)
			{
				if (WeakGlobalMonoBehavior<InGameImpl>.Instance.HasEnemyHasteCharm() && c.acceptsBuffs)
				{
					CharmSchema enemyHaste = Singleton<CharmsDatabase>.Instance[WeakGlobalMonoBehavior<InGameImpl>.Instance.activeEnemyCharm];
					if (enemyHaste != null && enemyHaste.multiplier > 0f)
					{
						c.buffIcon.Show("Assets/Game/Resources/FX/SpeedIcon.prefab");
						attackFrequency /= enemyHaste.multiplier;
						speedMax *= enemyHaste.multiplier;
						speedMin *= enemyHaste.multiplier;
					}
				}
				if (WeakGlobalMonoBehavior<InGameImpl>.Instance.HasEnemyPowerCharm())
				{
					CharmSchema enemyPower = Singleton<CharmsDatabase>.Instance[WeakGlobalMonoBehavior<InGameImpl>.Instance.activeEnemyCharm];
					if (enemyPower != null)
					{
						c.criticalChance = enemyPower.criticalChance;
						c.criticalMultiplier = enemyPower.multiplier;
					}
				}
			}
		}
		else if (WeakGlobalMonoBehavior<InGameImpl>.Instance.HasHasteCharm() && c.acceptsBuffs)
		{
			c.buffIcon.Show("Assets/Game/Resources/FX/SpeedIcon.prefab");
			float multiplier = Singleton<CharmsDatabase>.Instance[WeakGlobalMonoBehavior<InGameImpl>.Instance.activeCharm].multiplier;
			attackFrequency /= multiplier;
			speedMax *= multiplier;
			speedMin *= multiplier;
		}
		c.isUnique = unique;
		c.meleeAttackFrequency = attackFrequency;
		c.bowAttackFrequency = attackFrequency;
		c.meleeAttackRange = swordAttackRange;
		c.bowAttackRange = bowAttackRange;
		c.bowProjectile = GetProjectileForCurrentMode(c, projectile);
		c.meleeDamage = meleeDamage;
		c.bowDamage = bowDamage;
		c.knockbackPower = knockbackPower;
		c.knockbackResistance = knockbackResistance;
		c.isFlying = isFlying;
		c.canMeleeFliers = canMeleeFliers;
		c.canMeleeProjectiles = canMeleeProjectiles;
		c.autoHealthRecovery = autoHealthRecovery;
		if (criticalChance > 0f)
		{
			c.criticalChance = criticalChance;
		}
		if (criticalMultiplier > 0f)
		{
			c.criticalMultiplier = criticalMultiplier;
		}
		c.exploseOnMelee = exploseOnMelee;
		c.enemyIgnoresMe = enemyIgnoresMe;
		c.meleeFreeze = meleeFreeze;
		c.controller.speed = UnityEngine.Random.value * (speedMax - speedMin) + speedMin;
		c.meleeWeaponIsABlade = bladedWeapon;
		c.spawnFriendID = spawnFriendID;
		c.maxHealth = health;
		c.health = health;
		c.damageBuffPercent = damageBuffPercent;
		c.canBuffFunc = canBuffFunc;
		c.upgradeAlliesFrom = upgradeAlliesFrom;
		c.upgradeAlliesTo = upgradeAlliesTo;
		c.isGateRusher = GetGateRusherForCharacter(c);
		c.isBoss = isBoss;
		c.dotInfo = dotInfo;
		c.isMount = isMount;
		c.isMounted = isMounted;
		c.leadershipCostModifierBuff = leadershipCostModifierBuff;
		c.AssignCharData(this);
	}

	private string GetProjectileForCurrentMode(Character c, string projectileType)
	{
		if (c == null)
		{
			return projectileType;
		}
		if (ModeAvailabilityRules.IsMultiplayerContext() && c is Helper)
		{
			if (IsMultiplayerClassicPriestHealer(projectileType))
			{
				return "HealBolt";
			}
			if (IsMultiplayerZombieOnibabaHealer(projectileType))
			{
				return "EvilHealBolt";
			}
		}
		if (!ModeAvailabilityRules.IsZombieSinglePlayerContext())
		{
			return projectileType;
		}
		if (string.Equals(projectileType, "HealBolt", StringComparison.OrdinalIgnoreCase))
		{
			return (c.ownerId != 0) ? "HealBolt" : "EvilHealBolt";
		}
		if (string.Equals(projectileType, "EvilHealBolt", StringComparison.OrdinalIgnoreCase))
		{
			return (c.ownerId != 0) ? "HealBolt" : "EvilHealBolt";
		}
		return projectileType;
	}

	private bool IsMultiplayerClassicPriestHealer(string projectileType)
	{
		return IsHealProjectile(projectileType) && !usesZombieHelperTable && string.Equals(id, "Priest", StringComparison.OrdinalIgnoreCase);
	}

	private bool IsMultiplayerZombieOnibabaHealer(string projectileType)
	{
		return IsHealProjectile(projectileType) && usesZombieHelperTable && string.Equals(id, "onibaba", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsHealProjectile(string projectileType)
	{
		return string.Equals(projectileType, "HealBolt", StringComparison.OrdinalIgnoreCase) || string.Equals(projectileType, "EvilHealBolt", StringComparison.OrdinalIgnoreCase);
	}

	private bool GetGateRusherForCharacter(Character c)
	{
		if (c != null && isEnemy && string.Equals(id, "jurogumo_baby", StringComparison.OrdinalIgnoreCase) && Singleton<Profile>.Exists && Singleton<Profile>.Instance.inMultiplayerWave)
		{
			return !c.LeftToRight;
		}
		return gateRusher;
	}

	public void PreloadPrefab()
	{
	}

	internal static GameObject ResolveHelperMeleeWeapon(HelperSchema data, HelperLevelSchema helperLevelSchema)
	{
		GameObject gameObject = helperLevelSchema.meleeWeaponPrefab;
		string text = helperLevelSchema.MeleeWeaponPrefabPath;
		if (string.IsNullOrEmpty(text) && !DataBundleRecordTable.IsNullOrEmpty(data.levels))
		{
			text = DataBundleRuntime.Instance.GetValue<string>(typeof(HelperLevelSchema), data.levels.RecordTable, helperLevelSchema.id, "meleeWeaponPrefab", true);
		}
		if (gameObject == null && !string.IsNullOrEmpty(text))
		{
			SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource(text, 1);
			if (cachedResource == null && text.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase))
			{
				string path = text.Substring(0, text.Length - 4) + ".prefab";
				cachedResource = ResourceCache.GetCachedResource(path, 1);
			}
			if (cachedResource != null)
			{
				gameObject = cachedResource.Resource as GameObject;
			}
		}
		return gameObject != null ? gameObject : data.meleeWeaponPrefab;
	}

	private void Load(HelperSchema data, int level)
	{
		helperLevel = Mathf.Max(1, level);
		if (!string.IsNullOrEmpty(data.monsterEnemyId) && Singleton<EnemiesDatabase>.Exists && Singleton<EnemiesDatabase>.Instance[data.monsterEnemyId] != null)
		{
			Load(Singleton<EnemiesDatabase>.Instance[data.monsterEnemyId]);
			id = data.id;
			displayName = data.displayName;
			HUDIcon = data.TryGetHUDIcon();
			championIcon = null;
			leadershipCost = new Leadership.LeadershipCost(data.resourcesCost);
			currentCooldown = data.cooldownTimer;
			totalCooldown = data.cooldownTimer;
			isEnemy = true;
			return;
		}
		HelperLevelSchema level2 = data.GetLevel(level);
		HelperLevelSchema helperLevelSchema = data.ResolveVisualLevelData(level);
		if (helperLevelSchema == null)
		{
			helperLevelSchema = level2;
		}
		DataBundleRecordKey resourceKey = (DataBundleRecordKey.IsNullOrEmpty(helperLevelSchema.resources) ? data.resources : helperLevelSchema.resources);

		id = data.id;
		displayName = (DataBundleRecordKey.IsNullOrEmpty(helperLevelSchema.displayName) ? data.displayName : helperLevelSchema.displayName);
		record = resourceKey;
		HUDIcon = data.TryGetHUDIcon(level);
		championIcon = data.TryGetChampionIcon();
		leadershipCost = new Leadership.LeadershipCost(data.resourcesCost);
		currentCooldown = data.cooldownTimer;
		health = level2.health;
		speedMin = (baseSpeedMin = level2.speedMin);
		speedMax = (baseSpeedMax = level2.speedMax);
		unique = data.unique;
		isFlying = data.flying;
		autoHealthRecovery = data.autoHealthRecovery;
		isMount = data.isMount;
		isMounted = data.isMounted;
		canMeleeFliers = data.canMeleeFliers;
		canMeleeProjectiles = data.canMeleeProjectiles;
		exploseOnMelee = data.exploseOnMelee;
		enemyIgnoresMe = data.enemyIgnoresMe;
		canBeEaten = data.canBeEaten;
		if (IsFullSizeOniHelper(data, resourceKey))
		{
			canBeEaten = false;
		}
		BuffSchema buffSchema = level2.buffSchema;
		if (buffSchema != null)
		{
			damageBuffPercent = ((!(level2.damageBuffPercent >= 0f)) ? buffSchema.damageBuffPercent : level2.damageBuffPercent);
			leadershipCostModifierBuff = buffSchema.leadershipCostModifier;
			canBuffFunc = buffSchema.CanBuff;
			canBuffFuncData = buffSchema.CanBuff;
		}
		meleeWeaponPrefab = ResolveHelperMeleeWeapon(data, helperLevelSchema);
		rangedWeaponPrefab = data.rangedWeaponPrefab;
		bladedWeapon = data.usesBladeWeapon;
		attackFrequency = (baseAttackFrequency = data.attackFrequency);
		if (level2.attackFrequency > 0f)
		{
			attackFrequency = (baseAttackFrequency = level2.attackFrequency);
		}
		knockbackPower = level2.knockbackPower;
		knockbackResistance = level2.knockbackResistance;
		meleeFreeze = level2.meleeFreeze;
		totalCooldown = data.cooldownTimer;
		swordAttackRange = level2.meleeRange;
		meleeDamage = level2.meleeDamage;
		bowAttackRange = level2.bowRange;
		bowDamage = level2.bowDamage;
		ApplyOniSmallVisualShapeStats(data, resourceKey, helperLevelSchema);
		blocksHeroMovement = data.blocksHeroMovement;
		isCharger = data.isCharger;
		usesZombieHelperTable = data.UsesZombieHelperTable();
		award = data.award;
		resourceDropMax = data.resourceDropMax;
		resourceDropMin = data.resourceDropMin;
		eatCooldown = data.eatCooldown;
		summonAchievementMask = data.summonIndex;
		if (!DataBundleRecordKey.IsNullOrEmpty(level2.projectile))
		{
			projectile = level2.projectile.Key;
		}
		ApplyOnmorakiVisualShapeStats(data, resourceKey, helperLevelSchema, level2);
		if (!DataBundleRecordKey.IsNullOrEmpty(level2.spawnFriendID))
		{
			spawnFriendID = level2.spawnFriendID.Key;
		}
		if (!DataBundleRecordKey.IsNullOrEmpty(data.lane))
		{
			lanePref = (CharactersManager.ELanePreference)(int)Enum.Parse(typeof(CharactersManager.ELanePreference), data.lane.Key);
		}
		if (!DataBundleRecordKey.IsNullOrEmpty(level2.upgradeAlliesFrom))
		{
			upgradeAlliesFrom = level2.upgradeAlliesFrom.Key;
		}
		if (!DataBundleRecordKey.IsNullOrEmpty(level2.upgradeAlliesTo))
		{
			upgradeAlliesTo = level2.upgradeAlliesTo.Key;
		}
	}

	private static bool IsFullSizeOniHelper(HelperSchema data, DataBundleRecordKey resourceKey)
	{
		return data != null && string.Equals(data.id, "onismall", StringComparison.OrdinalIgnoreCase) && !DataBundleRecordKey.IsNullOrEmpty(resourceKey) && string.Equals(resourceKey.Key, "Oni", StringComparison.OrdinalIgnoreCase);
	}

	private void ApplyOniSmallVisualShapeStats(HelperSchema data, DataBundleRecordKey resourceKey, HelperLevelSchema visualLevel)
	{
		if (data != null && visualLevel != null && string.Equals(data.id, "onismall", StringComparison.OrdinalIgnoreCase) && !DataBundleRecordKey.IsNullOrEmpty(resourceKey) && string.Equals(resourceKey.Key, "OniSmall", StringComparison.OrdinalIgnoreCase))
		{
			speedMin = (baseSpeedMin = visualLevel.speedMin);
			speedMax = (baseSpeedMax = visualLevel.speedMax);
			swordAttackRange = visualLevel.meleeRange;
			knockbackPower = visualLevel.knockbackPower;
			knockbackResistance = visualLevel.knockbackResistance;
		}
	}

	private void ApplyOnmorakiVisualShapeStats(HelperSchema data, DataBundleRecordKey resourceKey, HelperLevelSchema visualLevel, HelperLevelSchema statLevel)
	{
		if (data != null && visualLevel != null && statLevel != null && string.Equals(data.id, "onmoraki", StringComparison.OrdinalIgnoreCase) && !DataBundleRecordKey.IsNullOrEmpty(resourceKey) && string.Equals(resourceKey.Key, "Onmoraki", StringComparison.OrdinalIgnoreCase))
		{
			speedMin = (baseSpeedMin = visualLevel.speedMin);
			speedMax = (baseSpeedMax = visualLevel.speedMax);
			swordAttackRange = visualLevel.meleeRange;
			bowAttackRange = visualLevel.bowRange;
			attackFrequency = (baseAttackFrequency = visualLevel.attackFrequency);
			meleeDamage = 0f;
			bowDamage = ((statLevel.bowDamage <= 0) ? statLevel.meleeDamage : statLevel.bowDamage);
			knockbackPower = visualLevel.knockbackPower;
			knockbackResistance = visualLevel.knockbackResistance;
			projectile = "Onmoraki_fire";
		}
	}

	private void Load(EnemySchema data)
	{
		id = data.id;
		displayName = data.displayName;
		record = data.resources;
		if (!string.IsNullOrEmpty(data.enemyHeroId))
		{
			enemyHeroId = data.enemyHeroId;
			usesHeroModelFacing = true;
			if (Singleton<HeroesDatabase>.Exists && Singleton<HeroesDatabase>.Instance[data.enemyHeroId] != null)
			{
				HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance[data.enemyHeroId];
				if (heroSchema.MeleeWeapon != null && heroSchema.MeleeWeapon.isDualWield)
				{
					isDualWieldMelee = true;
				}
			}
		}
		else if (!string.IsNullOrEmpty(data.enemyAllyId))
		{
			enemyAllyId = data.enemyAllyId;
			helperLevel = Mathf.Max(1, Singleton<Profile>.Instance.GetHelperLevel(enemyAllyId));
			usesHeroModelFacing = true;
		}
		health = data.health;
		speedMin = (baseSpeedMin = data.speedMin);
		speedMax = (baseSpeedMax = data.speedMax);
		gateRusher = data.gateRusher;
		isBoss = data.boss;
		isFlying = data.flying;
		canMeleeFliers = data.canMeleeFliers;
		canMeleeProjectiles = data.canMeleeProjectiles;
		exploseOnMelee = data.exploseOnMelee;
		enemyIgnoresMe = data.enemyIgnoresMe;
		canBeEaten = data.canBeEaten;
		damageBuffPercent = data.damageBuffPercent;
		meleeWeaponPrefab = data.meleeWeaponPrefab;
		rangedWeaponPrefab = data.rangedWeaponPrefab;
		bladedWeapon = data.usesBladeWeapon;
		attackFrequency = (baseAttackFrequency = data.attackFrequency);
		knockbackPower = data.knockbackPower;
		knockbackResistance = data.knockbackResistance;
		meleeFreeze = data.meleeFreeze;
		swordAttackRange = data.meleeRange;
		meleeDamage = data.meleeDamage;
		bowAttackRange = data.bowRange;
		bowDamage = data.bowDamage;
		blocksHeroMovement = data.blocksHeroMovement;
		resourceDropMax = data.resourceDropMax;
		resourceDropMin = data.resourceDropMin;
		award = data.award;
		eatCooldown = data.eatCooldown;
		autoHealthRecovery = data.customAutoHealthRecovery;
		if (!DataBundleRecordKey.IsNullOrEmpty(data.spawnOnDeath))
		{
			spawnOnDeathTypes = new List<string>(1);
			spawnOnDeathTypes.Add(data.spawnOnDeath.Key.ToString());
		}
		spawnOnDeathNum = data.spawnOnDeathCount;
		if (WeakGlobalInstance<WaveManager>.Instance != null)
		{
			DataBundleTableHandle<EnemySwapSchema> deathSwapData = WeakGlobalInstance<WaveManager>.Instance.GetDeathSwapData();
			EnemySwapSchema[] data2 = deathSwapData.Data;
			EnemySwapSchema[] array = data2;
			EnemySwapSchema[] array2 = array;
			foreach (EnemySwapSchema enemySwapSchema in array2)
			{
				string text = enemySwapSchema.swapFrom.Key.ToString();
				if (text == id)
				{
					if (spawnOnDeathTypes == null)
					{
						spawnOnDeathTypes = new List<string>(1);
					}
					spawnOnDeathTypes.Add(enemySwapSchema.swapTo.Key.ToString());
				}
			}
		}
		if (!DataBundleRecordKey.IsNullOrEmpty(data.projectile))
		{
			projectile = data.projectile.Key;
		}
		if (!DataBundleRecordKey.IsNullOrEmpty(data.lane))
		{
			lanePref = (CharactersManager.ELanePreference)(int)Enum.Parse(typeof(CharactersManager.ELanePreference), data.lane.Key);
		}
		isEnemy = true;
	}
}
