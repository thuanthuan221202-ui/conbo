using System.Collections.Generic;
using UnityEngine;

public class EnemiesDatabase : Singleton<EnemiesDatabase>
{
	private Dictionary<string, DataBundleRecordHandle<EnemySchema>> mData = new Dictionary<string, DataBundleRecordHandle<EnemySchema>>();

	private string[] mAllIDs;

	private Dictionary<string, GameObject> characterObjects = new Dictionary<string, GameObject>();

	private Dictionary<string, EnemySchema> mHeroEnemies = new Dictionary<string, EnemySchema>();

	private bool mHeroEnemiesBuilt;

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
		mHeroEnemiesBuilt = false;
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
		if (mHeroEnemiesBuilt)
		{
			return;
		}
		if (!Singleton<HeroesDatabase>.Exists || Singleton<HeroesDatabase>.Instance.AllHeroes == null || Singleton<HeroesDatabase>.Instance.AllHeroes.Count == 0)
		{
			return;
		}
		mHeroEnemiesBuilt = true;
		List<DataBundleRecordHandle<HeroSchema>> heroes = Singleton<HeroesDatabase>.Instance.AllHeroes;
		for (int i = 0; i < heroes.Count; i++)
		{
			HeroSchema hs = (heroes[i] != null) ? heroes[i].Data : null;
			if (hs == null || DataBundleRecordKey.IsNullOrEmpty(hs.resources))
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
		}
		CacheSimpleIDList();
	}

	private void SyncHeroEnemyWeapons(EnemySchema es)
	{
		if (es == null || string.IsNullOrEmpty(es.enemyHeroId) || !Singleton<HeroesDatabase>.Exists)
		{
			return;
		}
		HeroSchema hs = Singleton<HeroesDatabase>.Instance[es.enemyHeroId];
		if (hs == null)
		{
			return;
		}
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
		EnemySchema heroEs;
		if (mHeroEnemies.TryGetValue(id, out heroEs))
		{
			SyncHeroEnemyWeapons(heroEs);
			if (WeakGlobalMonoBehavior<InGameImpl>.Exists && !characterObjects.ContainsKey(id))
			{
				GameObject go = CharacterSchema.Deserialize(heroEs.resources);
				go.SetActive(false);
				characterObjects[id] = go;
			}
			return;
		}
		DataBundleResourceGroup dataBundleResourceGroup = ((!WeakGlobalMonoBehavior<InGameImpl>.Exists) ? DataBundleResourceGroup.Preview : DataBundleResourceGroup.InGame);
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
		if (!WeakGlobalMonoBehavior<InGameImpl>.Exists)
		{
			return;
		}
		foreach (string id in ids)
		{
			EnemySchema heroEs;
			if (mHeroEnemies.TryGetValue(id, out heroEs))
			{
				SyncHeroEnemyWeapons(heroEs);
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
