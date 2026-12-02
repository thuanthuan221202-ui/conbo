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
		mHeroEnemiesBuilt = false;
		mAllyEnemiesBuilt = false;
		if (DataBundleRuntime.Instance == null || !DataBundleRuntime.Instance.Initialized)
		{
			return;
		}
		foreach (string item in DataBundleRuntime.Instance.EnumerateRecordKeys(typeof(EnemySchema), "Enemies"))
		{
			DataBundleRecordHandle<EnemySchema> dataBundleRecordHandle = new DataBundleRecordHandle<EnemySchema>("Enemies", item);
			mData[dataBundleRecordHandle.Data.id] = dataBundleRecordHandle;
		}
		CacheSimpleIDList();
	}

	private void EnsureHeroEnemiesBuilt()
	{
		bool addedAny = false;
		if (!mHeroEnemiesBuilt && Singleton<HeroesDatabase>.Exists && Singleton<HeroesDatabase>.Instance.AllHeroes != null && Singleton<HeroesDatabase>.Instance.AllHeroes.Count > 0)
		{
			mHeroEnemiesBuilt = true;
			List<DataBundleRecordHandle<HeroSchema>> heroes = Singleton<HeroesDatabase>.Instance.AllHeroes;
			for (int i = 0; i < heroes.Count; i++)
			{
				HeroSchema hs = (heroes[i] != null) ? heroes[i].Data : null;
				if (hs == null || hs.disabled || DataBundleRecordKey.IsNullOrEmpty(hs.resources))
				{
					continue;
				}
				int hLvl = Singleton<Profile>.Exists ? Mathf.Max(3, Singleton<Profile>.Instance.GetHeroLevel(hs.id)) : 3;
				int wLvl = Singleton<Profile>.Exists ? Mathf.Max(3, Singleton<Profile>.Instance.GetMeleeWeaponLevel(hs.id)) : 3;
				int bLvl = Singleton<Profile>.Exists ? Mathf.Max(3, Singleton<Profile>.Instance.GetRangedWeaponLevel(hs.id)) : 3;
				hs.LoadCachedResources(wLvl, bLvl, 1, true);

				EnemySchema es = new EnemySchema();
				es.id = "EnemyHero_" + hs.id;
				es.enemyHeroId = hs.id;
				es.displayName = hs.displayName;
				es.resources = hs.resources;
				es.boss = true;
				es.health = Mathf.Max(200, Mathf.RoundToInt(hs.MaxHealth(hLvl)));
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
					es.meleeDamage = Mathf.RoundToInt(hs.MeleeWeapon.Damage(wLvl));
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
					es.bowDamage = Mathf.RoundToInt(hs.RangedWeapon.Damage(bLvl));
					es.rangedWeaponPrefab = rl.prefab;
					es.projectile = rl.projectile;
				}
				mHeroEnemies[es.id] = es;
				addedAny = true;
			}
		}

		if (!mAllyEnemiesBuilt && Singleton<HelpersDatabase>.Exists)
		{
			HelperSchema[] rawHelpers = Singleton<HelpersDatabase>.Instance.RawHelpers;
			if (rawHelpers != null && rawHelpers.Length > 0)
			{
				mAllyEnemiesBuilt = true;
				for (int i = 0; i < rawHelpers.Length; i++)
				{
					HelperSchema h = rawHelpers[i];
					if (h == null || h.isMount || !string.IsNullOrEmpty(h.monsterEnemyId) || DataBundleRecordKey.IsNullOrEmpty(h.resources) || h.Levels == null || h.Levels.Length == 0)
					{
						continue;
					}
					int lvl = Singleton<Profile>.Exists ? Mathf.Max(3, Singleton<Profile>.Instance.GetHelperLevel(h.id)) : 3;
					HelperLevelSchema hl = h.GetLevel(lvl);
					if (hl == null || hl.health <= 0)
					{
						continue;
					}
					EnemySchema es = new EnemySchema();
					es.id = "EnemyAlly_" + h.id;
					es.enemyAllyId = h.id;
					es.displayName = h.displayName;
					es.resources = h.resources;
					es.boss = h.unique;
					es.health = hl.health;
					es.speedMin = (hl.speedMin > 0f) ? hl.speedMin : 2.0f;
					es.speedMax = (hl.speedMax > 0f) ? hl.speedMax : es.speedMin;
					es.meleeRange = hl.meleeRange;
					es.meleeDamage = hl.meleeDamage;
					es.bowRange = hl.bowRange;
					es.bowDamage = hl.bowDamage;
					es.attackFrequency = (h.attackFrequency > 0.1f) ? h.attackFrequency : 1.2f;
					es.knockbackPower = hl.knockbackPower;
					es.knockbackResistance = hl.knockbackResistance;
					es.usesBladeWeapon = h.usesBladeWeapon;
					es.exploseOnMelee = h.exploseOnMelee;
					es.canMeleeFliers = h.canMeleeFliers;
					es.blocksHeroMovement = h.blocksHeroMovement;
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
					mHeroEnemies[es.id] = es;
					addedAny = true;
				}
			}
		}

		if (addedAny)
		{
			CacheSimpleIDList();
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
		if (!string.IsNullOrEmpty(es.enemyHeroId) && Singleton<HeroesDatabase>.Exists)
		{
			HeroSchema hs = Singleton<HeroesDatabase>.Instance[es.enemyHeroId];
			if (hs != null)
			{
				int wLvl = Singleton<Profile>.Exists ? Mathf.Max(3, Singleton<Profile>.Instance.GetMeleeWeaponLevel(hs.id)) : 3;
				int bLvl = Singleton<Profile>.Exists ? Mathf.Max(3, Singleton<Profile>.Instance.GetRangedWeaponLevel(hs.id)) : 3;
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
			HelperSchema helper = Singleton<HelpersDatabase>.Instance[es.enemyAllyId];
			if (helper != null)
			{
				es.meleeWeaponPrefab = helper.meleeWeaponPrefab;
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
