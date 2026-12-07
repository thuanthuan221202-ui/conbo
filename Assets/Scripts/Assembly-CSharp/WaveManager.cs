using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public class WaveManager : WeakGlobalInstance<WaveManager>
{
	private enum CommandType
	{
		Spawn = 0,
		Delay = 1,
		LegionTag = 2,
		UserDefined = 3,
		Num = 4,
		Unknown = 5
	}

	public enum WaveType
	{
		Wave_SinglePlayer = 0,
		Wave_Bonus = 1,
		Wave_Multiplayer = 2,
		Wave_DailyChallenge = 3
	}

	public class WaveRecyclingMultipliers
	{
		public float enemiesHealth = 1f;

		public float enemiesDamages = 1f;

		public float drops = 1f;
	}

	public delegate void OnLegionCallback();

	private const string kRevivePotionRewardId = "revivePotion";

	private const string kZombieRevivePotionRewardId = "revivePotion_ZM";

	private const string kBonusWavesTable = "BonusWaves";

	private const float kSpawnDelayTimerMin = 1f;

	private const float kSpawnDelayTimerMax = 4f;

	private const int kEnemiesMax = 10;

	private const int kEndlessEnemyReplaceStartWave = 51;

	private const int kEndlessEnemyReplaceEndWave = 999;

	private const int kEndlessSceneRandomStartWave = 52;

	private const int kEndlessSceneRandomEndWave = 999;

	private const int kZombieVillageArchersStartWave = 11;

	private const int kZombieVillageArchersInterval = 11;

	private const int kZombieBellStartWave = 20;

	private const int kZombieBellInterval = 20;

	private const string kClassicWavesTable = "Waves";

	private const string kEndlessSceneBattlefield = "Battlefield";

	private const string kEndlessSceneMountainLookoutDay = "MountainLookout";

	private const string kEndlessSceneMountainLookoutNight = "MountainLookout_Night";

	private const string kEndlessSceneWalledFortressDay = "WalledFortress";

	private const string kEndlessSceneWalledFortressNight = "WalledFortress_Night";

	private const string kEndlessSceneZenGardenDay = "ZenGarden_day";

	private const string kEndlessSceneZenGardenNight = "ZenGarden_night";

	private const string kEndlessSceneMusicBattlefield = "MusicEvents.BGM_Battlefield";

	private const string kEndlessSceneMusicMountainLookoutDay = "MusicEvents.BGM_MountainOutlook_Day";

	private const string kEndlessSceneMusicMountainLookoutNight = "MusicEvents.BGM_MountainOutlook_Night";

	private const string kEndlessSceneMusicWalledFortressDay = "MusicEvents.BGM_Walledfortress_Day";

	private const string kEndlessSceneMusicWalledFortressNight = "MusicEvents.BGM_Walledfortress_Night";

	private const string kEndlessSceneMusicZenGardenDay = "MusicEvents.BGM_ZenGarden_Day";

	private const string kEndlessSceneMusicZenGardenNight = "MusicEvents.BGM_ZenGarden_Night";

	private const int kMultiplayerSceneCooldownMatches = 2;

	private static readonly string[] kMultiplayerRandomScenes = new string[7] { "Battlefield", "MountainLookout", "MountainLookout_Night", "WalledFortress", "WalledFortress_Night", "ZenGarden_day", "ZenGarden_night" };

	private static readonly System.Random sMultiplayerSceneRandom = new System.Random(Environment.TickCount ^ DateTime.UtcNow.Ticks.GetHashCode());

	private static readonly List<int> sRemainingMultiplayerSceneIndices = new List<int>();

	private static readonly List<int> sMultiplayerSceneCooldownIndices = new List<int>();

	private const string kEndlessEnemyHorsemanToken = "horseman";

	private const string kEndlessEnemyHorsemanReplaceTo = "Enemies.evil_komusou";

	private const string kEndlessEnemyZombieSplit2From = "Enemies.Zombie_Split_2";

	private const string kEndlessEnemyCrawlingTorsoHardFrom = "Enemies.CrawlingTorso_Hard";

	private const string kEndlessEnemyHWarhammerFrom = "Enemies.h_zombie_warhammer";

	private const string kEndlessEnemyHWarhammerTo = "Enemies.evil_oni";

	private const string kEndlessEnemyLWarhammerFrom = "Enemies.l_zombie_warhammer";

	private const string kEndlessEnemyLWarhammerTo = "Enemies.evil_nobusuma";

	private const string kEndlessEnemyHSpearFrom = "Enemies.h_zombie_spear";

	private const string kEndlessEnemyHSpearTo = "Enemies.evil_chochinobake";

	private const string kEndlessEnemyHSwordFrom = "Enemies.h_zombie_sword";

	private const string kEndlessEnemyHSwordTo = "Enemies.evil_wayundo_metal";

	private const string kEndlessEnemyNecromancerFrom = "Enemies.necromancer";

	private const string kEndlessEnemyHBow3From = "Enemies.h_zombie_bow_3";

	private const string kEndlessEnemyRandomRangedSwapA = "Enemies.evil_tengu_air";

	private const string kEndlessEnemyRandomRangedSwapB = "Enemies.evil_zombie_gun";

	private const string kEndlessEnemyJurogumoFrom = "Enemies.jurogumo";

	private const string kEndlessEnemyHarionagoFrom = "Enemies.Harionago";

	private const string kEndlessEnemyRandomBossSwapA = "Enemies.evil_takeda";

	private const string kEndlessEnemyRandomBossSwapB = "Enemies.evil_wayundo_fire";

	private const string kEndlessEnemyShutenDojiKinFrom = "Enemies.ShutenDoji_Kin";

	private const string kEndlessEnemyRandomKinSwapA = "Enemies.evil_taiko_drummer";

	private const string kEndlessEnemyRandomKinSwapB = "Enemies.evil_wayundo_wood";

	private const string kEndlessEnemyRandomKinSwapC = "Enemies.evil_wayundo_wood_2";

	private const string kEndlessEnemyRandomKinSwapD = "Enemies.evil_wayundo_wood_4";

	private const string kEndlessEnemyRandomKinSwapE = "Enemies.evil_wayundo_wood_3";

	private const string kEndlessEnemyNobusumaAltFrom = "Enemies.nobusuma_alt";

	private const string kEndlessEnemyNobusumaAltTo = "Enemies.evil_zombie_sword";

	private const string kEndlessEnemyOnmorakiFrom = "Enemies.Onmoraki";

	private const string kEndlessEnemyOnmorakiAltFrom = "Enemies.Onmoraki_Alt";

	private const string kEndlessEnemyTenguFrom = "Enemies.tengu";

	private const string kEndlessEnemyTenguAirFrom = "Enemies.tengu_air";

	private const string kEndlessEnemyOnmorakiSwapTargetA = "Enemies.tengu_air";

	private const string kEndlessEnemyOnmorakiSwapTargetB = "Enemies.evil_onibaba";

	private const string kEndlessEnemyTenguFamilySwapTo = "Enemies.evil_onibaba";

	private const string kEndlessEnemyChochinobakeAltFrom = "Enemies.chochinobake_alt";

	private const string kEndlessEnemyChochinobakeRedFrom = "Enemies.Chochinobake_Red";

	private const string kEndlessEnemyChochinobakeSwapTo = "Enemies.evil_tengu";

	private const string kEndlessEnemyTaikoDrummerFrom = "Enemies.taiko_drummer";

	private const string kEndlessEnemyTaikoDrummerSwapTo = "Enemies.taiko_drummer_2";

	private const string kEndlessEnemyNioGuardianFrom = "Enemies.Nio_Guardian";

	private const string kEndlessEnemyOniFrom = "Enemies.oni";

	private const string kEndlessEnemyNioGuardianOniSwapTo = "Enemies.evil_zombie_warhammer";

	private const string kEndlessEnemyOnibabaFrom = "Enemies.onibaba";

	private const string kEndlessEnemyOnibabaSwapTo = "Enemies.evil_horseman";

	private const string kEndlessEnemyKomusou2From = "Enemies.komusou_2";

	private const string kEndlessEnemyKomusou2To = "Enemies.evil_oni_boss";

	private static WaveSchema sPreparedWaveData;

	private static int sPreparedWaveIndex = -1;

	private static WaveType sPreparedWaveType;

	private static string sPreparedWaveModeId = string.Empty;

	private string specialBossName = string.Empty;

	private int mWaveIndex;

	private WaveType mWaveType;

	private BoxCollider mEnemiesSpawnArea;

	private float mZTarget;

	private WaveSchema waveRootData;

	private Dictionary<string, CharacterData> mCharacterDataPool = new Dictionary<string, CharacterData>();

	private DataBundleTableHandle<HelperEnemySwapSchema> mCorruptionSwapData;

	private DataBundleTableHandle<EnemySwapSchema> mDeathSwapData;

	private WaveRecyclingMultipliers mLevelMultipliers = new WaveRecyclingMultipliers();

	private int mNextCommandToRun;

	private float mSpawnDelayTimer;

	private bool mSkipNextLegion;

	private string mTutorial = string.Empty;

	private int mTotalNumEnemies;

	private int mSpawnedEnemiesSoFar;

	private int mEnemiesKilledSoFar;

	private int mFreeEnemyMounts;
	private float mNextFreeEnemyMountTime;
	private readonly Dictionary<Character, Character> mIncomingEnemyMounts = new Dictionary<Character, Character>();
	private readonly List<Character> mFinishedMountTrips = new List<Character>();

	private List<string> mAllDifferentEnemies = new List<string>();

	private List<int> mLegionMarkers = new List<int>();

	private int mVillageArchersLevel;

	private int mBellLevel;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private OnLegionCallback onLegionStart__BackingField;

	public bool isDone
	{
		get
		{
			return mNextCommandToRun >= waveRootData.Commands.Length && specialBossName == string.Empty;
		}
	}

	public WaveSchema Data
	{
		get
		{
			return waveRootData;
		}
	}

	public DataBundleRecordKey WaveRecordKey { get; private set; }

	public int totalEnemies
	{
		get
		{
			return mTotalNumEnemies;
		}
		set
		{
			mTotalNumEnemies = value;
		}
	}

	public int enemiesKilledSoFar
	{
		get
		{
			return mEnemiesKilledSoFar;
		}
	}

	public List<string> allDifferentEnemies
	{
		get
		{
			return mAllDifferentEnemies;
		}
	}

	public bool skipNextLegion
	{
		get
		{
			return mSkipNextLegion;
		}
		set
		{
			mSkipNextLegion = value;
		}
	}

	public BoxCollider enemiesSpawnArea
	{
		get
		{
			return mEnemiesSpawnArea;
		}
	}

	public List<int> legionMarkers
	{
		get
		{
			return mLegionMarkers;
		}
	}

	public int waveLevel
	{
		get
		{
			return mWaveIndex;
		}
	}

	public string tutorial
	{
		get
		{
			return mTutorial;
		}
	}

	public WaveRecyclingMultipliers multipliers
	{
		get
		{
			return mLevelMultipliers;
		}
	}

	public int villageArchersLevel
	{
		get
		{
			return mVillageArchersLevel;
		}
	}

	public int bellLevel
	{
		get
		{
			return mBellLevel;
		}
	}

	public HelperEnemySwapSchema[] helperEnemySwaps
	{
		get
		{
			return mCorruptionSwapData.Data;
		}
		set
		{
		}
	}

	private GameObject corruptionSpawnEffect { get; set; }

	public event OnLegionCallback onLegionStart
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			OnLegionCallback onLegionCallback = onLegionStart__BackingField;
			OnLegionCallback onLegionCallback2;
			do
			{
				onLegionCallback2 = onLegionCallback;
				onLegionCallback = Interlocked.CompareExchange(ref onLegionStart__BackingField, (OnLegionCallback)Delegate.Combine(onLegionCallback2, value), onLegionCallback);
			}
			while ((object)onLegionCallback != onLegionCallback2);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			OnLegionCallback onLegionCallback = onLegionStart__BackingField;
			OnLegionCallback onLegionCallback2;
			do
			{
				onLegionCallback2 = onLegionCallback;
				onLegionCallback = Interlocked.CompareExchange(ref onLegionStart__BackingField, (OnLegionCallback)Delegate.Remove(onLegionCallback2, value), onLegionCallback);
			}
			while ((object)onLegionCallback != onLegionCallback2);
		}
	}

	public WaveManager(WaveType waveType, int waveIndex, BoxCollider enemiesSpawnArea, float zTarget)
	{
		SetUniqueInstance(this);
		mWaveType = waveType;
		mWaveIndex = waveIndex;
		mEnemiesSpawnArea = enemiesSpawnArea;
		mZTarget = zTarget;
		LoadData();
		AnalyseWaveCommandsForStats();
		mNextCommandToRun = 0;
		mEnemiesKilledSoFar = 0;
		mFreeEnemyMounts = CustomWaveConfig.HasEnemyMount ? CustomWaveConfig.GetCount(CustomWaveConfig.EnemyMountId) : 0;
		if (mFreeEnemyMounts > 0)
		{
			mNextFreeEnemyMountTime = Time.time + UnityEngine.Random.Range(CustomWaveConfig.SpawnDelayMin, CustomWaveConfig.SpawnDelayMax);
		}
		if (Singleton<Profile>.Instance.MultiplayerData.IsMultiplayerGameSessionActive())
		{
			int level = Singleton<Profile>.Instance.MultiplayerData.MultiplayerGameSessionData.defensiveBuffs[0];
			specialBossName = GetMultiplayerDefenseBossName(level);
			string text = specialBossName;
			if (text != string.Empty)
			{
				Singleton<EnemiesDatabase>.Instance.LoadInGameData(text);
				allDifferentEnemies.Add(text);
			}
		}
		if (helperEnemySwaps.Length > 0)
		{
			corruptionSpawnEffect = ResourceCache.GetCachedResource("FX/Corrupt", 1).Resource as GameObject;
		}
	}

	private static string GetMultiplayerDefenseBossName(int level)
	{
		MultiplayerData multiplayerData = Singleton<Profile>.Instance.MultiplayerData;
		MultiplayerWaveData multiplayerGameSessionData = multiplayerData.MultiplayerGameSessionData;
		if (multiplayerGameSessionData == null)
		{
			return SpecialBossName(level, string.Empty);
		}
		string text = string.Empty;
		if (multiplayerGameSessionData.gameMode == EMultiplayerMode.kDefending)
		{
			if (multiplayerData.LocalPlayerLoadout != null)
			{
				text = multiplayerData.LocalPlayerLoadout.heroId;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = Singleton<Profile>.Instance.SelectedDefendHero;
			}
		}
		else if (multiplayerData.CurrentOpponent != null && multiplayerData.CurrentOpponent.loadout != null)
		{
			text = multiplayerData.CurrentOpponent.loadout.heroId;
		}
		return SpecialBossName(level, text);
	}

	public static string SpecialBossName(int level)
	{
		return SpecialBossName(level, string.Empty);
	}

	public static string SpecialBossName(int level, string defendingHeroId)
	{
		if (ModeAvailabilityRules.IsZombieExclusiveHeroId(defendingHeroId))
		{
			switch (level)
			{
			case 1:
				return "zombiehero_boss_farmerbig";
			case 2:
				return "zombiehero_boss_takeda";
			case 3:
				return "zombiehero_boss_samurai_silver";
			}
		}
		string result = string.Empty;
		switch (level)
		{
		case 1:
			result = "oni_boss";
			break;
		case 2:
			result = "jurogumo";
			break;
		case 3:
			result = "Shogun_SvZ2";
			break;
		}
		return result;
	}

	public void Update()
	{
		UpdateDelayTimer();
		if (CustomWaveConfig.HasEnemyMount)
		{
			UpdateEnemyMounts();
		}
	}

	private void UpdateEnemyMounts()
	{
		foreach (KeyValuePair<Character, Character> trip in mIncomingEnemyMounts)
		{
			Character rider = trip.Key;
			Character horse = trip.Value;
			if (rider.controller == null || rider.health <= 0f || !rider.isActive)
			{
				horse.Destroy();
				mFinishedMountTrips.Add(rider);
				continue;
			}
			Vector3 target = rider.position;
			Vector3 position = horse.position;
			if (Mathf.Abs(target.z - position.z) > 0.05f)
			{
				horse.controller.facing = target.z > position.z ? FacingType.Right : FacingType.Left;
			}
			horse.position = Vector3.MoveTowards(position, target, (rider.controller.speed + horse.controller.speed) * Time.deltaTime);
			if ((horse.position - target).sqrMagnitude <= 0.01f)
			{
				if (!rider.TryRideCustomMount(horse))
				{
					horse.Destroy();
				}
				mFinishedMountTrips.Add(rider);
			}
		}
		foreach (Character rider in mFinishedMountTrips)
		{
			mIncomingEnemyMounts.Remove(rider);
		}
		mFinishedMountTrips.Clear();

		if (mFreeEnemyMounts > 0 && Time.time >= mNextFreeEnemyMountTime && TrySendEnemyMount())
		{
			mFreeEnemyMounts--;
			mNextFreeEnemyMountTime = Time.time + UnityEngine.Random.Range(CustomWaveConfig.SpawnDelayMin, CustomWaveConfig.SpawnDelayMax);
		}
	}

	public bool TrySendPaidEnemyMount()
	{
		return mFreeEnemyMounts == 0 && TrySendEnemyMount();
	}

	private bool TrySendEnemyMount()
	{
		Character rider = null;
		int candidates = 0;
		foreach (Character character in WeakGlobalInstance<CharactersManager>.Instance.GetPlayerCharacters(1))
		{
			bool isHero = character is Hero || (character.charData != null && !string.IsNullOrEmpty(character.charData.enemyHeroId));
			if (!isHero || character.controller == null || character.health <= 0f || !character.isActive ||
				character.mountedHealthMax > 0f || mIncomingEnemyMounts.ContainsKey(character))
			{
				continue;
			}
			if (UnityEngine.Random.Range(0, ++candidates) == 0)
			{
				rider = character;
			}
		}
		if (rider == null)
		{
			return false;
		}
		Leadership leadership = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(1);
		Character mount = leadership.CreateCustomEnemyMount(leadership.helperSpawnArea.transform.position);
		mIncomingEnemyMounts.Add(rider, mount);
		return true;
	}

	public bool SpawnCustomReinforcement(string id)
	{
		Enemy reinforcement = ConstructEnemy(id, mEnemiesSpawnArea.size.x, mEnemiesSpawnArea.transform.position, true);
		if (reinforcement == null)
		{
			return false;
		}
		reinforcement.isCustomReinforcement = true;
		WeakGlobalInstance<CharactersManager>.Instance.AddCharacter(reinforcement);
		return true;
	}

	public void registerEnemyKilled(string enemyID)
	{
		mEnemiesKilledSoFar++;
		Singleton<Profile>.Instance.IncNumKillsOfEnemyType(enemyID);
	}

	public void AddSpecialRewardsToCollectables()
	{
		if (CustomWaveConfig.IsCustomWaveActive)
		{
			return;
		}
		if (waveRootData.Rewards != null && Singleton<Profile>.Instance.GetWaveLevel(mWaveIndex) == 1)
		{
			WeakGlobalInstance<CollectableManager>.Instance.GiveResource(ECollectableType.coin, waveRootData.Rewards.coins);
			WeakGlobalInstance<CollectableManager>.Instance.GiveResource(ECollectableType.gem, waveRootData.Rewards.gems);
			WeakGlobalInstance<CollectableManager>.Instance.GiveResource(ECollectableType.pachinkoball, waveRootData.Rewards.pachinkoBalls);
			WeakGlobalInstance<CollectableManager>.Instance.GiveResource(ECollectableType.soul, waveRootData.Rewards.souls);
			string id = (ModeAvailabilityRules.IsZombieSinglePlayerContext() ? "revivePotion_ZM" : "revivePotion");
			WeakGlobalInstance<CollectableManager>.Instance.GiveSpecificPresent(id, waveRootData.Rewards.revive);
			WeakGlobalInstance<CollectableManager>.Instance.GiveSpecificPresent("power", waveRootData.Rewards.power);
			WeakGlobalInstance<CollectableManager>.Instance.GiveSpecificPresent("luck", waveRootData.Rewards.luck);
			WeakGlobalInstance<CollectableManager>.Instance.GiveSpecificPresent("friendship", waveRootData.Rewards.friendship);
			WeakGlobalInstance<CollectableManager>.Instance.GiveSpecificPresent("wealth", waveRootData.Rewards.wealth);
			WeakGlobalInstance<CollectableManager>.Instance.GiveSpecificPresent("haste", waveRootData.Rewards.haste);
			WeakGlobalInstance<CollectableManager>.Instance.GiveSpecificPresent("peace", waveRootData.Rewards.peace);
			WeakGlobalInstance<CollectableManager>.Instance.GiveSpecificPresent("healthPotion", waveRootData.Rewards.sushi);
			WeakGlobalInstance<CollectableManager>.Instance.GiveSpecificPresent("leadershipPotion", waveRootData.Rewards.tea);
		}
	}

	public static void LoadSceneForWave()
	{
		Singleton<Profile>.Instance.ClearBonusWaveData();
		if (Singleton<Profile>.Instance.readyToStartBonusWave)
		{
			WaveSchema waveData = GetWaveData(Singleton<Profile>.Instance.bonusWaveToBeat, WaveType.Wave_Bonus);
			if (waveData != null && !string.IsNullOrEmpty(waveData.scene))
			{
				Singleton<Profile>.Instance.LoadBonusWaveData(Singleton<Profile>.Instance.CreateBonusWaveProfileData());
				LoadingScreen.LoadLevel(waveData.scene);
				return;
			}
		}
		WaveSchema waveData2 = GetWaveData(Singleton<Profile>.Instance.waveToPlay, Singleton<Profile>.Instance.waveTypeToPlay);
		LoadingScreen.LoadLevel(waveData2.scene);
	}

	public WaveSchema GetWaveData()
	{
		return CloneWaveSchema(waveRootData);
	}

	public static WaveSchema GetWaveData(DataBundleRecordKey recordKey, SeededRandomizer randomizer)
	{
		return WaveSchema.Initialize(recordKey, randomizer);
	}

	public static WaveSchema GetWaveData(int waveID, WaveType waveType)
	{
		if (CustomWaveConfig.IsCustomWaveActive && waveType == WaveType.Wave_SinglePlayer)
		{
			return CustomWaveConfig.BuildWaveSchema();
		}
		WaveSchema waveSchema = TryGetPreparedWave(waveID, waveType);
		if (waveSchema != null)
		{
			return waveSchema;
		}
		switch (waveType)
		{
		case WaveType.Wave_Bonus:
		{
			int num4 = ValidateBonusWaveIndex(waveID);
			SeededRandomizer randomizer2 = new SeededRandomizer(Mathf.Max(1, waveID) * 1000 + num4);
			WaveSchema waveSchema3 = WaveSchema.Initialize(DataBundleRuntime.TableRecordKey("BonusWaves", num4.ToString()), randomizer2);
			if (waveSchema3 == null)
			{
				waveSchema3 = WaveSchema.Initialize(DataBundleRuntime.TableRecordKey("BonusWaves", "1"), randomizer2);
			}
			return waveSchema3;
		}
		case WaveType.Wave_Multiplayer:
		{
			string recordTable = Singleton<PlayModesManager>.Instance.selectedModeData.waves.RecordTable;
			WaveSchema waveSchema4 = WaveSchema.Initialize(DataBundleRuntime.TableRecordKey(recordTable, waveID.ToString()));
			ApplyMultiplayerSceneOverride(waveSchema4);
			if (waveSchema4 != null && !string.IsNullOrEmpty(waveSchema4.scene))
			{
				DataBundleRecordKey dataBundleRecordKey = ResolveMultiplayerMusicForScene(waveSchema4.scene);
				if (!DataBundleRecordKey.IsNullOrEmpty(dataBundleRecordKey))
				{
					waveSchema4.music = dataBundleRecordKey;
				}
			}
			if (waveSchema4 == null)
			{
			}
			return waveSchema4;
		}
		case WaveType.Wave_DailyChallenge:
		{
			ProceduralWaveSchema dailyChallengeProceduralWaveSchema = Singleton<Profile>.Instance.dailyChallengeProceduralWaveSchema;
			WaveSchema cachedWaveSchema = dailyChallengeProceduralWaveSchema.CachedWaveSchema;
			if (cachedWaveSchema == null)
			{
			}
			return cachedWaveSchema;
		}
		default:
		{
			int num = waveID;
			while (num > 0)
			{
				WaveSchema waveSchema2 = null;
				if (waveType == WaveType.Wave_SinglePlayer)
				{
					PlayModeSchema selectedModeData = Singleton<PlayModesManager>.Instance.selectedModeData;
					if (selectedModeData.maxBaseWave >= num)
					{
						waveSchema2 = WaveSchema.Initialize(DataBundleRuntime.TableRecordKey(selectedModeData.waves.RecordTable, num.ToString()));
						ApplyZombieBaseWaveSceneOverrides(waveSchema2, selectedModeData, num);
						ApplyZombieDefenseProgression(waveSchema2, selectedModeData, waveID);
					}
					else
					{
						SeededRandomizer randomizer = new SeededRandomizer(num);
						if (num % selectedModeData.bonusWaveInterval == 0)
						{
							int num2 = PickEndlessBonusWaveRecordIndex(selectedModeData, num);
							waveSchema2 = WaveSchema.Initialize(DataBundleRuntime.TableRecordKey(selectedModeData.endlessBonusWaves.RecordTable, num2.ToString()), randomizer);
						}
						else
						{
							int num3 = (num - 1) % DataBundleRuntime.Instance.GetRecordTableLength(typeof(WaveSchema), selectedModeData.endlessWaves) + 1;
							waveSchema2 = WaveSchema.Initialize(DataBundleRuntime.TableRecordKey(selectedModeData.endlessWaves.RecordTable, num3.ToString()), randomizer);
						}
						ApplyClassicEndlessEnemyOverrides(waveSchema2, selectedModeData, num);
						ApplyClassicEndlessSceneOverrides(waveSchema2, selectedModeData, num);
						ApplyZombieDefenseProgression(waveSchema2, selectedModeData, waveID);
					}
				}
				if (waveSchema2 == null)
				{
					num--;
					continue;
				}
				StorePreparedWave(waveID, waveType, waveSchema2);
				return waveSchema2;
			}
			return null;
		}
		}
	}

	private static int ValidateBonusWaveIndex(int waveIndex)
	{
		if (waveIndex < 1)
		{
			return 1;
		}
		int recordTableLength = DataBundleRuntime.Instance.GetRecordTableLength(typeof(WaveSchema), "BonusWaves");
		if (recordTableLength <= 0)
		{
			return 1;
		}
		return (waveIndex - 1) % recordTableLength + 1;
	}

	private static int PickEndlessBonusWaveRecordIndex(PlayModeSchema selectedModeData, int waveIndex)
	{
		int recordTableLength = DataBundleRuntime.Instance.GetRecordTableLength(typeof(WaveSchema), selectedModeData.endlessBonusWaves);
		if (recordTableLength <= 0)
		{
			return 1;
		}
		if (selectedModeData.id == (DataBundleRecordKey)"zombie" && waveIndex > selectedModeData.maxBaseWave)
		{
			int b = (waveIndex - selectedModeData.maxBaseWave) / selectedModeData.bonusWaveInterval - 1;
			return Mathf.Max(0, b) % recordTableLength + 1;
		}
		return waveIndex / selectedModeData.bonusWaveInterval % recordTableLength + 1;
	}

	private static void ApplyZombieBaseWaveSceneOverrides(WaveSchema waveSchema, PlayModeSchema selectedModeData, int waveIndex)
	{
		if (waveSchema != null && selectedModeData != null && !(selectedModeData.id != (DataBundleRecordKey)"zombie") && waveIndex >= 1 && waveIndex <= selectedModeData.maxBaseWave)
		{
			WaveSchema waveSchema2 = WaveSchema.Initialize(DataBundleRuntime.TableRecordKey("Waves", waveIndex.ToString()));
			if (waveSchema2 != null && !string.IsNullOrEmpty(waveSchema2.scene))
			{
				waveSchema.scene = waveSchema2.scene;
				waveSchema.music = waveSchema2.music;
			}
		}
	}

	private static void ApplyZombieDefenseProgression(WaveSchema waveSchema, PlayModeSchema selectedModeData, int waveIndex)
	{
		if (waveSchema != null && selectedModeData != null && !(selectedModeData.id != (DataBundleRecordKey)"zombie"))
		{
			waveSchema.villageArchers = GetZombieDefenseLevel(waveIndex, 11, 11, GetZombieVillageArchersMaxLevel());
			waveSchema.bell = GetZombieDefenseLevel(waveIndex, 20, 20, GetZombieBellMaxLevel());
		}
	}

	private static int GetZombieDefenseLevel(int waveIndex, int startWave, int interval, int maxLevel)
	{
		if (maxLevel <= 0 || waveIndex < startWave)
		{
			return 0;
		}
		int value = 1 + (waveIndex - startWave) / interval;
		return Mathf.Clamp(value, 1, maxLevel);
	}

	private static int GetZombieVillageArchersMaxLevel()
	{
		if (DataBundleRuntime.Instance == null)
		{
			return 0;
		}
		return DataBundleRuntime.Instance.GetRecordTableLength(typeof(VillageArcherSchema), "VillageArchers");
	}

	private static int GetZombieBellMaxLevel()
	{
		TextDBSchema[] array = DataBundleUtils.InitializeRecords<TextDBSchema>("Bell");
		if (array == null)
		{
			return 0;
		}
		return array.GetMaxLevels();
	}

	private static void ApplyClassicEndlessSceneOverrides(WaveSchema waveSchema, PlayModeSchema selectedModeData, int waveIndex)
	{
		if (waveSchema != null && UsesEndlessSceneRandomization(selectedModeData) && waveIndex >= 52 && waveIndex <= 999)
		{
			string text = PickClassicEndlessSceneByWave(waveIndex);
			if (!string.IsNullOrEmpty(text))
			{
				waveSchema.scene = text;
				waveSchema.music = ResolveMusicForScene(text);
			}
		}
	}

	private static bool UsesEndlessSceneRandomization(PlayModeSchema selectedModeData)
	{
		return selectedModeData != null && (selectedModeData.id == (DataBundleRecordKey)"classic" || selectedModeData.id == (DataBundleRecordKey)"zombie");
	}

	private static string PickClassicEndlessSceneByWave(int waveIndex)
	{
		int num = (waveIndex * 1664525 + 1013904223) & 0x7FFFFFFF;
		switch (num % 9)
		{
		case 0:
		case 1:
		case 2:
			return "Battlefield";
		case 3:
			return "MountainLookout";
		case 4:
			return "MountainLookout_Night";
		case 5:
			return "WalledFortress";
		case 6:
			return "WalledFortress_Night";
		case 7:
			return "ZenGarden_day";
		default:
			return "ZenGarden_night";
		}
	}

	public static void ApplyDailyChallengeMountainSceneVariant(WaveSchema waveSchema, int daySeed)
	{
		if (waveSchema != null && (string.Equals(waveSchema.scene, "MountainLookout", StringComparison.OrdinalIgnoreCase) || string.Equals(waveSchema.scene, "MountainLookout_Night", StringComparison.OrdinalIgnoreCase)))
		{
			int num = (daySeed * 1103515245 + 12345) & 0x7FFFFFFF;
			waveSchema.music = ResolveMusicForScene(waveSchema.scene = (((num & 1) != 0) ? "MountainLookout_Night" : "MountainLookout"));
		}
	}

	public static string PickRandomMultiplayerScene()
	{
		if (kMultiplayerRandomScenes == null || kMultiplayerRandomScenes.Length == 0)
		{
			return string.Empty;
		}
		for (int num = sRemainingMultiplayerSceneIndices.Count - 1; num >= 0; num--)
		{
			if (sMultiplayerSceneCooldownIndices.Contains(sRemainingMultiplayerSceneIndices[num]))
			{
				sRemainingMultiplayerSceneIndices.RemoveAt(num);
			}
		}
		if (sRemainingMultiplayerSceneIndices.Count == 0)
		{
			for (int i = 0; i < kMultiplayerRandomScenes.Length; i++)
			{
				if (!sMultiplayerSceneCooldownIndices.Contains(i))
				{
					sRemainingMultiplayerSceneIndices.Add(i);
				}
			}
			if (sRemainingMultiplayerSceneIndices.Count == 0)
			{
				for (int j = 0; j < kMultiplayerRandomScenes.Length; j++)
				{
					sRemainingMultiplayerSceneIndices.Add(j);
				}
			}
		}
		int index = sMultiplayerSceneRandom.Next(sRemainingMultiplayerSceneIndices.Count);
		int num2 = sRemainingMultiplayerSceneIndices[index];
		sRemainingMultiplayerSceneIndices.RemoveAt(index);
		sMultiplayerSceneCooldownIndices.Add(num2);
		while (sMultiplayerSceneCooldownIndices.Count > 2)
		{
			sMultiplayerSceneCooldownIndices.RemoveAt(0);
		}
		return kMultiplayerRandomScenes[num2];
	}

	private static DataBundleRecordKey ResolveMusicForScene(string sceneName)
	{
		switch (sceneName)
		{
		case "Battlefield":
			return "MusicEvents.BGM_Battlefield";
		case "MountainLookout":
			return "MusicEvents.BGM_MountainOutlook_Day";
		case "MountainLookout_Night":
			return "MusicEvents.BGM_MountainOutlook_Night";
		case "WalledFortress":
			return "MusicEvents.BGM_Walledfortress_Day";
		case "WalledFortress_Night":
			return "MusicEvents.BGM_Walledfortress_Night";
		case "ZenGarden_day":
			return "MusicEvents.BGM_ZenGarden_Day";
		case "ZenGarden_night":
			return "MusicEvents.BGM_ZenGarden_Night";
		default:
			return new DataBundleRecordKey();
		}
	}

	private static DataBundleRecordKey ResolveMultiplayerMusicForScene(string sceneName)
	{
		switch (sceneName)
		{
		case "Battlefield":
		case "ZenGarden_day":
		case "ZenGarden_night":
		case "MountainLookout":
		case "MountainLookout_Night":
		case "WalledFortress":
		case "WalledFortress_Night":
			return ResolveMusicForScene(sceneName);
		default:
			return new DataBundleRecordKey();
		}
	}

	private static void ApplyMultiplayerSceneOverride(WaveSchema waveSchema)
	{
		if (waveSchema != null && Singleton<Profile>.Exists && Singleton<Profile>.Instance.MultiplayerData != null)
		{
			MultiplayerWaveData multiplayerGameSessionData = Singleton<Profile>.Instance.MultiplayerData.MultiplayerGameSessionData;
			if (multiplayerGameSessionData != null && !string.IsNullOrEmpty(multiplayerGameSessionData.sceneName))
			{
				waveSchema.scene = multiplayerGameSessionData.sceneName;
			}
		}
	}

	private static void ApplyClassicEndlessEnemyOverrides(WaveSchema waveSchema, PlayModeSchema selectedModeData, int waveIndex)
	{
		if (waveSchema == null || selectedModeData == null || waveSchema.Commands == null || selectedModeData.id != (DataBundleRecordKey)"classic" || waveIndex < 51 || waveIndex > 999)
		{
			return;
		}
		DataBundleRecordKey dataBundleRecordKey = PickPresentEndlessSwapSource(waveSchema.Commands, waveIndex, 1664525, "Enemies.Onmoraki", "Enemies.Onmoraki_Alt");
		bool flag = !DataBundleRecordKey.IsNullOrEmpty(dataBundleRecordKey) && ShouldSwapOnmorakiFamilyAt50Percent(waveIndex);
		DataBundleRecordKey enemy = PickEndlessOnmorakiSwapTarget(waveIndex);
		DataBundleRecordKey dataBundleRecordKey2 = PickPresentEndlessSwapSource(waveSchema.Commands, waveIndex, 69069, "Enemies.tengu", "Enemies.tengu_air");
		bool flag2 = !DataBundleRecordKey.IsNullOrEmpty(dataBundleRecordKey2) && ShouldSwapTenguFamilyAt50Percent(waveIndex);
		DataBundleRecordKey dataBundleRecordKey3 = PickPresentEndlessSwapSource(waveSchema.Commands, waveIndex, 214013, "Enemies.chochinobake_alt", "Enemies.Chochinobake_Red");
		bool flag3 = !DataBundleRecordKey.IsNullOrEmpty(dataBundleRecordKey3) && ShouldSwapChochinobakeFamilyAt50Percent(waveIndex);
		bool flag4 = ContainsEnemy(waveSchema.Commands, "Enemies.taiko_drummer") && ShouldSwapEndlessEnemyAt50Percent();
		int num = PickPresentEndlessKomusouSwapSource(waveSchema.Commands, waveIndex);
		bool flag5 = num >= 0 && ShouldSwapKomusouFamilyAt50Percent(waveIndex);
		DataBundleRecordKey dataBundleRecordKey4 = PickPresentEndlessSwapSource(waveSchema.Commands, waveIndex, 48271, "Enemies.Nio_Guardian", "Enemies.oni");
		bool flag6 = !DataBundleRecordKey.IsNullOrEmpty(dataBundleRecordKey4) && ShouldSwapEndlessEnemyAt50Percent();
		bool flag7 = ContainsEnemy(waveSchema.Commands, "Enemies.onibaba") && ShouldSwapEndlessEnemyAt50Percent();
		bool flag8 = ContainsEnemy(waveSchema.Commands, "Enemies.komusou_2") && ShouldSwapEndlessEnemyAt50Percent();
		bool flag9 = ContainsEnemy(waveSchema.Commands, "Enemies.h_zombie_warhammer") && ShouldSwapEndlessEnemyAt50Percent();
		bool flag10 = ContainsEnemy(waveSchema.Commands, "Enemies.l_zombie_warhammer") && ShouldSwapEndlessEnemyAt50Percent();
		bool flag11 = ContainsEnemy(waveSchema.Commands, "Enemies.h_zombie_spear") && ShouldSwapEndlessEnemyAt50Percent();
		bool flag12 = ContainsEnemy(waveSchema.Commands, "Enemies.h_zombie_sword") && ShouldSwapEndlessEnemyAt50Percent();
		bool flag13 = ContainsEnemy(waveSchema.Commands, "Enemies.necromancer") && ShouldSwapEndlessEnemyAt50Percent();
		DataBundleRecordKey enemy2 = PickEndlessRangedSwapTarget(waveIndex, false);
		bool flag14 = ContainsEnemy(waveSchema.Commands, "Enemies.h_zombie_bow_3") && ShouldSwapEndlessEnemyAt50Percent();
		DataBundleRecordKey enemy3 = PickEndlessRangedSwapTarget(waveIndex, true);
		bool flag15 = ContainsEnemy(waveSchema.Commands, "Enemies.jurogumo") && ShouldSwapEndlessEnemyAt50Percent();
		DataBundleRecordKey enemy4 = PickEndlessBossSwapTarget(waveIndex, false);
		bool flag16 = ContainsEnemy(waveSchema.Commands, "Enemies.Harionago") && ShouldSwapEndlessEnemyAt50Percent();
		DataBundleRecordKey enemy5 = PickEndlessBossSwapTarget(waveIndex, true);
		for (int i = 0; i < waveSchema.Commands.Length; i++)
		{
			WaveCommandSchema waveCommandSchema = waveSchema.Commands[i];
			if (waveCommandSchema == null || DataBundleRecordKey.IsNullOrEmpty(waveCommandSchema.enemy))
			{
				continue;
			}
			if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.chochinobake_alt" || waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.Chochinobake_Red")
			{
				if (flag3 && waveCommandSchema.enemy == dataBundleRecordKey3)
				{
					waveCommandSchema.enemy = "Enemies.evil_tengu";
				}
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.tengu" || waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.tengu_air")
			{
				if (flag2 && waveCommandSchema.enemy == dataBundleRecordKey2)
				{
					waveCommandSchema.enemy = "Enemies.evil_onibaba";
				}
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.taiko_drummer")
			{
				if (flag4)
				{
					waveCommandSchema.enemy = "Enemies.taiko_drummer_2";
				}
			}
			else if (IsKomusouFamilySwapCandidate(waveCommandSchema.enemy))
			{
				if (flag5 && IsPickedEndlessKomusouSwapSource(waveCommandSchema.enemy, num))
				{
					waveCommandSchema.enemy = "Enemies.evil_komusou";
				}
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.Nio_Guardian" || waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.oni")
			{
				if (flag6 && waveCommandSchema.enemy == dataBundleRecordKey4)
				{
					waveCommandSchema.enemy = "Enemies.evil_zombie_warhammer";
				}
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.onibaba")
			{
				if (flag7)
				{
					waveCommandSchema.enemy = "Enemies.evil_horseman";
				}
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.komusou_2")
			{
				if (flag8)
				{
					waveCommandSchema.enemy = "Enemies.evil_oni_boss";
				}
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.h_zombie_warhammer")
			{
				if (flag9)
				{
					waveCommandSchema.enemy = "Enemies.evil_oni";
				}
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.l_zombie_warhammer")
			{
				if (flag10)
				{
					waveCommandSchema.enemy = "Enemies.evil_nobusuma";
				}
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.h_zombie_spear")
			{
				if (flag11)
				{
					waveCommandSchema.enemy = "Enemies.evil_chochinobake";
				}
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.h_zombie_sword")
			{
				if (flag12)
				{
					waveCommandSchema.enemy = "Enemies.evil_wayundo_metal";
				}
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.nobusuma_alt")
			{
				waveCommandSchema.enemy = "Enemies.evil_zombie_sword";
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.Onmoraki" || waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.Onmoraki_Alt")
			{
				if (flag && waveCommandSchema.enemy == dataBundleRecordKey)
				{
					waveCommandSchema.enemy = enemy;
				}
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.necromancer")
			{
				if (flag13)
				{
					waveCommandSchema.enemy = enemy2;
				}
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.h_zombie_bow_3")
			{
				if (flag14)
				{
					waveCommandSchema.enemy = enemy3;
				}
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.jurogumo")
			{
				if (flag15)
				{
					waveCommandSchema.enemy = enemy4;
				}
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.Harionago")
			{
				if (flag16)
				{
					waveCommandSchema.enemy = enemy5;
				}
			}
			else if (waveCommandSchema.enemy == (DataBundleRecordKey)"Enemies.ShutenDoji_Kin")
			{
				waveCommandSchema.enemy = ResolveShutenDojiKinByWave(waveIndex);
			}
		}
	}

	public void SetZTarget(float zTarget)
	{
		mZTarget = zTarget;
	}

	private static WaveSchema TryGetPreparedWave(int waveID, WaveType waveType)
	{
		if (CustomWaveConfig.IsCustomWaveActive)
		{
			return null;
		}
		if (sPreparedWaveData == null || sPreparedWaveIndex != waveID || sPreparedWaveType != waveType || !string.Equals(sPreparedWaveModeId, GetPreparedWaveModeId(), StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		return CloneWaveSchema(sPreparedWaveData);
	}

	private static void StorePreparedWave(int waveID, WaveType waveType, WaveSchema waveData)
	{
		if (CustomWaveConfig.IsCustomWaveActive)
		{
			return;
		}
		if (waveData != null)
		{
			sPreparedWaveIndex = waveID;
			sPreparedWaveType = waveType;
			sPreparedWaveModeId = GetPreparedWaveModeId();
			sPreparedWaveData = CloneWaveSchema(waveData);
		}
	}

	public static void ResetPreparedWaveCache()
	{
		sPreparedWaveData = null;
		sPreparedWaveIndex = -1;
		sPreparedWaveType = WaveType.Wave_SinglePlayer;
		sPreparedWaveModeId = string.Empty;
	}

	private static string GetPreparedWaveModeId()
	{
		if (!Singleton<PlayModesManager>.Exists)
		{
			return string.Empty;
		}
		return Singleton<PlayModesManager>.Instance.selectedMode;
	}

	private static WaveSchema CloneWaveSchema(WaveSchema source)
	{
		if (source == null)
		{
			return null;
		}
		WaveSchema waveSchema = new WaveSchema();
		waveSchema.index = source.index;
		waveSchema.scene = source.scene;
		waveSchema.tutorial = source.tutorial;
		waveSchema.bell = source.bell;
		waveSchema.villageArchers = source.villageArchers;
		waveSchema.music = CloneRecordKey(source.music);
		waveSchema.rewards = CloneRecordKey(source.rewards);
		waveSchema.commands = CloneRecordTable(source.commands);
		waveSchema.recommendedHero = CloneRecordKey(source.recommendedHero);
		waveSchema.recommendedHeroIsRequired = source.recommendedHeroIsRequired;
		waveSchema.VsModeAIOpponent = CloneRecordKey(source.VsModeAIOpponent);
		waveSchema.showRateMe = source.showRateMe;
		waveSchema.awardMysteryBox = source.awardMysteryBox;
		waveSchema.BossEnemy = CloneRecordKey(source.BossEnemy);
		waveSchema.Rewards = CloneWaveRewardSchema(source.Rewards);
		waveSchema.Commands = CloneWaveCommands(source.Commands);
		return waveSchema;
	}

	private static WaveRewardSchema CloneWaveRewardSchema(WaveRewardSchema source)
	{
		if (source == null)
		{
			return null;
		}
		WaveRewardSchema waveRewardSchema = new WaveRewardSchema();
		waveRewardSchema.id = source.id;
		waveRewardSchema.coins = source.coins;
		waveRewardSchema.gems = source.gems;
		waveRewardSchema.souls = source.souls;
		waveRewardSchema.pachinkoBalls = source.pachinkoBalls;
		waveRewardSchema.revive = source.revive;
		waveRewardSchema.power = source.power;
		waveRewardSchema.luck = source.luck;
		waveRewardSchema.friendship = source.friendship;
		waveRewardSchema.wealth = source.wealth;
		waveRewardSchema.haste = source.haste;
		waveRewardSchema.peace = source.peace;
		waveRewardSchema.tea = source.tea;
		waveRewardSchema.sushi = source.sushi;
		return waveRewardSchema;
	}

	private static WaveCommandSchema[] CloneWaveCommands(WaveCommandSchema[] source)
	{
		if (source == null)
		{
			return null;
		}
		WaveCommandSchema[] array = new WaveCommandSchema[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			WaveCommandSchema waveCommandSchema = source[i];
			if (waveCommandSchema != null)
			{
				array[i] = new WaveCommandSchema
				{
					index = waveCommandSchema.index,
					enemy = CloneRecordKey(waveCommandSchema.enemy),
					command = waveCommandSchema.command,
					enemyGroup = CloneRecordTable(waveCommandSchema.enemyGroup)
				};
			}
		}
		return array;
	}

	private static DataBundleRecordKey CloneRecordKey(DataBundleRecordKey source)
	{
		return (!DataBundleRecordKey.IsNullOrEmpty(source)) ? new DataBundleRecordKey(source.ToString()) : new DataBundleRecordKey();
	}

	private static DataBundleRecordTable CloneRecordTable(DataBundleRecordTable source)
	{
		return (!DataBundleRecordTable.IsNullOrEmpty(source)) ? new DataBundleRecordTable(source.ToString()) : new DataBundleRecordTable();
	}

	private static bool ContainsEnemy(WaveCommandSchema[] commands, DataBundleRecordKey enemyKey)
	{
		if (commands == null || DataBundleRecordKey.IsNullOrEmpty(enemyKey))
		{
			return false;
		}
		foreach (WaveCommandSchema waveCommandSchema in commands)
		{
			if (waveCommandSchema != null && waveCommandSchema.enemy == enemyKey)
			{
				return true;
			}
		}
		return false;
	}

	private static bool ContainsEnemyWithToken(WaveCommandSchema[] commands, string token)
	{
		if (commands == null || string.IsNullOrEmpty(token))
		{
			return false;
		}
		foreach (WaveCommandSchema waveCommandSchema in commands)
		{
			if (waveCommandSchema != null && !DataBundleRecordKey.IsNullOrEmpty(waveCommandSchema.enemy) && waveCommandSchema.enemy.Key.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private static DataBundleRecordKey PickPresentEndlessSwapSource(WaveCommandSchema[] commands, int waveIndex, int hashMultiplier, params DataBundleRecordKey[] candidates)
	{
		if (commands == null || candidates == null || candidates.Length == 0)
		{
			return new DataBundleRecordKey();
		}
		List<DataBundleRecordKey> list = new List<DataBundleRecordKey>();
		for (int i = 0; i < candidates.Length; i++)
		{
			if (ContainsEnemy(commands, candidates[i]))
			{
				list.Add(candidates[i]);
			}
		}
		if (list.Count == 0)
		{
			return new DataBundleRecordKey();
		}
		int num = (waveIndex * hashMultiplier + 1013904223) & 0x7FFFFFFF;
		return list[num % list.Count];
	}

	private static int PickPresentEndlessKomusouSwapSource(WaveCommandSchema[] commands, int waveIndex)
	{
		List<int> list = new List<int>();
		if (ContainsEnemy(commands, "Enemies.Zombie_Split_2"))
		{
			list.Add(0);
		}
		if (ContainsEnemy(commands, "Enemies.CrawlingTorso_Hard"))
		{
			list.Add(1);
		}
		if (ContainsEnemyWithToken(commands, "horseman"))
		{
			list.Add(2);
		}
		if (list.Count == 0)
		{
			return -1;
		}
		int num = (waveIndex * 69069 + 1) & 0x7FFFFFFF;
		return list[num % list.Count];
	}

	private static bool IsPickedEndlessKomusouSwapSource(DataBundleRecordKey enemyKey, int sourceIndex)
	{
		switch (sourceIndex)
		{
		case 0:
			return enemyKey == (DataBundleRecordKey)"Enemies.Zombie_Split_2";
		case 1:
			return enemyKey == (DataBundleRecordKey)"Enemies.CrawlingTorso_Hard";
		case 2:
			return !DataBundleRecordKey.IsNullOrEmpty(enemyKey) && enemyKey.Key.IndexOf("horseman", StringComparison.OrdinalIgnoreCase) >= 0;
		default:
			return false;
		}
	}

	private static DataBundleRecordKey PickEndlessRangedSwapTarget(int waveIndex, bool useOpposite)
	{
		int num = waveIndex * 397;
		bool flag = (num & 1) == 0;
		if (useOpposite)
		{
			flag = !flag;
		}
		return (!flag) ? "Enemies.evil_zombie_gun" : "Enemies.evil_tengu_air";
	}

	private static DataBundleRecordKey PickEndlessBossSwapTarget(int waveIndex, bool useOpposite)
	{
		int num = waveIndex * 733;
		bool flag = (num & 1) == 0;
		if (useOpposite)
		{
			flag = !flag;
		}
		return (!flag) ? "Enemies.evil_wayundo_fire" : "Enemies.evil_takeda";
	}

	private static DataBundleRecordKey PickEndlessOnmorakiSwapTarget(int waveIndex)
	{
		int num = waveIndex * 48271 + 1;
		return (((num >> 1) & 1) != 0) ? "Enemies.evil_onibaba" : "Enemies.tengu_air";
	}

	private static DataBundleRecordKey ResolveShutenDojiKinByWave(int waveIndex)
	{
		if (waveIndex < 60)
		{
			return "Enemies.ShutenDoji_Kin";
		}
		int num = (waveIndex - 60) % 60;
		if (num < 0)
		{
			num += 60;
		}
		switch (num)
		{
		case 10:
			return "Enemies.evil_taiko_drummer";
		case 20:
			return "Enemies.evil_wayundo_wood_2";
		case 30:
			return "Enemies.evil_wayundo_wood";
		case 40:
			return "Enemies.evil_wayundo_wood_4";
		case 50:
			return "Enemies.evil_wayundo_wood_3";
		default:
			return "Enemies.ShutenDoji_Kin";
		}
	}

	private static bool ShouldSwapEndlessEnemyAt50Percent()
	{
		return UnityEngine.Random.Range(0, 100) < 50;
	}

	private static bool ShouldSwapOnmorakiFamilyAt50Percent(int waveIndex)
	{
		int num = waveIndex * 1103515245 + 12345;
		return (num & 1) == 0;
	}

	private static bool ShouldSwapChochinobakeFamilyAt50Percent(int waveIndex)
	{
		int num = waveIndex * 1103515245 + 12345;
		return (num & 1) == 0;
	}

	private static bool ShouldSwapTenguFamilyAt50Percent(int waveIndex)
	{
		int num = waveIndex * 214013 + 2531011;
		return (num & 1) == 0;
	}

	private static bool ShouldSwapKomusouFamilyAt50Percent(int waveIndex)
	{
		int num = waveIndex * 69069 + 1;
		return (num & 1) == 0;
	}

	private static bool IsKomusouFamilySwapCandidate(DataBundleRecordKey enemyKey)
	{
		return enemyKey == (DataBundleRecordKey)"Enemies.Zombie_Split_2" || enemyKey == (DataBundleRecordKey)"Enemies.CrawlingTorso_Hard" || enemyKey.Key.IndexOf("horseman", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	public DataBundleTableHandle<HelperEnemySwapSchema> GetHelperSwapData()
	{
		if (mCorruptionSwapData == null)
		{
			mCorruptionSwapData = new DataBundleTableHandle<HelperEnemySwapSchema>("CorruptionSwap");
		}
		return mCorruptionSwapData;
	}

	public DataBundleTableHandle<EnemySwapSchema> GetDeathSwapData()
	{
		if (mDeathSwapData == null)
		{
			mDeathSwapData = new DataBundleTableHandle<EnemySwapSchema>("OnDeathSwaps");
		}
		return mDeathSwapData;
	}

	public void ReplaceHelperWithEnemy(Helper h)
	{
		if (h == null || h.health <= 0f)
		{
			return;
		}
		string text = null;
		HelperEnemySwapSchema[] data = mCorruptionSwapData.Data;
		HelperEnemySwapSchema[] array = data;
		foreach (HelperEnemySwapSchema helperEnemySwapSchema in array)
		{
			if (!DataBundleRecordKey.IsNullOrEmpty(helperEnemySwapSchema.helperSwapFrom) && !DataBundleRecordKey.IsNullOrEmpty(helperEnemySwapSchema.enemySwapTo) && helperEnemySwapSchema.helperSwapFrom.Key == h.id)
			{
				text = helperEnemySwapSchema.enemySwapTo.Key;
				break;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			Enemy enemy = ConstructEnemyWithEffect(text, 0f, h.transform.position, true, corruptionSpawnEffect);
			enemy.SetMirroredSkeleton(true);
			WeakGlobalInstance<CharactersManager>.Instance.AddCharacter(enemy);
			WeakGlobalInstance<CharactersManager>.Instance.DestroyCharacter(h);
		}
	}

	public void ReplaceEnemyArcherWithRifleman(Enemy archer, string riflemanId)
	{
		EnemiesDatabase enemies = Singleton<EnemiesDatabase>.Instance;
		if (archer.controller == null || archer.health <= 0f || !archer.isActive || !enemies.Contains(riflemanId))
		{
			return;
		}
		enemies.LoadInGameData(riflemanId);
		Enemy rifleman = ConstructEnemyWithEffect(riflemanId, 0f, archer.position, true, null);
		rifleman.position = archer.position;
		rifleman.health = rifleman.maxHealth * (archer.health / archer.maxHealth);
		rifleman.dynamicSpawn = archer.dynamicSpawn;
		rifleman.isCustomReinforcement = archer.isCustomReinforcement;
		CharactersManager characters = WeakGlobalInstance<CharactersManager>.Instance;
		characters.AddCharacter(rifleman);
		characters.DestroyCharacter(archer);
	}

	public void ReplaceEnemyWithHelper(Enemy e, int ownerId)
	{
		if (e == null || e.health <= 0f || !ModeAvailabilityRules.IsZombieSinglePlayerContext() || !WeakGlobalMonoBehavior<InGameImpl>.Exists)
		{
			return;
		}
		string text = null;
		HelperEnemySwapSchema[] data = mCorruptionSwapData.Data;
		HelperEnemySwapSchema[] array = data;
		foreach (HelperEnemySwapSchema helperEnemySwapSchema in array)
		{
			if (!DataBundleRecordKey.IsNullOrEmpty(helperEnemySwapSchema.enemySwapFrom) && !DataBundleRecordKey.IsNullOrEmpty(helperEnemySwapSchema.helperSwapTo) && helperEnemySwapSchema.enemySwapFrom.Key == e.id)
			{
				text = helperEnemySwapSchema.helperSwapTo.Key;
				break;
			}
		}
		if (!string.IsNullOrEmpty(text) && Singleton<HelpersDatabase>.Exists && Singleton<HelpersDatabase>.Instance.Contains(text))
		{
			Vector3 position = e.transform.position;
			HelpersDatabase instance = Singleton<HelpersDatabase>.Instance;
			if (!instance.HasLoadedCharacterObject(text, ownerId))
			{
				instance.LoadInGameData(text);
			}
			Character character = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(ownerId).SpawnForFree(text, 0f, position);
			if (character != null)
			{
				SpawnCorruptionEffect(character);
				ForceCorruptedHelperSkeletonFlip(character);
				RegisterCorruptedEnemyKill(e);
				WeakGlobalInstance<CharactersManager>.Instance.DestroyCharacter(e);
			}
		}
	}

	public bool IsCorruptibleTarget(Character attacker, Character target)
	{
		if (attacker == null || target == null || target.health <= 0f || target.isPlayer || !IsCorruptionTargetAwayFromGate(target))
		{
			return false;
		}
		Helper helper = target as Helper;
		if (helper != null && attacker is Enemy)
		{
			return !string.IsNullOrEmpty(helper.corruptionID);
		}
		Enemy enemy = target as Enemy;
		if (enemy != null && attacker is Helper && ModeAvailabilityRules.IsZombieSinglePlayerContext())
		{
			return HasEnemyToHelperCorruption(enemy);
		}
		return false;
	}

	private bool HasEnemyToHelperCorruption(Enemy e)
	{
		if (e == null)
		{
			return false;
		}
		HelperEnemySwapSchema[] data = GetHelperSwapData().Data;
		HelperEnemySwapSchema[] array = data;
		foreach (HelperEnemySwapSchema helperEnemySwapSchema in array)
		{
			if (!DataBundleRecordKey.IsNullOrEmpty(helperEnemySwapSchema.enemySwapFrom) && !DataBundleRecordKey.IsNullOrEmpty(helperEnemySwapSchema.helperSwapTo) && helperEnemySwapSchema.enemySwapFrom.Key == e.id)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsCorruptionTargetAwayFromGate(Character target)
	{
		if (target == null || !WeakGlobalMonoBehavior<InGameImpl>.Exists)
		{
			return false;
		}
		float z = target.position.z;
		if (target.ownerId != 0)
		{
			return WeakGlobalMonoBehavior<InGameImpl>.Instance.enemyGate == null || z < WeakGlobalMonoBehavior<InGameImpl>.Instance.enemyGate.transform.position.z - 1f;
		}
		return WeakGlobalMonoBehavior<InGameImpl>.Instance.gate == null || z > WeakGlobalMonoBehavior<InGameImpl>.Instance.gate.transform.position.z + 1f;
	}

	private void SpawnCorruptionEffect(Character character)
	{
		if (character != null && character.controller != null && corruptionSpawnEffect != null)
		{
			character.controller.SpawnEffectAtJoint(corruptionSpawnEffect, "body_effect", false);
		}
	}

	private void RegisterCorruptedEnemyKill(Enemy e)
	{
		if (e != null && e.ownerId != 0 && !e.dynamicSpawn && e.isEnemy)
		{
			registerEnemyKilled(e.uniqueID);
		}
	}

	private void ForceCorruptedHelperSkeletonFlip(Character character)
	{
		if (character == null || character.controlledObject == null)
		{
			return;
		}
		SkinnedMeshRenderer componentInChildren = character.controlledObject.GetComponentInChildren<SkinnedMeshRenderer>();
		if (!componentInChildren)
		{
			return;
		}
		Transform transform = componentInChildren.transform;
		Transform parent = componentInChildren.transform.parent;
		bool flag = false;
		int num = 0;
		while (parent != null && parent != null && !flag && num < 3)
		{
			for (int i = 0; i < parent.childCount; i++)
			{
				Transform child = parent.GetChild(i);
				if (child.name.Contains("root"))
				{
					transform = child;
					flag = true;
					break;
				}
			}
			parent = parent.parent;
			num++;
		}
		transform.localScale = new Vector3(-1f, 1f, 1f);
	}

	private void LoadData()
	{
		waveRootData = TryGetPreparedWave(mWaveIndex, mWaveType);
		if (waveRootData == null)
		{
			waveRootData = GetWaveData(mWaveIndex, mWaveType);
		}
		StorePreparedWave(mWaveIndex, mWaveType, waveRootData);
		string table = ((mWaveType == WaveType.Wave_Bonus) ? "BonusWaves" : Singleton<PlayModesManager>.Instance.selectedModeData.waves.RecordTable);
		WaveRecordKey = DataBundleRuntime.TableRecordKey(table, waveRootData.index.ToString());
		Singleton<PlayStatistics>.Instance.data.shouldShowRateMeDialog = waveRootData.showRateMe;
		Singleton<PlayStatistics>.Instance.data.shouldAwardMysteryBox = waveRootData.awardMysteryBox;
		GetHelperSwapData();
		mTutorial = waveRootData.tutorial;
		mVillageArchersLevel = waveRootData.villageArchers;
		mBellLevel = waveRootData.bell;
		LoadLevelMultipliers();
	}

	private void LoadLevelMultipliers()
	{
		if (CustomWaveConfig.IsCustomWaveActive)
		{
			mLevelMultipliers.enemiesHealth = CustomWaveConfig.HealthMultiplier;
			mLevelMultipliers.enemiesDamages = CustomWaveConfig.DamageMultiplier;
			mLevelMultipliers.drops = 1f;
			return;
		}
		if (mWaveType == WaveType.Wave_Bonus || Singleton<Profile>.Instance.inDailyChallenge || Singleton<Profile>.Instance.inMultiplayerWave)
		{
			return;
		}
		PlayModeSchema selectedModeData = Singleton<PlayModesManager>.Instance.selectedModeData;
		if (mWaveIndex <= selectedModeData.maxBaseWave)
		{
			int num = Singleton<Profile>.Instance.GetWaveLevel(mWaveIndex);
			if (num >= 2)
			{
				float mult = Singleton<Config>.Instance.data.GetFloat(TextDBSchema.ChildKey("waveLevelMultipliers", "enemiesHealth"));
				float mult2 = Singleton<Config>.Instance.data.GetFloat(TextDBSchema.ChildKey("waveLevelMultipliers", "enemiesDamages"));
				float mult3 = Singleton<Config>.Instance.data.GetFloat(TextDBSchema.ChildKey("waveLevelMultipliers", "drops"));
				mLevelMultipliers.enemiesHealth = CalcMultiplier(mult, num - 1);
				mLevelMultipliers.enemiesDamages = CalcMultiplier(mult2, num - 1);
				mLevelMultipliers.drops = CalcMultiplier(mult3, num - 1);
			}
		}
		else
		{
			int times = mWaveIndex - selectedModeData.maxBaseWave;
			float mult4 = Singleton<Config>.Instance.data.GetFloat(TextDBSchema.ChildKey("waveLevelMultipliersEndless", "enemiesHealth"));
			float mult5 = Singleton<Config>.Instance.data.GetFloat(TextDBSchema.ChildKey("waveLevelMultipliersEndless", "enemiesDamages"));
			float mult6 = Singleton<Config>.Instance.data.GetFloat(TextDBSchema.ChildKey("waveLevelMultipliersEndless", "drops"));
			mLevelMultipliers.enemiesHealth = CalcMultiplier(mult4, times);
			mLevelMultipliers.enemiesDamages = CalcMultiplier(mult5, times);
			mLevelMultipliers.drops = CalcMultiplier(mult6, times);
		}
	}

	private void RunNextCommand()
	{
		if (mNextCommandToRun >= waveRootData.Commands.Length)
		{
			if (specialBossName != string.Empty)
			{
				string text = specialBossName;
				WeakGlobalInstance<CharactersManager>.Instance.AddCharacter(ConstructEnemy(text));
				specialBossName = string.Empty;
				WeakGlobalMonoBehavior<BannerManager>.Instance.OpenBanner(new BannerBoss(5f * WeakGlobalMonoBehavior<InGameImpl>.Instance.timeScalar, text));
			}
			return;
		}
		string command = GetCommand(mNextCommandToRun);
		mNextCommandToRun++;
		switch (GetCommandType(command))
		{
		case CommandType.UserDefined:
			WeakGlobalMonoBehavior<InGameImpl>.Instance.RunSpecialWaveCommand(command.ToLower());
			break;
		case CommandType.Delay:
		{
			KeyValuePair<float, float> keyValuePair = ExtractTimer(command);
			mSpawnDelayTimer += UnityEngine.Random.value * (keyValuePair.Value - keyValuePair.Key) + keyValuePair.Key;
			break;
		}
		case CommandType.Spawn:
		{
			bool flag = false;
			foreach (string mAllDifferentEnemy in mAllDifferentEnemies)
			{
				if (string.Compare(mAllDifferentEnemy, command, true) == 0)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				WeakGlobalInstance<CharactersManager>.Instance.AddCharacter(ConstructEnemy(command));
			}
			break;
		}
		case CommandType.LegionTag:
			if (command[0] != '(')
			{
				break;
			}
			if (mSkipNextLegion)
			{
				SkipToEndOfLegion();
				mSkipNextLegion = false;
			}
			else if (mSpawnedEnemiesSoFar == mEnemiesKilledSoFar)
			{
				WeakGlobalMonoBehavior<InGameImpl>.Instance.RunSpecialWaveCommand("@legionalert");
				if (onLegionStart__BackingField != null)
				{
					onLegionStart__BackingField();
				}
			}
			else
			{
				mNextCommandToRun--;
			}
			break;
		}
	}

	public void SpawnRandomEnemy(Vector3 position, float spawnRange)
	{
		string cmd = mAllDifferentEnemies[UnityEngine.Random.Range(0, mAllDifferentEnemies.Count - 1)];
		SpawnExtraEnemy(cmd, position, spawnRange);
	}

	public void SpawnLegendaryStrikeEnemy(Vector3 position, float spawnRange)
	{
		if (WeakGlobalMonoBehavior<InGameImpl>.Instance.LegendaryStrikeEnemies != null)
		{
			string randomLegendaryStrikeEnemyId = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetRandomLegendaryStrikeEnemyId();
			SpawnExtraEnemy(randomLegendaryStrikeEnemyId, position, spawnRange);
		}
		else
		{
			SpawnRandomEnemy(position, spawnRange);
		}
	}

	public void SpawnExtraEnemy(string cmd, Vector3 position, float spawnRange)
	{
		bool flag = false;
		foreach (string mAllDifferentEnemy in mAllDifferentEnemies)
		{
			if (string.Compare(mAllDifferentEnemy, cmd, true) == 0)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			WeakGlobalInstance<CharactersManager>.Instance.AddCharacter(ConstructEnemy(cmd, spawnRange, position, true));
		}
	}

	private string GetCommand(int index)
	{
		if (waveRootData == null || waveRootData.Commands == null || index < 0 || index >= waveRootData.Commands.Length || waveRootData.Commands[index] == null)
		{
			return string.Empty;
		}
		return DataBundleRecordKey.IsNullOrEmpty(waveRootData.Commands[index].enemy) ? waveRootData.Commands[index].command : waveRootData.Commands[index].enemy.Key;
	}

	private void SkipToEndOfLegion()
	{
		while (mNextCommandToRun < waveRootData.Commands.Length)
		{
			string command = GetCommand(mNextCommandToRun);
			CommandType commandType = GetCommandType(command);
			mNextCommandToRun++;
			switch (commandType)
			{
			case CommandType.Spawn:
				mEnemiesKilledSoFar++;
				break;
			case CommandType.LegionTag:
				if (command[0] == ')')
				{
					return;
				}
				break;
			}
		}
	}

	private KeyValuePair<float, float> ExtractTimer(string cmd)
	{
		string[] array = cmd.Split(',');
		if (array.Length != 2)
		{
			return new KeyValuePair<float, float>(-1f, -1f);
		}
		return new KeyValuePair<float, float>(float.Parse(array[0]), float.Parse(array[1]));
	}

	private void UpdateDelayTimer()
	{
		if (isDone)
		{
			return;
		}
		mSpawnDelayTimer -= Time.deltaTime;
		if (!(mSpawnDelayTimer > 0f))
		{
			mSpawnDelayTimer = 0f;
			if (WeakGlobalInstance<CharactersManager>.Instance.enemiesCount < 10)
			{
				RunNextCommand();
			}
		}
	}

	public Enemy ConstructEnemy(string enemyID)
	{
		if (!Singleton<EnemiesDatabase>.Instance.Contains(enemyID))
		{
			return null;
		}
		return ConstructEnemyWithEffect(enemyID, mEnemiesSpawnArea.size.x, mEnemiesSpawnArea.transform.position, false, null);
	}

	public Enemy ConstructEnemy(string enemyID, float sizeOfSpawnArea, Vector3 spawnPos, bool dynamicSpawn)
	{
		if (!Singleton<EnemiesDatabase>.Instance.Contains(enemyID))
		{
			return null;
		}
		return ConstructEnemyWithEffect(enemyID, sizeOfSpawnArea, spawnPos, dynamicSpawn, null);
	}

	private Enemy ConstructEnemyWithEffect(string enemyID, float sizeOfSpawnArea, Vector3 spawnPos, bool dynamicSpawn, GameObject effectToSpawn)
	{
		return SpawnEnemy(enemyID, GetCharacterData(enemyID), sizeOfSpawnArea, spawnPos, dynamicSpawn, effectToSpawn);
	}

	private Enemy SpawnEnemy(string uniqueID, CharacterData data, float sizeOfSpawnArea, Vector3 spawnPos, bool dynamicSpawn, GameObject effectToUse)
	{
		spawnPos.x = WeakGlobalInstance<CharactersManager>.Instance.GetBestSpawnXPos(spawnPos, sizeOfSpawnArea, data.lanePref, true, data.isFlying, data.bowAttackRange > 0f);
		float num = mZTarget;
		if (ModeAvailabilityRules.IsZombieSinglePlayerContext() && data.isBoss && WeakGlobalMonoBehavior<InGameImpl>.Exists)
		{
			num += WeakGlobalMonoBehavior<InGameImpl>.Instance.GetZombieBossGateStopOffsetZ();
		}
		Enemy enemy = new Enemy(data, num, spawnPos, 1);
		data.Setup(enemy);
		enemy.maxHealth *= mLevelMultipliers.enemiesHealth;
		enemy.health = enemy.maxHealth;
		enemy.meleeDamage *= mLevelMultipliers.enemiesDamages;
		enemy.bowDamage *= mLevelMultipliers.enemiesDamages;
		if (WeakGlobalMonoBehavior<InGameImpl>.Instance.HasPeaceCharm())
		{
			CharmSchema charmSchema = Singleton<CharmsDatabase>.Instance[WeakGlobalMonoBehavior<InGameImpl>.Instance.activeCharm];
			enemy.meleeDamage *= charmSchema.multiplier;
			enemy.bowDamage *= charmSchema.multiplier;
		}
		enemy.SetupFromCharacterData(data);
		enemy.ActivateHealthBar();
		if (data.resourceDropAlways != string.Empty)
		{
			Character selfPtr = enemy;
			string resourceID = data.resourceDropAlways;
			enemy.onDeathEvent = (Action)Delegate.Combine(enemy.onDeathEvent, (Action)(() =>
			{
				SpawnExtraCollectable(resourceID, selfPtr);
			}));
		}
		if (effectToUse != null)
		{
			enemy.controller.SpawnEffectAtJoint(effectToUse, "body_effect", false);
		}
		else
		{
			string path = (ModeAvailabilityRules.IsZombieSinglePlayerContext() ? "Assets/Game/Resources/FX/Divine.prefab" : "Assets/Game/Resources/FX/DivineEnemy.prefab");
			SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource(path, 1);
			if (cachedResource != null)
			{
				enemy.controller.SpawnEffectAtJoint(cachedResource.Resource as GameObject, "body_effect", false);
			}
		}
		if (dynamicSpawn)
		{
			enemy.dynamicSpawn = true;
		}
		else
		{
			mSpawnedEnemiesSoFar++;
		}
		return enemy;
	}

	private void SpawnExtraCollectable(string collectableType, Character theEnemy)
	{
		if (theEnemy != null)
		{
			WeakGlobalInstance<CollectableManager>.Instance.ForceSpawnResourceType(collectableType, theEnemy.position);
		}
	}

	private void AnalyseWaveCommandsForStats()
	{
		mTotalNumEnemies = ((Singleton<Profile>.Instance.MultiplayerData.IsMultiplayerGameSessionActive() && Singleton<Profile>.Instance.MultiplayerData.MultiplayerGameSessionData.defensiveBuffs[0] > 0) ? 1 : 0);
		mAllDifferentEnemies.Clear();
		if (waveRootData == null || waveRootData.Commands == null)
		{
			return;
		}
		for (int i = 0; i < waveRootData.Commands.Length; i++)
		{
			string data = GetCommand(i);
			switch (GetCommandType(data))
			{
			case CommandType.Spawn:
				mTotalNumEnemies++;
				if (Singleton<EnemiesDatabase>.Instance.Contains(data) && !mAllDifferentEnemies.Exists((string element) => element == data))
				{
					mAllDifferentEnemies.Add(data);
				}
				break;
			case CommandType.LegionTag:
				if (data[0] == '(')
				{
					mLegionMarkers.Add(mTotalNumEnemies);
				}
				break;
			}
		}
	}

	private CommandType GetCommandType(string cmd)
	{
		if (cmd.Length == 0)
		{
			return CommandType.Unknown;
		}
		if (cmd[0] == '@')
		{
			return CommandType.UserDefined;
		}
		if (cmd[0] == '(' || cmd[0] == ')')
		{
			return CommandType.LegionTag;
		}
		if (ExtractTimer(cmd).Key != -1f)
		{
			return CommandType.Delay;
		}
		return CommandType.Spawn;
	}

	private CharacterData GetCharacterData(string id)
	{
		if (!mCharacterDataPool.ContainsKey(id))
		{
			mCharacterDataPool.Add(id, new CharacterData(id, 1, true));
		}
		return mCharacterDataPool[id];
	}

	public bool HasCorruptionEnemy()
	{
		for (int i = 0; i < allDifferentEnemies.Count; i++)
		{
			if (allDifferentEnemies[i] != null && allDifferentEnemies[i].Contains("Amanojaku"))
			{
				return true;
			}
		}
		return false;
	}

	public void UnloadData()
	{
		mCharacterDataPool.Clear();
		mCorruptionSwapData.Unload();
		waveRootData = null;
	}

	private static float CalcMultiplier(float mult, int times)
	{
		float num = mult;
		num--;
		num *= (float)times;
		return num + 1f;
	}
}
