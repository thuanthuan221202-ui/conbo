using System;
using System.Collections.Generic;
using UnityEngine;

public class AbilitiesDatabase : Singleton<AbilitiesDatabase>
{
	public abstract class AbilityData
	{
		public delegate void OnBuildStoreDataFunc(string id, List<StoreData.Item> items);

		public string id;

		public OnBuildStoreDataFunc OnBuildStoreData;

		public OnAbilityActivateFunc OnActivate;

		public OnAbilityExecuteFunc OnExecute;

		public SDFTreeNode registryData;

		public AbilitySchema schema { get; private set; }

		public DataBundleRecordHandle<AbilitySchema> handle { get; private set; }

		protected AbilityData(AbilitySchema data)
		{
			id = data.id;
			schema = data;
		}

		public AbilityData(string abId)
		{
			id = abId;
			handle = new DataBundleRecordHandle<AbilitySchema>(UdamanTableName, abId);
			schema = handle.Data;
			if (schema != null)
			{
				schema.Initialize(UdamanTableName);
			}
		}

		public void Initialize(OnAbilityActivateFunc activateFunc, OnAbilityExecuteFunc execFunc, OnBuildStoreDataFunc storeBuildDataFunc)
		{
			OnActivate = (Character executor) =>
			{
				activateFunc(executor);
			};
			OnExecute = (Character executor) =>
			{
				execFunc(executor);
			};
			OnBuildStoreData = storeBuildDataFunc;
		}

		public void Initialize(OnAbilityExecuteFunc execFunc, OnBuildStoreDataFunc storeBuildDataFunc)
		{
			OnExecute = (Character executor) =>
			{
				execFunc(executor);
			};
			OnBuildStoreData = storeBuildDataFunc;
		}

		public void EnsureDataCached()
		{
			if (registryData == null)
			{
				registryData = SDFTree.LoadFromResources("TextDB/Abilities/" + id);
			}
		}
	}

	private sealed class PixelSpellData : AbilityData
	{
		public PixelSpellData(string spell, AbilitySchema template) : base(AbilitySchema.CreatePixelSpell(spell, template))
		{
			Initialize(actor => PixelSpell.Execute(actor, spell), StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly);
		}
	}

	private class AbilityDataHandler<T> : AbilityData where T : AbilityHandler, new()
	{
		private T mAbilityHandler = new T();

		public AbilityDataHandler(string strID, OnBuildStoreDataFunc onBuildStoreData)
			: base(strID)
		{
			mAbilityHandler.schema = base.schema;
			Initialize((Character executor) =>
			{
				mAbilityHandler.Activate(executor);
			}, (Character executor) =>
			{
				mAbilityHandler.Execute(executor);
			}, onBuildStoreData);
		}
	}

	private class AbilityDataComponent<T> : AbilityData where T : AbilityHandlerComponent
	{
		public AbilityDataComponent(string strID, OnBuildStoreDataFunc onBuildStoreData)
			: base(strID)
		{
			Initialize((Character executor) =>
			{
				AttachAbilityHandler(base.schema, executor);
			}, onBuildStoreData);
		}

		public static void AttachAbilityHandler(AbilitySchema abSchema, Character executor)
		{
			GameObject gameObject = abSchema.prefab;
			if (executor != null && !executor.LeftToRight && abSchema.rightToLeftPrefab != null)
			{
				gameObject = abSchema.rightToLeftPrefab;
			}
			GameObject gameObject2 = ((gameObject != null) ? GameObjectPool.DefaultObjectPool.Acquire(gameObject) : new GameObject(abSchema.id + "_handler"));
			T val = gameObject2.GetComponent<T>();
			if (val == null)
			{
				val = gameObject2.AddComponent<T>();
			}
			val.Init(abSchema, executor);
		}
	}

	public delegate void OnAbilityActivateFunc(Character executor);

	public delegate void OnAbilityExecuteFunc(Character executor);

	private const string kZombieMultiplayerExplosiveCartAbility = "ExplosiveCart";

	private const string kZombieMultiplayerSummonTornadoAbility = "SummonTornado";

	private List<AbilityData> mData;

	private string[] mAllIDs;

	private List<string> mGlobalIDs;

	public static string UdamanTableName
	{
		get
		{
			return "Abilities";
		}
	}

	public string[] allIDs
	{
		get
		{
			return mAllIDs;
		}
	}

	public List<string> GlobalAbilityIDs
	{
		get
		{
			return mGlobalIDs;
		}
	}

	public AbilitySchema[] AllAbilitiesForActiveHero
	{
		get
		{
			return GetAbilitiesForHeroInCurrentMode(Singleton<Profile>.Instance.heroID);
		}
	}

	public AbilitySchema this[string id]
	{
		get
		{
			AbilityData abilityData = Seek(id);
			if (abilityData != null)
			{
				return abilityData.schema;
			}
			return null;
		}
	}

	public AbilitiesDatabase()
	{
		ResetCachedData();
	}

	public void ResetCachedData()
	{
		mData = new List<AbilityData>();
		if (DataBundleRuntime.Instance != null && DataBundleRuntime.Instance.Initialized)
		{
			mData.Add(new AbilityDataHandler<KatanaSlashHandler>("KatanaSlash", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataHandler<KatanaSlashHandler>("LifeSteal", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataHandler<GraveHandsHandler>("GraveHands", StoreAvailability_Abilities.GetAbilityUpgrade_SummonLightning));
			mData.Add(new AbilityDataHandler<NightOfTheDeadHandler>("NightOfTheDead", StoreAvailability_Abilities.GetAbilityUpgrade_NightOfTheDead));
			mData.Add(new AbilityDataHandler<SummonLightningHandler>("SummonLightning", StoreAvailability_Abilities.GetAbilityUpgrade_SummonLightning));
			mData.Add(new AbilityDataComponent<LethargyHandler>("Lethargy", StoreAvailability_Abilities.GetAbilityUpgrade_Lethargy));
			if (HasAbilitySchemaRecord("LethargyZM"))
			{
				mData.Add(new AbilityDataComponent<LethargyHandler>("LethargyZM", StoreAvailability_Abilities.GetAbilityUpgrade_Lethargy));
			}
			mData.Add(new AbilityDataHandler<DivineInterventionHandler>("DivineIntervention", StoreAvailability_Abilities.GetAbilityUpgrade_DivineIntervention));
			if (HasAbilitySchemaRecord("DivineInterventionZM"))
			{
				mData.Add(new AbilityDataHandler<DivineInterventionHandler>("DivineInterventionZM", StoreAvailability_Abilities.GetAbilityUpgrade_DivineIntervention));
			}
			if (HasAbilitySchemaRecord("DragonAttack"))
			{
				mData.Add(new AbilityDataComponent<DragonAttackHandler>("DragonAttack", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			}
			mData.Add(new AbilityDataComponent<SummonTornadoHandler>("SummonTornado", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataComponent<TroopTrampleHandler>("GiantWave", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataComponent<DivineWindHandler>("DivineWind", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataComponent<ThunderStrikeHandler>("ThunderStrike", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataComponent<DaggerBarrageHandler>("DaggerBarrage", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataHandler<ExplosiveCartHandler>("ExplosiveCart", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataHandler<DragonDamageHandler>("DragonDamage", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataComponent<FlashBombHandler>("FlashBomb", StoreAvailability_Abilities.GetAbilityUpgrade_FlashBomb));
			mData.Add(new AbilityDataComponent<SoulBurnHandler>("SoulBurn", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataComponent<MysticFlameHandler>("MysticFlame", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataHandler<RepelHandler>("Repel", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataComponent<SetTrapHandler>("SetTrap", StoreAvailability_Abilities.GetAbilityUpgrade_SetTrap));
			mData.Add(new AbilityDataComponent<InspireHandler>("Inspire", StoreAvailability_Abilities.GetAbilityUpgrade_Inspire));
			mData.Add(new AbilityDataComponent<InvincibilityHandler>("Invincibility", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataComponent<DestructionHandler>("Destruction", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataHandler<TagTeamHandler>("TagTeam", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataHandler<FriendshipHandler>("Friendship", StoreAvailability_Abilities.GetAbilityUpgrade_DamageOnly));
			mData.Add(new AbilityDataHandler<LegendaryStrikeLightningHandler>("LSLightningStrike", null));
			mData.Add(new AbilityDataComponent<LegendaryStrikeArrowHandler>("LSArrowVolley", null));
			mData.Add(new AbilityDataHandler<LegendaryStrikeRaiseDeadHandler>("LSRaiseDead", null));
			mData.Add(new AbilityDataComponent<LegendaryStrikeTornadoHandler>("LSTornado", null));
			mData.Add(new PixelSpellData(PixelSpell.Swords, this["ExplosiveCart"]));
			mData.Add(new PixelSpellData(PixelSpell.Cavalry, this["SummonTornado"]));
			CacheSimpleIDList();
			mGlobalIDs = new List<string>(DataBundleRuntime.Instance.GetRecordKeys(typeof(AbilitiesListSchema), "AbilitiesGlobal", false));
			mGlobalIDs.Add(PixelSpell.Swords);
			mGlobalIDs.Add(PixelSpell.Cavalry);
		}
	}

	private static bool HasAbilitySchemaRecord(string abilityID)
	{
		return DataBundleRuntime.Instance != null && DataBundleRuntime.Instance.GetRecordKeys(typeof(AbilitySchema), UdamanTableName, false).Contains(abilityID);
	}

	private void OnExecute_GraveHands(Character activator)
	{
	}

	private void OnExecute_GroundShock(Character activator)
	{
	}

	public void GetAbilityInfoByName(string abilityID, out string animName, out OnAbilityActivateFunc activateFunc, out OnAbilityExecuteFunc execFunc)
	{
		AbilityData abilityData = Seek(abilityID);
		if (abilityData.schema != null)
		{
			animName = abilityData.schema.animName;
		}
		else
		{
			animName = string.Empty;
		}
		execFunc = abilityData.OnExecute;
		activateFunc = abilityData.OnActivate;
	}

	public bool Contains(string id)
	{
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

	public string GetAttribute(string abilityID, string attributeName)
	{
		AbilityData abilityData = Seek(abilityID);
		if (abilityData == null)
		{
			return string.Empty;
		}
		abilityData.EnsureDataCached();
		int level = Mathf.Clamp(Singleton<Profile>.Instance.GetAbilityLevel(abilityID), 1, abilityData.registryData.childCount);
		return GetAttribute(abilityID, attributeName, level);
	}

	public string GetNextLevelAttribute(string abilityID, string attributeName)
	{
		AbilityData abilityData = Seek(abilityID);
		if (abilityData == null)
		{
			return string.Empty;
		}
		abilityData.EnsureDataCached();
		int level = Mathf.Clamp(Singleton<Profile>.Instance.GetAbilityLevel(abilityID) + 1, 1, abilityData.registryData.childCount);
		return GetAttribute(abilityID, attributeName, level);
	}

	public T Extrapolate<T>(string abilityID, string infiniteUpgradableAttributeName, string attributeName)
	{
		AbilityData abilityData = Seek(abilityID);
		if (abilityData == null)
		{
			return default(T);
		}
		abilityData.EnsureDataCached();
		int abilityLevel = Singleton<Profile>.Instance.GetAbilityLevel(abilityID);
		if (infiniteUpgradableAttributeName == string.Empty || !abilityData.registryData.hasAttribute(infiniteUpgradableAttributeName))
		{
			return InfiniteUpgrades.SnapToHighest<T>(abilityData.registryData, attributeName, abilityLevel);
		}
		return InfiniteUpgrades.Extrapolate<T>(abilityData.registryData, infiniteUpgradableAttributeName, attributeName, abilityLevel);
	}

	public int GetMaxLevel(string abilityID)
	{
		AbilityData abilityData = Seek(abilityID);
		if (abilityData != null)
		{
			if (abilityData.schema != null)
			{
				return abilityData.schema.levelData.Length;
			}
			abilityData.EnsureDataCached();
			for (int i = 1; i < 1000; i++)
			{
				if (abilityData.registryData.to(i) == null)
				{
					return i - 1;
				}
			}
		}
		return -1;
	}

	public AbilitySchema[] GetAbilitiesForHeroInCurrentMode(string heroId)
	{
		return GetAbilitiesForHero(heroId, ModeAvailabilityRules.IsMultiplayerContext());
	}

	public bool CanHeroUseAbilityForMultiplayer(string heroId, string abilityId)
	{
		return CanHeroUseAbility(heroId, abilityId, true);
	}

	public AbilitySchema[] GetAbilitiesForHero(string heroId, bool includeZombieMultiplayerAbilities)
	{
		HeroSchema heroSchema = ResolveHeroSchemaForAbilityLookup(heroId);
		if (heroSchema == null || heroSchema.Abilities == null)
		{
			return new AbilitySchema[0];
		}
		if (!ShouldIncludeZombieMultiplayerAbilities(heroId, includeZombieMultiplayerAbilities))
		{
			return heroSchema.Abilities;
		}
		List<AbilitySchema> list = new List<AbilitySchema>(heroSchema.Abilities);
		AddAbilityIfMissing(list, "ExplosiveCart");
		AddAbilityIfMissing(list, "SummonTornado");
		return list.ToArray();
	}

	private bool CanHeroUseAbility(string heroId, string abilityId, bool includeZombieMultiplayerAbilities)
	{
		if (string.IsNullOrEmpty(heroId) || string.IsNullOrEmpty(abilityId))
		{
			return false;
		}
		HeroSchema heroSchema = ResolveHeroSchemaForAbilityLookup(heroId);
		if (heroSchema == null || heroSchema.Abilities == null)
		{
			return false;
		}
		if (HasAbility(heroSchema.Abilities, abilityId))
		{
			return true;
		}
		return ShouldIncludeZombieMultiplayerAbilities(heroId, includeZombieMultiplayerAbilities) && IsZombieMultiplayerAbility(abilityId) && this[abilityId] != null;
	}

	private HeroSchema ResolveHeroSchemaForAbilityLookup(string heroId)
	{
		if (string.IsNullOrEmpty(heroId) || !Singleton<HeroesDatabase>.Exists)
		{
			return null;
		}
		if (ModeAvailabilityRules.IsZombieExclusiveHeroId(heroId))
		{
			HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance["HeroZombie"];
			if (heroSchema != null)
			{
				return heroSchema;
			}
		}
		HeroSchema heroSchema2 = Singleton<HeroesDatabase>.Instance[heroId];
		if (heroSchema2 != null)
		{
			return heroSchema2;
		}
		return Singleton<HeroesDatabase>.Instance.ResolveSchemaForLoadout(heroId);
	}

	private bool ShouldIncludeZombieMultiplayerAbilities(string heroId, bool includeZombieMultiplayerAbilities)
	{
		return includeZombieMultiplayerAbilities && ModeAvailabilityRules.IsZombieExclusiveHeroId(heroId);
	}

	private bool IsZombieMultiplayerAbility(string abilityId)
	{
		return string.Equals(abilityId, "ExplosiveCart", StringComparison.OrdinalIgnoreCase) || string.Equals(abilityId, "SummonTornado", StringComparison.OrdinalIgnoreCase);
	}

	private bool HasAbility(IEnumerable<AbilitySchema> abilities, string abilityId)
	{
		if (abilities == null || string.IsNullOrEmpty(abilityId))
		{
			return false;
		}
		foreach (AbilitySchema ability in abilities)
		{
			if (ability != null && string.Equals(ability.id, abilityId, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private void AddAbilityIfMissing(List<AbilitySchema> abilities, string abilityId)
	{
		if (abilities != null && !HasAbility(abilities, abilityId))
		{
			AbilitySchema abilitySchema = this[abilityId];
			if (abilitySchema != null)
			{
				abilities.Add(abilitySchema);
			}
		}
	}

	public List<HeroSchema> HeroesUsingAbility(string abilityID)
	{
		string text = abilityID + ": ";
		List<HeroSchema> list = new List<HeroSchema>();
		string[] array = Singleton<HeroesDatabase>.Instance.AllIDs;
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance[text2];
			AbilitySchema[] abilities = heroSchema.Abilities;
			AbilitySchema[] array3 = abilities;
			foreach (AbilitySchema abilitySchema in array3)
			{
				if (abilityID == abilitySchema.id)
				{
					list.Add(heroSchema);
					text = text + text2 + ", ";
					break;
				}
			}
		}
		return list;
	}

	public bool IsAbilityAvailableForCurrentMode(string abilityID)
	{
		if (string.IsNullOrEmpty(abilityID) || !Singleton<HeroesDatabase>.Exists)
		{
			return false;
		}
		List<HeroSchema> list = HeroesUsingAbility(abilityID);
		foreach (HeroSchema item in list)
		{
			if (item != null && Singleton<HeroesDatabase>.Instance.IsHeroAvailableForCurrentMode(item))
			{
				return true;
			}
		}
		return false;
	}

	private void CacheSimpleIDList()
	{
		mAllIDs = new string[mData.Count];
		mGlobalIDs = new List<string>();
		int num = 0;
		foreach (AbilityData mDatum in mData)
		{
			mAllIDs[num++] = mDatum.id;
		}
	}

	private AbilityData Seek(string abilityID)
	{
		foreach (AbilityData mDatum in mData)
		{
			if (mDatum.id == abilityID)
			{
				return mDatum;
			}
		}
		return null;
	}

	public AbilitySchema GetSchema(string abilityID)
	{
		foreach (AbilityData mDatum in mData)
		{
			if (mDatum.schema != null && mDatum.id == abilityID)
			{
				return mDatum.schema.ShallowCopy();
			}
		}
		return null;
	}

	private string GetAttribute(string abilityID, string attributeName, int level)
	{
		AbilityData abilityData = Seek(abilityID);
		if (abilityData == null)
		{
			return string.Empty;
		}
		abilityData.EnsureDataCached();
		if (abilityData.registryData.hasAttribute(attributeName))
		{
			return Singleton<Localizer>.Instance.Parse(abilityData.registryData[attributeName]);
		}
		SDFTreeNode sDFTreeNode = abilityData.registryData.to(level);
		if (sDFTreeNode != null && sDFTreeNode.hasAttribute(attributeName))
		{
			return Singleton<Localizer>.Instance.Parse(sDFTreeNode[attributeName]);
		}
		return string.Empty;
	}

	public void BuildStoreData(string abilityID, List<StoreData.Item> items)
	{
		AbilityData abilityData = Seek(abilityID);
		if (abilityData != null)
		{
			abilityData.OnBuildStoreData?.Invoke(abilityID, items);
		}
	}

	public void LoadFrontEndData()
	{
		foreach (AbilityData mDatum in mData)
		{
			mDatum.handle?.Load(DataBundleResourceGroup.FrontEnd, false, null);
		}
	}

	public void LoadInGameData(List<string> ids, bool unloadNotFound)
	{
		List<string> list = ids;
		if (Singleton<Profile>.Instance.inMultiplayerWave || CustomWaveConfig.HasCustomOpponent || CustomWaveConfig.HasAnyCustomLegendaryStrike)
		{
			list = new List<string>();
			foreach (string id in ids)
			{
				list.Add(id);
			}
			if (Singleton<Profile>.Instance.inMultiplayerWave || CustomWaveConfig.HasAnyCustomLegendaryStrike)
			{
				for (int i = 0; i < 4; i++)
				{
					list.Add(PlayerWaveEventData.LegendaryStrikeID[i]);
				}
			}
			if (Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout != null)
			{
				foreach (string abilityId in Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.abilityIdList)
				{
					if (!string.IsNullOrEmpty(abilityId) && !list.Contains(abilityId))
					{
						list.Add(abilityId);
					}
				}
			}
			if (CustomWaveConfig.HasCustomOpponent && !string.IsNullOrEmpty(CustomWaveConfig.EnemyCharm) && Singleton<CharmsDatabase>.Exists)
			{
				CharmSchema eCharm = Singleton<CharmsDatabase>.Instance[CustomWaveConfig.EnemyCharm];
				if (eCharm != null && !DataBundleRecordKey.IsNullOrEmpty(eCharm.abilityToActivate))
				{
					string eCharmAb = DataBundleRuntime.RecordKey(eCharm.abilityToActivate.Key.ToString());
					if (!string.IsNullOrEmpty(eCharmAb) && !list.Contains(eCharmAb))
					{
						list.Add(eCharmAb);
					}
				}
			}
		}
		foreach (AbilityData mDatum in mData)
		{
			if (mDatum.handle == null) continue;
			if (list.Contains(mDatum.handle.Data.id))
			{
				mDatum.handle.Load(DataBundleResourceGroup.InGame, true, null);
			}
			else if (unloadNotFound)
			{
				mDatum.handle?.Unload();
			}
		}
	}

	public void UnloadData()
	{
		foreach (AbilityData mDatum in mData)
		{
			mDatum.handle?.Unload();
		}
	}
}
