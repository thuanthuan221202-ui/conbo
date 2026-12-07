using UnityEngine;

[DataBundleClass(Category = "Design", Comment = "Consumables")]
public class PotionSchema
{
	private const string kZombieInventorySuffix = "_ZM";

	private const string kSushiZombieIconPath = "UI/Textures/DynamicIcons/Consumables/Rotten_Sushi";

	private const string kSushiBigZombieIconPath = "UI/Textures/DynamicIcons/Consumables/Rotten_Sushi2";

	private const string kTeaZombieIconPath = "UI/Textures/DynamicIcons/Consumables/Grave";

	private const string kTeaBigZombieIconPath = "UI/Textures/DynamicIcons/Consumables/Grave2";

	private const string kReviveZombieIconPath = "UI/Textures/DynamicIcons/Consumables/Zombie_Revive";

	private static readonly DataBundleRecordKey kZombieHealthPotionNameBasic = new DataBundleRecordKey("LocalizedStrings", "potion_z_healsmall_name");

	private static readonly DataBundleRecordKey kZombieHealthPotionDescBasic = new DataBundleRecordKey("LocalizedStrings", "potion_z_healsmall_desc");

	private static readonly DataBundleRecordKey kZombieHealthPotionNameUpgraded = new DataBundleRecordKey("LocalizedStrings", "potion_z_healbig_name");

	private static readonly DataBundleRecordKey kZombieHealthPotionDescUpgraded = new DataBundleRecordKey("LocalizedStrings", "potion_z_healbig_desc");

	private static readonly DataBundleRecordKey kZombieLeadershipPotionNameBasic = new DataBundleRecordKey("LocalizedStrings", "potion_z_leadersmall_name");

	private static readonly DataBundleRecordKey kZombieLeadershipPotionDescBasic = new DataBundleRecordKey("LocalizedStrings", "potion_z_leadersmall_desc");

	private static readonly DataBundleRecordKey kZombieLeadershipPotionNameUpgraded = new DataBundleRecordKey("LocalizedStrings", "potion_z_leaderbig_name");

	private static readonly DataBundleRecordKey kZombieLeadershipPotionDescUpgraded = new DataBundleRecordKey("LocalizedStrings", "potion_z_leaderbig_desc");

	private static readonly DataBundleRecordKey kZombieRevivePotionName = new DataBundleRecordKey("LocalizedStrings", "potion_z_revive_name");

	private static readonly DataBundleRecordKey kZombieRevivePotionDesc = new DataBundleRecordKey("LocalizedStrings", "potion_z_revive_desc");

	[DataBundleKey]
	public string id;

	[DataBundleField(StaticResource = true)]
	public AudioClip pressedSound;

	[DataBundleSchemaFilter(typeof(DynamicEnum), false)]
	[DataBundleRecordTableFilter("PlayMode")]
	public DataBundleRecordKey playmode;

	public bool gameHud;

	public int amount;

	public string cost;

	public int storePack;

	public string storePackCost;

	[DataBundleSchemaFilter(typeof(TaggedString), false)]
	public DataBundleRecordKey storeDescBasic;

	[DataBundleSchemaFilter(typeof(TaggedString), false)]
	public DataBundleRecordKey displayNameBasic;

	[DataBundleSchemaFilter(typeof(TaggedString), false)]
	public DataBundleRecordKey storeDescUpgraded;

	[DataBundleSchemaFilter(typeof(TaggedString), false)]
	public DataBundleRecordKey displayNameUpgraded;

	[DataBundleField(StaticResource = true, Group = DataBundleResourceGroup.All)]
	public Texture2D iconBasic;

	[DataBundleField(StaticResource = true, Group = DataBundleResourceGroup.All)]
	public Texture2D iconUpgraded;

	public string heal;

	public float leadership;

	private string iconPathBasic;

	private string iconPathUpgraded;

	public string iconType
	{
		get
		{
			string result = "iconBasic";
			switch (id)
			{
			case "healthPotion":
				if (Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Sushi") > 0)
				{
					result = "iconUpgraded";
				}
				break;
			case "leadershipPotion":
				if (Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Tea") > 0)
				{
					result = "iconUpgraded";
				}
				break;
			}
			return result;
		}
	}

	public Texture2D icon
	{
		get
		{
			return GetIcon(ModeAvailabilityRules.IsZombiePotionThemeContext());
		}
	}

	public DataBundleRecordKey storeDesc
	{
		get
		{
			return GetStoreDesc(ModeAvailabilityRules.IsZombiePotionThemeContext());
		}
	}

	public DataBundleRecordKey displayName
	{
		get
		{
			return GetDisplayName(ModeAvailabilityRules.IsZombiePotionThemeContext());
		}
	}

	public string IconPath
	{
		get
		{
			return GetIconPath(ModeAvailabilityRules.IsZombiePotionThemeContext());
		}
	}

	public void Initialize(string tableName)
	{
		iconPathBasic = DataBundleRuntime.Instance.GetValue<string>(typeof(PotionSchema), tableName, id, "iconBasic", true);
		iconPathUpgraded = DataBundleRuntime.Instance.GetValue<string>(typeof(PotionSchema), tableName, id, "iconUpgraded", true);
	}

	public static string GetInventoryID(string id, bool useZombieTheme)
	{
		if (useZombieTheme && id != "revivePotion" && SupportsZombieInventory(id))
		{
			return id + "_ZM";
		}
		return id;
	}

	public static string GetBasePotionID(string id)
	{
		if (IsZombieInventoryID(id))
		{
			return id.Substring(0, id.Length - "_ZM".Length);
		}
		return id;
	}

	public static bool IsZombieInventoryID(string id)
	{
		if (string.IsNullOrEmpty(id) || id.Length <= "_ZM".Length)
		{
			return false;
		}
		string text = id.Substring(id.Length - "_ZM".Length);
		if (text != "_ZM")
		{
			return false;
		}
		return SupportsZombieInventory(id.Substring(0, id.Length - "_ZM".Length));
	}

	private static bool SupportsZombieInventory(string id)
	{
		return id == "healthPotion" || id == "leadershipPotion" || id == "revivePotion";
	}

	public Texture2D GetIcon(bool useZombieTheme)
	{
		Texture2D zombieModeIcon = GetZombieModeIcon(useZombieTheme);
		if (zombieModeIcon != null)
		{
			return zombieModeIcon;
		}
		if (iconType == "iconBasic")
		{
			return iconBasic;
		}
		return iconUpgraded;
	}

	public DataBundleRecordKey GetStoreDesc(bool useZombieTheme)
	{
		DataBundleRecordKey zombieModeStoreDesc = GetZombieModeStoreDesc(useZombieTheme);
		if (!DataBundleRecordKey.IsNullOrEmpty(zombieModeStoreDesc))
		{
			return zombieModeStoreDesc;
		}
		if (iconType == "iconBasic")
		{
			return storeDescBasic;
		}
		return storeDescUpgraded;
	}

	public DataBundleRecordKey GetDisplayName(bool useZombieTheme)
	{
		DataBundleRecordKey zombieModeDisplayName = GetZombieModeDisplayName(useZombieTheme);
		if (!DataBundleRecordKey.IsNullOrEmpty(zombieModeDisplayName))
		{
			return zombieModeDisplayName;
		}
		if (iconType == "iconBasic")
		{
			return displayNameBasic;
		}
		return displayNameUpgraded;
	}

	public string GetIconPath(bool useZombieTheme)
	{
		string zombieModeIconPath = GetZombieModeIconPath(useZombieTheme);
		if (!string.IsNullOrEmpty(zombieModeIconPath))
		{
			return zombieModeIconPath;
		}
		if (iconType == "iconBasic")
		{
			return iconPathBasic;
		}
		return iconPathUpgraded;
	}

	private Texture2D GetZombieModeIcon(bool useZombieTheme)
	{
		string zombieModeIconPath = GetZombieModeIconPath(useZombieTheme);
		if (string.IsNullOrEmpty(zombieModeIconPath))
		{
			return null;
		}
		return SharedResourceLoader.LoadAsset(zombieModeIconPath).Resource as Texture2D;
	}

	private string GetZombieModeIconPath(bool useZombieTheme)
	{
		if (!useZombieTheme)
		{
			return null;
		}
		switch (id)
		{
		case "healthPotion":
			if (iconType == "iconBasic")
			{
				return "UI/Textures/DynamicIcons/Consumables/Rotten_Sushi";
			}
			return "UI/Textures/DynamicIcons/Consumables/Rotten_Sushi2";
		case "leadershipPotion":
			if (iconType == "iconBasic")
			{
				return "UI/Textures/DynamicIcons/Consumables/Grave";
			}
			return "UI/Textures/DynamicIcons/Consumables/Grave2";
		case "revivePotion":
			return "UI/Textures/DynamicIcons/Consumables/Zombie_Revive";
		default:
			return null;
		}
	}

	private DataBundleRecordKey GetZombieModeDisplayName(bool useZombieTheme)
	{
		if (!useZombieTheme)
		{
			return null;
		}
		switch (id)
		{
		case "healthPotion":
			if (iconType == "iconBasic")
			{
				return kZombieHealthPotionNameBasic;
			}
			return kZombieHealthPotionNameUpgraded;
		case "leadershipPotion":
			if (iconType == "iconBasic")
			{
				return kZombieLeadershipPotionNameBasic;
			}
			return kZombieLeadershipPotionNameUpgraded;
		case "revivePotion":
			return kZombieRevivePotionName;
		default:
			return null;
		}
	}

	private DataBundleRecordKey GetZombieModeStoreDesc(bool useZombieTheme)
	{
		if (!useZombieTheme)
		{
			return null;
		}
		switch (id)
		{
		case "healthPotion":
			if (iconType == "iconBasic")
			{
				return kZombieHealthPotionDescBasic;
			}
			return kZombieHealthPotionDescUpgraded;
		case "leadershipPotion":
			if (iconType == "iconBasic")
			{
				return kZombieLeadershipPotionDescBasic;
			}
			return kZombieLeadershipPotionDescUpgraded;
		case "revivePotion":
			return kZombieRevivePotionDesc;
		default:
			return null;
		}
	}
}
