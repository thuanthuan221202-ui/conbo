using UnityEngine;

[DataBundleClass(Category = "Design")]
public class EnemySchema
{
	internal EnemySchema CreateImpBoss()
	{
		EnemySchema bossCopy = (EnemySchema)MemberwiseClone();
		bossCopy.id = BossRoomActor.BossId;
		// Both weapon swings reach about two lane units at the contact frame.
		bossCopy.meleeRange = 1.85f;
		bossCopy.eatCooldown = 0f;
		return bossCopy;
	}

	[DataBundleKey]
	public string id;

	[DataBundleSchemaFilter(typeof(TaggedString), false)]
	[DataBundleRecordTableFilter("LocalizedStrings")]
	public DataBundleRecordKey displayName;

	[DataBundleSchemaFilter(typeof(CharacterSchema), false)]
	public DataBundleRecordKey resources;

	[DataBundleField(StaticResource = true, Group = (DataBundleResourceGroup.InGame | DataBundleResourceGroup.Preview))]
	public GameObject rangedWeaponPrefab;

	[DataBundleField(StaticResource = true, Group = (DataBundleResourceGroup.InGame | DataBundleResourceGroup.Preview))]
	public GameObject meleeWeaponPrefab;

	[DataBundleSchemaFilter(typeof(DynamicEnum), false)]
	[DataBundleRecordTableFilter("Projectile")]
	public DataBundleRecordKey projectile;

	public int health;

	public float speedMin;

	public float speedMax;

	public float meleeRange;

	public float bowRange;

	public int meleeDamage;

	public int bowDamage;

	public float attackFrequency;

	public int knockbackPower;

	public int knockbackResistance;

	public float damageBuffPercent;

	public float meleeFreeze;

	public float eatCooldown;

	public int award;

	public int resourceDropMin;

	public int resourceDropMax;

	public int previewPriority;

	public bool usesBladeWeapon;

	public bool boss;

	public bool flying;

	public bool canMeleeFliers;

	public bool canMeleeProjectiles;

	public bool canBeEaten;

	public bool exploseOnMelee;

	public bool enemyIgnoresMe;

	public bool gateRusher;

	public bool blocksHeroMovement;

	public float previewScale;

	public string enemyHeroId { get; set; }

	public string enemyAllyId { get; set; }

	public bool enemyAllyFromRising { get; set; }

	public float customAutoHealthRecovery { get; set; }

	public float customCriticalChance { get; set; }

	public float customCriticalMultiplier { get; set; }

	public DOTInfo customDotInfo { get; set; }

	[DataBundleSchemaFilter(typeof(DynamicEnum), false)]
	[DataBundleRecordTableFilter("Lane")]
	public DataBundleRecordKey lane;

	[DataBundleSchemaFilter(typeof(EnemySchema), false)]
	public DataBundleRecordKey spawnOnDeath;

	public int spawnOnDeathCount;

	[DataBundleSchemaFilter(typeof(TaggedString), false)]
	[DataBundleRecordTableFilter("LocalizedStrings")]
	public DataBundleRecordKey specialsDesc;
}
