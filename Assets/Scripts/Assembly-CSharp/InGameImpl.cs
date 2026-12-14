using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InGameImpl : WeakGlobalMonoBehavior<InGameImpl>
{
	private const int kMaxHelpers = 5;

	private const float kDialogPriority = 500f;

	private const float kWinPriority = 1000f;

	private const float kSlowMoEffectStartScale = 0.1f;

	private const float kSlowMoEffectIncrement = 0.8f;

	private const float kCameraZoomInOffset = 2f;

	private const float kCameraZoomOutSpeed = 0.4f;

	private const float kCameraMoveUpSpeed = 0.25f;

	private const float kMinTimeBetweenTutorials = 8f;

	private const int kWaveToShowEndGameNarrative = 70;

	public static readonly int kMaxPlayers = 2;

	private const string kLegendaryStrikeSwordEnemyId = "h_zombie_sword";

	private const string kLegendaryStrikeSwordSwapAId = "h_zombie_ax";

	private const string kLegendaryStrikeSwordSwapBId = "h_zombie_warhammer";

	private const float kLegendaryStrikeSwordAxeSwapChance = 0.2f;

	private const float kLegendaryStrikeSwordWarhammerSwapChance = 0.05f;

	private const string kLegendaryStrikeLightBowEnemyId = "l_zombie_bow";

	private const string kLegendaryStrikeHeavyBowEnemyId = "h_zombie_bow";

	private const string kLegendaryStrikeLightSpearEnemyId = "l_zombie_spear";

	private const string kLegendaryStrikeHeavySpearEnemyId = "h_zombie_spear";

	private const float kLegendaryStrikeLightUpgradeChance = 0.05f;

	private static readonly string[] kZombieHeroLegendaryStrikeRaiseDeadEnemyIds = new string[6] { "Farmer", "FarmerAx", "FarmerSword", "SamuraiArcher", "Samurai", "SamuraiSpear" };

	private const string kCrawlingBodyHelperId = "crawlingbody";

	private const string kDivineInterventionAbilityId = "DivineIntervention";

	private const string kZombieDivineInterventionAbilityId = "DivineInterventionZM";

	private const string kDivineInterventionFallbackHelperId = "Farmer";

	private const string kZombieDivineInterventionFallbackHelperId = "crawlingtorso";

	private const string kCorruptionProjectileId = "Corruption";

	private static readonly string[] kCrawlingBodySpawnHelperIds = new string[4] { "spawnCrawlingLegs", "spawnCrawlingTorso_Tutorial", "spawnCrawlingTorso_2", "spawncrawlingtorso" };

	private static readonly string[] kLegionOnTheLooseHelperIds = new string[14]
	{
		"Undead_Farmer", "Undead_Samurai", "Undead_Samurai_Spear", "Undead_Panzer", "Undead_FemaleWarrior", "Undead_Takeda", "Undead_Nobunaga", "Undead_SamuraiRifleman", "Undead_SamuraiArcherIce", "Undead_ZombieHero",
		"Undead_BlindSwordsmanClone", "Undead_RocketFarmer", "Undead_Swordsmith", "Undead_PriestClone"
	};

	private const string kZombieGatePrefabPath = "Assets/Game/Resources/props/PFZombieGate.prefab";

	private const string kMultiplayerZombieGatePrefabPath = "Assets/Game/Resources/props/PFZombieGateMultiplayer.prefab";

	private const string kZombieGateMagicFxPath = "Assets/Game/Resources/FX/GateMagic.prefab";

	private const string kSceneGateMagicObjectName = "GateMagic";

	private const string kSceneZenGardenDay = "ZenGarden_day";

	private const string kSceneZenGardenNight = "ZenGarden_night";

	private const float kZombieZenGardenBannerZ = 34.5f;

	private const float kZombieBannerScaleZ = -1f;

	private const float kZombieMountainLookoutBannerX = -1.648f;

	private const float kZombieMountainLookoutBannerY = -1.03f;

	private const float kZombieMountainLookoutBannerZ = 38.796f;

	private const string kSceneMountainLookoutDay = "MountainLookout";

	private const string kSceneMountainLookoutNight = "MountainLookout_Night";

	private const string kSceneWalledFortressDay = "WalledFortress";

	private const string kSceneWalledFortressNight = "WalledFortress_Night";

	private const float kZombieWalledFortressBannerX = -1.731f;

	private const float kZombieWalledFortressBannerY = -0.1812334f;

	private const float kZombieWalledFortressBannerZ = 34.86f;

	private const float kZombieBattlefieldBannerX = -1.838f;

	private const float kZombieBattlefieldBannerY = 0.082f;

	private const float kZombieBattlefieldBannerZ = 33.565f;

	private const string kSceneBattlefield = "Battlefield";

	private const float kZombieGateMagicFxY = 0.5f;

	private const float kZombieGateMagicFxZ = 37.48f;

	private const float kZombieGateMagicFxZenGardenZ = 38.54f;

	private const float kGateDefenseFxY = 1.25f;

	private const float kZombieGateDefenseFxY = 0.5f;

	private const float kZombieGateZenGardenX = -0.3f;

	private const float kZombieGateZenGardenZ = 37.7f;

	private const float kZombieHeroExtraRightConstraintZ = 1.5f;

	private const float kZombieHeroLeftEdgeFromVortexZOffset = 1.25f;

	private const float kZombieZenGardenSpawnAndVortexZ = -2.8496113f;

	private const float kZombieZenGardenHelperSpawnExtraZOffset = -1f;

	private const float kZombieZenGardenVortexExtraZOffset = -1f;

	private const float kZombieVortexZOffset = -2f;

	private const float kZombieMountainLookoutSpawnAndVortexZ = -3.623956f;

	private const float kZombieMountainLookoutVortexY = 0.9f;

	private const float kZombieMountainLookoutGateX = 0.003f;

	private const float kZombieMountainLookoutGateZ = 41.48f;

	private const float kZombieMountainLookoutGateMagicY = 0.01f;

	private const float kZombieMountainLookoutGateMagicZ = 43f;

	private const float kZombieMountainLookoutGateDefenseFxZ = 41.27f;

	private const float kZombieEnemyGateStopOffsetZ = -1f;

	private const float kZombieWalledFortressGateX = -0.8f;

	private const float kZombieWalledFortressGateZ = 38.2f;

	private const float kZombieWalledFortressGateMagicZ = 37.71f;

	private const float kZombieWalledFortressVortexY = 0.9f;

	private const float kZombieWalledFortressHelperSpawnZ = 39.08f;

	private const float kZombieWalledFortressHeroRightEdgeZ = 39f;

	private const float kZombieBattlefieldGateX = -0.2f;

	private const float kZombieBattlefieldGateZ = 37.47f;

	private const float kZombieBattlefieldHeroSpawnXOffsetFromGate = -0.019701f;

	private const float kZombieBattlefieldHeroSpawnZOffsetFromGate = -1.75f;

	private const float kZombieBattlefieldGateMagicY = 0.96f;

	private const float kZombieBattlefieldGateMagicZ = 39.41f;

	private const string kZombieVortexRingTextureResourcePath = "fx/textures/flash_ring_zombie";

	private static readonly Color kZombieVortexMainColor = new Color(0.28f, 0.58f, 1f, 1f);

	private static readonly Color kZombieVortexRingColor = new Color(0.78f, 0.9f, 1f, 1f);

	public Transform heroSpawnPointLeft;

	public Transform heroSpawnPointRight;

	public GameObject enemiesTargetLeft;

	public GameObject vortexLeft;

	public GameObject vortexRight;

	public GameObject gateSparklesLeft;

	public GameObject enemiesTargetRight;

	public Camera gameCamera;

	public Transform heroWalkLeftEdge;

	public Transform heroWalkRightEdge;

	public BoxCollider enemiesSpawnAreaRight;

	public BoxCollider helpersSpawnAreaLeft;

	public GameObject bellRingerLocationObject;

	public GameObject bellLocationObject;

	public Transform[] villageArcher = new Transform[3];

	public Transform bannerLocObject;

	public BoxCollider pitArea;

	private float mTimeToNextTutorial;

	private float mHitEffectTimer;

	private float mHitEffectFrequency;

	private string mFriendshipHelperID;

	private BuffIconManager mBuffIconManager = new BuffIconManager();

	private Hero[] mHero = new Hero[kMaxPlayers];

	private Gate[] mGate = new Gate[kMaxPlayers];

	private Bell mBell;

	private Pit mPit;

	private CharactersManager mCharactersManager;

	private CollectableManager mCollectableManager;

	private ProjectileManager mProjectileManager;

	private WaveManager mWaveManager;

	private LegionOnTheLooseManager mLegionManager;

	private ProceduralShaderManager mShaderManager;

	private Leadership[] mLeadership = new Leadership[kMaxPlayers];

	private VillageArchers mVillageArchers;

	private float mTimeStarted;

	private List<string> mLegendaryStrikeEnemies = new List<string>();

	private RailManager mRailManager;

	private bool mGameOver;

	private float mAllAlliesInvincibleTimer;

	private bool mAllAlliesInvincibleFromZombieHero;

	private int mAllAlliesInvincibleOwnerId = -1;

	private float[] mZombieHeroNightOfTheDeadTimers = new float[kMaxPlayers];

	private float mCameraYOffset = 100f;

	private float mBaseTimeScale = 1f;

	private bool mStartedSlowMoFinisher;

	private float mGameTimer;

	private bool mReviveOfferDismissed;

	private PlayModesManager.GameDirection mGameDirection;

	private string mTagHeroID;

	private string mTagAbilityID;

	private bool mStartupComplete;

	public Transform heroSpawnPoint
	{
		get
		{
			if (mGameDirection == PlayModesManager.GameDirection.RightToLeft)
			{
				return heroSpawnPointRight;
			}
			return heroSpawnPointLeft;
		}
	}

	public float heroWalkRightConstraintZ
	{
		get
		{
			float num = heroWalkRightEdge.position.z;
			if (UseZombieWalledFortressSceneOverrides())
			{
				return 39f;
			}
			if (UseZombieSinglePlayerRightToLeft())
			{
				num += 1.5f;
			}
			return num;
		}
	}

	public Transform enemySpawnPoint
	{
		get
		{
			if (mGameDirection == PlayModesManager.GameDirection.RightToLeft)
			{
				return heroSpawnPointLeft;
			}
			return heroSpawnPointRight;
		}
	}

	public GameObject enemiesTarget
	{
		get
		{
			if (mGameDirection == PlayModesManager.GameDirection.RightToLeft)
			{
				return enemiesTargetRight;
			}
			return enemiesTargetLeft;
		}
	}

	public GameObject heroTarget
	{
		get
		{
			if (mGameDirection == PlayModesManager.GameDirection.RightToLeft)
			{
				return enemiesTargetLeft;
			}
			return enemiesTargetRight;
		}
	}

	public BoxCollider enemiesSpawnArea
	{
		get
		{
			if (mGameDirection == PlayModesManager.GameDirection.RightToLeft)
			{
				return helpersSpawnAreaLeft;
			}
			return enemiesSpawnAreaRight;
		}
	}

	public BoxCollider helpersSpawnArea
	{
		get
		{
			if (mGameDirection == PlayModesManager.GameDirection.RightToLeft)
			{
				return enemiesSpawnAreaRight;
			}
			return helpersSpawnAreaLeft;
		}
	}

	public bool gameOver
	{
		get
		{
			return mGameOver;
		}
	}

	public bool playerWon
	{
		get
		{
			return mGameOver && hero.health > 0f;
		}
	}

	public bool enemiesWon
	{
		get
		{
			return mGameOver && hero.health <= 0f;
		}
	}

	public bool useSlowMoFinisher
	{
		get
		{
			if (mStartedSlowMoFinisher)
			{
				return true;
			}
			if (hero != null && (hero.controller.currentAnimation == "attack" || hero.controller.currentAnimation == "katanaslash"))
			{
				return true;
			}
			return false;
		}
	}

	public Hero hero
	{
		get
		{
			return mHero[0];
		}
	}

	public Hero enemyHero
	{
		get
		{
			return mHero[1];
		}
	}

	public Gate gate
	{
		get
		{
			return (mGate[0] != null) ? mGate[0] : mGate[1];
		}
	}

	public Gate enemyGate
	{
		get
		{
			return mGate[1];
		}
	}

	public string activeCharm { get; private set; }

	public string activeEnemyCharm { get; private set; }

	public float timeScalar
	{
		get
		{
			return useSlowMoFinisher ? 0.8f : 1f;
		}
		set
		{
		}
	}

	public float TimeSinceStart
	{
		get
		{
			return Time.time - mTimeStarted;
		}
	}

	public float allAlliesInvincibleTimer
	{
		get
		{
			return Mathf.Max(mAllAlliesInvincibleTimer, GetMaxZombieHeroNightOfTheDeadTimer());
		}
		set
		{
			mAllAlliesInvincibleTimer = value;
			mAllAlliesInvincibleFromZombieHero = false;
			mAllAlliesInvincibleOwnerId = -1;
			for (int i = 0; i < mZombieHeroNightOfTheDeadTimers.Length; i++)
			{
				mZombieHeroNightOfTheDeadTimers[i] = 0f;
			}
		}
	}

	public bool zombieHeroNightOfTheDeadBypassActive
	{
		get
		{
			return (mAllAlliesInvincibleTimer > 0f && mAllAlliesInvincibleFromZombieHero) || GetMaxZombieHeroNightOfTheDeadTimer() > 0f;
		}
	}

	private GameObject fireworksResource { get; set; }

	public bool gamePaused
	{
		get
		{
			return Time.timeScale == 0f;
		}
		set
		{
			if (value != (Time.timeScale == 0f))
			{
				SingletonSpawningMonoBehaviour<USoundThemeManager>.Instance.PauseSoundThemes(value);
				if (value)
				{
					Time.timeScale = 0f;
				}
				else
				{
					Time.timeScale = mBaseTimeScale;
				}
				if (WeakGlobalMonoBehavior<HUD>.Exists)
				{
					WeakGlobalMonoBehavior<HUD>.Instance.HandleGamePause(value);
				}
			}
		}
	}

	public string FriendshipHelperID
	{
		get
		{
			if (mFriendshipHelperID == null)
			{
				CharmSchema charmSchema = Singleton<CharmsDatabase>.Instance[activeCharm];
				if (charmSchema == null || charmSchema.id != "friendship")
				{
					mFriendshipHelperID = string.Empty;
				}
				else
				{
					mFriendshipHelperID = HelperListSchema.PickRandomFriendshipCharmHelperId(UseZombieFriendshipCharmHelpers());
				}
			}
			return mFriendshipHelperID;
		}
		set
		{
		}
	}

	public Pit Pit
	{
		get
		{
			return mPit;
		}
		set
		{
		}
	}

	public CharactersManager CharacterMgr
	{
		get
		{
			return mCharactersManager;
		}
	}

	public List<string> LegendaryStrikeEnemies
	{
		get
		{
			return mLegendaryStrikeEnemies;
		}
	}

	public float GameTimer
	{
		get
		{
			return mGameTimer;
		}
	}

	public bool CanDoRevolutionAchievement { get; set; }

	public string TagHeroID
	{
		get
		{
			return mTagHeroID;
		}
	}

	public string TagAbilityID
	{
		get
		{
			return mTagAbilityID;
		}
	}

	public void StartNightOfTheDeadInvincibility(float duration, Character executor)
	{
		int num = ((executor == null) ? (-1) : executor.ownerId);
		Hero hero = executor as Hero;
		bool flag = hero != null && hero.IsZombieHero();
		if (flag && Singleton<Profile>.Exists && Singleton<Profile>.Instance.inMultiplayerWave && IsNightOfTheDeadOwnerValid(num))
		{
			mZombieHeroNightOfTheDeadTimers[num] = duration;
			return;
		}
		mAllAlliesInvincibleTimer = duration;
		mAllAlliesInvincibleOwnerId = num;
		mAllAlliesInvincibleFromZombieHero = flag;
	}

	public bool IsZombieHeroNightOfTheDeadOwner(int ownerId)
	{
		return (mAllAlliesInvincibleTimer > 0f && mAllAlliesInvincibleFromZombieHero && mAllAlliesInvincibleOwnerId == ownerId) || (IsNightOfTheDeadOwnerValid(ownerId) && mZombieHeroNightOfTheDeadTimers[ownerId] > 0f);
	}

	public bool IsNightOfTheDeadActiveForOwner(int ownerId)
	{
		return IsZombieHeroNightOfTheDeadOwner(ownerId) || mAllAlliesInvincibleTimer > 0f;
	}

	private bool IsNightOfTheDeadOwnerValid(int ownerId)
	{
		return ownerId >= 0 && ownerId < mZombieHeroNightOfTheDeadTimers.Length;
	}

	private float GetMaxZombieHeroNightOfTheDeadTimer()
	{
		float num = 0f;
		for (int i = 0; i < mZombieHeroNightOfTheDeadTimers.Length; i++)
		{
			num = Mathf.Max(num, mZombieHeroNightOfTheDeadTimers[i]);
		}
		return num;
	}

	public string GetRandomLegendaryStrikeEnemyId()
	{
		if (mLegendaryStrikeEnemies == null || mLegendaryStrikeEnemies.Count == 0)
		{
			return string.Empty;
		}
		string text = mLegendaryStrikeEnemies[UnityEngine.Random.Range(0, mLegendaryStrikeEnemies.Count)];
		if (string.Equals(text, "h_zombie_sword", StringComparison.Ordinal))
		{
			float value = UnityEngine.Random.value;
			if (value < 0.2f)
			{
				return "h_zombie_ax";
			}
			if (value < 0.25f)
			{
				return "h_zombie_warhammer";
			}
			return text;
		}
		if (string.Equals(text, "l_zombie_bow", StringComparison.Ordinal) && UnityEngine.Random.value < 0.05f)
		{
			return "h_zombie_bow";
		}
		if (string.Equals(text, "l_zombie_spear", StringComparison.Ordinal) && UnityEngine.Random.value < 0.05f)
		{
			return "h_zombie_spear";
		}
		return text;
	}

	public string GetRandomLegendaryStrikeEnemyId(Character executor)
	{
		if (ShouldUseZombieHeroLegendaryStrikeRaiseDeadEnemies(executor))
		{
			EnsureZombieHeroLegendaryStrikeRaiseDeadEnemyRecords();
			return kZombieHeroLegendaryStrikeRaiseDeadEnemyIds[UnityEngine.Random.Range(0, kZombieHeroLegendaryStrikeRaiseDeadEnemyIds.Length)];
		}
		return GetRandomLegendaryStrikeEnemyId();
	}

	public bool ShouldUseZombieHeroLegendaryStrikeRaiseDeadEnemies(Character executor)
	{
		if (!Singleton<Profile>.Exists || !Singleton<Profile>.Instance.inMultiplayerWave)
		{
			return false;
		}
		Hero hero = executor as Hero;
		if (hero != null)
		{
			return hero.IsZombieHero();
		}
		if (executor != null)
		{
			hero = GetHero(executor.ownerId);
			if (hero != null)
			{
				return hero.IsZombieHero();
			}
			return IsZombieHeroLegendaryStrikeOwner(executor.ownerId);
		}
		return IsZombieHeroLegendaryStrikeOwner(0);
	}

	private bool IsZombieHeroLegendaryStrikeOwner(int ownerId)
	{
		if (!Singleton<Profile>.Exists)
		{
			return false;
		}
		Profile instance = Singleton<Profile>.Instance;
		if (instance.MultiplayerData != null)
		{
			if (ownerId == 0 && instance.MultiplayerData.LocalPlayerLoadout != null)
			{
				return ModeAvailabilityRules.IsZombieExclusiveHeroId(instance.MultiplayerData.LocalPlayerLoadout.heroId);
			}
			if (ownerId != 0 && instance.MultiplayerData.CurrentOpponent != null && instance.MultiplayerData.CurrentOpponent.loadout != null)
			{
				return ModeAvailabilityRules.IsZombieExclusiveHeroId(instance.MultiplayerData.CurrentOpponent.loadout.heroId);
			}
		}
		if (ownerId == 0)
		{
			if (!string.IsNullOrEmpty(instance.SelectedDefendHero))
			{
				return ModeAvailabilityRules.IsZombieExclusiveHeroId(instance.SelectedDefendHero);
			}
			return false;
		}
		return false;
	}

	public bool IsZombieHeroLegendaryStrikeRaiseDeadEnemyId(string enemyId)
	{
		if (string.IsNullOrEmpty(enemyId))
		{
			return false;
		}
		string[] array = kZombieHeroLegendaryStrikeRaiseDeadEnemyIds;
		foreach (string a in array)
		{
			if (string.Equals(a, enemyId, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private bool ShouldPreloadZombieHeroLegendaryStrikeRaiseDeadEnemies()
	{
		if (!Singleton<Profile>.Exists || !Singleton<Profile>.Instance.inMultiplayerWave)
		{
			return false;
		}
		Profile instance = Singleton<Profile>.Instance;
		if (ModeAvailabilityRules.IsZombieHeroSelectedForMultiplayer())
		{
			return true;
		}
		return instance.MultiplayerData != null && instance.MultiplayerData.CurrentOpponent != null && instance.MultiplayerData.CurrentOpponent.loadout != null && ModeAvailabilityRules.IsZombieExclusiveHeroId(instance.MultiplayerData.CurrentOpponent.loadout.heroId);
	}

	private void EnsureZombieHeroLegendaryStrikeRaiseDeadEnemyRecords()
	{
		if (Singleton<EnemiesDatabase>.Exists)
		{
			Singleton<EnemiesDatabase>.Instance.AddTableRecords("Enemies_Zombie", kZombieHeroLegendaryStrikeRaiseDeadEnemyIds);
		}
	}

	private void Awake()
	{
		SetUniqueInstance(this);
		if (!Singleton<Profile>.Exists)
		{
			StartCoroutine(Singleton<Profile>.Instance.Init());
		}
		SingletonSpawningMonoBehaviour<USoundThemeManager>.Instance.SetResourceLevel(1);
	}

	private static void AddCrawlingBodySpawnHelpersToLoad(List<string> helpersToLoad)
	{
		if (!helpersToLoad.Contains("crawlingbody"))
		{
			return;
		}
		string[] array = kCrawlingBodySpawnHelperIds;
		foreach (string item in array)
		{
			if (!helpersToLoad.Contains(item))
			{
				helpersToLoad.Add(item);
			}
		}
	}

	private static void AddLegionOnTheLooseHelpersToLoad(List<string> helpersToLoad)
	{
		if (ModeAvailabilityRules.IsZombieSinglePlayerContext() && Singleton<Profile>.Instance.legionOnTheLooseLevel > 0)
		{
			string[] array = kLegionOnTheLooseHelperIds;
			foreach (string helperId in array)
			{
				AddHelperToLoadIfMissing(helpersToLoad, helperId);
			}
		}
	}

	private static bool SelectedHelpersCanCorruptEnemies(IEnumerable<string> helperIds)
	{
		if (helperIds == null || !Singleton<HelpersDatabase>.Exists)
		{
			return false;
		}
		foreach (string helperId in helperIds)
		{
			if (string.IsNullOrEmpty(helperId))
			{
				continue;
			}
			HelperSchema helperSchema = Singleton<HelpersDatabase>.Instance[helperId];
			if (helperSchema != null)
			{
				HelperLevelSchema curLevel = helperSchema.CurLevel;
				if (curLevel != null && !DataBundleRecordKey.IsNullOrEmpty(curLevel.projectile) && string.Equals(curLevel.projectile.Key, "Corruption", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static List<string> GetWaveEnemyKeysForPreload()
	{
		List<string> list = new List<string>();
		if (!Singleton<Profile>.Exists)
		{
			return list;
		}
		WaveSchema waveData = WaveManager.GetWaveData(Singleton<Profile>.Instance.waveToPlay, Singleton<Profile>.Instance.waveTypeToPlay);
		if (waveData == null || waveData.Commands == null)
		{
			return list;
		}
		WaveCommandSchema[] commands = waveData.Commands;
		foreach (WaveCommandSchema waveCommandSchema in commands)
		{
			if (waveCommandSchema != null && !DataBundleRecordKey.IsNullOrEmpty(waveCommandSchema.enemy))
			{
				string key = waveCommandSchema.enemy.Key;
				AddEnemyKeyForPreload(list, key);
			}
		}
		AddSpawnedEnemyKeysForPreload(list);
		return list;
	}

	private static void AddEnemyKeyForPreload(List<string> enemyKeys, string enemyId)
	{
		if (enemyKeys != null && !string.IsNullOrEmpty(enemyId) && !enemyKeys.Contains(enemyId))
		{
			enemyKeys.Add(enemyId);
		}
	}

	private static void AddSpawnedEnemyKeysForPreload(List<string> enemyKeys)
	{
		if (enemyKeys == null || !Singleton<EnemiesDatabase>.Exists)
		{
			return;
		}
		List<string> list = new List<string>(enemyKeys);
		foreach (string item in list)
		{
			EnemySchema enemySchema = Singleton<EnemiesDatabase>.Instance[item];
			if (enemySchema != null && !DataBundleRecordKey.IsNullOrEmpty(enemySchema.spawnOnDeath))
			{
				AddEnemyKeyForPreload(enemyKeys, enemySchema.spawnOnDeath.Key);
			}
		}
		DataBundleTableHandle<EnemySwapSchema> dataBundleTableHandle = new DataBundleTableHandle<EnemySwapSchema>("OnDeathSwaps");
		try
		{
			EnemySwapSchema[] data = dataBundleTableHandle.Data;
			if (data == null)
			{
				return;
			}
			EnemySwapSchema[] array = data;
			foreach (EnemySwapSchema enemySwapSchema in array)
			{
				if (enemySwapSchema != null && !DataBundleRecordKey.IsNullOrEmpty(enemySwapSchema.swapFrom) && !DataBundleRecordKey.IsNullOrEmpty(enemySwapSchema.swapTo) && enemyKeys.Contains(enemySwapSchema.swapFrom.Key))
				{
					AddEnemyKeyForPreload(enemyKeys, enemySwapSchema.swapTo.Key);
				}
			}
		}
		finally
		{
			dataBundleTableHandle.Unload();
		}
	}

	private static List<string> AddZombieCorruptionHelpersToLoad(List<string> helpersToLoad, IEnumerable<string> selectedHelpers)
	{
		List<string> list = new List<string>();
		if (helpersToLoad == null || !ModeAvailabilityRules.IsZombieSinglePlayerContext() || !SelectedHelpersCanCorruptEnemies(selectedHelpers))
		{
			return list;
		}
		List<string> waveEnemyKeysForPreload = GetWaveEnemyKeysForPreload();
		if (waveEnemyKeysForPreload.Count == 0)
		{
			return list;
		}
		DataBundleTableHandle<HelperEnemySwapSchema> dataBundleTableHandle = new DataBundleTableHandle<HelperEnemySwapSchema>("CorruptionSwap");
		try
		{
			HelperEnemySwapSchema[] data = dataBundleTableHandle.Data;
			if (data == null)
			{
				return list;
			}
			HelperEnemySwapSchema[] array = data;
			foreach (HelperEnemySwapSchema helperEnemySwapSchema in array)
			{
				if (helperEnemySwapSchema != null && !DataBundleRecordKey.IsNullOrEmpty(helperEnemySwapSchema.enemySwapFrom) && !DataBundleRecordKey.IsNullOrEmpty(helperEnemySwapSchema.helperSwapTo) && waveEnemyKeysForPreload.Contains(helperEnemySwapSchema.enemySwapFrom.Key))
				{
					string key = helperEnemySwapSchema.helperSwapTo.Key;
					AddHelperToLoadIfMissing(helpersToLoad, key);
					if (!string.IsNullOrEmpty(key) && !list.Contains(key))
					{
						list.Add(key);
					}
				}
			}
			return list;
		}
		finally
		{
			dataBundleTableHandle.Unload();
		}
	}

	private void PreloadZombieCorruptionLeadershipData(IEnumerable<string> helperIds)
	{
		if (helperIds == null || mLeadership[0] == null)
		{
			return;
		}
		foreach (string helperId in helperIds)
		{
			if (!string.IsNullOrEmpty(helperId))
			{
				mLeadership[0].PreloadHelperData(helperId);
			}
		}
	}

	private static bool HasAbility(IEnumerable<string> abilityIds, string abilityId)
	{
		if (abilityIds == null || string.IsNullOrEmpty(abilityId))
		{
			return false;
		}
		foreach (string abilityId2 in abilityIds)
		{
			if (string.Equals(abilityId2, abilityId, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static bool HasNoNonUniqueHelpers(IEnumerable<string> helperIds)
	{
		if (helperIds == null)
		{
			return true;
		}
		foreach (string helperId in helperIds)
		{
			if (!string.IsNullOrEmpty(helperId))
			{
				HelperSchema helperSchema = Singleton<HelpersDatabase>.Instance[helperId];
				if (helperSchema != null && !helperSchema.unique)
				{
					return false;
				}
			}
		}
		return true;
	}

	private static void AddHelperToLoadIfMissing(List<string> helpersToLoad, string helperId)
	{
		if (!string.IsNullOrEmpty(helperId) && !helpersToLoad.Contains(helperId))
		{
			helpersToLoad.Add(helperId);
		}
	}

	private static void AddDivineInterventionFallbackHelpersToLoad(List<string> helpersToLoad, IEnumerable<string> abilityIds, IEnumerable<string> helperIds)
	{
		if (HasNoNonUniqueHelpers(helperIds))
		{
			if (HasAbility(abilityIds, "DivineIntervention"))
			{
				AddHelperToLoadIfMissing(helpersToLoad, "Farmer");
			}
			if (HasAbility(abilityIds, "DivineInterventionZM"))
			{
				AddHelperToLoadIfMissing(helpersToLoad, "crawlingtorso");
			}
		}
	}

	private IEnumerator Start()
	{
		while (!Singleton<Profile>.Instance.Initialized)
		{
			yield return null;
		}
		ApplicationUtilities._allowAutoSave = true;
		ResourceCache.DefaultCacheLevel = 1;
		Singleton<Achievements>.Instance.SuppressPartialReporting(true);
		CustomWaveConfig.PrepareCustomOpponent();
		fireworksResource = ResourceCache.GetCachedResource("FX/Fireworks", 1).Resource as GameObject;
		int currentWave = Singleton<Profile>.Instance.wave_SinglePlayerGame;
		if (!Singleton<Profile>.Instance.MultiplayerData.IsMultiplayerGameSessionActive() && !Singleton<Profile>.Instance.inDailyChallenge)
		{
			if (currentWave == 2 && Singleton<Profile>.Instance.GetWaveLevel(2) == 1 && !ModeAvailabilityRules.IsZombieSinglePlayerContext())
			{
				Singleton<Profile>.Instance.SetSelectedHelpers(new List<string>(new string[1] { "Farmer" }));
				Singleton<Profile>.Instance.ForceOnboardingStage("OnboardingStep17_StartWave2");
			}
			else if (currentWave == 1 && Singleton<Profile>.Instance.GetWaveLevel(1) == 1)
			{
				Singleton<Profile>.Instance.ForceOnboardingStage("OnboardingStep3_StartWave1");
				ApplicationUtilities.MakePlayHavenContentRequest("tutorial_start");
			}
		}
		LoadingScreen.LogStep("InGame Start BEGIN");
		List<string> helpersToLoad = new List<string>();
		List<string> abilitiesToLoad = new List<string>();
		foreach (string selectedAbility in Singleton<Profile>.Instance.GetSelectedAbilities())
		{
			abilitiesToLoad.Add(selectedAbility);
		}
		activeCharm = Singleton<Profile>.Instance.selectedCharm;
		activeEnemyCharm = CustomWaveConfig.IsCustomWaveActive ? CustomWaveConfig.EnemyCharm : string.Empty;
		if (IsFriendshipCharmBlockedInMultiplayer(activeCharm))
		{
			activeCharm = string.Empty;
			Singleton<Profile>.Instance.selectedCharm = string.Empty;
		}
		if (!string.IsNullOrEmpty(activeCharm))
		{
			CharmSchema charmSchema = Singleton<CharmsDatabase>.Instance[activeCharm];
			string friendshipHelperID = FriendshipHelperID;
			string text = DataBundleRuntime.RecordKey(charmSchema.abilityToActivate.Key.ToString());
			if (!string.IsNullOrEmpty(friendshipHelperID) || !string.IsNullOrEmpty(text))
			{
				List<string> selectedAbilities = Singleton<Profile>.Instance.GetSelectedAbilities();
				if (!string.IsNullOrEmpty(text))
				{
					selectedAbilities.Add(text);
					if (Singleton<Profile>.Instance.inDailyChallenge && Singleton<Profile>.Instance.dailyChallengeAbilities != null && !Singleton<Profile>.Instance.dailyChallengeAbilities.Contains(text))
					{
						Singleton<Profile>.Instance.dailyChallengeAbilities.Add(text);
					}
				}
				else
				{
					selectedAbilities.Add("ActiveCharm");
				}
				Singleton<Profile>.Instance.SetSelectedAbilities(selectedAbilities);
				if (!string.IsNullOrEmpty(friendshipHelperID) && !helpersToLoad.Contains(friendshipHelperID))
				{
					helpersToLoad.Add(friendshipHelperID);
				}
				if (!string.IsNullOrEmpty(text) && !abilitiesToLoad.Contains(text))
				{
					abilitiesToLoad.Add(text);
				}
			}
		}
		List<string> selectedPlayerHelpers = Singleton<Profile>.Instance.GetSelectedHelpers();
		AddDivineInterventionFallbackHelpersToLoad(helpersToLoad, Singleton<Profile>.Instance.GetSelectedAbilities(), selectedPlayerHelpers);
		foreach (string item4 in selectedPlayerHelpers)
		{
			if (!helpersToLoad.Contains(item4))
			{
				helpersToLoad.Add(item4);
			}
		}
		if ((Singleton<Profile>.Instance.inVSMultiplayerWave || CustomWaveConfig.HasCustomOpponent) && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout != null)
		{
			foreach (string abilityId in Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.abilityIdList)
			{
				if (!string.IsNullOrEmpty(abilityId) && !abilitiesToLoad.Contains(abilityId))
				{
					abilitiesToLoad.Add(abilityId);
				}
			}
			string[] selectedHelperIDs = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.GetSelectedHelperIDs();
			string[] array = selectedHelperIDs;
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (!string.IsNullOrEmpty(text2) && !helpersToLoad.Contains(text2))
				{
					helpersToLoad.Add(text2);
				}
			}
			AddDivineInterventionFallbackHelpersToLoad(helpersToLoad, Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.abilityIdList, selectedHelperIDs);
		}
		if (CustomWaveConfig.HasEnemyMount && !helpersToLoad.Contains(HelpersDatabase.HeroicMountHelperId))
		{
			helpersToLoad.Add(HelpersDatabase.HeroicMountHelperId);
		}
		if (!string.IsNullOrEmpty(CustomWaveConfig.ActiveEnemyFriendshipHelperId) && !helpersToLoad.Contains(CustomWaveConfig.ActiveEnemyFriendshipHelperId))
		{
			helpersToLoad.Add(CustomWaveConfig.ActiveEnemyFriendshipHelperId);
		}
		AddCrawlingBodySpawnHelpersToLoad(helpersToLoad);
		AddLegionOnTheLooseHelpersToLoad(helpersToLoad);
		List<string> zombieCorruptionHelpersToPreload = AddZombieCorruptionHelpersToLoad(helpersToLoad, selectedPlayerHelpers);
		Singleton<CharmsDatabase>.Instance.LoadInGameData(Singleton<Profile>.Instance.selectedCharm, true);
		if (!string.IsNullOrEmpty(activeEnemyCharm))
		{
			Singleton<CharmsDatabase>.Instance.LoadInGameData(activeEnemyCharm, false);
			CharmSchema enemyCharmSchema = Singleton<CharmsDatabase>.Instance[activeEnemyCharm];
			if (enemyCharmSchema != null && !DataBundleRecordKey.IsNullOrEmpty(enemyCharmSchema.abilityToActivate))
			{
				string enemyCharmAb = DataBundleRuntime.RecordKey(enemyCharmSchema.abilityToActivate.Key.ToString());
				if (!string.IsNullOrEmpty(enemyCharmAb) && !abilitiesToLoad.Contains(enemyCharmAb))
				{
					abilitiesToLoad.Add(enemyCharmAb);
				}
			}
		}
		LoadingScreen.LogStep("CharmsDatabase.Instance.LoadInGameData");
		if (!string.IsNullOrEmpty(CustomWaveConfig.ActiveEnemyTagHeroId))
		{
			Singleton<HeroesDatabase>.Instance.LoadInGameData(CustomWaveConfig.ActiveEnemyTagHeroId, 1);
			Vector3 enemyTagSpawnPos = new Vector3(0f, -100f, 0f);
			Hero enemyTagHero = new Hero(enemyTagSpawnPos, 1, CustomWaveConfig.ActiveEnemyTagHeroId, false);
			UnityEngine.Object.Destroy(enemyTagHero.controlledObject);
			enemyTagHero.Destroy();
		}
		if (Singleton<Profile>.Instance.selectedCharm == "TagTeam")
		{
			List<string> list = new List<string>();
			string[] array3 = new string[6] { "HeroBalanced", "HeroAttack", "HeroDefense", "HeroAbility", "HeroLeadership", "HeroZombie" };
			string[] array4 = array3;
			string[] array5 = array4;
			foreach (string text3 in array5)
			{
				if (Singleton<Profile>.Instance.heroID != text3 && (!Singleton<Profile>.Instance.inMultiplayerWave || Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.heroId != text3))
				{
					list.Add(text3);
				}
			}
			mTagHeroID = list[UnityEngine.Random.Range(0, list.Count)];
			Singleton<HeroesDatabase>.Instance.LoadInGameData(mTagHeroID, 0);
			switch (mTagHeroID)
			{
			case "HeroBalanced":
				mTagAbilityID = "SummonLightning";
				break;
			case "HeroAttack":
				mTagAbilityID = "DaggerBarrage";
				break;
			case "HeroDefense":
				mTagAbilityID = "DivineWind";
				break;
			case "HeroAbility":
				mTagAbilityID = "DragonDamage";
				break;
			case "HeroLeadership":
				mTagAbilityID = "Inspire";
				break;
			case "HeroZombie":
				mTagAbilityID = "NightOfTheDead";
				break;
			}
			if (!abilitiesToLoad.Contains(mTagAbilityID))
			{
				abilitiesToLoad.Add(mTagAbilityID);
			}
			if (mTagAbilityID == "DragonDamage" && !helpersToLoad.Contains("DragonDamageHelper"))
			{
				helpersToLoad.Add("DragonDamageHelper");
			}
			Vector3 spawnPoint = new Vector3(0f, -100f, 0f);
			Hero hero = new Hero(spawnPoint, 0, TagHeroID, false);
			UnityEngine.Object.Destroy(hero.controlledObject);
			hero.Destroy();
		}
		Singleton<AbilitiesDatabase>.Instance.LoadInGameData(abilitiesToLoad, true);
		LoadingScreen.LogStep("AbilitiesDatabase.Instance.LoadInGameData");
		List<string> adhocHelpers = new List<string>();
		Singleton<HelpersDatabase>.Instance.LoadInGameData(helpersToLoad, adhocHelpers);
		LoadingScreen.LogStep("HelpersDatabase.Instance.LoadInGameData");
		Singleton<PotionsDatabase>.Instance.LoadInGameData();
		LoadingScreen.LogStep("PotionsDatabase.Instance.LoadInGameData");
		Singleton<PlayStatistics>.Instance.Reset();
		Singleton<PlayStatistics>.Instance.data.wavePlayed = Singleton<Profile>.Instance.waveToPlay;
		Singleton<PlayStatistics>.Instance.data.wavePlayedLevel = Singleton<Profile>.Instance.GetWaveLevel(Singleton<Profile>.Instance.waveToPlay);
		Singleton<PlayStatistics>.Instance.data.waveTypePlayed = Singleton<Profile>.Instance.waveTypeToPlay;
		Profile.UpdatePlayMode();
		mGameDirection = Singleton<PlayModesManager>.Instance.gameDirection;
		ApplyZombieSinglePlayerOverrides();
		HideUnusedGate();
		ApplyZombieVortexOverrides();
		mRailManager = new RailManager();
		mProjectileManager = new ProjectileManager();
		List<string> allEnemyKeys = new List<string>();
		if (!Singleton<Profile>.Instance.inVSMultiplayerWave)
		{
			mWaveManager = new WaveManager(Singleton<Profile>.Instance.waveTypeToPlay, Singleton<Profile>.Instance.waveToPlay, enemiesSpawnArea, enemiesTarget.transform.position.z);
			allEnemyKeys = new List<string>(mWaveManager.allDifferentEnemies);
			if (mWaveManager.HasCorruptionEnemy())
			{
				DataBundleTableHandle<HelperEnemySwapSchema> helperSwapData = WeakGlobalInstance<WaveManager>.Instance.GetHelperSwapData();
				HelperEnemySwapSchema[] data = helperSwapData.Data;
				List<string> selectedHelpers = Singleton<Profile>.Instance.GetSelectedHelpers();
				HelperEnemySwapSchema[] array6 = data;
				HelperEnemySwapSchema[] array7 = array6;
				foreach (HelperEnemySwapSchema helperEnemySwapSchema in array7)
				{
					if (!DataBundleRecordKey.IsNullOrEmpty(helperEnemySwapSchema.helperSwapFrom) && !DataBundleRecordKey.IsNullOrEmpty(helperEnemySwapSchema.enemySwapTo))
					{
						string item = helperEnemySwapSchema.helperSwapFrom.Key.ToString();
						if (selectedHelpers.Contains(item) || adhocHelpers.Contains(item))
						{
							allEnemyKeys.Add(helperEnemySwapSchema.enemySwapTo.Key.ToString());
						}
					}
				}
			}
			if (ModeAvailabilityRules.IsZombieSinglePlayerContext())
			{
				mLegionManager = new LegionOnTheLooseManager();
			}
		}
		if (Singleton<Profile>.Instance.inDailyChallenge)
		{
			mGameTimer = Singleton<Profile>.Instance.dailyChallengeProceduralWaveSchema.maxTime;
		}
		if (Singleton<Profile>.Instance.inMultiplayerWave || CustomWaveConfig.HasAnyCustomLegendaryStrike)
		{
			mLegendaryStrikeEnemies = DataBundleRuntime.Instance.GetRecordKeys(typeof(EnemyListSchema), "LegendaryStrikeEnemies", false);
			foreach (string mLegendaryStrikeEnemy in mLegendaryStrikeEnemies)
			{
				if (!allEnemyKeys.Contains(mLegendaryStrikeEnemy))
				{
					allEnemyKeys.Add(mLegendaryStrikeEnemy);
				}
			}
			if (mLegendaryStrikeEnemies.Contains("h_zombie_sword"))
			{
				if (!allEnemyKeys.Contains("h_zombie_ax"))
				{
					allEnemyKeys.Add("h_zombie_ax");
				}
				if (!allEnemyKeys.Contains("h_zombie_warhammer"))
				{
					allEnemyKeys.Add("h_zombie_warhammer");
				}
			}
			if (mLegendaryStrikeEnemies.Contains("l_zombie_bow") && !allEnemyKeys.Contains("h_zombie_bow"))
			{
				allEnemyKeys.Add("h_zombie_bow");
			}
			if (mLegendaryStrikeEnemies.Contains("l_zombie_spear") && !allEnemyKeys.Contains("h_zombie_spear"))
			{
				allEnemyKeys.Add("h_zombie_spear");
			}
			if (ShouldPreloadZombieHeroLegendaryStrikeRaiseDeadEnemies())
			{
				EnsureZombieHeroLegendaryStrikeRaiseDeadEnemyRecords();
				string[] array8 = kZombieHeroLegendaryStrikeRaiseDeadEnemyIds;
				foreach (string item2 in array8)
				{
					if (!allEnemyKeys.Contains(item2))
					{
						allEnemyKeys.Add(item2);
					}
				}
			}
			if (Singleton<PlayModesManager>.Instance.Attacking)
			{
				mGameTimer = SingletonSpawningMonoBehaviour<DesignerVariables>.Instance.GetVariable("AttackTime", 300f);
			}
		}
		if (!Singleton<Profile>.Instance.inVSMultiplayerWave)
		{
			List<string> list2 = new List<string>(allEnemyKeys);
			foreach (string item5 in list2)
			{
				EnemySchema enemySchema = Singleton<EnemiesDatabase>.Instance[item5];
				DataBundleRecordKey spawnOnDeath = enemySchema.spawnOnDeath;
				if (!DataBundleRecordKey.IsNullOrEmpty(spawnOnDeath))
				{
					string text4 = spawnOnDeath.Key.ToString();
					if (!string.IsNullOrEmpty(text4) && !allEnemyKeys.Contains(text4))
					{
						allEnemyKeys.Add(text4);
					}
				}
			}
			DataBundleTableHandle<EnemySwapSchema> deathSwapData = WeakGlobalInstance<WaveManager>.Instance.GetDeathSwapData();
			EnemySwapSchema[] data2 = deathSwapData.Data;
			EnemySwapSchema[] array9 = data2;
			EnemySwapSchema[] array10 = array9;
			foreach (EnemySwapSchema enemySwapSchema in array10)
			{
				string item3 = enemySwapSchema.swapFrom.Key.ToString();
				if (allEnemyKeys.Contains(item3))
				{
					allEnemyKeys.Add(enemySwapSchema.swapTo.Key.ToString());
				}
			}
		}
		foreach (string selHelper in Singleton<Profile>.Instance.GetSelectedHelpers())
		{
			HelperSchema hs = Singleton<HelpersDatabase>.Instance[selHelper];
			if (hs != null && !string.IsNullOrEmpty(hs.monsterEnemyId) && !allEnemyKeys.Contains(hs.monsterEnemyId))
			{
				allEnemyKeys.Add(hs.monsterEnemyId);
			}
		}
		Singleton<EnemiesDatabase>.Instance.LoadInGameData(allEnemyKeys);
		LoadingScreen.LogStep("EnemiesDatabase.Instance.LoadInGameData");
		mLeadership[0] = new Leadership(0);
		PreloadZombieCorruptionLeadershipData(zombieCorruptionHelpersToPreload);
		bool isReverseBattle = (Singleton<Profile>.Instance.inVSMultiplayerWave && Singleton<PlayModesManager>.Instance.Attacking) || CustomWaveConfig.IsCustomReverseActive;
		int defenderId = 0;
		if (isReverseBattle)
		{
			defenderId = 1;
		}
		mGate[defenderId] = new Gate(GetDefenderGateObject(defenderId), defenderId);
		SyncZombieEnemyZTargetToGate(defenderId);
		ApplyZombieGateMagicFx(defenderId);
		if (Singleton<Profile>.Instance.inVSMultiplayerWave || CustomWaveConfig.HasEnemyLeadershipAI)
		{
			mLeadership[1] = new EnemyLeadership(1);
		}
		mBell = new Bell(bellRingerLocationObject, bellLocationObject, defenderId);
		mPit = new Pit(pitArea, defenderId);
		int bannerLevel = Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Banner");
		if (isReverseBattle && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout != null)
		{
			bannerLevel = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.bannersCollected;
		}
		SharedResourceLoader.SharedResource res3;
		if (bannerLocObject != null && bannerLevel > 0)
		{
			string path = (Singleton<Profile>.Instance.inVSMultiplayerWave ? "Assets/Game/Resources/Props/LevelProps/banner_multiplayer.prefab" : (UseZombieSinglePlayerRightToLeft() ? "Assets/Game/Resources/Props/LevelProps/bannerzombie.prefab" : "Assets/Game/Resources/Props/LevelProps/Banner.prefab"));
			res3 = ResourceCache.GetCachedResource(path, 1);
			if (res3 != null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(res3.Resource, bannerLocObject.position, Quaternion.identity) as GameObject;
				if (gameObject != null && UseZombieZenGardenGateOverrides())
				{
					Vector3 position = gameObject.transform.position;
					position.z = 34.5f;
					gameObject.transform.position = position;
					Vector3 localScale = gameObject.transform.localScale;
					localScale.z = -1f;
					gameObject.transform.localScale = localScale;
				}
				else if (gameObject != null && UseZombieMountainLookoutSpawnOverrides())
				{
					Vector3 position2 = gameObject.transform.position;
					position2.x = -1.648f;
					position2.y = -1.03f;
					position2.z = 38.796f;
					gameObject.transform.position = position2;
					Vector3 localScale2 = gameObject.transform.localScale;
					localScale2.z = -1f;
					gameObject.transform.localScale = localScale2;
				}
				else if (gameObject != null && UseZombieWalledFortressSceneOverrides())
				{
					Vector3 position3 = gameObject.transform.position;
					position3.x = -1.731f;
					position3.y = -0.1812334f;
					position3.z = 34.86f;
					gameObject.transform.position = position3;
					Vector3 localScale3 = gameObject.transform.localScale;
					localScale3.z = -1f;
					gameObject.transform.localScale = localScale3;
				}
				else if (gameObject != null && UseZombieBattlefieldSceneOverrides())
				{
					Vector3 position4 = gameObject.transform.position;
					position4.x = -1.838f;
					position4.y = 0.082f;
					position4.z = 33.565f;
					gameObject.transform.position = position4;
					Vector3 localScale4 = gameObject.transform.localScale;
					localScale4.z = -1f;
					gameObject.transform.localScale = localScale4;
				}
				else if (gameObject != null && UseZombieSinglePlayerRightToLeft())
				{
					Vector3 localScale5 = gameObject.transform.localScale;
					localScale5.z = -1f;
					gameObject.transform.localScale = localScale5;
				}
			}
		}
		int flowerCount = Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Flower");
		if (isReverseBattle && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout != null)
		{
			flowerCount = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.flowersCollected;
		}
		if (flowerCount > 0)
		{
			res3 = ResourceCache.GetCachedResource("Assets/Game/Resources/FX/GateDefense.prefab", 1);
			if (res3 != null)
			{
				Vector3 position5 = gate.transform.position;
				if (UseZombieMountainLookoutSpawnOverrides())
				{
					position5.y = 0.5f;
					position5.z = 41.27f;
				}
				else
				{
					position5.y = (UseZombieSinglePlayerRightToLeft() ? 0.5f : 1.25f);
				}
				mGate[defenderId].controller.SpawnEffectAt(res3.Resource as GameObject, position5);
			}
		}
		mShaderManager = new ProceduralShaderManager();
		mCollectableManager = new CollectableManager(heroWalkLeftEdge.position.z + 0.16f, heroWalkRightEdge.position.z - 0.16f, heroSpawnPoint.position.x);
		mVillageArchers = new VillageArchers();
		mCharactersManager = new CharactersManager();
		if (mGate[0] != null)
		{
			mCharactersManager.AddCharacter(mGate[0]);
		}
		if (mGate[1] != null)
		{
			mCharactersManager.AddCharacter(mGate[1]);
		}
		LoadingScreen.LogStep("InGame load misc");
		CreateHero(0, heroSpawnPoint);
		if (Singleton<Profile>.Instance.inVSMultiplayerWave || CustomWaveConfig.HasEnemyCombatHero)
		{
			try
			{
				if (CustomWaveConfig.HasEnemyHero && !string.IsNullOrEmpty(CustomWaveConfig.SelectedEnemyHeroId))
				{
					Singleton<HeroesDatabase>.Instance.LoadInGameData(CustomWaveConfig.SelectedEnemyHeroId, 1);
				}
				Transform esp = (enemySpawnPoint != null) ? enemySpawnPoint : ((enemiesSpawnArea != null) ? enemiesSpawnArea.transform : heroSpawnPoint);
				if (esp != null)
				{
					CreateHero(1, esp);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[InGameImpl] CreateHero(1) error: " + ex);
			}
		}
		mLeadership[0].characterManagerRef = mCharactersManager;
		mLeadership[0].helperSpawnArea = helpersSpawnArea;
		mLeadership[0].helpersZTarget = GetPlayerHelpersZTarget();
		mLeadership[0].hero = mHero[0];
		if (mLeadership[1] != null)
		{
			mLeadership[1].characterManagerRef = mCharactersManager;
			mLeadership[1].helperSpawnArea = enemiesSpawnArea;
			if (enemiesTarget != null)
			{
				mLeadership[1].helpersZTarget = enemiesTarget.transform.position.z;
			}
			mLeadership[1].hero = mHero[1];
			if (heroTarget != null)
			{
				mLeadership[0].helpersZTarget = heroTarget.transform.position.z;
			}
		}
		try
		{
			ApplyInitialCharmEffects();
		}
		catch (Exception ex2)
		{
			Debug.LogWarning("[InGameImpl] ApplyInitialCharmEffects error: " + ex2);
		}
		LoadingScreen.LogStep("InGame load hero");
		mCameraYOffset = gameCamera.transform.position.y - heroSpawnPointLeft.transform.position.y;
		RenderSettings.fog = false;
		WaveSchema waveSchema = ((mWaveManager == null) ? WaveManager.GetWaveData(Singleton<Profile>.Instance.waveToPlay, Singleton<Profile>.Instance.waveTypeToPlay) : mWaveManager.Data);
		if (waveSchema != null && !DataBundleRecordKey.IsNullOrEmpty(waveSchema.music))
		{
			SingletonSpawningMonoBehaviour<UMusicManager>.Instance.PlayByKey(waveSchema.music);
		}
		else
		{
			SingletonSpawningMonoBehaviour<UMusicManager>.Instance.PlayByKey(new DataBundleRecordKey(SingletonSpawningMonoBehaviour<DesignerVariables>.Instance.GetVariable<string>("DefaultWaveMusic")));
		}
		WeakGlobalMonoBehavior<HUD>.Instance.Init();
		WeakGlobalMonoBehavior<BannerManager>.Instance.Init();
		SingletonMonoBehaviour<TutorialMain>.Instance.Init();
		mTimeStarted = Time.time;
		if (!CustomWaveConfig.IsCustomWaveActive && !Singleton<Profile>.Instance.MultiplayerData.IsMultiplayerGameSessionActive() && !Singleton<Profile>.Instance.inDailyChallenge && SingletonMonoBehaviour<TutorialMain>.Instance.TutorialStartIfNeeded("Tutorial_Game01_ProtectGate"))
		{
			WeakGlobalMonoBehavior<HUD>.Instance.abilitiesEnabled = false;
			if (!ModeAvailabilityRules.IsZombieSinglePlayerContext())
			{
				WeakGlobalMonoBehavior<HUD>.Instance.alliesEnabled = false;
			}
			mTimeToNextTutorial = 7f;
		}
		else
		{
			mTimeToNextTutorial = 5f;
			RunAfterDelay(() =>
			{
				WeakGlobalMonoBehavior<BannerManager>.Instance.OpenBanner(new BannerStartWave(5f, Singleton<Profile>.Instance.waveToPlay));
			}, 2f);
		}
		if (currentWave == 1 && Singleton<Profile>.Instance.GetWaveLevel(1) == 1)
		{
			if (!ModeAvailabilityRules.IsZombieSinglePlayerContext())
			{
				WeakGlobalMonoBehavior<HUD>.Instance.alliesEnabled = false;
			}
			StartCoroutine(CheckForHeroMovement());
			StartCoroutine(CheckForHeroAttack());
		}
		StartCoroutine(CheckTutorials());
		if (!Singleton<Profile>.Instance.inDailyChallenge)
		{
			if (!Singleton<Profile>.Instance.MultiplayerData.IsMultiplayerGameSessionActive())
			{
				Singleton<Profile>.Instance.IncrementWaveAttemptCount(currentWave);
			}
			else
			{
				Singleton<Profile>.Instance.IncrementMPWaveAttemptCount(Singleton<Profile>.Instance.MultiplayerData.MultiplayerGameSessionData.missionName);
			}
		}
		Singleton<Profile>.Instance.FlurrySession.ReportWaveStarted();
		Singleton<Analytics>.Instance.LogEvent("AudioSettings", Analytics.Param("DeviceVolume", NUF.GetHardwareVolume()), Analytics.Param("GameMusicVolume", AudioUtils.MasterMusicVolume), Analytics.Param("GameSfxVolume", AudioUtils.MasterSoundThemeVolume));
		res3 = ResourceCache.GetCachedResource("Assets/Game/Resources/FX/FullScreenBloodEffect.prefab", 1);
		if (res3 != null)
		{
			this.hero.HUDBloodEffect = UnityEngine.Object.Instantiate(res3.Resource) as GameObject;
		}
		Singleton<PlayerWaveEventData>.Instance.StartWave();
		EnemyLeadership.ResetCustomEnemyLegendaryStrike();
		Shader.WarmupAllShaders();
		MemoryWarningHandler.Instance.unloadOnMemoryWarning = true;
		if (PortableQualitySettings.GetQuality() == EPortableQualitySetting.Low)
		{
			mHitEffectFrequency = 4f;
		}
		else if (PortableQualitySettings.GetQuality() == EPortableQualitySetting.Medium)
		{
			mHitEffectFrequency = 2.5f;
		}
		else
		{
			mHitEffectFrequency = 0.5f;
		}
		mStartupComplete = true;
		LoadingScreen.LogStep("InGame Start COMPLETE");
	}

	private IEnumerator CheckForKatanaSlashUse()
	{
		while (true)
		{
			yield return new WaitForSeconds(0f);
			if (SingletonMonoBehaviour<TutorialMain>.Instance.GetCurrentTutorial_Key() == "Tutorial_Game04_Ability")
			{
				if (!WeakGlobalMonoBehavior<HUD>.Instance.FindHUD<HUDAbilities>().IsAvailable("KatanaSlash"))
				{
					SingletonMonoBehaviour<TutorialMain>.Instance.TutorialDone();
					Singleton<Profile>.Instance.ForceOnboardingStage("OnboardingStep6_AbilityWave1");
					yield break;
				}
				if (mGameOver)
				{
					break;
				}
			}
		}
		SingletonMonoBehaviour<TutorialMain>.Instance.TutorialDone();
	}

	private IEnumerator CheckForFarmerSpawn()
	{
		do
		{
			yield return new WaitForSeconds(0f);
		}
		while (!(SingletonMonoBehaviour<TutorialMain>.Instance.GetCurrentTutorial_Key() == "Tutorial_Game03_Ally") || (WeakGlobalInstance<CharactersManager>.Instance.helpersCount <= 0 && !mGameOver));
		SingletonMonoBehaviour<TutorialMain>.Instance.TutorialDone();
		Singleton<Profile>.Instance.ForceOnboardingStage("OnboardingStep18_SummonFarmer");
	}

	private IEnumerator CheckTutorials()
	{
		while (!Singleton<Profile>.Instance.MultiplayerData.IsMultiplayerGameSessionActive() && !Singleton<Profile>.Instance.inDailyChallenge)
		{
			int currentWave = Singleton<Profile>.Instance.wave_SinglePlayerGame;
			if (mTimeToNextTutorial <= 0f)
			{
				if (currentWave <= 1)
				{
					if (SingletonMonoBehaviour<TutorialMain>.Instance.TutorialStartIfNeeded("Tutorial_Game02_Movement"))
					{
						yield return new WaitForSeconds(20f);
						mTimeToNextTutorial = 0f;
					}
					else if (SingletonMonoBehaviour<TutorialMain>.Instance.IsTutorialNeeded("Tutorial_Game04_Ability"))
					{
						List<Character> enemiesPlayerCanSee2 = WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRangeMaxCount(hero.controller.position.z, hero.controller.position.z + 4f, 1, 1f);
						if (enemiesPlayerCanSee2.Count >= 1 && SingletonMonoBehaviour<TutorialMain>.Instance.GetCurrentTutorial_Key() != "Tutorial_Game04_Ability" && SingletonMonoBehaviour<TutorialMain>.Instance.TutorialStartIfNeeded("Tutorial_Game04_Ability"))
						{
							Singleton<Profile>.Instance.SetSelectedAbilities(new List<string>(new string[1] { "KatanaSlash" }));
							WeakGlobalMonoBehavior<HUD>.Instance.ResetAbilities();
							WeakGlobalMonoBehavior<HUD>.Instance.abilitiesEnabled = true;
							StartCoroutine(CheckForKatanaSlashUse());
							mTimeToNextTutorial = 0f;
							yield return new WaitForSeconds(5f);
						}
					}
				}
				else if (currentWave == 2 && SingletonMonoBehaviour<TutorialMain>.Instance.IsTutorialNeeded("Tutorial_Game03_Ally") && SingletonMonoBehaviour<TutorialMain>.Instance.GetCurrentTutorial_Key() != "Tutorial_Game03_Ally")
				{
					if (SingletonMonoBehaviour<TutorialMain>.Instance.TutorialStartIfNeeded("Tutorial_Game03_Ally"))
					{
						WeakGlobalMonoBehavior<HUD>.Instance.alliesEnabled = true;
						StartCoroutine(CheckForFarmerSpawn());
						mTimeToNextTutorial = 0f;
						yield return new WaitForSeconds(5f);
					}
				}
				else
				{
					if (currentWave != 4 || !SingletonMonoBehaviour<TutorialMain>.Instance.IsTutorialNeeded("Tutorial_Game05_Flying"))
					{
						break;
					}
					List<Character> enemiesPlayerCanSee3 = WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRange(hero.controller.position.z, hero.controller.position.z + 4f, 1);
					int foundIndex = enemiesPlayerCanSee3.FindIndex((Character c) => c.isFlying);
					if (foundIndex >= 0 && SingletonMonoBehaviour<TutorialMain>.Instance.GetCurrentTutorial_Key() != "Tutorial_Game05_Flying" && SingletonMonoBehaviour<TutorialMain>.Instance.TutorialStartIfNeeded("Tutorial_Game05_Flying"))
					{
						mTimeToNextTutorial = 0f;
						yield return new WaitForSeconds(5f);
					}
				}
			}
			mTimeToNextTutorial -= Time.deltaTime;
			yield return new WaitForSeconds(0f);
		}
	}

	private IEnumerator CheckForHeroMovement()
	{
		while (!hero.controller.isMoving)
		{
			yield return new WaitForSeconds(0f);
		}
		Singleton<Profile>.Instance.ForceOnboardingStage("OnboardingStep4_MoveWave1");
	}

	private IEnumerator CheckForHeroAttack()
	{
		while (!hero.controller.isAttacking)
		{
			yield return new WaitForSeconds(0f);
		}
		Singleton<Profile>.Instance.ForceOnboardingStage("OnboardingStep5_AttackWave1");
	}

	public void CreateHero(int index, Transform spawnPoint)
	{
		if (mHero[index] != null)
		{
			WeakGlobalInstance<CharactersManager>.Instance.DestroyCharacter(mHero[index]);
			mHero[index] = null;
		}
		mHero[index] = new Hero(spawnPoint, index);
		mHero[index].controller.constraintLeft = heroWalkLeftEdge.position.z;
		mHero[index].controller.constraintRight = heroWalkRightConstraintZ;
		mCharactersManager.AddCharacter(mHero[index]);
	}

	private void OnDestroy()
	{
		CustomWaveConfig.ClearCustomOpponent();
		Time.timeScale = 1f;
		if (!ApplicationUtilities.HasShutdown)
		{
			MemoryWarningHandler.Instance.unloadOnMemoryWarning = false;
			Singleton<AbilitiesDatabase>.Instance.UnloadData();
			Singleton<CharmsDatabase>.Instance.UnloadData();
			Singleton<HelpersDatabase>.Instance.UnloadData();
			Singleton<EnemiesDatabase>.Instance.UnloadData();
			Singleton<HeroesDatabase>.Instance.UnloadData();
			Singleton<PotionsDatabase>.Instance.UnloadData();
			mProjectileManager.UnloadData();
			if (mWaveManager != null)
			{
				mWaveManager.UnloadData();
			}
			if (mVillageArchers != null)
			{
				mVillageArchers.UnloadData();
			}
			if (mBell != null)
			{
				mBell.UnloadData();
			}
			if (mLeadership.Length > 0)
			{
				mLeadership[0].Clear();
			}
			mLeadership = null;
			mBuffIconManager = null;
			mHero = null;
			mGate = null;
			mBell = null;
			mPit = null;
			mCharactersManager = null;
			mCollectableManager = null;
			mProjectileManager = null;
			mWaveManager = null;
			mLegionManager = null;
			mShaderManager = null;
			mVillageArchers = null;
			mRailManager = null;
			ResourceCache.UnloadAllAboveLevel(1);
			ResourceCache.DefaultCacheLevel = 0;
			SingletonSpawningMonoBehaviour<USoundThemeManager>.Instance.UnloadResourceLevel(1);
			SingletonSpawningMonoBehaviour<USoundThemeManager>.Instance.SetResourceLevel(0);
			GluiCore.sMaterialDictionary.Clear();
		}
	}

	private void OnApplicationPause(bool pause)
	{
		if (!gamePaused && pause)
		{
			GluiActionSender.SendGluiAction("POPUP_PAUSEMENU", null, null);
		}
	}

	private void Update()
	{
		if (!Singleton<Profile>.Instance.Initialized || !mStartupComplete)
		{
			return;
		}
		if (gamePaused)
		{
			if (!mGameOver)
			{
				StoreMenuImpl.UpdateTapJoyPoints(base.gameObject);
			}
			return;
		}
		mHitEffectTimer -= Time.deltaTime;
		if (mGameOver)
		{
			if (useSlowMoFinisher)
			{
				mBaseTimeScale = Mathf.Min(1f, mBaseTimeScale + 0.8f * Time.deltaTime);
				Time.timeScale = mBaseTimeScale;
				mCameraYOffset += 0.25f * Time.deltaTime;
				gameCamera.transform.position = new Vector3(gameCamera.transform.position.x + 0.4f * Time.deltaTime, gameCamera.transform.position.y, gameCamera.transform.position.z);
			}
			mLeadership[0].Update();
			mCharactersManager.Update();
			mCollectableManager.Update();
			mProjectileManager.Update();
			mShaderManager.update();
			mBell.Update();
			mPit.Update();
			mVillageArchers.Update();
			return;
		}
		if (Debug.isDebugBuild && !WeakGlobalMonoBehavior<HUD>.Instance.gameObject.activeInHierarchy && Input.touchCount >= 2)
		{
			string text = Singleton<Profile>.Instance.GetSelectedAbilities()[0];
			if (!string.IsNullOrEmpty(text))
			{
				hero.DoAbility(text);
			}
		}
		mLeadership[0].Update();
		if (mLeadership[1] != null)
		{
			mLeadership[1].Update();
		}
		if (mWaveManager != null)
		{
			mWaveManager.Update();
		}
		mCharactersManager.Update();
		mCollectableManager.Update();
		mProjectileManager.Update();
		mShaderManager.update();
		mBell.Update();
		mPit.Update();
		mVillageArchers.Update();
		if (mLegionManager != null)
		{
			mLegionManager.Update();
		}
		CheckWinLoseConditions();
		if (mAllAlliesInvincibleTimer > 0f)
		{
			mAllAlliesInvincibleTimer = Mathf.Max(0f, mAllAlliesInvincibleTimer - Time.deltaTime);
			if (mAllAlliesInvincibleTimer <= 0f)
			{
				mAllAlliesInvincibleFromZombieHero = false;
				mAllAlliesInvincibleOwnerId = -1;
			}
		}
		for (int i = 0; i < mZombieHeroNightOfTheDeadTimers.Length; i++)
		{
			if (mZombieHeroNightOfTheDeadTimers[i] > 0f)
			{
				mZombieHeroNightOfTheDeadTimers[i] = Mathf.Max(0f, mZombieHeroNightOfTheDeadTimers[i] - Time.deltaTime);
			}
		}
		Singleton<PlayerWaveEventData>.Instance.Update(Time.deltaTime);
		EnemyLeadership.UpdateStandaloneCustomLegendaryStrike(Time.deltaTime);
		if (mGameTimer > 0f)
		{
			mGameTimer -= Time.deltaTime;
			if (mGameTimer <= 0f)
			{
				mGameTimer = 0f;
				mHero[0].ForceDeath();
			}
		}
		StoreMenuImpl.UpdateTapJoyPoints(base.gameObject);
	}

	private void LateUpdate()
	{
		if (Singleton<Profile>.Instance.Initialized && mStartupComplete)
		{
			UpdateCamera();
		}
	}

	public Hero GetHero(int playerId)
	{
		if (playerId >= 0 && playerId < kMaxPlayers)
		{
			return mHero[playerId];
		}
		return null;
	}

	public Gate GetGate(int playerId)
	{
		if (playerId >= 0 && playerId < kMaxPlayers)
		{
			return mGate[playerId];
		}
		return null;
	}

	public Leadership GetLeadership(int playerIndex)
	{
		if (playerIndex >= 0 && playerIndex < kMaxPlayers)
		{
			return mLeadership[playerIndex];
		}
		return null;
	}

	public void RunSpecialWaveCommand(string cmd)
	{
		switch (cmd)
		{
		case "@bossalert":
			WeakGlobalMonoBehavior<BannerManager>.Instance.OpenBanner(new BannerBoss(5f * timeScalar));
			break;
		case "@legionalert":
			if (!Singleton<Profile>.Instance.inMultiplayerWave)
			{
				WeakGlobalMonoBehavior<BannerManager>.Instance.OpenBanner(new BannerLegion(5f * timeScalar));
			}
			break;
		default:
			UnityEngine.Debug.Log("WARNING: Unknown wave command: " + cmd);
			break;
		}
	}

	public void ShowInGameStore(string itemID)
	{
	}

	public bool ShouldShowHitFX()
	{
		return mHitEffectTimer <= 0f;
	}

	public void ResetHitEffectTimer()
	{
		mHitEffectTimer = mHitEffectFrequency;
	}

	public void RunAfterDelay(Action fn, float delay)
	{
		if (fn != null)
		{
			StartCoroutine(RunAfterDelayInternal(fn, delay));
		}
	}

	public void RunNextUpdate(Action fn)
	{
		if (fn != null)
		{
			StartCoroutine(RunAfterYieldInternal(fn));
		}
	}

	public void Win()
	{
		Singleton<Profile>.Instance.FlurrySession.ReportWaveWon();
		Singleton<PlayStatistics>.Instance.data.victory = true;
		mGameOver = true;
		PlayRaiseDeadVictoryAnimations();
		if (mWaveManager != null)
		{
			Singleton<Profile>.Instance.AddSeenEnemies(mWaveManager.allDifferentEnemies);
		}
		if (Singleton<Profile>.Instance.MultiplayerData.IsMultiplayerGameSessionActive())
		{
			Singleton<Profile>.Instance.MultiplayerData.FinishMultiplayerGameSession(true);
		}
		if (fireworksResource != null)
		{
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(fireworksResource, hero.transform.position, Quaternion.identity), 10f);
		}
		CreateWinDialog();
		StartCoroutine(PostWinDelay());
		if (!Singleton<Profile>.Instance.inMultiplayerWave && Singleton<Profile>.Instance.waveToPlay > 2)
		{
			if (mGate[0] != null && mGate[0].NoDamage)
			{
				Singleton<Achievements>.Instance.IncrementAchievement("PerfectWave", 1);
			}
			if (mLeadership[0] != null)
			{
				if (mLeadership[0].ResourcesSpentOnHelpers == 0f)
				{
					Singleton<Achievements>.Instance.IncrementAchievement("OneManArmy", 1);
				}
				if (CanDoRevolutionAchievement && mLeadership[0].CanDoRevolutionAchievement)
				{
					Singleton<Achievements>.Instance.IncrementAchievement("Revolution", 1);
				}
			}
			if (mHero[0] != null && mHero[0].NoAttack)
			{
				Singleton<Achievements>.Instance.IncrementAchievement("NoAttack", 1);
			}
		}
		if (mWaveManager != null)
		{
			NarrativeSchema narrativeSchema = NarrativeSchema.NarrativeForWave(mWaveManager.WaveRecordKey);
			if (narrativeSchema != null)
			{
				GluiState_NarrativePanel.resourceToLoad = DataBundleRuntime.Instance.GetValue<string>(typeof(NarrativeSchema), NarrativeSchema.UdamanTableName, narrativeSchema.id, "prefab", true);
			}
		}
	}

	private void PlayRaiseDeadVictoryAnimations()
	{
		if (mCharactersManager == null)
		{
			return;
		}
		foreach (Character item in mCharactersManager.allAlive)
		{
			if (item != null && item.ownerId == 0 && item.spawnedByRaiseDead && item.health > 0f && item.controller != null)
			{
				item.controller.PlayVictoryAnim();
			}
		}
	}

	public void Lose()
	{
		Singleton<Profile>.Instance.FlurrySession.ReportWaveLost();
		mGameOver = true;
		if (Singleton<Profile>.Instance.MultiplayerData.IsMultiplayerGameSessionActive())
		{
			Singleton<Profile>.Instance.MultiplayerData.FinishMultiplayerGameSession(false);
		}
		CreateLoseDialog();
		Singleton<Profile>.Instance.Save();
	}

	public void Restart()
	{
		WaveManager.LoadSceneForWave();
		Singleton<PlayerWaveEventData>.Instance.StartWave();
		EnemyLeadership.ResetCustomEnemyLegendaryStrike();
	}

	public void OnHudRestart()
	{
		if (!string.IsNullOrEmpty(activeCharm))
		{
			List<string> selectedAbilities = Singleton<Profile>.Instance.GetSelectedAbilities();
			CharmSchema charmSchema = Singleton<CharmsDatabase>.Instance[activeCharm];
			string text = charmSchema.abilityToActivate;
			if (!string.IsNullOrEmpty(text))
			{
				string item = DataBundleRuntime.RecordKey(text);
				selectedAbilities.Remove(item);
				Singleton<Profile>.Instance.SetSelectedAbilities(selectedAbilities);
				WeakGlobalMonoBehavior<HUD>.Instance.ResetAbilities();
			}
		}
	}

	public void OnReviveDialog_Accept()
	{
		hero.Revive();
		mReviveOfferDismissed = false;
		Singleton<Profile>.Instance.globalPlayerRating += 20;
		Singleton<Achievements>.Instance.IncrementAchievement("UseRevive", 1);
		if (Singleton<Profile>.Instance.inVSMultiplayerWave && Singleton<PlayModesManager>.Instance.Attacking)
		{
			mGameTimer = SingletonSpawningMonoBehaviour<DesignerVariables>.Instance.GetVariable("AttackTime", 300f);
		}
		else if (Singleton<Profile>.Instance.inDailyChallenge)
		{
			mGameTimer = Singleton<Profile>.Instance.dailyChallengeProceduralWaveSchema.maxTime;
		}
	}

	public void OnReviveDialog_Dismissed()
	{
		mReviveOfferDismissed = true;
	}

	private void onFinishGameRequest()
	{
		if (Singleton<Profile>.Instance.waveTypeToPlay == WaveManager.WaveType.Wave_SinglePlayer && !CustomWaveConfig.IsCustomWaveActive && Singleton<PlayStatistics>.Instance.data.victory)
		{
			Singleton<Achievements>.Instance.CheckThresholdAchievement("CompleteWave1", Singleton<PlayStatistics>.Instance.data.wavePlayed);
			Singleton<Achievements>.Instance.CheckThresholdAchievement("CompleteWave2", Singleton<PlayStatistics>.Instance.data.wavePlayed);
		}
		Singleton<PlayerWaveEventData>.Instance.Reset();
		Singleton<Profile>.Instance.ClearBonusWaveData();
		if (Singleton<PlayStatistics>.Instance.data.victory && LootListController.allLoots.Count > 0)
		{
			SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("MainMenuScreen", "Menu_Results");
		}
		else
		{
			SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("MainMenuScreen", "Menu_Results_NoLoot");
		}
		StoreMenuImpl.ReturnedFromGame = true;
		LoadingScreen.LoadLevel("AllMenus");
	}

	private float wyvernFraming;
	private float normalFieldOfView;

	private void UpdateCamera()
	{
		var heroPos = mHero[0].position;
		bool nearby = false;
		if (mCharactersManager != null)
		{
			for (int side = 0; side < 2 && !nearby; side++)
			{
				foreach (var unit in mCharactersManager.GetPlayerCharacters(side))
					if (WaterWyvern.IsWyvern(unit.id) && unit.controlledObject && unit.health > 0 &&
						Mathf.Abs(unit.position.z - heroPos.z) < 9f)
					{
						nearby = true;
						break;
					}
			}
		}
		if (nearby || wyvernFraming > 0)
		{
			if (wyvernFraming == 0) normalFieldOfView = gameCamera.fieldOfView;
			wyvernFraming = Mathf.MoveTowards(wyvernFraming, nearby ? 1 : 0, Time.deltaTime * 3f);
			gameCamera.fieldOfView = normalFieldOfView * (1f + .43f * wyvernFraming);
		}
		gameCamera.transform.position = new Vector3(gameCamera.transform.position.x, heroPos.y + mCameraYOffset + .83f * wyvernFraming, heroPos.z);
	}

	private void CheckWinLoseConditions()
	{
		if (mGameOver)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		if (mHero[0].isOver)
		{
			if ((Singleton<Profile>.Instance.wave_SinglePlayerGame > 1 || Singleton<Profile>.Instance.GetWaveLevel(1) > 1) && !mReviveOfferDismissed)
			{
				WeakGlobalInstance<CollectableManager>.Instance.OpenPresents(true);
				GluiActionSender.SendGluiAction("POPUP_REVIVE", base.gameObject, null);
				return;
			}
			flag = true;
		}
		else
		{
			if (mGate[0] != null && mGate[0].health == 0f && mHero[0] != null)
			{
				mHero[0].ForceDeath();
				if (Singleton<Profile>.Instance.inVSMultiplayerWave)
				{
					flag = true;
					flag2 = true;
				}
			}
			if (mGate[1] != null && mHero[1] != null && mGate[1].health == 0f)
			{
				mHero[1].ForceDeath();
			}
		}
		if (flag)
		{
			if (flag2)
			{
				ForceMultiplayerEnemyMatchEndDeaths();
			}
			Lose();
		}
		else if (Singleton<Profile>.Instance.inVSMultiplayerWave)
		{
			if (Singleton<PlayModesManager>.Instance.Attacking)
			{
				if (mGate[1] != null && mGate[1].health <= 0f)
				{
					ForceMultiplayerEnemyMatchEndDeaths();
					Win();
				}
			}
			else if (mLeadership[1].GetPercentDoneWithWave() == 1f && mCharactersManager.GetPlayerCharacters(1).Count <= 1 && mHero[1].health == 0f)
			{
				Win();
			}
		}
		else if (CustomWaveConfig.IsCustomReverseActive)
		{
			if (mGate[1] != null && mGate[1].health <= 0f)
			{
				Win();
				if (mHero[1] != null)
				{
					mHero[1].health = 0f;
				}
			}
		}
		else if (mWaveManager.isDone && mCharactersManager.enemiesCount == 0)
		{
			Win();
		}
	}

	private void ForceMultiplayerEnemyMatchEndDeaths()
	{
		if (!Singleton<Profile>.Instance.inVSMultiplayerWave || mCharactersManager == null)
		{
			return;
		}
		List<Character> list = new List<Character>(mCharactersManager.GetPlayerCharacters(1));
		foreach (Character item in list)
		{
			if (item != null && !item.isBase)
			{
				item.ForceMatchEndDeath();
			}
		}
	}

	private void CreateWinDialog()
	{
		if (useSlowMoFinisher)
		{
			mBaseTimeScale = 0.1f;
			Time.timeScale = mBaseTimeScale;
			gameCamera.transform.position = new Vector3(gameCamera.transform.position.x - 2f, gameCamera.transform.position.y, gameCamera.transform.position.z);
			mCameraYOffset /= 2f;
			mStartedSlowMoFinisher = true;
		}
		RunAfterDelay(() =>
		{
			WeakGlobalMonoBehavior<BannerManager>.Instance.OpenBanner(new BannerWinGame(5f * timeScalar));
		}, timeScalar * 0.5f);
	}

	private void CreateLoseDialog()
	{
		RunAfterDelay(() =>
		{
			WeakGlobalMonoBehavior<BannerManager>.Instance.OpenBanner(new BannerLoseGame(onFinishGameRequest));
		}, 0.5f);
	}

	private IEnumerator PostWinDelay()
	{
		float waitTime = Singleton<Config>.Instance.data.GetFloat(TextDBSchema.ChildKey("Game", "postWinTime"));
		yield return new WaitForSeconds(waitTime);
		RegisterWin();
		onFinishGameRequest();
	}

	private void RegisterWin()
	{
		if (WeakGlobalInstance<WaveManager>.Instance != null)
		{
			WeakGlobalInstance<WaveManager>.Instance.AddSpecialRewardsToCollectables();
		}
		WeakGlobalInstance<CollectableManager>.Instance.BankAllResources();
		NextWave();
		Singleton<Profile>.Instance.Save();
	}

	private void NextWave()
	{
		if (Singleton<Profile>.Instance.inBonusWave)
		{
			Singleton<Profile>.Instance.CompleteBonusWave();
		}
		else if (!CustomWaveConfig.IsCustomWaveActive && !Singleton<Profile>.Instance.inMultiplayerWave && !Singleton<Profile>.Instance.inDailyChallenge)
		{
			Singleton<Profile>.Instance.SetWaveLevel(Singleton<Profile>.Instance.wave_SinglePlayerGame, Singleton<Profile>.Instance.GetWaveLevel(Singleton<Profile>.Instance.wave_SinglePlayerGame) + 1);
			Singleton<Profile>.Instance.wave_SinglePlayerGame++;
			if (Singleton<Profile>.Instance.GetWaveLevel(Singleton<Profile>.Instance.wave_SinglePlayerGame) == 0)
			{
				Singleton<Profile>.Instance.SetWaveLevel(Singleton<Profile>.Instance.wave_SinglePlayerGame, 1);
			}
			if (ModeAvailabilityRules.IsClassicSinglePlayerContext() && Singleton<PlayModesManager>.Instance.selectedModeData != null && Singleton<PlayModesManager>.Instance.selectedModeData.bonusWaveInterval > 0)
			{
				Singleton<Profile>.Instance.wavesSinceLastBonusWave++;
			}
			WaveSchema waveData = WaveManager.GetWaveData(Singleton<Profile>.Instance.wave_SinglePlayerGame, Singleton<Profile>.Instance.waveTypeToPlay);
			if (Singleton<PlayModesManager>.Instance.selectedMode == "classic")
			{
				Singleton<Profile>.Instance.heroID = waveData.recommendedHero.Key;
			}
			if (Singleton<Profile>.Instance.GetWaveLevel(Singleton<PlayStatistics>.Instance.data.wavePlayed) == 2)
			{
				ResultsMenuImpl.UnlockedFeature unlockedHero = ResultsMenuImpl.GetUnlockedHero();
				Singleton<Profile>.Instance.AutoEquipNewAbilities(Singleton<PlayStatistics>.Instance.data.wavePlayed + 1, (unlockedHero != null) ? unlockedHero.id : null);
			}
		}
	}

	private IEnumerator RunAfterDelayInternal(Action fn, float delay)
	{
		yield return new WaitForSeconds(delay);
		if (fn != null)
		{
			fn();
		}
	}

	private IEnumerator RunAfterYieldInternal(Action fn)
	{
		yield return null;
		if (fn != null)
		{
			fn();
		}
	}

	private void SpendCharm()
	{
		if (!Singleton<Profile>.Instance.inBonusWave)
		{
			string selectedCharm = Singleton<Profile>.Instance.selectedCharm;
			if (selectedCharm != string.Empty)
			{
				Singleton<Profile>.Instance.SetNumCharms(selectedCharm, Mathf.Max(0, Singleton<Profile>.Instance.GetNumCharms(selectedCharm) - 1));
				Singleton<Profile>.Instance.selectedCharm = string.Empty;
				Singleton<Profile>.Instance.globalPlayerRating += 20;
			}
		}
	}

	public void ApplyInitialCharmEffects()
	{
		CharmSchema charmSchema = Singleton<CharmsDatabase>.Instance[activeCharm];
		if (charmSchema != null)
		{
			UseCharm();
		}
		if (!string.IsNullOrEmpty(activeEnemyCharm) && Singleton<CharmsDatabase>.Exists)
		{
			CharmSchema enemyCharmSchema = Singleton<CharmsDatabase>.Instance[activeEnemyCharm];
			if (enemyCharmSchema != null && HasEnemyCommandCharm() && mLeadership[1] != null)
			{
				mLeadership[1].ApplyLeadershipCostBuff(enemyCharmSchema.leadershipReduction);
			}
			if (!CustomWaveConfig.HasEnemyHero && !string.IsNullOrEmpty(CustomWaveConfig.ActiveEnemyFriendshipHelperId))
			{
				RunAfterDelay(delegate
				{
					SpawnFriendshipHelper(1);
				}, 3f);
			}
		}
	}

	public void UseCharm()
	{
		if (IsFriendshipCharmBlockedInMultiplayer(activeCharm))
		{
			activeCharm = string.Empty;
			Singleton<Profile>.Instance.selectedCharm = string.Empty;
			return;
		}
		CharmSchema charmSchema = Singleton<CharmsDatabase>.Instance[activeCharm];
		if (charmSchema == null)
		{
			return;
		}
		if (string.Equals(charmSchema.id, "friendship", StringComparison.OrdinalIgnoreCase) && mFriendshipHelperID == null)
		{
			mFriendshipHelperID = HelperListSchema.PickRandomFriendshipCharmHelperId(UseZombieFriendshipCharmHelpers());
		}
		if (!string.IsNullOrEmpty(charmSchema.abilityToActivate.Key))
		{
			Singleton<Achievements>.Instance.IncrementAchievement("UseCharm", 1);
		}
		else
		{
			if (HasCommandCharm())
			{
				GetLeadership(0).ApplyLeadershipCostBuff(charmSchema.leadershipReduction);
			}
			Singleton<Achievements>.Instance.IncrementAchievement("UseCharm", 1);
		}
		SpendCharm();
	}

	private static bool IsFriendshipCharmBlockedInMultiplayer(string charmID)
	{
		return !string.IsNullOrEmpty(charmID) && string.Equals(charmID, "friendship", StringComparison.OrdinalIgnoreCase) && Singleton<Profile>.Exists && Singleton<Profile>.Instance.inMultiplayerWave && !UseZombieFriendshipCharmHelpers();
	}

	private static bool UseZombieFriendshipCharmHelpers()
	{
		return ModeAvailabilityRules.IsZombieModeContext();
	}

	public bool HasHasteCharm()
	{
		return activeCharm == "haste" || activeCharm.Contains("+haste");
	}

	public bool HasPowerCharm()
	{
		return activeCharm == "power" || activeCharm.Contains("+power");
	}

	public bool HasWealthCharm()
	{
		return activeCharm == "wealth" || activeCharm.Contains("+wealth");
	}

	public bool HasPeaceCharm()
	{
		return activeCharm == "peace" || activeCharm.Contains("+peace");
	}

	public bool HasLuckCharm()
	{
		return activeCharm == "luck" || activeCharm.Contains("+luck");
	}

	public bool HasCommandCharm()
	{
		return activeCharm == "command";
	}

	public bool HasMagicCharm()
	{
		return activeCharm == "magic";
	}

	private bool HasEnemyCharmId(string charmId)
	{
		return CustomWaveConfig.IsCustomWaveActive && !string.IsNullOrEmpty(activeEnemyCharm) && string.Equals(activeEnemyCharm, charmId, StringComparison.OrdinalIgnoreCase);
	}

	public bool HasEnemyHasteCharm()
	{
		return HasEnemyCharmId("haste");
	}

	public bool HasEnemyPowerCharm()
	{
		return HasEnemyCharmId("power");
	}

	public bool HasEnemyPeaceCharm()
	{
		return HasEnemyCharmId("peace");
	}

	public bool HasEnemyCommandCharm()
	{
		return HasEnemyCharmId("command");
	}

	public bool HasEnemyMagicCharm()
	{
		return HasEnemyCharmId("magic");
	}

	private void ShowReviveDialog()
	{
	}

	public bool SpawnFriendshipHelper()
	{
		return SpawnFriendshipHelper(0);
	}

	public bool SpawnFriendshipHelper(int ownerId)
	{
		string helperId = (ownerId == 0) ? FriendshipHelperID : CustomWaveConfig.ActiveEnemyFriendshipHelperId;
		Leadership leadership = GetLeadership(ownerId);
		if (!string.IsNullOrEmpty(helperId) && leadership != null)
		{
			Character character = leadership.ForceSpawn(helperId);
			if (character != null && mWaveManager != null && (!CustomWaveConfig.IsCustomWaveActive || ownerId != 0))
			{
				character.maxHealth *= mWaveManager.multipliers.enemiesHealth;
				character.health = character.maxHealth;
				character.meleeDamage *= mWaveManager.multipliers.enemiesDamages;
				character.bowDamage *= mWaveManager.multipliers.enemiesDamages;
			}
			if (character != null)
			{
				return true;
			}
		}
		return false;
	}

	private void HideUnusedGate()
	{
		if (Singleton<Profile>.Instance.inVSMultiplayerWave || CustomWaveConfig.IsCustomReverseActive)
		{
			return;
		}
		switch (mGameDirection)
		{
		case PlayModesManager.GameDirection.LeftToRight:
			if (enemiesTargetRight != null)
			{
				UnityEngine.Object.DestroyImmediate(enemiesTargetRight, true);
				enemiesTargetRight = null;
			}
			break;
		case PlayModesManager.GameDirection.RightToLeft:
			if (enemiesTargetLeft != null)
			{
				UnityEngine.Object.DestroyImmediate(enemiesTargetLeft, true);
				enemiesTargetLeft = null;
				if (vortexLeft != null)
				{
					UnityEngine.Object.DestroyImmediate(vortexLeft, true);
					vortexLeft = null;
				}
				if (gateSparklesLeft != null)
				{
					UnityEngine.Object.DestroyImmediate(gateSparklesLeft, true);
					gateSparklesLeft = null;
				}
			}
			break;
		}
	}

	private void ApplyZombieSinglePlayerOverrides()
	{
		if (!UseZombieSinglePlayerRightToLeft())
		{
			return;
		}
		enemiesTargetRight = ReplaceGateTarget(enemiesTargetRight, "Assets/Game/Resources/props/PFZombieGate.prefab");
		ApplyZombieHeroRightEdgeOverrides();
		if (UseZombieWalledFortressSceneOverrides() && enemiesSpawnAreaRight != null)
		{
			Vector3 position = enemiesSpawnAreaRight.transform.position;
			position.z = 39.08f;
			enemiesSpawnAreaRight.transform.position = position;
		}
		if (UseZombieMountainLookoutSpawnOverrides())
		{
			if (helpersSpawnAreaLeft != null)
			{
				Vector3 position2 = helpersSpawnAreaLeft.transform.position;
				position2.z = -3.623956f;
				helpersSpawnAreaLeft.transform.position = position2;
			}
		}
		else if (UseZombieBattlefieldSceneOverrides())
		{
			if (heroSpawnPointRight != null && enemiesTargetRight != null)
			{
				Vector3 position3 = heroSpawnPointRight.position;
				Vector3 position4 = enemiesTargetRight.transform.position;
				position3.x = position4.x + -0.019701f;
				position3.z = position4.z + -1.75f;
				heroSpawnPointRight.position = position3;
			}
		}
		else if (UseZombieZenGardenGateOverrides())
		{
			if (heroSpawnPointLeft != null)
			{
				Vector3 position5 = heroSpawnPointLeft.position;
				position5.z = -2.8496113f;
				heroSpawnPointLeft.position = position5;
			}
			if (helpersSpawnAreaLeft != null)
			{
				Vector3 position6 = helpersSpawnAreaLeft.transform.position;
				position6.z = -3.8496113f;
				helpersSpawnAreaLeft.transform.position = position6;
			}
		}
	}

	private GameObject GetDefenderGateObject(int defenderId)
	{
		if (Singleton<Profile>.Instance.inVSMultiplayerWave)
		{
			if (UseMultiplayerZombieGate(defenderId))
			{
				enemiesTargetLeft = ReplaceGateTarget(enemiesTargetLeft, "Assets/Game/Resources/props/PFZombieGateMultiplayer.prefab");
			}
			return enemiesTargetLeft;
		}
		if (UseZombieSinglePlayerRightToLeft() && mGameDirection == PlayModesManager.GameDirection.RightToLeft && enemiesTargetRight != null)
		{
			return enemiesTargetRight;
		}
		if (enemiesTargetLeft != null)
		{
			return enemiesTargetLeft;
		}
		return enemiesTargetRight;
	}

	private bool UseMultiplayerZombieGate(int defenderId)
	{
		if (!Singleton<Profile>.Instance.inVSMultiplayerWave || Singleton<Profile>.Instance.MultiplayerData == null)
		{
			return false;
		}
		MultiplayerProfileLoadout multiplayerProfileLoadout = null;
		if (defenderId == 0)
		{
			multiplayerProfileLoadout = Singleton<Profile>.Instance.MultiplayerData.LocalPlayerLoadout;
		}
		else if (Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null)
		{
			multiplayerProfileLoadout = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout;
		}
		return multiplayerProfileLoadout != null && multiplayerProfileLoadout.useZombieGate;
	}

	private bool UseZombieSinglePlayerRightToLeft()
	{
		return !Singleton<Profile>.Instance.inVSMultiplayerWave && string.Equals(Singleton<PlayModesManager>.Instance.selectedMode, "zombie", StringComparison.OrdinalIgnoreCase);
	}

	private bool UseZombieZenGardenGateOverrides()
	{
		if (!UseZombieSinglePlayerRightToLeft())
		{
			return false;
		}
		string loadedLevelName = Application.loadedLevelName;
		return string.Equals(loadedLevelName, "ZenGarden_day", StringComparison.OrdinalIgnoreCase) || string.Equals(loadedLevelName, "ZenGarden_night", StringComparison.OrdinalIgnoreCase);
	}

	private bool UseZombieMountainLookoutSpawnOverrides()
	{
		if (!UseZombieSinglePlayerRightToLeft())
		{
			return false;
		}
		string loadedLevelName = Application.loadedLevelName;
		return string.Equals(loadedLevelName, "MountainLookout", StringComparison.OrdinalIgnoreCase) || string.Equals(loadedLevelName, "MountainLookout_Night", StringComparison.OrdinalIgnoreCase);
	}

	private bool UseZombieWalledFortressSceneOverrides()
	{
		if (!UseZombieSinglePlayerRightToLeft())
		{
			return false;
		}
		string loadedLevelName = Application.loadedLevelName;
		return string.Equals(loadedLevelName, "WalledFortress", StringComparison.OrdinalIgnoreCase) || string.Equals(loadedLevelName, "WalledFortress_Night", StringComparison.OrdinalIgnoreCase);
	}

	private bool UseZombieBattlefieldSceneOverrides()
	{
		if (!UseZombieSinglePlayerRightToLeft())
		{
			return false;
		}
		return string.Equals(Application.loadedLevelName, "Battlefield", StringComparison.OrdinalIgnoreCase);
	}

	private void ApplyZombieHeroRightEdgeOverrides()
	{
		if (UseZombieWalledFortressSceneOverrides() && !(heroWalkRightEdge == null))
		{
			Vector3 position = heroWalkRightEdge.position;
			position.z = 39f;
			heroWalkRightEdge.position = position;
		}
	}

	private float GetPlayerHelpersZTarget()
	{
		if (UseZombieSinglePlayerRightToLeft() && heroWalkLeftEdge != null)
		{
			return heroWalkLeftEdge.position.z;
		}
		return enemiesSpawnArea.transform.position.z;
	}

	public float GetZombieBossGateStopOffsetZ()
	{
		return -1f;
	}

	private void SyncZombieEnemyZTargetToGate(int defenderId)
	{
		if (UseZombieSinglePlayerRightToLeft() && mWaveManager != null && mGate != null && defenderId >= 0 && defenderId < mGate.Length && mGate[defenderId] != null)
		{
			mWaveManager.SetZTarget(mGate[defenderId].transform.position.z);
		}
	}

	private void ApplyZombieGateMagicFx(int defenderId)
	{
		if (!UseZombieSinglePlayerRightToLeft() || mGate == null || defenderId < 0 || defenderId >= mGate.Length || mGate[defenderId] == null)
		{
			return;
		}
		Vector3 position = mGate[defenderId].transform.position;
		if (UseZombieMountainLookoutSpawnOverrides())
		{
			position.y = 0.01f;
			position.z = 43f;
		}
		else if (UseZombieBattlefieldSceneOverrides())
		{
			position.y = 0.96f;
			position.z = 39.41f;
		}
		else if (UseZombieWalledFortressSceneOverrides())
		{
			position.y = 0.5f;
			position.z = 37.71f;
		}
		else
		{
			position.y = 0.5f;
			position.z = (UseZombieZenGardenGateOverrides() ? 38.54f : 37.48f);
		}
		GameObject gameObject = GameObject.Find("GateMagic");
		if (gameObject != null)
		{
			gameObject.transform.position = position;
			return;
		}
		SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource("Assets/Game/Resources/FX/GateMagic.prefab", 1);
		if (cachedResource != null && !(cachedResource.Resource == null))
		{
			GameObject gameObject2 = mGate[defenderId].controller.SpawnEffectAt(cachedResource.Resource as GameObject, position);
			if (gameObject2 != null)
			{
				gameObject2.transform.position = position;
			}
		}
	}

	private void ApplyZombieVortexOverrides()
	{
		if (!UseZombieSinglePlayerRightToLeft() || vortexRight == null || enemiesSpawnArea == null)
		{
			return;
		}
		bool flag = UseZombieMountainLookoutSpawnOverrides();
		bool flag2 = UseZombieBattlefieldSceneOverrides();
		bool flag3 = UseZombieWalledFortressSceneOverrides();
		float y = (flag ? 0.9f : ((!flag3) ? vortexRight.transform.position.y : 0.9f));
		Vector3 position = enemiesSpawnArea.transform.position;
		position.y = y;
		position.z = (flag ? (-3.623956f) : ((flag3 || flag2) ? position.z : (UseZombieZenGardenGateOverrides() ? (-3.8496113f) : (position.z + -2f))));
		vortexRight.transform.position = position;
		vortexRight.transform.rotation = enemiesSpawnArea.transform.rotation * Quaternion.Euler(0f, 180f, 0f);
		ParticleSystem[] componentsInChildren = vortexRight.GetComponentsInChildren<ParticleSystem>(true);
		ParticleSystem[] array = componentsInChildren;
		ParticleSystem[] array2 = array;
		foreach (ParticleSystem particleSystem in array2)
		{
			if (!(particleSystem == null))
			{
				bool flag4 = string.Equals(particleSystem.gameObject.name, "Ring", StringComparison.OrdinalIgnoreCase);
				particleSystem.startColor = (flag4 ? kZombieVortexRingColor : kZombieVortexMainColor);
				ApplyZombieVortexMaterialOverride(particleSystem.GetComponent<Renderer>(), flag4);
				particleSystem.Stop();
				particleSystem.Clear();
				particleSystem.Play();
			}
		}
		if (heroWalkLeftEdge != null)
		{
			Vector3 position2 = vortexRight.transform.position;
			position2.z += 1.25f;
			heroWalkLeftEdge.position = position2;
		}
	}

	private void ApplyZombieVortexMaterialOverride(Renderer renderer, bool isRing)
	{
		if (renderer == null)
		{
			return;
		}
		Material material = renderer.material;
		if (material == null)
		{
			return;
		}
		Color color = (isRing ? kZombieVortexRingColor : kZombieVortexMainColor);
		if (material.HasProperty("_Color"))
		{
			material.SetColor("_Color", color);
		}
		if (material.HasProperty("_TintColor"))
		{
			Color value = color;
			value.a = 1f;
			material.SetColor("_TintColor", value);
		}
		if (isRing)
		{
			Texture texture = Resources.Load("fx/textures/flash_ring_zombie") as Texture;
			if (texture != null)
			{
				material.mainTexture = texture;
			}
		}
	}

	private GameObject ReplaceGateTarget(GameObject currentGateTarget, string prefabPath)
	{
		if (currentGateTarget == null || string.IsNullOrEmpty(prefabPath))
		{
			return currentGateTarget;
		}
		SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource(prefabPath, 1);
		GameObject gameObject = ((cachedResource == null) ? null : (cachedResource.Resource as GameObject));
		if (gameObject == null)
		{
			return currentGateTarget;
		}
		Transform transform = currentGateTarget.transform;
		Transform parent = transform.parent;
		Vector3 localPosition = transform.localPosition;
		bool flag = heroSpawnPointLeft == transform;
		bool flag2 = heroSpawnPointRight == transform;
		Transform transform2 = null;
		if (flag || flag2)
		{
			GameObject gameObject2 = new GameObject(currentGateTarget.name + "_HeroSpawnPoint");
			transform2 = gameObject2.transform;
			transform2.parent = parent;
			transform2.localPosition = transform.localPosition;
			transform2.localRotation = transform.localRotation;
			transform2.localScale = transform.localScale;
		}
		if (UseZombieZenGardenGateOverrides())
		{
			localPosition.x = -0.3f;
			localPosition.z = 37.7f;
		}
		else if (UseZombieBattlefieldSceneOverrides())
		{
			localPosition.x = -0.2f;
			localPosition.z = 37.47f;
		}
		else if (UseZombieWalledFortressSceneOverrides())
		{
			localPosition.x = -0.8f;
			localPosition.z = 38.2f;
		}
		else if (UseZombieMountainLookoutSpawnOverrides())
		{
			localPosition.x = 0.003f;
			localPosition.z = 41.48f;
		}
		Quaternion localRotation = transform.localRotation;
		Vector3 localScale = transform.localScale;
		GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject);
		if (gameObject3 == null)
		{
			return currentGateTarget;
		}
		Transform transform3 = gameObject3.transform;
		gameObject3.name = currentGateTarget.name;
		transform3.parent = parent;
		transform3.localPosition = localPosition;
		transform3.localRotation = localRotation;
		transform3.localScale = localScale;
		gameObject3.layer = currentGateTarget.layer;
		gameObject3.tag = currentGateTarget.tag;
		if (flag)
		{
			heroSpawnPointLeft = ((!(transform2 != null)) ? transform3 : transform2);
		}
		if (flag2)
		{
			heroSpawnPointRight = ((!(transform2 != null)) ? transform3 : transform2);
		}
		currentGateTarget.SetActive(false);
		UnityEngine.Object.Destroy(currentGateTarget);
		return gameObject3;
	}

	public bool SetCheatAbility(string ability)
	{
		if (Singleton<AbilitiesDatabase>.Instance.GetSchema(ability) != null)
		{
			List<string> list = new List<string>(1);
			list.Add(ability);
			Singleton<Profile>.Instance.SetSelectedAbilities(list);
			return true;
		}
		return false;
	}

	public void SetHeroInvulnByDefault(bool toSet)
	{
		Singleton<Profile>.Instance.debugHeroInvuln = toSet;
		ResetHeroInvulnToDefault(0);
	}

	public void ResetHeroInvulnToDefault(int ownerID)
	{
		bool invuln = ownerID == 0 && Singleton<Profile>.Instance.debugHeroInvuln;
		GetHero(ownerID).invuln = invuln;
		if (GetGate(ownerID) != null)
		{
			GetGate(ownerID).invuln = invuln;
		}
	}
}
