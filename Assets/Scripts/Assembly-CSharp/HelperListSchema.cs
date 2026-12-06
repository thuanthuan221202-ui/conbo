using System;
using System.Collections.Generic;
using UnityEngine;

[DataBundleClass(Category = "Design")]
public class HelperListSchema
{
	private const string kFriendshipCharmHelpersTable = "FriendshipCharmHelpers";

	private const string kZombieFriendshipCharmHelpersTable = "FriendshipCharmHelpers_ZM";

	private const string kZombieHelpersTable = "Helpers_Zombie";

	private static readonly string[] kFallbackFriendshipCharmHelperIds = new string[8] { "CharmAssassin", "CharmFarmer", "CharmNobunaga", "CharmPanzer", "CharmSamurai", "CharmSpearman", "CharmTakeda", "Charm_Blind_Swordsman" };

	private static readonly string[] kFallbackZombieFriendshipCharmHelperIds = new string[3] { "CrawlingTorso_Charm", "Oni_Charm", "UndeadShogun_Charm" };

	[DataBundleKey(Schema = typeof(HelperSchema))]
	public DataBundleRecordKey ability;

	public static HelperListSchema Initialize(DataBundleRecordKey record)
	{
		return DataBundleUtils.InitializeRecord<HelperListSchema>(record);
	}

	public static List<DataBundleRecordKey> GetFriendshipCharmHelpers()
	{
		return GetFriendshipCharmHelpers(false);
	}

	public static List<DataBundleRecordKey> GetFriendshipCharmHelpers(bool useZombieMode)
	{
		List<DataBundleRecordKey> list = new List<DataBundleRecordKey>();
		HashSet<string> helperKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string table = (useZombieMode ? "FriendshipCharmHelpers_ZM" : "FriendshipCharmHelpers");
		string table2 = (useZombieMode ? "Helpers_Zombie" : "Helpers");
		string[] array = (useZombieMode ? kFallbackZombieFriendshipCharmHelperIds : kFallbackFriendshipCharmHelperIds);
		DataBundleRecordTable dataBundleRecordTable = new DataBundleRecordTable(table);
		HelperListSchema[] array2 = dataBundleRecordTable.InitializeRecords<HelperListSchema>();
		if (array2 != null)
		{
			HelperListSchema[] array3 = array2;
			HelperListSchema[] array4 = array3;
			foreach (HelperListSchema helperListSchema in array4)
			{
				AddHelperIfMissing(list, helperKeys, (helperListSchema == null) ? null : helperListSchema.ability);
			}
		}
		string[] array5 = array;
		string[] array6 = array5;
		foreach (string key in array6)
		{
			AddHelperIfMissing(list, helperKeys, new DataBundleRecordKey(table2, key));
		}
		return list;
	}

	public static string PickRandomFriendshipCharmHelperId()
	{
		return PickRandomFriendshipCharmHelperId(false);
	}

	public static string PickRandomFriendshipCharmHelperId(bool useZombieMode)
	{
		List<DataBundleRecordKey> friendshipCharmHelpers = GetFriendshipCharmHelpers(useZombieMode);
		if (friendshipCharmHelpers.Count == 0)
		{
			return string.Empty;
		}
		return DataBundleRuntime.RecordKey(friendshipCharmHelpers[UnityEngine.Random.Range(0, friendshipCharmHelpers.Count)]);
	}

	private static void AddHelperIfMissing(List<DataBundleRecordKey> helpers, HashSet<string> helperKeys, DataBundleRecordKey helper)
	{
		if (helpers != null && helperKeys != null && !DataBundleRecordKey.IsNullOrEmpty(helper))
		{
			string text = helper.ToString();
			if (!string.IsNullOrEmpty(text) && helperKeys.Add(text))
			{
				helpers.Add(new DataBundleRecordKey(text));
			}
		}
	}
}
