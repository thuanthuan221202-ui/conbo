using UnityEngine;

[DataBundleClass(Category = "Design")]
public class HelperLevelSchema
{
	[DataBundleKey]
	public string id;

	[DataBundleRecordTableFilter("LocalizedStrings")]
	[DataBundleSchemaFilter(typeof(TaggedString), false)]
	public DataBundleRecordKey displayName;

	public string cost;

	public int health;

	public float speedMin;

	public float speedMax;

	public float meleeRange;

	public float bowRange;

	public int meleeDamage;

	public int bowDamage;

	public float damageBuffPercent = -1f;

	public float attackFrequency = -1f;

	public int knockbackPower;

	public int knockbackResistance;

	public float meleeFreeze;

	[DataBundleField(StaticResource = true, Group = (DataBundleResourceGroup.FrontEnd | DataBundleResourceGroup.Preview))]
	public Texture2D HUDIcon;

	[DataBundleField(StaticResource = true, Group = (DataBundleResourceGroup.InGame | DataBundleResourceGroup.Preview))]
	public GameObject meleeWeaponPrefab;

	[DataBundleRecordTableFilter("Character")]
	[DataBundleSchemaFilter(typeof(CharacterSchema), false, DontFollowRecordLink = true)]
	public DataBundleRecordKey resources;

	[DataBundleSchemaFilter(typeof(DynamicEnum), false)]
	[DataBundleRecordTableFilter("Projectile")]
	public DataBundleRecordKey projectile;

	[DataBundleSchemaFilter(typeof(HelperSchema), false)]
	public DataBundleRecordKey upgradeAlliesFrom;

	[DataBundleSchemaFilter(typeof(HelperSchema), false)]
	public DataBundleRecordKey upgradeAlliesTo;

	[DataBundleSchemaFilter(typeof(HelperSchema), false)]
	public DataBundleRecordKey spawnFriendID;

	[DataBundleRecordTableFilter("LocalizedStrings")]
	[DataBundleSchemaFilter(typeof(TaggedString), false)]
	public DataBundleRecordKey specialUnlockText;

	[DataBundleSchemaFilter(typeof(BuffSchema), false)]
	public DataBundleRecordKey buffRecordKey;

	public string IconPath { get; private set; }

	public string MeleeWeaponPrefabPath { get; private set; }

	public BuffSchema buffSchema { get; private set; }

	public void Initialize(string tableName)
	{
		IconPath = DataBundleRuntime.Instance.GetValue<string>(typeof(HelperLevelSchema), tableName, id, "HUDIcon", true);
		MeleeWeaponPrefabPath = DataBundleRuntime.Instance.GetValue<string>(typeof(HelperLevelSchema), tableName, id, "meleeWeaponPrefab", true);
		if (!string.IsNullOrEmpty(buffRecordKey.Key))
		{
			buffSchema = DataBundleRuntime.Instance.InitializeRecord<BuffSchema>(buffRecordKey);
		}
	}
}
