using System;
using System.Collections.Generic;
using UnityEngine;

public class HeroesDatabase : Singleton<HeroesDatabase>
{
	private const string kFallbackHeroId = "HeroBalanced";

	private List<DataBundleRecordHandle<HeroSchema>> mData = new List<DataBundleRecordHandle<HeroSchema>>();

	private List<HeroSchema> mCustomHeroes = new List<HeroSchema>();

	private bool mCustomHeroesBuilt;

	private string[] mAllIDs;

	public static string UdamanTableName
	{
		get
		{
			return "Heroes";
		}
	}

	public string[] AllIDs
	{
		get
		{
			return mAllIDs;
		}
	}

	public List<DataBundleRecordHandle<HeroSchema>> AllHeroes
	{
		get
		{
			return mData;
		}
	}

	public List<HeroSchema> AllHeroSchemas
	{
		get
		{
			EnsureCustomHeroesBuilt();
			List<HeroSchema> list = new List<HeroSchema>(mData.Count + mCustomHeroes.Count);
			foreach (DataBundleRecordHandle<HeroSchema> mDatum in mData)
			{
				list.Add(mDatum.Data);
			}
			list.AddRange(mCustomHeroes);
			return list;
		}
	}

	public HeroSchema this[string id]
	{
		get
		{
			EnsureCustomHeroesBuilt();
			HeroSchema heroSchema = FindBuiltInHero(id);
			if (heroSchema != null)
			{
				return heroSchema;
			}
			heroSchema = FindCustomHero(id);
			if (heroSchema != null)
			{
				return heroSchema;
			}
			if (ModeAvailabilityRules.IsBaseZombieHeroId(id))
			{
				return FindBaseZombieHeroSchema();
			}
			return null;
		}
	}

	public HeroesDatabase()
	{
		ResetCachedData();
	}

	public bool IsHeroAvailableForCurrentMode(HeroSchema heroSchema)
	{
		return heroSchema != null && IsHeroAvailableForCurrentMode(heroSchema.id);
	}

	public bool IsHeroAvailableForCurrentMode(string heroId)
	{
		return ModeAvailabilityRules.IsHeroAvailableForCurrentMode(heroId);
	}

	public bool IsHeroSelectableForCurrentMode(HeroSchema heroSchema)
	{
		return heroSchema != null && IsHeroSelectableForCurrentMode(heroSchema.id);
	}

	public bool IsHeroSelectableForCurrentMode(string heroId)
	{
		return ModeAvailabilityRules.IsHeroSelectableForCurrentMode(heroId);
	}

	public HeroSchema ResolveSchemaForLoadout(string id)
	{
		HeroSchema heroSchema = this[id];
		if (heroSchema == null)
		{
			string sharedHeroResourceId = ModeAvailabilityRules.GetSharedHeroResourceId(id);
			if (!string.Equals(sharedHeroResourceId, id, StringComparison.OrdinalIgnoreCase))
			{
				heroSchema = this[sharedHeroResourceId];
			}
		}
		if (heroSchema == null && string.Equals(ModeAvailabilityRules.GetSharedHeroResourceId(id), "ZombieHero", StringComparison.OrdinalIgnoreCase))
		{
			heroSchema = this["HeroBalanced"];
		}
		return heroSchema;
	}

	public void ResetCachedData()
	{
		mData.Clear();
		mCustomHeroes.Clear();
		mCustomHeroesBuilt = false;
		if (DataBundleRuntime.Instance == null || !DataBundleRuntime.Instance.Initialized)
		{
			return;
		}
		foreach (string item in DataBundleRuntime.Instance.EnumerateRecordKeys<HeroSchema>(UdamanTableName))
		{
			DataBundleRecordHandle<HeroSchema> dataBundleRecordHandle = new DataBundleRecordHandle<HeroSchema>(UdamanTableName, item);
			dataBundleRecordHandle.Data.Initialize(UdamanTableName);
			mData.Add(dataBundleRecordHandle);
		}
		BuildCustomHeroes();
		CacheSimpleIDList();
	}

	public bool Contains(string id)
	{
		EnsureCustomHeroesBuilt();
		if (ModeAvailabilityRules.IsBaseZombieHeroId(id) && FindBaseZombieHeroSchema() != null)
		{
			return true;
		}
		if (mAllIDs == null)
		{
			return false;
		}
		for (int i = 0; i < mAllIDs.Length; i++)
		{
			if (string.Compare(mAllIDs[i], id, true) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public int GetMaxLevel(string heroID)
	{
		HeroSchema heroSchema = this[heroID];
		if (heroSchema != null)
		{
			return heroSchema.Levels.Length;
		}
		return -1;
	}

	public void LoadFrontEndData()
	{
		foreach (DataBundleRecordHandle<HeroSchema> mDatum in mData)
		{
			mDatum.Load(DataBundleResourceGroup.FrontEnd, false, (HeroSchema s) =>
			{
				int meleeWeaponLevel = Singleton<Profile>.Instance.GetMeleeWeaponLevel(s.id);
				int rangedWeaponLevel = Singleton<Profile>.Instance.GetRangedWeaponLevel(s.id);
				int armorLevel = Singleton<Profile>.Instance.GetArmorLevel(s.id);
				s.LoadCachedResources(meleeWeaponLevel, rangedWeaponLevel, armorLevel, true);
			});
		}
		foreach (HeroSchema mCustomHero in mCustomHeroes)
		{
			LoadCustomHeroFrontEndData(mCustomHero);
		}
	}

	public void LoadInGameData(string id, int ownerId)
	{
		DataBundleResourceGroup groupToLoad = (WeakGlobalMonoBehavior<InGameImpl>.Exists ? DataBundleResourceGroup.InGame : DataBundleResourceGroup.Preview);
		HeroSchema heroSchema = this[id];
		string a = ((heroSchema != null) ? heroSchema.id : id);
		foreach (DataBundleRecordHandle<HeroSchema> mDatum in mData)
		{
			if (string.Equals(a, mDatum.Data.id))
			{
				int swordLevel = ((ownerId == 0) ? Singleton<Profile>.Instance.GetMeleeWeaponLevel(mDatum.Data.id) : Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.meleeLevel);
				int bowLevel = ((ownerId == 0) ? Singleton<Profile>.Instance.GetRangedWeaponLevel(mDatum.Data.id) : Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.bowLevel);
				int armorLevel = ((ownerId == 0) ? Singleton<Profile>.Instance.GetArmorLevel(mDatum.Data.id) : Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.armorLevel);
				mDatum.Load(groupToLoad, true, (HeroSchema s) =>
				{
					s.LoadCachedResources(swordLevel, bowLevel, armorLevel, false);
				});
				return;
			}
		}
		HeroSchema heroSchema2 = heroSchema;
		if (heroSchema2 != null)
		{
			LoadCustomHeroInGameData(heroSchema2, ownerId, groupToLoad);
		}
	}

	public void UnloadData()
	{
		foreach (DataBundleRecordHandle<HeroSchema> mDatum in mData)
		{
			CharacterSchema characterSchema = CharacterSchema.Initialize(mDatum.Data.resources);
			if (characterSchema != null)
			{
				SingletonSpawningMonoBehaviour<USoundThemeManager>.Instance.UnloadSoundTheme(characterSchema.soundTheme);
			}
			int meleeWeaponLevel = Singleton<Profile>.Instance.GetMeleeWeaponLevel(mDatum.Data.id);
			int rangedWeaponLevel = Singleton<Profile>.Instance.GetRangedWeaponLevel(mDatum.Data.id);
			int armorLevel = Singleton<Profile>.Instance.GetArmorLevel(mDatum.Data.id);
			mDatum.Data.UnloadCachedResources(meleeWeaponLevel, rangedWeaponLevel, armorLevel);
			mDatum.Unload();
		}
		foreach (HeroSchema mCustomHero in mCustomHeroes)
		{
			ClearCustomHeroLoadedResources(mCustomHero);
		}
	}

	private void CacheSimpleIDList()
	{
		mAllIDs = new string[mData.Count + mCustomHeroes.Count];
		int num = 0;
		foreach (DataBundleRecordHandle<HeroSchema> mDatum in mData)
		{
			mAllIDs[num++] = mDatum.Data.id;
		}
		foreach (HeroSchema mCustomHero in mCustomHeroes)
		{
			mAllIDs[num++] = mCustomHero.id;
		}
	}

	private void BuildCustomHeroes()
	{
		HeroSchema sorceress = FindBuiltInHero("HeroAbility");
		if (sorceress != null)
		{
			mCustomHeroes.Add(sorceress.CreateGuestVariant(BossRoomActor.HeroId));
		}
		HeroSchema kunoichi = FindBuiltInHero("HeroAttack");
		if (kunoichi != null) mCustomHeroes.Add(kunoichi.CreateGuestVariant(BossRoomActor.RogueId));
		mCustomHeroesBuilt = true;
	}

	private void EnsureCustomHeroesBuilt()
	{
		if (!mCustomHeroesBuilt)
		{
			BuildCustomHeroes();
			CacheSimpleIDList();
		}
	}

	private void LoadCustomHeroFrontEndData(HeroSchema customHero)
	{
		HeroSchema sharedHeroData = GetSharedHeroData(customHero.id);
		CopySharedHeroFrontEndResources(sharedHeroData, customHero);
	}

	private void LoadCustomHeroInGameData(HeroSchema customHero, int ownerId, DataBundleResourceGroup groupToLoad)
	{
		DataBundleRecordHandle<HeroSchema> sharedHeroHandle = GetSharedHeroHandle(customHero.id);
		if (sharedHeroHandle != null)
		{
			sharedHeroHandle.Load(groupToLoad, true, null);
			CopySharedHeroFrontEndResources(sharedHeroHandle.Data, customHero);
			if (BossRoomActor.IsGuest(customHero.id))
			{
				var profile = Singleton<Profile>.Instance;
				customHero.LoadCachedResources(profile.GetMeleeWeaponLevel(customHero.id),
					profile.GetRangedWeaponLevel(customHero.id), profile.GetArmorLevel(customHero.id), false);
				return;
			}
			CopyWeaponPrefabs(sharedHeroHandle.Data.MeleeWeapon, customHero.MeleeWeapon);
			CopyWeaponPrefabs(sharedHeroHandle.Data.RangedWeapon, customHero.RangedWeapon);
		}
	}

	private void CopySharedHeroFrontEndResources(HeroSchema sourceHero, HeroSchema targetHero)
	{
		if (sourceHero == null || targetHero == null)
		{
			return;
		}
		targetHero.icon = BossRoomActor.IsGuest(targetHero.id) ? BossRoomActor.HeroBadge(targetHero.id) : sourceHero.icon;
		targetHero.storePortrait = BossRoomActor.IsGuest(targetHero.id) ? targetHero.icon : sourceHero.storePortrait;
		if (targetHero.icon == null && !string.IsNullOrEmpty(targetHero.IconPath))
		{
			SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource(targetHero.IconPath, 1);
			if (cachedResource != null)
			{
				targetHero.icon = cachedResource.Resource as Texture2D;
			}
		}
		if (targetHero.storePortrait == null && !WeakGlobalMonoBehavior<InGameImpl>.Exists)
		{
			SharedResourceLoader.SharedResource cachedResource2 = ResourceCache.GetCachedResource("UI/Textures/DynamicIcons/Misc/Store_" + ModeAvailabilityRules.GetSharedHeroResourceId(targetHero.id), 1);
			if (cachedResource2 != null)
			{
				targetHero.storePortrait = cachedResource2.Resource as Texture2D;
			}
		}
	}

	private void CopyWeaponPrefabs(WeaponSchema sourceWeapon, WeaponSchema targetWeapon)
	{
		if (sourceWeapon != null && targetWeapon != null && sourceWeapon.Levels != null && targetWeapon.Levels != null && sourceWeapon.Levels.Length != 0 && targetWeapon.Levels.Length != 0)
		{
			for (int i = 0; i < targetWeapon.Levels.Length; i++)
			{
				int num = Mathf.Clamp(i, 0, sourceWeapon.Levels.Length - 1);
				targetWeapon.Levels[i].prefab = sourceWeapon.Levels[num].prefab;
				targetWeapon.Levels[i].prefab2 = sourceWeapon.Levels[num].prefab2;
			}
		}
	}

	private void ClearCustomHeroLoadedResources(HeroSchema customHero)
	{
		if (customHero != null)
		{
			customHero.icon = null;
			customHero.storePortrait = null;
			if (BossRoomActor.IsGuest(customHero.id))
			{
				return; // The built-in hero owns these shared weapon resources.
			}
			ClearWeaponPrefabs(customHero.MeleeWeapon);
			ClearWeaponPrefabs(customHero.RangedWeapon);
		}
	}

	private void ClearWeaponPrefabs(WeaponSchema weapon)
	{
		if (weapon != null && weapon.Levels != null)
		{
			WeaponLevelSchema[] levels = weapon.Levels;
			foreach (WeaponLevelSchema weaponLevelSchema in levels)
			{
				weaponLevelSchema.prefab = null;
				weaponLevelSchema.prefab2 = null;
			}
		}
	}

	private DataBundleRecordHandle<HeroSchema> GetSharedHeroHandle(string heroId)
	{
		string sharedHeroResourceId = ModeAvailabilityRules.GetSharedHeroResourceId(heroId);
		DataBundleRecordHandle<HeroSchema> dataBundleRecordHandle = FindBuiltInHeroHandle(sharedHeroResourceId);
		if (dataBundleRecordHandle == null && ModeAvailabilityRules.IsBaseZombieHeroId(sharedHeroResourceId))
		{
			return FindBaseZombieHeroHandle();
		}
		return dataBundleRecordHandle;
	}

	private HeroSchema GetSharedHeroData(string heroId)
	{
		DataBundleRecordHandle<HeroSchema> sharedHeroHandle = GetSharedHeroHandle(heroId);
		return (sharedHeroHandle != null) ? sharedHeroHandle.Data : null;
	}

	private DataBundleRecordHandle<HeroSchema> FindBuiltInHeroHandle(string id)
	{
		return mData.Find((DataBundleRecordHandle<HeroSchema> d) => d.Data.id.Equals(id, StringComparison.OrdinalIgnoreCase));
	}

	private HeroSchema FindBuiltInHero(string id)
	{
		DataBundleRecordHandle<HeroSchema> dataBundleRecordHandle = FindBuiltInHeroHandle(id);
		return (dataBundleRecordHandle != null) ? dataBundleRecordHandle.Data : null;
	}

	private HeroSchema FindCustomHero(string id)
	{
		return mCustomHeroes.Find((HeroSchema s) => string.Equals(s.id, id, StringComparison.OrdinalIgnoreCase));
	}

	private DataBundleRecordHandle<HeroSchema> FindBaseZombieHeroHandle()
	{
		DataBundleRecordHandle<HeroSchema> dataBundleRecordHandle = FindBuiltInHeroHandle("HeroZombie");
		if (dataBundleRecordHandle == null)
		{
			dataBundleRecordHandle = FindBuiltInHeroHandle("ZombieHero");
		}
		return dataBundleRecordHandle;
	}

	private HeroSchema FindBaseZombieHeroSchema()
	{
		DataBundleRecordHandle<HeroSchema> dataBundleRecordHandle = FindBaseZombieHeroHandle();
		return (dataBundleRecordHandle != null) ? dataBundleRecordHandle.Data : null;
	}
}
