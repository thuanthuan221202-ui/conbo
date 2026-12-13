using UnityEngine;

[DataBundleClass(Category = "Design")]
public class AbilitySchema
{
	[DataBundleKey]
	public string id;

	[DataBundleField(StaticResource = true)]
	public GameObject prefab;

	[DataBundleField(StaticResource = true)]
	public GameObject rightToLeftPrefab;

	[DataBundleField(StaticResource = true)]
	public GameObject prop;

	[DataBundleField(StaticResource = true)]
	public GameObject activateFX;

	[DataBundleField(StaticResource = true)]
	public GameObject resultFX;

	[DataBundleRecordTableFilter("LocalizedStrings")]
	[DataBundleSchemaFilter(typeof(TaggedString), false)]
	public DataBundleRecordKey displayName;

	[DataBundleSchemaFilter(typeof(TaggedString), false)]
	[DataBundleRecordTableFilter("LocalizedStrings")]
	public DataBundleRecordKey description;

	[DataBundleField(StaticResource = true, Group = DataBundleResourceGroup.All)]
	public Texture2D icon;

	[DataBundleField(StaticResource = true, Group = DataBundleResourceGroup.All)]
	public Texture2D iconNoText;

	[DataBundleField]
	public float cooldown;

	[DataBundleField]
	public float AIMinRange;

	[DataBundleField]
	public float AIMaxRange;

	[DataBundleField]
	public float levelToUnlock;

	[DataBundleField]
	public string animName;

	[DataBundleField]
	public float spawnOffsetHorizontal;

	[DataBundleField]
	public float spawnOffsetVertical;

	[DataBundleField]
	public float infiniteUpgradeMagnitude;

	[DataBundleField]
	public float infiniteUpgradeCostCoins;

	[DataBundleField]
	public float infiniteUpgradeCostGems;

	[DataBundleSchemaFilter(typeof(USoundThemeSetSchema), false)]
	public DataBundleRecordKey soundTheme;

	[DataBundleRecordTableFilter("SoundThemeEnum")]
	[DataBundleSchemaFilter(typeof(DynamicEnum), false)]
	public DataBundleRecordKey soundEvent;

	[DataBundleSchemaFilter(typeof(AbilityLevelSchema), false)]
	public DataBundleRecordTable abilityLevelData;

	[DataBundleSchemaFilter(typeof(HeroSchema), false)]
	public DataBundleRecordKey exclusiveHero;

	[DataBundleSchemaFilter(typeof(AchievementSchema), false)]
	public DataBundleRecordKey upgradeAchievement;

	public int defenseRating;

	public AbilityLevelSchema[] levelData { get; private set; }

	public DynamicEnum SoundEvent { get; private set; }

	public string IconPath { get; private set; }

	public bool EquipLocked
	{
		get
		{
			return Singleton<Profile>.Instance.GetAbilityLevel(id) == 0;
		}
	}

	public static AbilitySchema Initialize(DataBundleRecordKey record)
	{
		AbilitySchema abilitySchema = DataBundleUtils.InitializeRecord<AbilitySchema>(record);
		if (abilitySchema != null)
		{
			abilitySchema.Initialize(record.Table);
		}
		return abilitySchema;
	}

	public void Initialize(string tableName)
	{
		if (!DataBundleRecordTable.IsNullOrEmpty(abilityLevelData))
		{
			levelData = abilityLevelData.InitializeRecords<AbilityLevelSchema>();
		}
		SoundEvent = soundEvent.InitializeRecord<DynamicEnum>();
		IconPath = LocalizedTextureSchema.GetLocalizedPath("Icons", DataBundleRuntime.Instance.GetValue<string>(typeof(AbilitySchema), tableName, id, "icon", true));
	}

	internal static AbilitySchema CreatePixelSpell(string spell, AbilitySchema template)
	{
		bool cavalry = spell == PixelSpell.Cavalry;
		Texture2D icon = PixelSpell.CreateIcon(cavalry);
		return new AbilitySchema
		{
			exclusiveHero = new DataBundleRecordKey(),
			id = spell, icon = icon, iconNoText = icon,
			cooldown = 18f, AIMaxRange = 6f, animName = string.Empty,
			levelData = (AbilityLevelSchema[])template.levelData.Clone(),
			infiniteUpgradeCostCoins = template.infiniteUpgradeCostCoins,
			infiniteUpgradeCostGems = template.infiniteUpgradeCostGems,
			infiniteUpgradeMagnitude = template.infiniteUpgradeMagnitude
		};
	}

	public AbilitySchema ShallowCopy()
	{
		return (AbilitySchema)MemberwiseClone();
	}

	public float Extrapolate(int abLevel, LevelValueAccessor accessor)
	{
		abLevel = Mathf.Max(0, abLevel - 1);
		int num = levelData.Length - 1;
		if (abLevel <= num)
		{
			return accessor(levelData[abLevel]);
		}
		return InfiniteUpgrades.Extrapolate(accessor(levelData[num]), infiniteUpgradeMagnitude, abLevel - num);
	}
}
