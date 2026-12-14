using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelpersDatabase : Singleton<HelpersDatabase>
{
	private class CharacterObjectRedirect
	{
		public GameObject[] gObj = new GameObject[2];

		public DataBundleRecordHandle<CharacterSchema>[] recordHandles = new DataBundleRecordHandle<CharacterSchema>[2];
	}

	private delegate bool ShouldSwap(int ownerID);

	private const string goldenHelperPrefix = "GoldenHelper.";

	private const string multiplayerRemovedZombieHelperId = "Amanojaku";

	public const string HeroicMountHelperId = "Mount_Balanced";

	internal static bool IsRisingPresentReward(string helperId)
	{
		return string.Equals(helperId, "jurogumo", StringComparison.OrdinalIgnoreCase)
			|| string.Equals(helperId, "komusou", StringComparison.OrdinalIgnoreCase)
			|| string.Equals(helperId, "shogun", StringComparison.OrdinalIgnoreCase)
			|| string.Equals(helperId, "ShutenDoji_Kin", StringComparison.OrdinalIgnoreCase);
	}

	public const string HeroBalancedId = "HeroBalanced";

	private DataBundleTableHandle<HelperSchema> mData;

	private DataBundleTableHandle<HelperSchema> mDefaultHelpersData;

	private DataBundleTableHandle<HelperSchema> mZombieHelpersData;

	private string[] mAllIDs;

	private HashSet<string> mDefaultIDs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private HelperSchema[] mDefaultHelpersCache;

	private HelperSchema[] mZombieHelpersCache;

	private string mZombieHelpersCacheTableName = string.Empty;

	private List<HelperSchema> mMonsterAllies;

	private bool mMonsterAlliesBuilt;

	private Dictionary<string, CharacterObjectRedirect> characterObjects = new Dictionary<string, CharacterObjectRedirect>();

	private DataBundleTableHandle<HelperSwapSchema> mMountedSwapData;

	public const string DefaultTableName = "Helpers";

	public static string UdamanTableName
	{
		get
		{
			if (!Singleton<PlayModesManager>.Exists)
			{
				return "Helpers";
			}
			return Singleton<PlayModesManager>.Instance.helpersTableName;
		}
	}

	public string[] allIDs
	{
		get
		{
			return GetHelperIDs(GetMultiplayerHelpers());
		}
	}

	public HelperSchema[] AllHelpers
	{
		get
		{
			return GetMultiplayerHelpers();
		}
	}

	public HelperSchema this[string id]
	{
		get
		{
			return SeekCurrentMode(id);
		}
	}

	public HelpersDatabase()
	{
		ResetCachedData();
	}

	public static string GoldenHelperID(string helperID)
	{
		return "GoldenHelper." + helperID;
	}

	public static bool IsGoldenHelperID(string id)
	{
		return id.StartsWith("GoldenHelper.");
	}

	public static string HelperIDFromGoldenHelperID(string goldenHelperID)
	{
		if (IsGoldenHelperID(goldenHelperID))
		{
			return goldenHelperID.Substring("GoldenHelper.".Length);
		}
		return goldenHelperID;
	}

	public void ResetCachedData()
	{
		if (DataBundleRuntime.Instance != null && DataBundleRuntime.Instance.Initialized)
		{
			mDefaultHelpersCache = null;
			mZombieHelpersCache = null;
			mZombieHelpersCacheTableName = string.Empty;
			mDefaultHelpersData = null;
			mZombieHelpersData = null;
			mMonsterAllies = null;
			mMonsterAlliesBuilt = false;
			characterObjects.Clear();
			string udamanTableName = UdamanTableName;
			mData = new DataBundleTableHandle<HelperSchema>(udamanTableName);
			HelperSchema[] data = mData.Data;
			HelperSchema[] array = data;
			foreach (HelperSchema helperSchema in array)
			{
				helperSchema.Initialize(udamanTableName);
			}
			CacheSimpleIDList();
			CacheDefaultIDList();
		}
	}

	public bool IsHelperAvailableForCurrentMode(HelperSchema helperSchema)
	{
		return helperSchema != null && IsHelperAvailableForCurrentMode(helperSchema.id);
	}

	public bool IsHelperAvailableForCurrentMode(string helperID)
	{
		return !string.IsNullOrEmpty(helperID) && SeekCurrentMode(helperID) != null;
	}

	public bool IsHelperAvailableForMultiplayer(string helperID)
	{
		return GetMultiplayerHelper(helperID) != null;
	}

	public bool IsHelperAvailableForMultiplayer(string helperID, string heroID)
	{
		return GetMultiplayerHelper(helperID, heroID) != null;
	}

	public bool IsHelperAllowedForMultiplayerHero(string helperID, string heroID)
	{
		if (IsRemovedZombieHelperFromMultiplayer(helperID))
		{
			return false;
		}
		return true;
	}

	public HelperSchema GetMultiplayerHelper(string helperID)
	{
		if (string.IsNullOrEmpty(helperID) || IsRemovedZombieHelperFromMultiplayer(helperID))
		{
			return null;
		}
		return SeekHelperById(GetMultiplayerHelpers(), helperID);
	}

	public HelperSchema GetMultiplayerHelper(string helperID, string heroID)
	{
		if (!IsHelperAllowedForMultiplayerHero(helperID, heroID))
		{
			return null;
		}
		return GetMultiplayerHelper(helperID);
	}

	public bool Contains(string id)
	{
		return SeekCurrentMode(id) != null;
	}

	public bool ContainsAnyMode(string id)
	{
		return SeekAnyMode(id) != null;
	}

	public HelperSchema GetAnyMode(string helperID)
	{
		return SeekAnyMode(helperID);
	}

	public HelperSchema[] GetClassicHelpers()
	{
		if (IsCurrentDataTable("Helpers"))
		{
			return mData.Data;
		}
		if (mDefaultHelpersCache == null)
		{
			mDefaultHelpersCache = LoadHelpersForTable("Helpers", ref mDefaultHelpersData);
		}
		return mDefaultHelpersCache;
	}

	public HelperSchema[] GetZombieOnlyHelpers()
	{
		HelperSchema[] zombieHelpersForLookup = GetZombieHelpersForLookup();
		if (zombieHelpersForLookup == null)
		{
			return new HelperSchema[0];
		}
		List<HelperSchema> list = new List<HelperSchema>();
		HelperSchema[] array = zombieHelpersForLookup;
		foreach (HelperSchema helperSchema in array)
		{
			if (helperSchema != null && !mDefaultIDs.Contains(helperSchema.id) && helperSchema.Levels != null && helperSchema.Levels.Length > 0 && helperSchema.summonIndex > 0)
			{
				list.Add(helperSchema);
			}
		}
		return list.ToArray();
	}

	public bool IsZombieHelper(string helperID)
	{
		if (string.IsNullOrEmpty(helperID))
		{
			return false;
		}
		return SeekHelperById(GetZombieHelpersForLookup(), helperID) != null;
	}

	private bool ContainsCurrentTable(string id)
	{
		if (mAllIDs == null)
		{
			return false;
		}
		string[] array = mAllIDs;
		string[] array2 = array;
		foreach (string strA in array2)
		{
			if (string.Compare(strA, id, true) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public int GetMaxLevel(string helperID)
	{
		HelperSchema helperSchema = SeekAnyMode(helperID);
		if (helperSchema != null)
		{
			if (helperSchema.Levels == null)
			{
				return 1;
			}
			return helperSchema.Levels.Length;
		}
		return -1;
	}

	public HelperLevelSchema GetHelperLevelData(HelperSchema data)
	{
		if (data == null)
		{
			return null;
		}
		string key = data.levelMatchOtherHelper.Key;
		int num = 0;
		num = ((key != string.Empty) ? Singleton<Profile>.Instance.GetHelperLevel(key) : Singleton<Profile>.Instance.GetHelperLevel(data.id));
		if (num == 0)
		{
			if (data.Levels != null && data.Levels.Length > 0)
			{
				return data.Levels[0];
			}
			return null;
		}
		return data.Levels[num - 1];
	}

	public int EnsureProperInitialHelperLevel(string helperID)
	{
		int num = Singleton<Profile>.Instance.GetHelperLevel(helperID);
		if (num == 0)
		{
			num++;
			Singleton<Profile>.Instance.SetHelperLevel(helperID, num);
			Singleton<Profile>.Instance.Save();
		}
		return num;
	}

	public void LoadFrontEndData()
	{
		mData.Load(DataBundleResourceGroup.FrontEnd, false, null);
	}

	private DataBundleRecordHandle<CharacterSchema> BuildCharacter(string newCharacterName, out GameObject newCharacterObject, string baseCharacterName)
	{
		return BuildCharacter(new DataBundleRecordKey(newCharacterName), out newCharacterObject, baseCharacterName);
	}

	private DataBundleRecordHandle<CharacterSchema> BuildCharacter(DataBundleRecordKey newCharacterKey, out GameObject newCharacterObject, string baseCharacterName)
	{
		DataBundleRecordHandle<CharacterSchema> dataBundleRecordHandle = new DataBundleRecordHandle<CharacterSchema>(newCharacterKey);
		if (dataBundleRecordHandle.Data != null)
		{
			dataBundleRecordHandle.Load(DataBundleResourceGroup.InGame, true, null);
			dataBundleRecordHandle.Data.Initialize("Character");
			newCharacterObject = CharacterSchema.Deserialize(dataBundleRecordHandle.Data);
			AddExtraAnims(baseCharacterName, newCharacterObject);
			newCharacterObject.SetActive(false);
		}
		else
		{
			dataBundleRecordHandle = null;
			newCharacterObject = null;
		}
		return dataBundleRecordHandle;
	}

	private int GetHelperLevelForOwner(HelperSchema helperSchema, string levelSourceHelperId, int ownerId)
	{
		string text = levelSourceHelperId;
		if (!DataBundleRecordKey.IsNullOrEmpty(helperSchema.levelMatchOtherHelper))
		{
			text = helperSchema.levelMatchOtherHelper.Key;
		}
		int b = ((ownerId == 1 && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null) ? Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.GetHelperLevel(text) : Singleton<Profile>.Instance.GetHelperLevel(text));
		return Mathf.Max(1, b);
	}

	private DataBundleRecordKey GetHelperResourcesForLevel(HelperSchema helperSchema, int level, bool useSelectedVisualForm)
	{
		HelperLevelSchema helperLevelSchema = (useSelectedVisualForm ? helperSchema.ResolveVisualLevelData(level) : helperSchema.GetLevel(level));
		if (helperLevelSchema != null && !DataBundleRecordKey.IsNullOrEmpty(helperLevelSchema.resources))
		{
			return helperLevelSchema.resources;
		}
		return helperSchema.resources;
	}

	private void AddCharacterObjects(string id, string upgradedFrom)
	{
		CharacterObjectRedirect value = null;
		if (characterObjects.TryGetValue(id, out value))
		{
			return;
		}
		value = new CharacterObjectRedirect();
		characterObjects[id] = value;
		DataBundleRecordHandle<CharacterSchema> dataBundleRecordHandle = null;
		GameObject newCharacterObject = null;
		HelperSchema helperSchema = SeekCurrentMode(id);
		string text = ((!string.IsNullOrEmpty(upgradedFrom)) ? upgradedFrom : id);
		HelperSchema helperSchema2 = this[text];
		bool flag = Singleton<Profile>.Instance.GetHelperLevel(text) > Helper.kPlatinumLevel;
		bool flag2 = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.GetHelperLevel(text) > Helper.kPlatinumLevel;
		bool flag3 = helperSchema2.isMount || helperSchema2.isMounted;
		bool flag4 = flag3 && Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Horse") > 0;
		if (helperSchema2.HasHorseNightmareVisualToggle())
		{
			flag4 = helperSchema2.UsesNightmareHorseVisualForm();
		}
		bool flag5 = flag3 && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.horsesCollected > 0;
		int helperLevelForOwner = GetHelperLevelForOwner(helperSchema, text, 0);
		DataBundleRecordKey helperResourcesForLevel = GetHelperResourcesForLevel(helperSchema, helperLevelForOwner, true);
		GameObject newCharacterObject2 = null;
		string newCharacterName = string.Concat(helperResourcesForLevel, flag ? "_Platinum" : string.Empty, flag4 ? "_Nightmare" : string.Empty);
		DataBundleRecordHandle<CharacterSchema> dataBundleRecordHandle2 = BuildCharacter(newCharacterName, out newCharacterObject2, helperResourcesForLevel.Key);
		if (newCharacterObject2 != null)
		{
			value.gObj[0] = newCharacterObject2;
			value.recordHandles[0] = dataBundleRecordHandle2;
		}
		else
		{
			dataBundleRecordHandle = BuildCharacter(helperResourcesForLevel, out newCharacterObject, helperResourcesForLevel.Key);
			value.gObj[0] = newCharacterObject;
			value.recordHandles[0] = dataBundleRecordHandle;
		}
		bool flag6 = CustomWaveConfig.HasEnemyMount && id == HeroicMountHelperId;
		if (Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null)
		{
			HelperSelectionInfo[] selectedHelpers = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.selectedHelpers;
			HelperSelectionInfo[] array = selectedHelpers;
			foreach (HelperSelectionInfo helperSelectionInfo in array)
			{
				if (helperSelectionInfo != null && string.Equals(helperSelectionInfo.helperId, id))
				{
					flag6 = true;
					break;
				}
			}
			if (!flag6)
			{
				string upgradeHelper = GetUpgradeHelper(this[id], new List<string>(Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.GetSelectedHelperIDs()));
				flag6 = !string.IsNullOrEmpty(upgradeHelper);
			}
		}
		if (!flag6)
		{
			return;
		}
		int helperLevelForOwner2 = GetHelperLevelForOwner(helperSchema, text, 1);
		DataBundleRecordKey helperResourcesForLevel2 = GetHelperResourcesForLevel(helperSchema, helperLevelForOwner2, false);
		string text2 = string.Concat(helperResourcesForLevel2, flag2 ? "_Platinum" : string.Empty, flag5 ? "_Nightmare" : string.Empty);
		if (dataBundleRecordHandle2 == null || text2 != dataBundleRecordHandle2.TableRecordKey)
		{
			dataBundleRecordHandle2 = BuildCharacter(text2, out newCharacterObject2, helperResourcesForLevel2.Key);
		}
		if (newCharacterObject2 != null)
		{
			value.gObj[1] = newCharacterObject2;
			value.recordHandles[1] = dataBundleRecordHandle2;
			return;
		}
		if (newCharacterObject == null || (dataBundleRecordHandle != null && helperResourcesForLevel2.ToString() != dataBundleRecordHandle.TableRecordKey))
		{
			dataBundleRecordHandle = BuildCharacter(helperResourcesForLevel2, out newCharacterObject, helperResourcesForLevel2.Key);
		}
		value.gObj[1] = newCharacterObject;
		value.recordHandles[1] = dataBundleRecordHandle;
	}

	public void LoadInGameData(string id)
	{
		DataBundleResourceGroup groupToLoad = (WeakGlobalMonoBehavior<InGameImpl>.Exists ? DataBundleResourceGroup.InGame : DataBundleResourceGroup.Preview);
		List<string> list = new List<string>();
		list.Add(id);
		LoadHelperTablesForIds(groupToLoad, list, null);
		if (!characterObjects.ContainsKey(id) && SeekCurrentMode(id) != null)
		{
			AddCharacterObjects(id, null);
		}
	}

	private string GetUpgradeHelper(HelperSchema hSchema, List<string> selectedHelpers)
	{
		foreach (string selectedHelper in selectedHelpers)
		{
			HelperSchema helperSchema = SeekCurrentMode(selectedHelper);
			if (helperSchema == null)
			{
				continue;
			}
			HelperLevelSchema curLevel = helperSchema.CurLevel;
			if (curLevel != null)
			{
				DataBundleRecordKey upgradeAlliesFrom = curLevel.upgradeAlliesFrom;
				if (upgradeAlliesFrom != null && !string.IsNullOrEmpty(upgradeAlliesFrom.Key) && selectedHelpers.Contains(upgradeAlliesFrom.Key) && hSchema.id == helperSchema.CurLevel.upgradeAlliesTo.Key)
				{
					return upgradeAlliesFrom.Key;
				}
			}
		}
		return string.Empty;
	}

	private void AddExtraAnims(string id, GameObject character)
	{
		if (!Singleton<Profile>.Instance.inMultiplayerWave)
		{
			return;
		}
		GameObject gameObject = Resources.Load("Characters/" + id + "/" + id + "@stun") as GameObject;
		if (!(gameObject != null))
		{
			AddMountedStunClipIfNeeded(id, character);
			return;
		}
		Animation component = gameObject.GetComponent<Animation>();
		IEnumerator enumerator = component.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AnimationState animationState = (AnimationState)enumerator.Current;
			AnimationClip clip = animationState.clip;
			if (!(clip.name == "stun"))
			{
				continue;
			}
			Animation[] componentsInChildren = character.GetComponentsInChildren<Animation>();
			Animation[] array = componentsInChildren;
			Animation[] array2 = array;
			foreach (Animation animation in array2)
			{
				if (animation.GetClip("stun") == null)
				{
					animation.AddClip(clip, "stun");
				}
			}
		}
		AddMountedStunClipIfNeeded(id, character);
	}

	private void AddMountedStunClipIfNeeded(string id, GameObject character)
	{
		if (IsWarriorHorseResource(id))
		{
			AddClipFromPrefab(character, "characters/warriorhorse/warriorhorse@horsestun", "horsestun");
		}
	}

	private bool IsWarriorHorseResource(string id)
	{
		return string.Equals(id, "WarriorHorse", StringComparison.OrdinalIgnoreCase) || string.Equals(id, "WarriorHorse_Nightmare", StringComparison.OrdinalIgnoreCase);
	}

	private void AddClipFromPrefab(GameObject character, string resourcePath, string clipName)
	{
		GameObject gameObject = Resources.Load(resourcePath) as GameObject;
		if (gameObject == null)
		{
			return;
		}
		Animation component = gameObject.GetComponent<Animation>();
		if (component == null)
		{
			return;
		}
		IEnumerator enumerator = component.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AnimationState animationState = (AnimationState)enumerator.Current;
			AnimationClip clip = animationState.clip;
			if (clip == null || !string.Equals(clip.name, clipName, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			Animation[] componentsInChildren = character.GetComponentsInChildren<Animation>();
			Animation[] array = componentsInChildren;
			Animation[] array2 = array;
			foreach (Animation animation in array2)
			{
				if (animation.GetClip(clipName) == null)
				{
					animation.AddClip(clip, clipName);
				}
			}
		}
	}

	public void LoadInGameData(List<string> ids, List<string> adhocHelpers)
	{
		if (Singleton<Profile>.Instance.GetSelectedAbilities().Contains("ExplosiveCart") || (Singleton<Profile>.Instance.inVSMultiplayerWave && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.HasAbilitiy("ExplosiveCart")))
		{
			ids.Add("CartOfDoom");
		}
		if (Singleton<Profile>.Instance.GetSelectedAbilities().Contains("DragonDamage") || (Singleton<Profile>.Instance.inVSMultiplayerWave && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.HasAbilitiy("DragonDamage")))
		{
			ids.Add("DragonDamageHelper");
		}
		LoadHelperTablesForIds(DataBundleResourceGroup.InGame, ids, adhocHelpers);
		foreach (string id in ids)
		{
			if (!characterObjects.ContainsKey(id) && SeekCurrentMode(id) != null)
			{
				AddCharacterObjects(id, null);
			}
		}
	}

	public void UnloadData()
	{
		foreach (KeyValuePair<string, CharacterObjectRedirect> characterObject in characterObjects)
		{
			CharacterObjectRedirect value = characterObject.Value;
			if (value.recordHandles[0] != null && value.recordHandles[0].Data != null)
			{
				if (value.recordHandles[0].Data.soundTheme != null)
				{
					SingletonSpawningMonoBehaviour<USoundThemeManager>.Instance.UnloadSoundTheme(value.recordHandles[0].Data.soundTheme);
				}
				value.recordHandles[0].Unload();
			}
			if (value.recordHandles[1] != null && value.recordHandles[1].Data != null)
			{
				if (value.recordHandles[1].Data.soundTheme != null)
				{
					SingletonSpawningMonoBehaviour<USoundThemeManager>.Instance.UnloadSoundTheme(value.recordHandles[1].Data.soundTheme);
				}
				if (value.recordHandles[1] != value.recordHandles[0])
				{
					value.recordHandles[1].Unload();
				}
			}
		}
		characterObjects.Clear();
		mData.Unload();
		UnloadHelperTable(mDefaultHelpersData);
		UnloadHelperTable(mZombieHelpersData);
	}

	public GameObject GetCharacterObject(string id, int ownerID)
	{
		CharacterObjectRedirect value = null;
		characterObjects.TryGetValue(id, out value);
		if (value != null)
		{
			return value.gObj[ownerID];
		}
		return null;
	}

	public bool HasLoadedCharacterObject(string id, int ownerID)
	{
		CharacterObjectRedirect value = null;
		if (string.IsNullOrEmpty(id) || ownerID < 0 || !characterObjects.TryGetValue(id, out value) || value == null || value.gObj == null || ownerID >= value.gObj.Length)
		{
			return false;
		}
		return value.gObj[ownerID] != null;
	}

	public string ModelName(string id, int ownerID)
	{
		GameObject characterObject = GetCharacterObject(id, ownerID);
		if (characterObject != null)
		{
			return characterObject.transform.GetChild(0).name;
		}
		return null;
	}

	public string GetRandomAvailableGoldenHelper(bool includeUnlocked = false)
	{
		return GetRandomAvailableGoldenHelperFromList(mData.Data, includeUnlocked);
	}

	public string GetRandomAvailableGoldenHelperAnyMode(bool includeUnlocked = false)
	{
		List<HelperSchema> list = new List<HelperSchema>();
		AddGoldenHelperCandidates(list, GetClassicHelpers(), includeUnlocked, true);
		AddGoldenHelperCandidates(list, GetZombieOnlyHelpers(), includeUnlocked, true);
		return GetRandomGoldenHelperFromCandidates(list);
	}

	private string GetRandomAvailableGoldenHelperFromList(IEnumerable<HelperSchema> helpers, bool includeUnlocked)
	{
		List<HelperSchema> list = new List<HelperSchema>();
		AddGoldenHelperCandidates(list, helpers, includeUnlocked, false);
		return GetRandomGoldenHelperFromCandidates(list);
	}

	private void AddGoldenHelperCandidates(List<HelperSchema> list, IEnumerable<HelperSchema> helpers, bool includeUnlocked, bool includeLocked)
	{
		if (helpers == null)
		{
			return;
		}
		foreach (HelperSchema helper in helpers)
		{
			if (helper != null && (includeUnlocked || !Singleton<Profile>.Instance.GetGoldenHelperUnlocked(helper.id)) && (includeLocked || !helper.Locked) && helper.goldenHelperProbability > 0 && SeekHelperById(list, helper.id) == null)
			{
				list.Add(helper);
			}
		}
	}

	private string GetRandomGoldenHelperFromCandidates(List<HelperSchema> list)
	{
		int num = 0;
		foreach (HelperSchema item in list)
		{
			num += item.goldenHelperProbability;
		}
		if (list.Count > 0 && num > 0)
		{
			int num2 = UnityEngine.Random.Range(1, num);
			for (int i = 0; i < list.Count; i++)
			{
				num2 -= list[i].goldenHelperProbability;
				if (num2 <= 0)
				{
					return GoldenHelperID(list[i].id);
				}
			}
		}
		return null;
	}

	public int GetTotalGoldenHelperUnlocks()
	{
		int num = 0;
		HelperSchema[] data = mData.Data;
		HelperSchema[] array = data;
		foreach (HelperSchema helperSchema in array)
		{
			if (Singleton<Profile>.Instance.GetGoldenHelperUnlocked(helperSchema.id))
			{
				num++;
			}
		}
		return num;
	}

	public int GetTotalGoldenHelperUnlocksAnyMode()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		AddUnlockedGoldenHelperIDs(hashSet, GetClassicHelpers());
		AddUnlockedGoldenHelperIDs(hashSet, GetZombieOnlyHelpers());
		return hashSet.Count;
	}

	private void AddUnlockedGoldenHelperIDs(HashSet<string> helperIDs, IEnumerable<HelperSchema> helpers)
	{
		if (helpers == null)
		{
			return;
		}
		foreach (HelperSchema helper in helpers)
		{
			if (helper != null && helper.goldenHelperProbability > 0 && Singleton<Profile>.Instance.GetGoldenHelperUnlocked(helper.id))
			{
				helperIDs.Add(helper.id);
			}
		}
	}

	private void CacheSimpleIDList()
	{
		mAllIDs = new string[mData.Data.Length];
		int num = 0;
		HelperSchema[] data = mData.Data;
		HelperSchema[] array = data;
		foreach (HelperSchema helperSchema in array)
		{
			mAllIDs[num++] = helperSchema.id;
		}
	}

	private void CacheDefaultIDList()
	{
		mDefaultIDs.Clear();
		if (DataBundleRuntime.Instance == null || !DataBundleRuntime.Instance.Initialized)
		{
			return;
		}
		foreach (string item in DataBundleRuntime.Instance.EnumerateRecordKeys<HelperSchema>("Helpers"))
		{
			mDefaultIDs.Add(item);
		}
	}

	private bool IsHelperInDefaultTable(string helperID)
	{
		if (mDefaultIDs.Count == 0)
		{
			CacheDefaultIDList();
		}
		return mDefaultIDs.Contains(helperID);
	}

	private HelperSchema[] GetZombieHelpersForLookup()
	{
		string zombieHelpersTableName = GetZombieHelpersTableName();
		if (string.IsNullOrEmpty(zombieHelpersTableName) || string.Equals(zombieHelpersTableName, "Helpers", StringComparison.OrdinalIgnoreCase))
		{
			return new HelperSchema[0];
		}
		if (IsCurrentDataTable(zombieHelpersTableName))
		{
			return mData.Data;
		}
		if (mZombieHelpersCache == null || !string.Equals(mZombieHelpersCacheTableName, zombieHelpersTableName, StringComparison.OrdinalIgnoreCase))
		{
			mZombieHelpersCache = LoadHelpersForTable(zombieHelpersTableName, ref mZombieHelpersData);
			mZombieHelpersCacheTableName = zombieHelpersTableName;
		}
		return mZombieHelpersCache ?? new HelperSchema[0];
	}

	private string GetZombieHelpersTableName()
	{
		if (!Singleton<PlayModesManager>.Exists)
		{
			return "Helpers_Zombie";
		}
		PlayModeSchema modeData = Singleton<PlayModesManager>.Instance.GetModeData("zombie");
		if (modeData == null || string.IsNullOrEmpty(modeData.helpersTable))
		{
			return "Helpers_Zombie";
		}
		return modeData.helpersTable;
	}

	private bool IsCurrentDataTable(string tableName)
	{
		return mData != null && !string.IsNullOrEmpty(tableName) && string.Equals(mData.TableKey, tableName, StringComparison.OrdinalIgnoreCase);
	}

	private HelperSchema[] LoadHelpersForTable(string tableName, ref DataBundleTableHandle<HelperSchema> tableHandle)
	{
		if (DataBundleRuntime.Instance == null || !DataBundleRuntime.Instance.Initialized || string.IsNullOrEmpty(tableName))
		{
			return new HelperSchema[0];
		}
		tableHandle = new DataBundleTableHandle<HelperSchema>(tableName);
		HelperSchema[] data = tableHandle.Data;
		if (data == null)
		{
			return new HelperSchema[0];
		}
		HelperSchema[] array = data;
		HelperSchema[] array2 = array;
		foreach (HelperSchema helperSchema in array2)
		{
			if (helperSchema != null)
			{
				helperSchema.Initialize(tableName);
			}
		}
		return data;
	}

	private void LoadHelperTablesForIds(DataBundleResourceGroup groupToLoad, List<string> ids, List<string> adhocHelpers)
	{
		LoadHelperTableResources(mData, groupToLoad, ids, adhocHelpers);
		if (AllowZombieHelpersForCurrentMode())
		{
			if (!IsCurrentDataTable("Helpers"))
			{
				GetClassicHelpers();
				LoadHelperTableResources(mDefaultHelpersData, groupToLoad, ids, adhocHelpers);
			}
			string zombieHelpersTableName = GetZombieHelpersTableName();
			if (!string.IsNullOrEmpty(zombieHelpersTableName) && !string.Equals(zombieHelpersTableName, "Helpers", StringComparison.OrdinalIgnoreCase) && !IsCurrentDataTable(zombieHelpersTableName))
			{
				GetZombieOnlyHelpers();
				LoadHelperTableResources(mZombieHelpersData, groupToLoad, ids, adhocHelpers);
			}
		}
	}

	private void LoadHelperTableResources(DataBundleTableHandle<HelperSchema> tableHandle, DataBundleResourceGroup groupToLoad, List<string> ids, List<string> adhocHelpers)
	{
		if (tableHandle == null || ids == null)
		{
			return;
		}
		tableHandle.LoadWithFilter(groupToLoad, true, null, (HelperSchema s) =>
		{
			if (s == null)
			{
				return false;
			}
			if (ids.Contains(s.id) && SeekCurrentMode(s.id) != null)
			{
				AddCharacterObjects(s.id, null);
				return true;
			}
			string upgradeHelper = GetUpgradeHelper(s, ids);
			if (!string.IsNullOrEmpty(upgradeHelper) && SeekCurrentMode(s.id) != null)
			{
				if (adhocHelpers != null && !adhocHelpers.Contains(s.id))
				{
					adhocHelpers.Add(s.id);
				}
				AddCharacterObjects(s.id, upgradeHelper);
				return true;
			}
			return false;
		});
	}

	private void UnloadHelperTable(DataBundleTableHandle<HelperSchema> tableHandle)
	{
		if (tableHandle != null)
		{
			tableHandle.Unload();
		}
	}

	private HelperSchema[] GetMultiplayerHelpers()
	{
		List<HelperSchema> list = new List<HelperSchema>();
		AddUniqueHelpers(list, GetClassicHelpers());
		AddUniqueHelpers(list, GetZombieOnlyHelpers());
		EnsureMonsterAlliesBuilt();
		AddUniqueHelpers(list, mMonsterAllies);
		return list.ToArray();
	}

	private void EnsureMonsterAlliesBuilt()
	{
		if (mMonsterAlliesBuilt)
		{
			return;
		}
		if (!Singleton<EnemiesDatabase>.Exists || Singleton<EnemiesDatabase>.Instance.allIDs == null || Singleton<EnemiesDatabase>.Instance.allIDs.Length == 0)
		{
			return;
		}
		mMonsterAlliesBuilt = true;
		mMonsterAllies = new List<HelperSchema>();
		string[] enemyIds = Singleton<EnemiesDatabase>.Instance.allIDs;
		List<EnemySchema> validEnemies = new List<EnemySchema>();
		List<float> logPowers = new List<float>();
		float minLogP = float.MaxValue;
		float maxLogP = float.MinValue;
		HashSet<string> existingHelperIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		HelperSchema[] existingC = GetClassicHelpers();
		if (existingC != null)
		{
			for (int c = 0; c < existingC.Length; c++)
			{
				if (existingC[c] != null && !string.IsNullOrEmpty(existingC[c].id)) existingHelperIds.Add(existingC[c].id);
			}
		}
		HelperSchema[] existingZ = GetZombieOnlyHelpers();
		if (existingZ != null)
		{
			for (int z = 0; z < existingZ.Length; z++)
			{
				if (existingZ[z] != null && !string.IsNullOrEmpty(existingZ[z].id)) existingHelperIds.Add(existingZ[z].id);
			}
		}
		Dictionary<string, int> dedupIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		List<int> variantTiers = new List<int>();
		for (int i = 0; i < enemyIds.Length; i++)
		{
			string eid = enemyIds[i];
			bool isGiantRisingBoss =
				string.Equals(eid, "evil_wayundo_wood_2", StringComparison.OrdinalIgnoreCase) ||
				string.Equals(eid, "evil_wayundo_wood_3", StringComparison.OrdinalIgnoreCase) ||
				string.Equals(eid, "evil_wayundo_wood_4", StringComparison.OrdinalIgnoreCase) ||
				string.Equals(eid, "evil_panzer_charm", StringComparison.OrdinalIgnoreCase) ||
				string.Equals(eid, "evil_farmer_charm", StringComparison.OrdinalIgnoreCase);
			bool isRiflesmithZombie = string.Equals(eid, "taiko_drummer_2", StringComparison.OrdinalIgnoreCase);
			if (string.IsNullOrEmpty(eid) || eid.StartsWith("EnemyHero_") || eid.StartsWith("EnemyAlly_") ||
				eid.StartsWith("Test_", StringComparison.OrdinalIgnoreCase) ||
				string.Equals(eid, "TakedaBig", StringComparison.OrdinalIgnoreCase) ||
				eid.StartsWith("zombiehero_boss_", StringComparison.OrdinalIgnoreCase) ||
				(!isGiantRisingBoss && !isRiflesmithZombie && (
					eid.EndsWith("_2", StringComparison.OrdinalIgnoreCase) ||
					eid.EndsWith("_3", StringComparison.OrdinalIgnoreCase) ||
					eid.EndsWith("_4", StringComparison.OrdinalIgnoreCase) ||
					eid.IndexOf("_charm", StringComparison.OrdinalIgnoreCase) >= 0)) ||
				eid.IndexOf("tutorial", StringComparison.OrdinalIgnoreCase) >= 0 ||
				eid.IndexOf("Cart", StringComparison.OrdinalIgnoreCase) >= 0 ||
				eid.IndexOf("Dragon", StringComparison.OrdinalIgnoreCase) >= 0 ||
				existingHelperIds.Contains(eid))
			{
				continue;
			}
			EnemySchema es = Singleton<EnemiesDatabase>.Instance[eid];
			if (es == null || DataBundleRecordKey.IsNullOrEmpty(es.resources) || es.health <= 0)
			{
				continue;
			}
			string resKey = (es.resources != null && !string.IsNullOrEmpty(es.resources.Key)) ? es.resources.Key : string.Empty;
			if (string.Equals(resKey, "SamuraiArcherVillage", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			bool isSupportOrRanged = isRiflesmithZombie || es.damageBuffPercent > 0f || !DataBundleRecordKey.IsNullOrEmpty(es.projectile);
			if (es.meleeDamage <= 0 && es.bowDamage <= 0 && !isSupportOrRanged)
			{
				continue;
			}
			float effectiveDmg = Mathf.Max(es.meleeDamage, es.bowDamage);
			float freq = (es.attackFrequency > 0.1f) ? es.attackFrequency : 1.5f;
			float dps = effectiveDmg / freq;
			if (es.exploseOnMelee)
			{
				dps *= 0.35f;
			}
			float rawPower = es.health + dps * 12f;
			if (es.boss) rawPower *= 1.45f;
			if (es.flying) rawPower *= 1.15f;
			if (es.exploseOnMelee) rawPower *= 1.15f;
			float logP = Mathf.Log(1f + Mathf.Max(1f, rawPower));

			// Separate distinct visual buckets so giant bosses (e.g. NobunagaBig), giant Rising Zombie Bosses, and real Zombie-skinned variants do not overwrite each other
			int tier = 0;
			string bucket = "base";
			if (isGiantRisingBoss)
			{
				tier = 3;
				bucket = "zmboss_" + eid.ToLowerInvariant();
			}
			else if (isRiflesmithZombie)
			{
				tier = 3;
				bucket = "riflesmith_zm";
			}
			else if (eid.StartsWith("evil_", StringComparison.OrdinalIgnoreCase) && resKey.IndexOf("Zombie", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				tier = 2;
				bucket = "zombie";
			}
			else if (eid.EndsWith("Big", StringComparison.OrdinalIgnoreCase) || resKey.EndsWith("Big", StringComparison.OrdinalIgnoreCase))
			{
				tier = 2;
				bucket = "boss";
			}
			else if (eid.StartsWith("Corrupt_", StringComparison.OrdinalIgnoreCase))
			{
				tier = 1;
				bucket = "base";
			}

			string dName = !DataBundleRecordKey.IsNullOrEmpty(es.displayName) ? StringUtils.GetStringFromStringRef(es.displayName) : eid;
			if (string.IsNullOrEmpty(dName)) dName = eid;
			// Cloned bosses inherit their donor's localized name, but are separate summons.
			if (BossRoomActor.IsImp(eid) || WaterWyvern.IsWyvern(eid)) bucket = eid;
			string dedupKey = dName.Trim().ToLowerInvariant() + "|" + bucket;
			int prevIdx;
			if (dedupIndex.TryGetValue(dedupKey, out prevIdx))
			{
				if (tier > variantTiers[prevIdx] || (tier == variantTiers[prevIdx] && logP > logPowers[prevIdx]))
				{
					validEnemies[prevIdx] = es;
					logPowers[prevIdx] = logP;
					variantTiers[prevIdx] = tier;
				}
				continue;
			}
			dedupIndex[dedupKey] = validEnemies.Count;
			validEnemies.Add(es);
			logPowers.Add(logP);
			variantTiers.Add(tier);
		}
		// Remove redundant plain "base" human-ally copy when a real "zombie" variant already exists for the same displayName
		HashSet<string> hasZombieVariantNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string dk in dedupIndex.Keys)
		{
			if (dk.EndsWith("|zombie"))
			{
				hasZombieVariantNames.Add(dk.Substring(0, dk.Length - "|zombie".Length));
			}
		}
		for (int i = validEnemies.Count - 1; i >= 0; i--)
		{
			EnemySchema ve = validEnemies[i];
			string dn = !DataBundleRecordKey.IsNullOrEmpty(ve.displayName) ? StringUtils.GetStringFromStringRef(ve.displayName) : ve.id;
			if (string.IsNullOrEmpty(dn)) dn = ve.id;
			string lowName = dn.Trim().ToLowerInvariant();
			string rk = (ve.resources != null && !string.IsNullOrEmpty(ve.resources.Key)) ? ve.resources.Key : string.Empty;
			bool isZombieBucket = ve.id.StartsWith("evil_", StringComparison.OrdinalIgnoreCase) && rk.IndexOf("Zombie", StringComparison.OrdinalIgnoreCase) >= 0;
			bool isBossBucket = ve.id.EndsWith("Big", StringComparison.OrdinalIgnoreCase) || rk.EndsWith("Big", StringComparison.OrdinalIgnoreCase);
			if (!BossRoomActor.IsImp(ve.id) && !WaterWyvern.IsWyvern(ve.id) && !isZombieBucket && !isBossBucket && hasZombieVariantNames.Contains(lowName))
			{
				validEnemies.RemoveAt(i);
				logPowers.RemoveAt(i);
			}
		}
		for (int i = 0; i < logPowers.Count; i++)
		{
			if (logPowers[i] < minLogP) minLogP = logPowers[i];
			if (logPowers[i] > maxLogP) maxLogP = logPowers[i];
		}
		float logSpan = Mathf.Max(0.001f, maxLogP - minLogP);
		for (int i = 0; i < validEnemies.Count; i++)
		{
			EnemySchema es = validEnemies[i];
			float t = Mathf.Clamp01((logPowers[i] - minLogP) / logSpan);
			float scaledCost = Mathf.Lerp(5f, 60f, t);
			int cost = Mathf.Clamp(Mathf.RoundToInt(scaledCost / 5f) * 5, 5, 60);
			float cd = Mathf.Clamp(cost * 0.18f, 2f, 12f);

			HelperSchema hs = new HelperSchema();
			hs.id = "MonsterAlly_" + es.id;
			hs.monsterEnemyId = es.id;
			hs.displayName = !DataBundleRecordKey.IsNullOrEmpty(es.displayName) ? es.displayName : new DataBundleRecordKey();
			hs.desc = hs.displayName;
			hs.resources = es.resources;
			hs.lane = (es.lane != null) ? es.lane : new DataBundleRecordKey();
			hs.requiredHero = new DataBundleRecordKey();
			hs.levelMatchOtherHelper = new DataBundleRecordKey();
			hs.upgradeAchievement = new DataBundleRecordKey();
			hs.waveToUnlock = 0;
			hs.hideInStore = true;
			hs.availableAtWave = 1000 + cost;
			hs.resourcesCost = cost;
			hs.cooldownTimer = cd;
			hs.attackFrequency = es.attackFrequency;
			hs.usesBladeWeapon = es.usesBladeWeapon;
			hs.exploseOnMelee = es.exploseOnMelee;
			hs.enemyIgnoresMe = es.enemyIgnoresMe;
			hs.canMeleeFliers = es.canMeleeFliers;
			hs.blocksHeroMovement = es.blocksHeroMovement;
			hs.meleeWeaponPrefab = es.meleeWeaponPrefab;
			hs.rangedWeaponPrefab = es.rangedWeaponPrefab;
			hs.HUDIcon = null; // Loaded lazily with circular frame via HelperSchema.TryGetHUDIcon() -> GetCircleBadge
			HelperLevelSchema lvlData = new HelperLevelSchema();
			lvlData.health = Mathf.Max(1, es.health);
			lvlData.speedMin = (es.speedMin > 0f) ? es.speedMin : 2.0f;
			lvlData.speedMax = (es.speedMax > 0f) ? es.speedMax : lvlData.speedMin;
			lvlData.meleeRange = es.meleeRange;
			lvlData.meleeDamage = es.meleeDamage;
			lvlData.bowRange = es.bowRange;
			lvlData.bowDamage = es.bowDamage;
			lvlData.knockbackPower = es.knockbackPower;
			lvlData.knockbackResistance = es.knockbackResistance;
			lvlData.projectile = es.projectile;
			hs.Levels = new HelperLevelSchema[1] { lvlData };
			mMonsterAllies.Add(hs);
		}
	}

	private void AddUniqueHelpers(List<HelperSchema> helpers, IEnumerable<HelperSchema> helpersToAdd)
	{
		if (helpersToAdd == null)
		{
			return;
		}
		foreach (HelperSchema item in helpersToAdd)
		{
			if (item != null && !IsRemovedZombieHelperFromMultiplayer(item.id) && SeekHelperById(helpers, item.id) == null)
			{
				helpers.Add(item);
			}
		}
	}

	private string[] GetHelperIDs(IEnumerable<HelperSchema> helpers)
	{
		List<string> list = new List<string>();
		if (helpers != null)
		{
			foreach (HelperSchema helper in helpers)
			{
				if (helper != null && !string.IsNullOrEmpty(helper.id))
				{
					list.Add(helper.id);
				}
			}
		}
		return list.ToArray();
	}

	private bool AllowZombieHelpersForCurrentMode()
	{
		return true;
	}

	private static bool IsRemovedZombieHelperFromMultiplayer(string helperID)
	{
		if (CustomWaveConfig.IsCustomWaveActive)
		{
			return false;
		}
		return string.Equals(helperID, "Amanojaku", StringComparison.OrdinalIgnoreCase);
	}

	private HelperSchema SeekHelperById(IEnumerable<HelperSchema> helpers, string helperID)
	{
		if (helpers == null || string.IsNullOrEmpty(helperID))
		{
			return null;
		}
		foreach (HelperSchema helper in helpers)
		{
			if (helper != null && helper.id.Equals(helperID, StringComparison.OrdinalIgnoreCase))
			{
				return helper;
			}
		}
		return null;
	}

	private HelperSchema SeekCurrentMode(string helperID)
	{
		if (IsRemovedZombieHelperFromMultiplayer(helperID) && ModeAvailabilityRules.IsMultiplayerContext())
		{
			return null;
		}
		HelperSchema helperSchema = SeekHelperById(GetClassicHelpers(), helperID);
		if (helperSchema != null)
		{
			return helperSchema;
		}
		helperSchema = SeekHelperById(GetZombieHelpersForLookup(), helperID);
		if (helperSchema != null)
		{
			return helperSchema;
		}
		EnsureMonsterAlliesBuilt();
		return SeekHelperById(mMonsterAllies, helperID);
	}

	private HelperSchema SeekAnyMode(string helperID)
	{
		HelperSchema helperSchema = SeekCurrentMode(helperID);
		if (helperSchema != null)
		{
			return helperSchema;
		}
		HelperSchema[] classicHelpers = GetClassicHelpers();
		HelperSchema[] array = classicHelpers;
		foreach (HelperSchema helperSchema2 in array)
		{
			if (helperSchema2 != null && helperSchema2.id.Equals(helperID, StringComparison.OrdinalIgnoreCase))
			{
				return helperSchema2;
			}
		}
		HelperSchema[] zombieOnlyHelpers = GetZombieOnlyHelpers();
		HelperSchema[] array2 = zombieOnlyHelpers;
		foreach (HelperSchema helperSchema3 in array2)
		{
			if (helperSchema3 != null && helperSchema3.id.Equals(helperID, StringComparison.OrdinalIgnoreCase))
			{
				return helperSchema3;
			}
		}
		return null;
	}

	public int SeekIndex(string helperID)
	{
		int num = 0;
		HelperSchema[] data = mData.Data;
		HelperSchema[] array = data;
		foreach (HelperSchema helperSchema in array)
		{
			if (helperSchema.id.Equals(helperID, StringComparison.OrdinalIgnoreCase))
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	public DataBundleTableHandle<HelperSwapSchema> GetMountSwapData()
	{
		if (mMountedSwapData == null)
		{
			mMountedSwapData = new DataBundleTableHandle<HelperSwapSchema>("HorseCollectionSwaps");
		}
		return mMountedSwapData;
	}
}
