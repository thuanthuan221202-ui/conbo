using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Glu.Plugins.ASocial;
using UnityEngine;

public class Profile : Singleton<Profile>
{
	private const int kMaxCurrencies = 999999999;

	public const int kMaxLevel = 999;

	public const int kMaxWaveLevel = 99;

	public const int kWaveToUnlockZombieMode = 11;

	private const int kDailyChallengeUnlockWave = 11;

	private const int kWave50RewardWave = 50;

	private const int kWave50RewardGems = 100;

	public const int kCoinGemExchangeUnlockWave = 50;

	public const int kCoinGemExchangeDailyLimit = 5;

	private const string kWave50RewardGrantedKey = "wave50RewardGranted";

	private const string kLegacyWave50RewardPopupPendingKey = "legacyWave50RewardPopupPending";

	private const string kCoinGemExchangeLastDateKey = "coinGemExchangeLastDate";

	private const string kCoinGemExchangeUsesTodayKey = "coinGemExchangeUsesToday";

	private const string kZombieProgressionSeparatedKey = "zombieProgressionSeparated";

	private const string kZombieModeAvailabilityMigratedKey = "zombieModeAvailabilityMigrated";

	private const string kBonusWaveSequenceMigratedKey = "bonusWaveSequenceMigrated";

	private const string kBonusWave15SequenceMigratedKey = "bonusWave15SequenceMigrated";

	private const string kDailyChallengeUpdateWaveSequenceStateKey = "dailyChallengeUpdateWaveSequenceState";

	private const string kDailyChallengeUpdateWaveSequenceDayKey = "dailyChallengeUpdateWaveSequenceDay";

	private const int kDailyChallengeUpdateWaveSequenceUninitialized = 0;

	private const int kDailyChallengeUpdateWaveSequenceReturnPending = 1;

	private const int kDailyChallengeUpdateWaveSequenceRisePending = 2;

	private const int kDailyChallengeUpdateWaveSequenceComplete = 3;

	private const string kBonusWaveChoiceUnlockedKey = "bonusWaveChoiceUnlocked";

	private const string kClassicModeId = "classic";

	private const string kClassicModeButtonName = "Button_Story";

	private static readonly bool kBonusWavesEnabled = true;

	private const bool kForceBonusWaveReadyForTesting = false;

	private const bool kForceBonusWaveChoiceUnlockedForTesting = false;

	private const string kBonusWaveHeroId = "HeroGhost_Bonus";

	private static readonly string[] kBonusWaveHelpers = new string[5] { "Farmer", "Swordsmith", "SamuraiArcher", "HeavySamurai", "Nobunaga" };

	private static readonly string[] kBonusWaveAbilities = new string[2] { "SummonLightning", "Lethargy" };

	private static readonly string[] kBonusWave2Helpers = new string[5] { "Samurai", "SpearSamurai", "SpearHorseman", "Priest", "FarmerOnStilts" };

	private static readonly string[] kBonusWave2Abilities = new string[2] { "DivineIntervention", "SummonTornado" };

	private static readonly string[] kBonusWave3Helpers = new string[5] { "SamuraiShield", "Rocket_Farmer", "Handmaiden", "Blind_Swordsman", "NinjaGirl" };

	private static readonly string[] kBonusWave3Abilities = new string[2] { "ExplosiveCart", "Lethargy" };

	private static readonly string[] kBonusWave4Helpers = new string[5] { "HeavySamurai", "Horse_Master", "Horse_Archer", "IceArcher", "Takeda" };

	private static readonly string[] kBonusWave4Abilities = new string[2] { "Lethargy", "DivineIntervention" };

	private static readonly string[] kBonusWave5Helpers = new string[5] { "Farmer", "Rocket_Farmer", "SamuraiShield", "Rocky_Tman", "Blind_Swordsman" };

	private static readonly string[] kBonusWave5Abilities = new string[3] { "Lethargy", "ExplosiveCart", "GiantWave" };

	private static readonly string[] kBonusWave6Helpers = new string[5] { "FarmerOnStilts", "NinjaGirl", "SamuraiArcher", "Rifleman", "SpearSamurai" };

	private static readonly string[] kBonusWave6Abilities = new string[3] { "SummonLightning", "GiantWave", "DivineIntervention" };

	private static readonly string[] kBonusWave7Helpers = new string[5] { "Farmer", "Swordsmith", "Handmaiden", "SpearHorseman", "Priest" };

	private static readonly string[] kBonusWave7Abilities = new string[3] { "SummonLightning", "ExplosiveCart", "DivineIntervention" };

	private static readonly string[] kBonusWave8Helpers = new string[5] { "Samurai", "Blind_Swordsman", "Priest", "Takeda", "IceArcher" };

	private static readonly string[] kBonusWave8Abilities = new string[3] { "Lethargy", "SummonTornado", "ExplosiveCart" };

	private static readonly string[] kBonusWave9Helpers = new string[5] { "Farmer", "Rocket_Farmer", "SamuraiShield", "SpearHorseman", "Rocky_Tman" };

	private static readonly string[] kBonusWave9Abilities = new string[3] { "Lethargy", "DivineIntervention", "GiantWave" };

	private static readonly string[] kBonusWave10Helpers = new string[5] { "HeavySamurai", "Blind_Swordsman", "Nobunaga", "Takeda", "Horse_Master" };

	private static readonly string[] kBonusWave10Abilities = new string[3] { "Lethargy", "GiantWave", "ExplosiveCart" };

	private static readonly string[] kBonusWave11Helpers = new string[5] { "Samurai", "HeavySamurai", "Horse_Archer", "SpearHorseman", "SamuraiShield" };

	private static readonly string[] kBonusWave11Abilities = new string[3] { "SummonLightning", "SummonTornado", "Lethargy" };

	private static readonly string[] kBonusWave12Helpers = new string[5] { "Farmer", "FarmerOnStilts", "SamuraiArcher", "Handmaiden", "Nobunaga" };

	private static readonly string[] kBonusWave12Abilities = new string[2] { "ExplosiveCart", "SummonLightning" };

	private static readonly string[] kBonusWave13Helpers = new string[5] { "SamuraiArcher", "IceArcher", "Rifleman", "Rocky_Tman", "HeavySamurai" };

	private static readonly string[] kBonusWave13Abilities = new string[2] { "Lethargy", "SummonTornado" };

	private static readonly string[] kBonusWave14Helpers = new string[5] { "Samurai", "SpearSamurai", "SpearHorseman", "Nobunaga", "Takeda" };

	private static readonly string[] kBonusWave14Abilities = new string[3] { "Lethargy", "DivineIntervention", "GiantWave" };

	private static readonly string[] kBonusWave15Helpers = new string[5] { "Farmer", "Swordsmith", "SamuraiArcher", "Rifleman", "Blind_Swordsman" };

	private static readonly string[] kBonusWave15Abilities = new string[3] { "GiantWave", "SummonTornado", "Lethargy" };

	private const string kBonusWaveCharmId = "luck";

	private const string kBonusWave2CharmId = "friendship";

	private const string kBonusWave3CharmId = "peace";

	private const string kBonusWave4CharmId = "TagTeam";

	private const string kBonusWave5CharmId = "friendship";

	private const string kBonusWave6CharmId = "wealth";

	private const string kBonusWave7CharmId = "Destruction";

	private const string kBonusWave8CharmId = "haste";

	private const string kBonusWave9CharmId = "luck";

	private const string kBonusWave10CharmId = "friendship";

	private const string kBonusWave11CharmId = "haste";

	private const string kBonusWave12CharmId = "luck";

	private const string kBonusWave13CharmId = "Destruction";

	private const string kBonusWave14CharmId = "haste";

	private const string kBonusWave15CharmId = "friendship";

	public const string kLocalSaveName = "local";

	public const string kCloudSaveName = "cloud";

	public const string UpgradesUdamanTable = "Upgrades";

	public static bool UseVsMode = true;

	public static bool FastLoseItem = false;

	public static readonly string kCloudSaveDisabledKey = "cloudSaveDisabled";

	public static readonly string kPlayerRatingLeaderboard = "SAMUZOMBIE2_PLAYER_POWER";

	public static readonly string kDailyChallengeLeaderboard = "SAMUZOMBIE2_DAILY_CHALLENGE";

	public static readonly string kMultiplayerLeaderboard = "SAMUZOMBIE2_MP_WINS";

	protected int mPlayerAttackRating;

	protected int[] mAttackRatingCategory = new int[14];

	private static bool mRefreshingDailyChallenge = false;

	private ProceduralWaveSchema mDailyChallengProceduralWaveSchema;

	private HeroSchema mDailyChallengeHeroSchema;

	private List<string> mDailyChallengeHelpers;

	private List<string> mDailyChallengeAbilities;

	private static DateTime? lastUpdateCheck;

	private static TimeSpan? timeBetweenUpdateChecks;

	private static object _lock = new object();

	private SDFTreeSaveProvider mSavedData;

	private SDFTreeSaveProvider mCloudSavedData;

	private SDFTreeSaveProvider mBonusWaveData;

	private bool mForcingBaseSaveData;

	private MultiplayerData multiplayerData;

	private WaveManager.WaveType mWaveTypeToPlay;

	private DataBundleTableHandle<UpgradesSchema> upgradeData;

	private DateTime mMultiplayerShieldExpireTime = new DateTime(2000, 1, 1);

	private string soulQtyString;

	private Flurry_Session flurrySession = new Flurry_Session();

	private string[] onboardingEvents = new string[20]
	{
		"OnboardingStep1_AppStart", "OnboardingStep2_StartScreen", "OnboardingStep3_StartWave1", "OnboardingStep4_MoveWave1", "OnboardingStep5_AttackWave1", "OnboardingStep6_AbilityWave1", "OnboardingStep7_CompleteWave1", "OnboardingStep8_StoreTutorial", "OnboardingStep9_StoreMain1", "OnboardingStep10_LeaveStore",
		"OnboardingStep11_Wave2Select", "OnboardingStep12_HeroSelect", "OnboardingStep13_AllySelect", "OnboardingStep14_AbilitySelect", "OnboardingStep15_CharmSelect", "OnboardingStep16_LeaveCarousel", "OnboardingStep17_StartWave2", "OnboardingStep18_SummonFarmer", "OnboardingStep19_CompleteWave2", "OnboardingStep20_StoreMain2"
	};

	private float mMinutesPerSoulTick;

	private int mHighestUnlockedWave;

	private string mHighestUnlockedWaveSubSection;

	private bool mHighestUnlockedWaveCacheValid;

	private bool mJustMadeSC_IAP;

	private bool mJustMadeHC_IAP;

	public DateTime MultiplayerSessionStartUtc { get; private set; }

	public int[] AttackRatingCategory
	{
		get
		{
			return mAttackRatingCategory;
		}
	}

	public SeededRandomizer dailyRandomizer { get; private set; }

	private static DateTime CurrentTime
	{
		get
		{
			return SntpTime.CurrentTime;
		}
		set
		{
		}
	}

	public ProceduralWaveSchema dailyChallengeProceduralWaveSchema
	{
		get
		{
			return mDailyChallengProceduralWaveSchema;
		}
		private set
		{
			mDailyChallengProceduralWaveSchema = value;
		}
	}

	public HeroSchema dailyChallengeHeroSchema
	{
		get
		{
			return mDailyChallengeHeroSchema;
		}
		private set
		{
			mDailyChallengeHeroSchema = value;
		}
	}

	public List<string> dailyChallengeHelpers
	{
		get
		{
			return mDailyChallengeHelpers;
		}
		private set
		{
			mDailyChallengeHelpers = value;
		}
	}

	public List<string> dailyChallengeAbilities
	{
		get
		{
			return mDailyChallengeAbilities;
		}
		private set
		{
			mDailyChallengeAbilities = value;
		}
	}

	public static bool iCloudEnabled
	{
		get
		{
			return GeneralConfig.iCloudEnabled && PlayerPrefs.GetInt(kCloudSaveDisabledKey, 1) == 0;
		}
		set
		{
			PlayerPrefs.SetInt(kCloudSaveDisabledKey, (!value) ? 1 : 0);
		}
	}

	public SDFTreeSaveProvider CloudSave
	{
		get
		{
			SetupCloudSave();
			return mCloudSavedData;
		}
	}

	public SaveProvider.Result CloudSaveResult { get; private set; }

	public string this[string key]
	{
		get
		{
			return mSavedData.Data[key];
		}
		set
		{
			mSavedData.Data[key] = value;
		}
	}

	public MultiplayerData MultiplayerData
	{
		get
		{
			return multiplayerData;
		}
	}

	public string singlePlayerMode
	{
		get
		{
			string value = mSavedData.GetValue("singlePlayerMode");
			if (string.IsNullOrEmpty(value))
			{
				return "classic";
			}
			return value;
		}
		set
		{
			mSavedData.SetValue("singlePlayerMode", (!string.IsNullOrEmpty(value)) ? value : "classic");
		}
	}

	public Flurry_Session FlurrySession
	{
		get
		{
			return flurrySession;
		}
	}

	public bool Initialized { get; private set; }

	public bool Loading { get; private set; }

	public bool HasSeenSoulJarFullPopup { get; set; }

	public string GameSpyUserID
	{
		get
		{
			return mSavedData.GetValue("GameSpyUserID");
		}
		set
		{
			mSavedData.SetValue("GameSpyUserID", value);
		}
	}

	public float GameSpyUserAccountVersion
	{
		get
		{
			return mSavedData.GetValueFloat("GameSpyUserAccountVersion");
		}
		set
		{
			mSavedData.SetValueFloat("GameSpyUserAccountVersion", value);
		}
	}

	public int lastDailyRewardIndex
	{
		get
		{
			return mSavedData.GetValueInt("lastDailyRewardIndex");
		}
		set
		{
			mSavedData.SetValueInt("lastDailyRewardIndex", value);
		}
	}

	public DateTime? lastDailyRewardDate
	{
		get
		{
			string value = mSavedData.GetValue("lastDailyReward");
			DateTime result;
			if (DateTime.TryParseExact(value, "O", null, DateTimeStyles.None, out result))
			{
				return result;
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				mSavedData.SetValue("lastDailyReward", value.Value.ToString("O"));
			}
			else
			{
				mSavedData.SetValue("lastDailyReward", string.Empty);
			}
		}
	}

	public bool DailyRewardPending
	{
		get
		{
			return mSavedData.GetValueBool("dailyRewardPending");
		}
		set
		{
			mSavedData.SetValueBool("dailyRewardPending", value);
		}
	}

	private DateTime? coinGemExchangeLastDate
	{
		get
		{
			string value = mSavedData.GetValue("coinGemExchangeLastDate");
			DateTime result;
			if (DateTime.TryParseExact(value, "O", null, DateTimeStyles.None, out result))
			{
				return result;
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				mSavedData.SetValue("coinGemExchangeLastDate", value.Value.ToString("O"));
			}
			else
			{
				mSavedData.SetValue("coinGemExchangeLastDate", string.Empty);
			}
		}
	}

	private int coinGemExchangeUsesToday
	{
		get
		{
			return mSavedData.GetValueInt("coinGemExchangeUsesToday");
		}
		set
		{
			mSavedData.SetValueInt("coinGemExchangeUsesToday", Mathf.Clamp(value, 0, 5));
		}
	}

	public int playerLevel
	{
		get
		{
			return mSavedData.GetValueInt("playerLevel");
		}
		set
		{
			mSavedData.SetValueInt("playerLevel", value);
		}
	}

	public int mpWavesWon
	{
		get
		{
			return mSavedData.GetValueInt("mpWavesWon");
		}
		set
		{
			mSavedData.SetValueInt("mpWavesWon", value);
		}
	}

	public bool MultiplayerWelcomeRewardPending
	{
		get
		{
			return mSavedData.GetValueBool("multiplayerWelcomeRewardPending");
		}
		set
		{
			mSavedData.SetValueBool("multiplayerWelcomeRewardPending", value);
		}
	}

	public bool MultiplayerWelcomeRewardGranted
	{
		get
		{
			return mSavedData.GetValueBool("multiplayerWelcomeRewardGranted");
		}
		set
		{
			mSavedData.SetValueBool("multiplayerWelcomeRewardGranted", value);
		}
	}

	public bool LegacyWave50RewardPopupPending
	{
		get
		{
			return mSavedData.GetValueBool("legacyWave50RewardPopupPending");
		}
		set
		{
			mSavedData.SetValueBool("legacyWave50RewardPopupPending", value);
		}
	}

	private bool wave50RewardGranted
	{
		get
		{
			return mSavedData.GetValueBool("wave50RewardGranted");
		}
		set
		{
			mSavedData.SetValueBool("wave50RewardGranted", value);
		}
	}

	public bool neverShowRateMeAlertAgain
	{
		get
		{
			return mSavedData.GetValueBool("neverShowRateMeAlertAgain");
		}
		set
		{
			mSavedData.SetValueBool("neverShowRateMeAlertAgain", value);
		}
	}

	public bool wasBasicGameBeaten
	{
		get
		{
			return GetWaveLevel(maxBaseWave) > 1;
		}
	}

	public DateTime timeStamp
	{
		get
		{
			DateTime result;
			if (DateTime.TryParseExact(mSavedData.GetValue("timeStamp"), "O", null, DateTimeStyles.None, out result))
			{
				return result.ToUniversalTime();
			}
			return ApplicationUtilities.Now;
		}
		set
		{
			mSavedData.SetValue("timeStamp", value.ToString("O"));
		}
	}

	public DateTime sntpTimeStamp
	{
		get
		{
			DateTime result;
			if (DateTime.TryParseExact(mSavedData.GetValue("sntpTimeStamp"), "O", null, DateTimeStyles.None, out result))
			{
				return result.ToUniversalTime();
			}
			return SntpTime.UniversalTime;
		}
		set
		{
			mSavedData.SetValue("sntpTimeStamp", value.ToString("O"));
		}
	}

	public int timeRemainingUntilNotification
	{
		get
		{
			return mSavedData.GetValueInt("timeRemainingUntilNotification");
		}
		set
		{
			mSavedData.SetValueInt("timeRemainingUntilNotification", value);
		}
	}

	public int lastYearPlayed
	{
		get
		{
			return mSavedData.GetValueInt("lastYearPlayed");
		}
		set
		{
			mSavedData.SetValueInt("lastYearPlayed", value);
		}
	}

	public int lastMonthPlayed
	{
		get
		{
			return mSavedData.GetValueInt("lastMonthPlayed");
		}
		set
		{
			mSavedData.SetValueInt("lastMonthPlayed", value);
		}
	}

	public int lastDayPlayed
	{
		get
		{
			return mSavedData.GetValueInt("lastDayPlayed");
		}
		set
		{
			mSavedData.SetValueInt("lastDayPlayed", value);
		}
	}

	public string profileName
	{
		get
		{
			return mSavedData.GetValue("profileName");
		}
		set
		{
			mSavedData.SetValue("profileName", value);
		}
	}

	public string latestDetectedOnlineVersion
	{
		get
		{
			return mSavedData.GetValue("latestDetectedOnlineVersion");
		}
		set
		{
			mSavedData.SetValue("latestDetectedOnlineVersion", value);
		}
	}

	public bool newVersionDetected
	{
		get
		{
			return activeSavedData.GetValueBool("newVersionDetected");
		}
		set
		{
			mSavedData.SetValueBool("newVersionDetected", value);
		}
	}

	public bool tutorialIsComplete
	{
		get
		{
			return GetWaveLevel(3) > 0;
		}
	}

	public bool hasReportedUser
	{
		get
		{
			return mSavedData.GetValueBool("hasReportedUser");
		}
		set
		{
			mSavedData.SetValueBool("hasReportedUser", value);
		}
	}

	public bool hasReportedGemPurchase
	{
		get
		{
			return mSavedData.GetValueBool("hasReportedGemPurchase");
		}
		set
		{
			mSavedData.SetValueBool("hasReportedGemPurchase", value);
		}
	}

	public int latestOnlineBundleVersion
	{
		get
		{
			return mSavedData.GetValueInt("onlineBundleVersion");
		}
		set
		{
			mSavedData.SetValueInt("onlineBundleVersion", value);
		}
	}

	public bool hasWonPachinkoBefore
	{
		get
		{
			return mSavedData.GetValueBool("hasWonPachinkoBefore");
		}
		set
		{
			mSavedData.SetValueBool("hasWonPachinkoBefore", value);
		}
	}

	public int lifetimeSCSpent
	{
		get
		{
			return mSavedData.GetValueInt("lifetimeSCSpent");
		}
		set
		{
			mSavedData.SetValueInt("lifetimeSCSpent", value);
		}
	}

	public int lifetimeHCSpent
	{
		get
		{
			return mSavedData.GetValueInt("lifetimeHCSpent");
		}
		set
		{
			mSavedData.SetValueInt("lifetimeHCSpent", value);
		}
	}

	public int globalPlayerRating
	{
		get
		{
			return mSavedData.GetValueInt("playerRating");
		}
		set
		{
			mSavedData.SetValueInt("playerRating", Mathf.Max(0, value));
		}
	}

	public int dailyRewardRating
	{
		get
		{
			return mSavedData.GetValueInt("dailyRewardRating");
		}
		set
		{
			mSavedData.SetValueInt("dailyRewardRating", Mathf.Max(0, value));
		}
	}

	public int multiplayerWinRating
	{
		get
		{
			return mSavedData.GetValueInt("multiplayerWinRating");
		}
		set
		{
			mSavedData.SetValueInt("multiplayerWinRating", Mathf.Max(0, value));
		}
	}

	public int multiplayerLossRating
	{
		get
		{
			return mSavedData.GetValueInt("multiplayerLossRating");
		}
		set
		{
			mSavedData.SetValueInt("multiplayerLossRating", Mathf.Max(0, value));
		}
	}

	public int collectionItemLossRating
	{
		get
		{
			return mSavedData.GetValueInt("collectionItemLossRating");
		}
		set
		{
			mSavedData.SetValueInt("collectionItemLossRating", Mathf.Max(0, value));
		}
	}

	public int achievementRating
	{
		get
		{
			return mSavedData.GetValueInt("achievementRating");
		}
		set
		{
			mSavedData.SetValueInt("achievementRating", Mathf.Max(0, value));
		}
	}

	public int playerAttackRating
	{
		get
		{
			return mPlayerAttackRating;
		}
	}

	public int coins
	{
		get
		{
			return mSavedData.GetValueInt("coins");
		}
		set
		{
			Singleton<Achievements>.Instance.CheckThresholdAchievement("CollectCoins", value);
			if (WeakGlobalMonoBehavior<InGameImpl>.Instance != null)
			{
				int num = value - coins;
				if (num > 0)
				{
					Singleton<PlayStatistics>.Instance.data.inGameGoldGained += num;
				}
			}
			int num2 = Mathf.Clamp(value, 0, 999999999);
			mSavedData.SetValueInt("coins", num2);
			if (SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Exists)
			{
				SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("coins", StringUtils.FormatAmountString(num2));
			}
		}
	}

	public int purchasedCoins
	{
		get
		{
			return mSavedData.GetValueInt("purchasedCoins");
		}
		set
		{
			mSavedData.SetValueInt("purchasedCoins", Mathf.Clamp(value, 0, 999999999));
		}
	}

	public int gems
	{
		get
		{
			return mSavedData.GetValueInt("gems");
		}
		set
		{
			int num = Mathf.Clamp(value, 0, 999999999);
			mSavedData.SetValueInt("gems", num);
			if (SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Exists)
			{
				SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("gems", StringUtils.FormatAmountString(num));
			}
		}
	}

	public int purchasedGems
	{
		get
		{
			return mSavedData.GetValueInt("purchasedGems");
		}
		set
		{
			mSavedData.SetValueInt("purchasedGems", Mathf.Clamp(value, 0, 999999999));
		}
	}

	public int pachinkoBalls
	{
		get
		{
			return mSavedData.GetValueInt("pachinkoBalls");
		}
		set
		{
			int num = Mathf.Clamp(value, 0, 999999999);
			mSavedData.SetValueInt("pachinkoBalls", num);
			if (SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Exists)
			{
				SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("pachinkoBalls", num);
			}
		}
	}

	public int pachinkoBallsLaunched
	{
		get
		{
			return mSavedData.GetValueInt("pachinkoBallsLaunched");
		}
		set
		{
			mSavedData.SetValueInt("pachinkoBallsLaunched", Mathf.Clamp(value, 0, 999999999));
		}
	}

	public int freeBoosterPacks
	{
		get
		{
			return mSavedData.GetValueInt("fbp");
		}
		set
		{
			mSavedData.SetValueInt("fbp", value);
		}
	}

	public int souls
	{
		get
		{
			return mSavedData.GetValueInt("souls");
		}
		set
		{
			if (WeakGlobalMonoBehavior<InGameImpl>.Instance != null)
			{
				int num = value - souls;
				if (num > 0)
				{
					Singleton<PlayStatistics>.Instance.data.inGameSoulsAwarded += num;
					Singleton<Achievements>.Instance.IncrementAchievement("CollectSouls", num);
				}
			}
			int maxSouls = GetMaxSouls();
			value = Mathf.Clamp(value, 0, maxSouls);
			if (WeakGlobalMonoBehavior<InGameImpl>.Instance != null)
			{
				int num2 = value - souls;
				if (num2 > 0)
				{
					Singleton<PlayStatistics>.Instance.data.inGameSoulsGained += num2;
				}
			}
			mSavedData.SetValueInt("souls", value);
			if (SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Exists)
			{
				if (soulQtyString == null)
				{
					soulQtyString = StringUtils.GetStringFromStringRef("MenuFixedStrings", "Menu_QtyOfQty");
				}
				SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("souls", string.Format(soulQtyString, StringUtils.FormatAmountString(value), StringUtils.FormatAmountString(maxSouls)));
				SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("CUR_SOULS", value);
				SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("MAX_SOULS", maxSouls);
			}
		}
	}

	public int storeVisitCount
	{
		get
		{
			return mSavedData.GetValueInt("storeVisitsCount");
		}
		set
		{
			mSavedData.SetValueInt("storeVisitsCount", value);
		}
	}

	public int wavesSinceLastBonusWave
	{
		get
		{
			return mSavedData.GetValueInt("wavesSinceLastBonusWave");
		}
		set
		{
			mSavedData.SetValueInt("wavesSinceLastBonusWave", value);
		}
	}

	public bool readyToStartBonusWave
	{
		get
		{
			if (!kBonusWavesEnabled || inDailyChallenge || inBonusWave || inMultiplayerWave)
			{
				return false;
			}
			PlayModeSchema selectedModeData = Singleton<PlayModesManager>.Instance.selectedModeData;
			return selectedModeData != null && selectedModeData.id == (DataBundleRecordKey)"classic" && selectedModeData.bonusWaveInterval > 0 && wavesSinceLastBonusWave >= selectedModeData.bonusWaveInterval;
		}
	}

	public string bonusWaveHeroID
	{
		get
		{
			return "HeroGhost_Bonus";
		}
	}

	public List<string> bonusWaveHelpers
	{
		get
		{
			return new List<string>(GetBonusWaveHelpers(bonusWaveToBeat));
		}
	}

	public List<string> bonusWaveAbilities
	{
		get
		{
			return new List<string>(GetBonusWaveAbilities(bonusWaveToBeat));
		}
	}

	public int bonusWaveToBeat
	{
		get
		{
			return Mathf.Max(1, mSavedData.GetValueInt("bonusWaveToBeat"));
		}
		set
		{
			int val = ValidateBonusWaveIndex(value);
			mSavedData.SetValueInt("bonusWaveToBeat", val);
		}
	}

	public bool bonusWaveChoiceUnlocked
	{
		get
		{
			return mSavedData.GetValueBool("bonusWaveChoiceUnlocked");
		}
	}

	public int bonusWaveCount
	{
		get
		{
			return GetBonusWaveRecordCount();
		}
	}

	public WaveManager.WaveType waveTypeToPlay
	{
		get
		{
			if (inBonusWave)
			{
				return WaveManager.WaveType.Wave_Bonus;
			}
			if (inMultiplayerWave)
			{
				return WaveManager.WaveType.Wave_Multiplayer;
			}
			if (inDailyChallenge)
			{
				return WaveManager.WaveType.Wave_DailyChallenge;
			}
			return WaveManager.WaveType.Wave_SinglePlayer;
		}
	}

	public bool allNormalWavesBeaten
	{
		get
		{
			PlayModeSchema selectedModeData = Singleton<PlayModesManager>.Instance.selectedModeData;
			return Singleton<Profile>.Instance.highestUnlockedWave > selectedModeData.maxBaseWave || GetWaveLevel(selectedModeData.maxBaseWave) > 1;
		}
	}

	public int waveToPlay
	{
		get
		{
			if (inBonusWave)
			{
				return bonusWaveToBeat;
			}
			if (inMultiplayerWave)
			{
				return MultiplayerData.MultiplayerGameSessionData.waveToPlay;
			}
			return wave_SinglePlayerGame;
		}
	}

	public int wave_SinglePlayerGame
	{
		get
		{
			return Mathf.Max(1, mSavedData.GetValueInt("waveToBeat", playModeSubSection));
		}
		set
		{
			int num = ValidateWaveIndex(value);
			mSavedData.SetValueInt("waveToBeat", num, playModeSubSection);
			if (GetWaveLevel(num) == 0)
			{
				SetWaveLevel(num, 1);
			}
		}
	}

	public bool waveAllowBow
	{
		get
		{
			return Singleton<Profile>.Instance.waveToPlay > 1 || Singleton<Profile>.Instance.GetWaveLevel(1) > 1;
		}
	}

	public bool inBonusWave
	{
		get
		{
			return mBonusWaveData != null;
		}
	}

	public bool inMultiplayerWave
	{
		get
		{
			return MultiplayerData != null && MultiplayerData.IsMultiplayerGameSessionActive();
		}
	}

	public bool inVSMultiplayerWave
	{
		get
		{
			return MultiplayerData != null && MultiplayerData.IsMultiplayerGameSessionActive() && UseVsMode;
		}
	}

	public bool inDailyChallenge
	{
		get
		{
			return (string)SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.GetData("GAME_MODE") == "Button_DailyChallenge";
		}
	}

	public SDFTreeSaveProvider activeSavedData
	{
		get
		{
			return (inBonusWave && !mForcingBaseSaveData) ? mBonusWaveData : mSavedData;
		}
	}

	public SDFTreeSaveProvider saveData
	{
		get
		{
			return mSavedData;
		}
	}

	public int heroLevel
	{
		get
		{
			return GetHeroLevel(heroID);
		}
		set
		{
			SetHeroLevel(heroID, value);
		}
	}

	public string heroID
	{
		get
		{
			if (ChangingDefenseLoadout)
			{
				return SelectedDefendHero;
			}
			if (inDailyChallenge && dailyChallengeHeroSchema != null)
			{
				return (!ModeAvailabilityRules.IsMultiplayerContext()) ? dailyChallengeHeroSchema.id : ModeAvailabilityRules.GetMultiplayerSafeHeroId(dailyChallengeHeroSchema.id);
			}
			string text = (inDailyChallenge ? activeSavedData.GetValue("dailychallenge_heroID", playModeSubSection) : activeSavedData.GetValue("heroID", playModeSubSection));
			if (ModeAvailabilityRules.IsMultiplayerContext())
			{
				text = ModeAvailabilityRules.GetMultiplayerSafeHeroId(text);
			}
			if (ModeAvailabilityRules.IsZombieSinglePlayerContext() && (string.IsNullOrEmpty(text) || !Singleton<HeroesDatabase>.Exists || !Singleton<HeroesDatabase>.Instance.IsHeroSelectableForCurrentMode(text)))
			{
				return ModeAvailabilityRules.GetPrimaryZombieHeroId();
			}
			if (!inBonusWave && !readyToStartBonusWave && ModeAvailabilityRules.IsBonusWaveHeroId(text))
			{
				if (Singleton<PlayModesManager>.Exists && Singleton<PlayModesManager>.Instance.selectedModeData != null)
				{
					return Singleton<PlayModesManager>.Instance.selectedModeData.defaultHeroID;
				}
				return "HeroBalanced";
			}
			if (text == string.Empty && Singleton<PlayModesManager>.Exists && Singleton<PlayModesManager>.Instance.selectedModeData != null)
			{
				return Singleton<PlayModesManager>.Instance.selectedModeData.defaultHeroID;
			}
			return text;
		}
		set
		{
			if (ModeAvailabilityRules.IsMultiplayerContext())
			{
				value = ModeAvailabilityRules.GetMultiplayerSafeHeroId(value);
			}
			if (ModeAvailabilityRules.IsZombieSinglePlayerContext() && !ModeAvailabilityRules.IsHeroSelectableForCurrentMode(value))
			{
				value = ModeAvailabilityRules.GetPrimaryZombieHeroId();
			}
			if (ChangingDefenseLoadout)
			{
				SelectedDefendHero = value;
				multiplayerData.LocalPlayerLoadout.UpdateLocalProfile();
			}
			else if (inDailyChallenge)
			{
				if (dailyChallengeHeroSchema != null)
				{
					value = dailyChallengeHeroSchema.id;
				}
				activeSavedData.SetValue("dailychallenge_heroID", value, playModeSubSection);
			}
			else
			{
				activeSavedData.SetValue("heroID", value, playModeSubSection);
			}
		}
	}

	public int initialLeadershipLevel
	{
		get
		{
			return GetLeadershipLevel(heroID);
		}
		set
		{
			SetLeadershipLevel(heroID, value);
		}
	}

	public int swordLevel
	{
		get
		{
			return GetMeleeWeaponLevel(heroID);
		}
		set
		{
			SetMeleeWeaponLevel(heroID, value);
		}
	}

	public string swordID
	{
		get
		{
			string value = activeSavedData.GetValue("swordID", playModeSubSection);
			if (value == string.Empty)
			{
				return Singleton<PlayModesManager>.Instance.selectedModeData.defaultMeleeWeaponID;
			}
			return value;
		}
		set
		{
			activeSavedData.SetValue("swordID", value, playModeSubSection);
		}
	}

	public int bowLevel
	{
		get
		{
			return GetRangedWeaponLevel(heroID);
		}
		set
		{
			SetRangedWeaponLevel(heroID, value);
		}
	}

	public string bowID
	{
		get
		{
			string value = activeSavedData.GetValue("bowID", playModeSubSection);
			if (value == string.Empty)
			{
				return Singleton<PlayModesManager>.Instance.selectedModeData.defaultRangeWeaponID;
			}
			return value;
		}
		set
		{
			activeSavedData.SetValue("bowID", value, playModeSubSection);
		}
	}

	public int armorLevel
	{
		get
		{
			return GetArmorLevel(heroID);
		}
		set
		{
			SetArmorLevel(heroID, value);
		}
	}

	public int archerLevel
	{
		get
		{
			return GetSharedVillageUpgradeLevel("archerLevel");
		}
		set
		{
			SetSharedVillageUpgradeLevel("archerLevel", value);
		}
	}

	public int baseLevel
	{
		get
		{
			return Mathf.Max(1, GetProgressionValueInt("baseLevel"));
		}
		set
		{
			activeSavedData.SetValueInt("baseLevel", Mathf.Max(0, value), progressionSubSection);
			CalculateAttackRating();
		}
	}

	public int classicBaseLevel
	{
		get
		{
			return Mathf.Max(1, GetProgressionValueInt("baseLevel", null));
		}
		set
		{
			activeSavedData.SetValueInt("baseLevel", Mathf.Max(0, value), null);
			CalculateAttackRating();
		}
	}

	public int zombieBaseLevel
	{
		get
		{
			return Mathf.Max(1, GetProgressionValueInt("zombieBaseLevel", GetZombieModeStoreSubSection()));
		}
		set
		{
			activeSavedData.SetValueInt("zombieBaseLevel", Mathf.Max(0, value), GetZombieModeStoreSubSection());
			CalculateAttackRating();
		}
	}

	public int bellLevel
	{
		get
		{
			return GetSharedVillageUpgradeLevel("bellLevel");
		}
		set
		{
			SetSharedVillageUpgradeLevel("bellLevel", value);
		}
	}

	public int pitLevel
	{
		get
		{
			return GetSharedVillageUpgradeLevel("pitLevel");
		}
		set
		{
			SetSharedVillageUpgradeLevel("pitLevel", value);
		}
	}

	public int undeathLevel
	{
		get
		{
			return GetProgressionValueInt("undeathLevel");
		}
		set
		{
			mSavedData.SetValueInt("undeathLevel", value, progressionSubSection);
		}
	}

	public int legionOnTheLooseLevel
	{
		get
		{
			return GetProgressionValueInt("legionOnTheLoose", GetZombieModeStoreSubSection());
		}
		set
		{
			mSavedData.SetValueInt("legionOnTheLoose", value, GetZombieModeStoreSubSection());
		}
	}

	public int deathFromAboveLevel
	{
		get
		{
			return GetProgressionValueInt("deathFromAbove");
		}
		set
		{
			mSavedData.SetValueInt("deathFromAbove", value, progressionSubSection);
		}
	}

	public bool fromTheShadows
	{
		get
		{
			return GetProgressionValueBool("fromTheShadows");
		}
		set
		{
			mSavedData.SetValueBool("fromTheShadows", value, progressionSubSection);
		}
	}

	public List<string> novelties
	{
		get
		{
			return mSavedData.GetSimpleList("novelties", playModeSubSection);
		}
		set
		{
			mSavedData.SetSimpleList("novelties", value, playModeSubSection);
		}
	}

	public List<string> alreadyEarnedAchievements
	{
		get
		{
			return mSavedData.GetSimpleList("alreadyEarnedAchievements");
		}
		set
		{
			mSavedData.SetSimpleList("alreadyEarnedAchievements", value);
		}
	}

	public List<string> giveOnceCompleted
	{
		get
		{
			return mSavedData.GetSimpleList("giveOnce");
		}
		set
		{
			mSavedData.SetSimpleList("giveOnce", value);
		}
	}

	public bool zombieModeUnlocked
	{
		get
		{
			if (activeSavedData.GetValueBool("zombieMode"))
			{
				return true;
			}
			return classicModeHighestUnlockedWave >= 11;
		}
	}

	public bool zombieModeUnlockedMessageShown
	{
		get
		{
			return activeSavedData.GetValueBool("zombieModeUnlockedMessageShown");
		}
		set
		{
			mSavedData.SetValueBool("zombieModeUnlockedMessageShown", value);
		}
	}

	public List<string> alreadySeenEnemies
	{
		get
		{
			return mSavedData.GetSimpleList("seenEnemies");
		}
	}

	public string SelectedDefendHero
	{
		get
		{
			return ModeAvailabilityRules.GetMultiplayerSafeHeroId(activeSavedData.GetDictionaryValue<string>("defend", "hero"));
		}
		set
		{
			activeSavedData.SetDictionaryValue("defend", "hero", ModeAvailabilityRules.GetMultiplayerSafeHeroId(value));
		}
	}

	public bool HasSetupDefenses
	{
		get
		{
			return activeSavedData.GetDictionaryValue<bool>("defend", "setup");
		}
		set
		{
			activeSavedData.SetDictionaryValue("defend", "setup", value);
		}
	}

	public bool SelectedDefendZombieGate
	{
		get
		{
			return zombieModeUnlocked && activeSavedData.GetDictionaryValue<bool>("defend", "zombieGate");
		}
		set
		{
			if (!zombieModeUnlocked)
			{
				value = false;
			}
			activeSavedData.SetDictionaryValue("defend", "zombieGate", value);
			if (multiplayerData != null)
			{
				multiplayerData.LocalPlayerLoadout.UpdateLocalProfile();
			}
		}
	}

	public int SelectedDefendBaseLevel
	{
		get
		{
			return SelectedDefendZombieGate ? zombieBaseLevel : classicBaseLevel;
		}
	}

	public int MaxDefensiveRating
	{
		get
		{
			return activeSavedData.GetDictionaryValue<int>("defend", "maxRating");
		}
		set
		{
			activeSavedData.SetDictionaryValue("defend", "maxRating", value);
		}
	}

	public int maxSelectedHelpers
	{
		get
		{
			HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance.ResolveSchemaForLoadout(heroID);
			int num = ((heroSchema != null) ? heroSchema.allySlots : 0);
			if (GetUpgradeLevel("AllySlot") > 0)
			{
				num++;
			}
			return num;
		}
	}

	public int maxSelectedAbilities
	{
		get
		{
			HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance.ResolveSchemaForLoadout(heroID);
			int num = ((heroSchema != null) ? heroSchema.abilitySlots : 0);
			if (GetUpgradeLevel("AbilitySlot") > 0)
			{
				num++;
			}
			else if (bonusWaveChoiceUnlocked && (readyToStartBonusWave || inBonusWave))
			{
				num++;
			}
			return num;
		}
	}

	public int maxSelectedCharms
	{
		get
		{
			return 1;
		}
	}

	public string selectedCharm
	{
		get
		{
			return activeSavedData.GetValue("selectedCharm", playModeSubSection);
		}
		set
		{
			activeSavedData.SetValue("selectedCharm", value, playModeSubSection);
		}
	}

	public int highestUnlockedWave
	{
		get
		{
			EnsureHighestWaveMatchesCurrentMode();
			return mHighestUnlockedWave;
		}
	}

	public bool hasSummonedFarmer
	{
		get
		{
			return mSavedData.GetValueBool("hasSummonedFarmer");
		}
		set
		{
			mSavedData.SetValueBool("hasSummonedFarmer", value);
		}
	}

	public bool hasSummonedSwordWarrior
	{
		get
		{
			return mSavedData.GetValueBool("hasSummonedSwordWarrior");
		}
		set
		{
			mSavedData.SetValueBool("hasSummonedSwordWarrior", value);
		}
	}

	public bool hasSummonedSpearWarrior
	{
		get
		{
			return mSavedData.GetValueBool("hasSummonedSpearWarrior");
		}
		set
		{
			mSavedData.SetValueBool("hasSummonedSpearWarrior", value);
		}
	}

	public bool hasSummonedBowman
	{
		get
		{
			return mSavedData.GetValueBool("hasSummonedBowman");
		}
		set
		{
			mSavedData.SetValueBool("hasSummonedBowman", value);
		}
	}

	public bool hasSummonedPanzerSamurai
	{
		get
		{
			return mSavedData.GetValueBool("hasSummonedPanzerSamurai");
		}
		set
		{
			mSavedData.SetValueBool("hasSummonedPanzerSamurai", value);
		}
	}

	public bool hasSummonedPriest
	{
		get
		{
			return mSavedData.GetValueBool("hasSummonedPriest");
		}
		set
		{
			mSavedData.SetValueBool("hasSummonedPriest", value);
		}
	}

	public bool hasSummonedNobunaga
	{
		get
		{
			return mSavedData.GetValueBool("hasSummonedNobunaga");
		}
		set
		{
			mSavedData.SetValueBool("hasSummonedNobunaga", value);
		}
	}

	public bool hasSummonedSpearHorseman
	{
		get
		{
			return mSavedData.GetValueBool("hasSummonedSpearHorseman");
		}
		set
		{
			mSavedData.SetValueBool("hasSummonedSpearHorseman", value);
		}
	}

	public bool hasSummonedTakeda
	{
		get
		{
			return mSavedData.GetValueBool("hasSummonedTakeda");
		}
		set
		{
			mSavedData.SetValueBool("hasSummonedTakeda", value);
		}
	}

	public bool hasSummonedRifleman
	{
		get
		{
			return mSavedData.GetValueBool("hasSummonedRifleman");
		}
		set
		{
			mSavedData.SetValueBool("hasSummonedRifleman", value);
		}
	}

	public bool hasSummonedFrostie
	{
		get
		{
			return mSavedData.GetValueBool("hasSummonedFrostie");
		}
		set
		{
			mSavedData.SetValueBool("hasSummonedFrostie", value);
		}
	}

	public bool hasSummonedSwordsmith
	{
		get
		{
			return mSavedData.GetValueBool("hasSummonedSwordsmith");
		}
		set
		{
			mSavedData.SetValueBool("hasSummonedSwordsmith", value);
		}
	}

	public UpgradesSchema[] AllUpgrades
	{
		get
		{
			if (upgradeData != null)
			{
				return upgradeData.Data;
			}
			return null;
		}
	}

	public int maxBaseWave
	{
		get
		{
			return Singleton<PlayModesManager>.Instance.selectedModeData.maxBaseWave;
		}
	}

	public int maxStoryModeWave
	{
		get
		{
			return Singleton<PlayModesManager>.Instance.allModes[0].maxBaseWave;
		}
	}

	public string playModeSubSection
	{
		get
		{
			if (Singleton<PlayModesManager>.Exists && Singleton<PlayModesManager>.Instance.selectedModeData != null)
			{
				string profileSubSection = Singleton<PlayModesManager>.Instance.selectedModeData.profileSubSection;
				if (!string.IsNullOrEmpty(profileSubSection))
				{
					return profileSubSection;
				}
			}
			return null;
		}
	}

	private bool isZombieSinglePlayerModeActive
	{
		get
		{
			return !ChangingDefenseLoadout && !inDailyChallenge && !inMultiplayerWave && Singleton<PlayModesManager>.Exists && string.Equals(Singleton<PlayModesManager>.Instance.selectedMode, "zombie", StringComparison.OrdinalIgnoreCase);
		}
	}

	private string progressionSubSection
	{
		get
		{
			EnsureZombieModeProgressionSeparated();
			return playModeSubSection;
		}
	}

	private bool useCrossModeStoreProgression
	{
		get
		{
			return SingletonMonoBehaviour<StoreMenuImpl>.Exists;
		}
	}

	private string charmInventorySubSection
	{
		get
		{
			return null;
		}
	}

	public int unlockProgressHighestWave
	{
		get
		{
			return highestUnlockedWave;
		}
	}

	private int classicModeHighestUnlockedWave
	{
		get
		{
			return GetHighestUnlockedWaveForSubSection(null);
		}
	}

	public int lastCompletedDailyChallenge
	{
		get
		{
			return mSavedData.GetValueInt("lastCompletedDailyChallenge");
		}
		set
		{
			mSavedData.SetValueInt("lastCompletedDailyChallenge", value);
		}
	}

	public int dailyChallengesCompleted
	{
		get
		{
			return mSavedData.GetValueInt("dailyChallengesCompleted");
		}
		set
		{
			mSavedData.SetValueInt("dailyChallengesCompleted", value);
		}
	}

	public bool CompletedTodaysDailyChallenge
	{
		get
		{
			return lastCompletedDailyChallenge == GetDailyChallengeDaysSinceStart();
		}
		private set
		{
		}
	}

	public DateTime MultiplayerShieldExpireTime
	{
		get
		{
			return mMultiplayerShieldExpireTime;
		}
	}

	private int onboardingStage
	{
		get
		{
			return saveData.GetValueInt("OnboardingStage");
		}
		set
		{
			saveData.SetValueInt("OnboardingStage", value);
		}
	}

	public bool showHealthText
	{
		get
		{
			return saveData.GetValueBool("ShowHealthText");
		}
		set
		{
			saveData.SetValueBool("ShowHealthText", value);
		}
	}

	public bool debugHeroInvuln
	{
		get
		{
			return saveData.GetValueBool("DebugHeroInvuln");
		}
		set
		{
			saveData.SetValueBool("DebugHeroInvuln", value);
		}
	}

	public bool DisplayedDailyChallengeUnlock
	{
		get
		{
			return saveData.GetValueBool("DisplayedDailyChallengeUnlock");
		}
		set
		{
			saveData.SetValueBool("DisplayedDailyChallengeUnlock", value);
		}
	}

	public bool DisplayedDailyChallengeModeSelectUnlockFX
	{
		get
		{
			return saveData.GetValueBool("DisplayedDailyChallengeModeSelectUnlockFX");
		}
		set
		{
			saveData.SetValueBool("DisplayedDailyChallengeModeSelectUnlockFX", value);
		}
	}

	public bool DisplayedCoinGemExchangeUnlock
	{
		get
		{
			return saveData.GetValueBool("DisplayedCoinGemExchangeUnlock");
		}
		set
		{
			saveData.SetValueBool("DisplayedCoinGemExchangeUnlock", value);
		}
	}

	public bool DisplayedArmorLookToggleHint
	{
		get
		{
			return saveData.GetValueBool("DisplayedArmorLookToggleHint");
		}
		set
		{
			saveData.SetValueBool("DisplayedArmorLookToggleHint", value);
		}
	}

	public bool ChangingDefenseLoadout { get; set; }

	public bool JustMadeSC_IAP
	{
		get
		{
			return mJustMadeSC_IAP;
		}
		set
		{
			mJustMadeSC_IAP = value;
		}
	}

	public bool JustMadeHC_IAP
	{
		get
		{
			return mJustMadeHC_IAP;
		}
		set
		{
			mJustMadeHC_IAP = value;
		}
	}

	public int RemainingCoinGemExchangesToday
	{
		get
		{
			RefreshCoinGemExchangeDailyState();
			return Mathf.Max(0, 5 - coinGemExchangeUsesToday);
		}
	}

	public Profile()
	{
		MultiplayerSessionStartUtc = SntpTime.UniversalTime;
		mSavedData = SaveProvider.Create<SDFTreeSaveProvider>("profile");
		FileSaveTarget fileSaveTarget = mSavedData.AddTarget<FileSaveTarget>("local");
		mSavedData.AutoSaveEnabled = false;
		mSavedData.SaveOnExit = false;
		mSavedData.Header.UseDeviceData = true;
		fileSaveTarget.UseBackup = true;
		iCloudSaveTarget iCloudSaveTarget2 = mSavedData.AddTarget<iCloudSaveTarget>("cloud");
		iCloudSaveTarget2.UseBackup = true;
		mSavedData.RequireCRCMatch = !Debug.isDebugBuild;
		mSavedData.Header.UseEncoding = !Debug.isDebugBuild;
	}

	public void CompleteBonusWave()
	{
		int num = bonusWaveToBeat;
		int num2 = GetBonusWaveRecordCount();
		if (num2 <= 0)
		{
			num2 = 1;
		}
		if (!bonusWaveChoiceUnlocked)
		{
			if (num >= num2)
			{
				mSavedData.SetValueBool("bonusWaveChoiceUnlocked", true);
				EnsureBonusWaveChoiceLoadoutDefaults(num);
				bonusWaveToBeat = 1;
			}
			else
			{
				bonusWaveToBeat = num + 1;
			}
		}
		wavesSinceLastBonusWave = 0;
	}

	public bool HasViewedStoreNewItem(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return false;
		}
		return mSavedData.GetSimpleList("storeViewedNewItems").Contains(id);
	}

	public void SetViewedStoreNewItem(string id)
	{
		if (!string.IsNullOrEmpty(id))
		{
			List<string> simpleList = mSavedData.GetSimpleList("storeViewedNewItems");
			if (!simpleList.Contains(id))
			{
				simpleList.Add(id);
				mSavedData.SetSimpleList("storeViewedNewItems", FilterOutDuplicateIDs(simpleList));
			}
		}
	}

	private int GetSharedVillageUpgradeLevel(string key)
	{
		int progressionValueInt = GetProgressionValueInt(key, null);
		int progressionValueInt2 = GetProgressionValueInt(key);
		int num = Mathf.Max(progressionValueInt, progressionValueInt2);
		if (num != progressionValueInt)
		{
			activeSavedData.SetValueInt(key, num, null);
		}
		if (progressionSubSection != null && num != progressionValueInt2)
		{
			activeSavedData.SetValueInt(key, num, progressionSubSection);
		}
		return num;
	}

	private void SetSharedVillageUpgradeLevel(string key, int value)
	{
		activeSavedData.SetValueInt(key, value, null);
		if (progressionSubSection != null)
		{
			activeSavedData.SetValueInt(key, value, progressionSubSection);
		}
		CalculateAttackRating();
	}

	private int GetProgressionValueInt(string key)
	{
		return activeSavedData.GetValueInt(key, progressionSubSection);
	}

	private int GetProgressionValueInt(string key, string subsection)
	{
		return activeSavedData.GetValueInt(key, subsection);
	}

	private bool GetProgressionValueBool(string key)
	{
		return activeSavedData.GetValueBool(key, progressionSubSection);
	}

	private bool GetProgressionValueBool(string key, string subsection)
	{
		return activeSavedData.GetValueBool(key, subsection);
	}

	private int GetProgressionDictInt(string dictionary, string key)
	{
		return activeSavedData.GetDictionaryValue<int>(dictionary, key, progressionSubSection);
	}

	private int GetProgressionDictInt(string dictionary, string key, string subsection)
	{
		return activeSavedData.GetDictionaryValue<int>(dictionary, key, subsection);
	}

	private bool GetProgressionDictBool(string dictionary, string key)
	{
		return activeSavedData.GetDictionaryValue<bool>(dictionary, key, progressionSubSection);
	}

	private bool GetProgressionDictBool(string dictionary, string key, string subsection)
	{
		return activeSavedData.GetDictionaryValue<bool>(dictionary, key, subsection);
	}

	private void EnsureZombieModeProgressionSeparated()
	{
		if (!isZombieSinglePlayerModeActive || DataBundleRuntime.Instance == null || !DataBundleRuntime.Instance.Initialized || Singleton<PlayModesManager>.Instance.selectedModeData == null)
		{
			return;
		}
		string profileSubSection = Singleton<PlayModesManager>.Instance.selectedModeData.profileSubSection;
		if (!string.IsNullOrEmpty(profileSubSection))
		{
			if (!activeSavedData.GetValueBool("zombieProgressionSeparated", profileSubSection))
			{
				activeSavedData.SetValueBool("zombieProgressionSeparated", true, profileSubSection);
			}
			if (!activeSavedData.GetValueBool("zombieModeAvailabilityMigrated", profileSubSection) && Singleton<HeroesDatabase>.Exists && Singleton<HelpersDatabase>.Exists && Singleton<AbilitiesDatabase>.Exists)
			{
				RemoveZombieModeProgressionForUnavailableContent(profileSubSection);
				activeSavedData.SetValueBool("zombieModeAvailabilityMigrated", true, profileSubSection);
			}
		}
	}

	private void RemoveZombieModeProgressionForUnavailableContent(string zombieSubSection)
	{
		string[] allIDs = Singleton<HeroesDatabase>.Instance.AllIDs;
		string[] array = allIDs;
		foreach (string heroId in array)
		{
			if (!ModeAvailabilityRules.IsZombieExclusiveHeroId(heroId))
			{
				ClearHeroProgressionFromSubSection(heroId, zombieSubSection);
			}
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in DataBundleRuntime.Instance.EnumerateRecordKeys<HelperSchema>("Helpers"))
		{
			hashSet.Add(item);
		}
		string helpersTable = Singleton<PlayModesManager>.Instance.selectedModeData.helpersTable;
		if (!string.IsNullOrEmpty(helpersTable) && !string.Equals(helpersTable, "Helpers", StringComparison.OrdinalIgnoreCase))
		{
			foreach (string item2 in DataBundleRuntime.Instance.EnumerateRecordKeys<HelperSchema>(helpersTable))
			{
				hashSet.Add(item2);
			}
		}
		foreach (string item3 in hashSet)
		{
			if (!Singleton<HelpersDatabase>.Instance.IsHelperAvailableForCurrentMode(item3))
			{
				ClearHelperProgressionFromSubSection(item3, zombieSubSection);
			}
		}
	}

	private bool IsZombieHeroExclusiveAbility(string abilityId)
	{
		if (!Singleton<AbilitiesDatabase>.Exists || string.IsNullOrEmpty(abilityId))
		{
			return false;
		}
		List<HeroSchema> list = Singleton<AbilitiesDatabase>.Instance.HeroesUsingAbility(abilityId);
		foreach (HeroSchema item in list)
		{
			if (item != null && ModeAvailabilityRules.IsZombieExclusiveHeroId(item.id))
			{
				return true;
			}
		}
		return false;
	}

	private void ClearHeroProgressionFromSubSection(string heroId, string zombieSubSection)
	{
		mSavedData.SetValueInt(heroStat(heroId, "heroLevel"), 0, zombieSubSection);
		mSavedData.SetValueBool(heroStat(heroId, "purchased"), false, zombieSubSection);
		mSavedData.SetValueInt(heroStat(heroId, "initialLeadershipLevel"), 0, zombieSubSection);
		mSavedData.SetValueInt(heroStat(heroId, "swordLevel"), 0, zombieSubSection);
		mSavedData.SetValueInt(heroStat(heroId, "bowLevel"), 0, zombieSubSection);
		mSavedData.SetValueInt(heroStat(heroId, "armorLevel"), 0, zombieSubSection);
		activeSavedData.SetSubNodeValueList(heroStat(heroId, "selectedHelpers"), new List<string>(), zombieSubSection);
		activeSavedData.SetSubNodeValueList(heroStat(heroId, "selectedAbilities"), new List<string>(), zombieSubSection);
	}

	private void ClearHelperProgressionFromSubSection(string helperId, string zombieSubSection)
	{
		activeSavedData.SetDictionaryValue("helperLevels", helperId, 0, zombieSubSection);
		activeSavedData.SetDictionaryValue("goldenHelperUnlocked", helperId, false, zombieSubSection);
		activeSavedData.SetDictionaryValue("helperVisualForms", helperId, 0, zombieSubSection);
	}

	private int GetHighestUnlockedWaveForSubSection(string subsection)
	{
		for (int i = 1; i <= 999; i++)
		{
			if (GetWaveLevel(i, subsection) == 0)
			{
				return Mathf.Max(1, i - 1);
			}
		}
		return 999;
	}

	private string GetZombieModeStoreSubSection()
	{
		if (!Singleton<PlayModesManager>.Exists)
		{
			return "zombie";
		}
		PlayModeSchema modeData = Singleton<PlayModesManager>.Instance.GetModeData("zombie");
		if (modeData != null && !string.IsNullOrEmpty(modeData.profileSubSection))
		{
			return modeData.profileSubSection;
		}
		return "zombie";
	}

	private string GetStoreProgressionSubSectionForHero(string heroId)
	{
		if (ModeAvailabilityRules.IsZombieExclusiveHeroId(heroId))
		{
			return null;
		}
		if (ModeAvailabilityRules.IsMultiplayerContext() || (MultiplayerData != null && MultiplayerData.IsMultiplayerGameSessionActive()))
		{
			return null;
		}
		if (!useCrossModeStoreProgression)
		{
			return progressionSubSection;
		}
		return null;
	}

	private string GetStoreProgressionSubSectionForHelper(string helperId)
	{
		if (!Singleton<HelpersDatabase>.Exists || string.IsNullOrEmpty(helperId))
		{
			return progressionSubSection;
		}
		HelperSchema anyMode = Singleton<HelpersDatabase>.Instance.GetAnyMode(helperId);
		if (ShouldUseZombieModeStoreProgressionForHelper(anyMode))
		{
			return GetZombieModeStoreSubSection();
		}
		HelperSchema[] classicHelpers = Singleton<HelpersDatabase>.Instance.GetClassicHelpers();
		HelperSchema[] array = classicHelpers;
		foreach (HelperSchema helperSchema in array)
		{
			if (helperSchema != null && string.Equals(helperSchema.id, helperId, StringComparison.OrdinalIgnoreCase))
			{
				if (ModeAvailabilityRules.IsMultiplayerContext() || (MultiplayerData != null && MultiplayerData.IsMultiplayerGameSessionActive()))
				{
					return null;
				}
				return useCrossModeStoreProgression ? null : progressionSubSection;
			}
		}
		HelperSchema[] zombieOnlyHelpers = Singleton<HelpersDatabase>.Instance.GetZombieOnlyHelpers();
		HelperSchema[] array2 = zombieOnlyHelpers;
		foreach (HelperSchema helperSchema2 in array2)
		{
			if (helperSchema2 != null && string.Equals(helperSchema2.id, helperId, StringComparison.OrdinalIgnoreCase))
			{
				if (ShouldUseZombieModeStoreProgressionForHelper(helperSchema2))
				{
					return GetZombieModeStoreSubSection();
				}
				if (useCrossModeStoreProgression || ModeAvailabilityRules.IsMultiplayerContext() || (MultiplayerData != null && MultiplayerData.IsMultiplayerGameSessionActive()))
				{
					return GetZombieModeStoreSubSection();
				}
				return progressionSubSection;
			}
		}
		if (ModeAvailabilityRules.IsMultiplayerContext() || (MultiplayerData != null && MultiplayerData.IsMultiplayerGameSessionActive()))
		{
			return null;
		}
		return progressionSubSection;
	}

	private string GetClassicHeroUnlockProgressSubSection()
	{
		if (!Singleton<PlayModesManager>.Exists)
		{
			return null;
		}
		PlayModeSchema modeData = Singleton<PlayModesManager>.Instance.GetModeData("classic");
		if (modeData != null && !string.IsNullOrEmpty(modeData.profileSubSection))
		{
			return modeData.profileSubSection;
		}
		return null;
	}

	private string GetStoreProgressionSubSectionForAbility(string abilityId)
	{
		if (IsZombieHeroExclusiveAbility(abilityId))
		{
			return GetZombieModeStoreSubSection();
		}
		if (ModeAvailabilityRules.IsMultiplayerContext() || (MultiplayerData != null && MultiplayerData.IsMultiplayerGameSessionActive()))
		{
			return null;
		}
		if (!useCrossModeStoreProgression)
		{
			return progressionSubSection;
		}
		return null;
	}

	private bool IsZombieOnlyHelperForStoreProgression(string helperId)
	{
		if (!Singleton<HelpersDatabase>.Exists || string.IsNullOrEmpty(helperId))
		{
			return false;
		}
		HelperSchema[] zombieOnlyHelpers = Singleton<HelpersDatabase>.Instance.GetZombieOnlyHelpers();
		HelperSchema[] array = zombieOnlyHelpers;
		foreach (HelperSchema helperSchema in array)
		{
			if (helperSchema != null && string.Equals(helperSchema.id, helperId, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private bool ShouldUseZombieModeStoreProgressionForHelper(HelperSchema helperSchema)
	{
		return helperSchema != null && helperSchema.UsesZombieHelperTable() && !helperSchema.hideInStore && !helperSchema.hideInEquip && helperSchema.availableAtWave == 0;
	}

	public int GetStoreUnlockProgressHighestWaveForHero(string heroId)
	{
		return GetHighestUnlockedWaveForSubSection(GetClassicHeroUnlockProgressSubSection());
	}

	public int GetStoreUnlockProgressHighestWaveForHelper(string helperId)
	{
		if (Singleton<HelpersDatabase>.Exists && !string.IsNullOrEmpty(helperId))
		{
			HelperSchema anyMode = Singleton<HelpersDatabase>.Instance.GetAnyMode(helperId);
			if (ShouldUseZombieModeStoreProgressionForHelper(anyMode))
			{
				string zombieModeStoreSubSection = GetZombieModeStoreSubSection();
				if (GetWaveLevel(1, zombieModeStoreSubSection) == 0)
				{
					return 0;
				}
				return GetHighestUnlockedWaveForSubSection(zombieModeStoreSubSection);
			}
		}
		return GetHighestUnlockedWaveForSubSection(GetStoreProgressionSubSectionForHelper(helperId));
	}

	public int GetStoreUnlockProgressHighestWaveForAbility(string abilityId)
	{
		return GetHighestUnlockedWaveForSubSection(GetStoreProgressionSubSectionForAbility(abilityId));
	}

	public int GetZombieModeStoreHighestUnlockedWave()
	{
		string zombieModeStoreSubSection = GetZombieModeStoreSubSection();
		if (GetWaveLevel(1, zombieModeStoreSubSection) == 0)
		{
			return 0;
		}
		return GetHighestUnlockedWaveForSubSection(zombieModeStoreSubSection);
	}

	public bool GetDisplayedHelperFormToggleHint(string helperId)
	{
		if (string.IsNullOrEmpty(helperId))
		{
			return false;
		}
		return saveData.GetValueBool("DisplayedHelperFormToggleHint_" + helperId);
	}

	public void SetDisplayedHelperFormToggleHint(string helperId, bool value)
	{
		if (!string.IsNullOrEmpty(helperId))
		{
			saveData.SetValueBool("DisplayedHelperFormToggleHint_" + helperId, value);
		}
	}

	public bool GetDisplayedHeroUnlock(string heroId)
	{
		if (string.IsNullOrEmpty(heroId))
		{
			return false;
		}
		return saveData.GetValueBool("DisplayedHeroUnlock_" + heroId);
	}

	public void SetDisplayedHeroUnlock(string heroId, bool value)
	{
		if (!string.IsNullOrEmpty(heroId))
		{
			saveData.SetValueBool("DisplayedHeroUnlock_" + heroId, value);
		}
	}

	public bool GetHeroUseOriginalArmorMaterial(string heroId)
	{
		if (string.IsNullOrEmpty(heroId))
		{
			return false;
		}
		heroId = ModeAvailabilityRules.GetSharedHeroResourceId(heroId);
		return saveData.GetValueBool("HeroUseOriginalArmorMaterial_" + heroId);
	}

	public void SetHeroUseOriginalArmorMaterial(string heroId, bool value)
	{
		if (!string.IsNullOrEmpty(heroId))
		{
			heroId = ModeAvailabilityRules.GetSharedHeroResourceId(heroId);
			saveData.SetValueBool("HeroUseOriginalArmorMaterial_" + heroId, value);
		}
	}

	private bool SetupCloudSave()
	{
		if (mCloudSavedData == null && GeneralConfig.iCloudEnabled)
		{
			mCloudSavedData = SaveProvider.Create<SDFTreeSaveProvider>("cloudProfile");
			mCloudSavedData.AutoSaveEnabled = false;
			mCloudSavedData.SaveOnExit = false;
			mCloudSavedData.Header.UseDeviceData = true;
			iCloudSaveTarget iCloudSaveTarget2 = mCloudSavedData.AddTarget<iCloudSaveTarget>("cloud");
			iCloudSaveTarget2.UseBackup = true;
			mCloudSavedData.RequireCRCMatch = !Debug.isDebugBuild;
			mCloudSavedData.Header.UseEncoding = !Debug.isDebugBuild;
			return true;
		}
		return false;
	}

	public IEnumerator Init()
	{
		if (Initialized || Loading)
		{
			yield break;
		}
		try
		{
			if (!GeneralConfig.IsLive)
			{
				SingletonSpawningMonoBehaviour<OutputLogFile>.Instance.Initialize();
			}
		}
		catch (Exception ex) { Debug.LogWarning("Profile.Init OutputLogFile: " + ex); }

		try { UnityThreadHelper.Activate(); } catch (Exception ex) { Debug.LogWarning("Profile.Init UnityThreadHelper: " + ex); }
		try { MemoryWarningHandler.CreateInstance(); } catch (Exception ex) { Debug.LogWarning("Profile.Init MemoryWarningHandler: " + ex); }
		try { PortableQualitySettings.SetQualityLevelForDevice(); } catch (Exception ex) { Debug.LogWarning("Profile.Init PortableQualitySettings: " + ex); }
		try { LoadingScreen.LogStep("Misc"); } catch {}

		try { DataBundleRuntime.Initialize(); } catch (Exception ex) { Debug.LogWarning("Profile.Init DataBundleRuntime: " + ex); }
		try { LoadingScreen.LogStep("DataBundleRuntime.Initialize"); } catch {}

		// Skip blocking CheckForUpdates() on iOS so dead servers / missing cache cannot freeze startup
		yield return null;
		try { LoadingScreen.LogStep("CheckForUpdates"); } catch {}

		try { SingletonSpawningMonoBehaviour<ApplicationUtilities>.Instance.Init(); } catch (Exception ex) { Debug.LogWarning("Profile.Init ApplicationUtilities: " + ex); }
		try { LoadingScreen.LogStep("ApplicationUtilities.Instance.Init"); } catch {}

		try
		{
			DataBundleRuntime.PreloadItemRecords<DynamicEnum>();
			DataBundleRuntime.PreloadItemRecords<UMusicEventSchema>();
			DataBundleRuntime.PreloadItemRecords<USoundBusSchema>();
			DataBundleRuntime.PreloadItemRecords<USoundThemeSetSchema>();
			DataBundleRuntime.PreloadItemRecords<USoundThemeEventSetSchema>();
			DataBundleRuntime.PreloadItemRecords<USoundThemeClipsetSchema>();
			DataBundleRuntime.PreloadItemRecords<GluiAtlasedTextureSchema>();
			DataBundleRuntime.PreloadItemRecords<GluiState_MetadataSchema>();
			DataBundleRuntime.PreloadItemRecords<LeadershipSchema>();
			DataBundleRuntime.PreloadItemRecords<TextDBSchema>();
			DataBundleRuntime.PreloadItemRecords<AIEnemySchema>();
			DataBundleRuntime.PreloadItemRecords<MultiplayerAIOpponentSchema>();
			DataBundleRuntime.PreloadItemRecords<MultiplayerTweakSchema>();
			DataBundleRuntime.PreloadItemRecords<DesignerVariablesSchema>();
		}
		catch (Exception ex) { Debug.LogWarning("Profile.Init PreloadItemRecords: " + ex); }
		try { LoadingScreen.LogStep("DataBundleRuntime.PreloadItemRecords"); } catch {}

		try { SingletonSpawningMonoBehaviour<GluIap>.Instance.Init(); } catch (Exception ex) { Debug.LogWarning("Profile.Init GluIap: " + ex); }
		try { LoadingScreen.LogStep("GluIap.Instance.Init"); } catch {}

		try { upgradeData = new DataBundleTableHandle<UpgradesSchema>("Upgrades"); } catch (Exception ex) { Debug.LogWarning("Profile.Init Upgrades: " + ex); }
		try { LoadingScreen.LogStep("DataBundleTableHandle<UpgradesSchema>"); } catch {}

		try { CFlurry.SetSessionReportsOnPauseEnabled(true); } catch (Exception ex) { Debug.LogWarning("Profile.Init CFlurry: " + ex); }

		try
		{
			multiplayerData = SaveProvider.Create<MultiplayerData>("MultiplayerData");
			multiplayerData.Init();
		}
		catch (Exception ex) { Debug.LogWarning("Profile.Init multiplayerData: " + ex); }
		try { LoadingScreen.LogStep("multiplayerData.Init"); } catch {}

		try
		{
			SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("GAME_VERSION", string.Format(StringUtils.GetStringFromStringRef("MenuFixedStrings", "LegalText_Version"), GeneralConfig.DisplayVersion, GeneralConfig.DataVersion));
		}
		catch (Exception ex) { Debug.LogWarning("Profile.Init GAME_VERSION: " + ex); }

		try
		{
			SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("PUSH_NOTIFICATION_TEXT", StringUtils.GetStringFromStringRef("MenuFixedStrings", PushNotification.IsEnabled() ? "Menu_On" : "Menu_Off"));
		}
		catch (Exception ex) { Debug.LogWarning("Profile.Init PUSH_NOTIFICATION_TEXT: " + ex); }

		try
		{
			SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("GAME_MODE", "Button_Story");
		}
		catch (Exception ex) { Debug.LogWarning("Profile.Init GAME_MODE: " + ex); }

		try
		{
			Load(() =>
			{
				try { LoadingScreen.LogStep("Profile.Load"); } catch {}
				try { ClearBonusWaveData(); } catch (Exception ex) { Debug.LogWarning("Profile.Init ClearBonusWaveData: " + ex); }
				try { ResetStartupModeSelection(); } catch (Exception ex) { Debug.LogWarning("Profile.Init ResetStartupModeSelection: " + ex); }
				Initialized = true;
			});
		}
		catch (Exception ex)
		{
			Debug.LogWarning("Profile.Init Load failed: " + ex);
			Loading = false;
			try { ResetData(); } catch {}
			try { PostLoadSyncing(); } catch {}
			Initialized = true;
		}

		float waitStart = Time.realtimeSinceStartup;
		while (!Initialized && (Time.realtimeSinceStartup - waitStart) < 2.0f)
		{
			yield return null;
		}
		if (!Initialized)
		{
			Debug.LogWarning("Profile.Init Load timed out; forcing Initialized = true");
			Loading = false;
			try { ResetData(); } catch {}
			try { PostLoadSyncing(); } catch {}
			Initialized = true;
		}

		try { NUF.CancelAllLocalNotification(); } catch (Exception ex) { Debug.LogWarning("Profile.Init NUF: " + ex); }

		try
		{
			DecaySchema soulTable = DataBundleRuntime.Instance.InitializeRecord<DecaySchema>("DecayTimers", "Souls");
			if (soulTable != null)
			{
				mMinutesPerSoulTick = soulTable.minutesPerTick;
			}
		}
		catch (Exception ex) { Debug.LogWarning("Profile.Init DecayTimers: " + ex); }
	}

	private void ResetStartupModeSelection()
	{
		singlePlayerMode = "classic";
		SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("GAME_MODE", "Button_Story");
	}

	private void RefreshDailyChallengeHero()
	{
		DataBundleRecordTable possibleHeroes = dailyChallengeProceduralWaveSchema.possibleHeroes;
		List<string> list = new List<string>(5);
		foreach (string item2 in DataBundleRuntime.Instance.EnumerateRecordKeys(typeof(HeroListSchema), possibleHeroes.RecordTable))
		{
			string item = DataBundleRuntime.RecordKey(item2);
			list.Add(item);
		}
		int count = list.Count;
		int index = dailyRandomizer.NextRange(0, count - 1, this);
		string id = list[index];
		dailyChallengeHeroSchema = Singleton<HeroesDatabase>.Instance[id];
		heroID = dailyChallengeHeroSchema.id;
	}

	private void RefreshDailyChallengeHelpers()
	{
		if (dailyChallengeHelpers == null)
		{
			dailyChallengeHelpers = new List<string>(6);
		}
		else
		{
			dailyChallengeHelpers.Clear();
		}
		DataBundleRecordTable possibleHelpers = dailyChallengeProceduralWaveSchema.possibleHelpers;
		List<string> list = new List<string>(10);
		foreach (string item2 in DataBundleRuntime.Instance.EnumerateRecordKeys(typeof(HelperListSchema), possibleHelpers.RecordTable))
		{
			string text = DataBundleRuntime.RecordKey(item2);
			HelperSchema helperSchema = Singleton<HelpersDatabase>.Instance[text];
			DataBundleRecordKey requiredHero = helperSchema.requiredHero;
			if (DataBundleRecordKey.IsNullOrEmpty(requiredHero) || DataBundleRuntime.RecordKey(requiredHero) == dailyChallengeHeroSchema.id)
			{
				list.Add(text);
			}
		}
		while (dailyChallengeHelpers.Count < maxSelectedHelpers && list.Count > 0)
		{
			int num = maxSelectedHelpers - dailyChallengeHelpers.Count;
			for (int i = 0; i < num; i++)
			{
				if (list.Count <= 0)
				{
					break;
				}
				int count = list.Count;
				int index = dailyRandomizer.NextRange(0, count - 1, this);
				string item = list[index];
				dailyChallengeHelpers.Add(item);
				list.RemoveAt(index);
			}
			int num2 = 0;
			while (num2 < dailyChallengeHelpers.Count)
			{
				string id = dailyChallengeHelpers[num2];
				HelperSchema helperSchema2 = Singleton<HelpersDatabase>.Instance[id];
				HelperLevelSchema curLevel = helperSchema2.CurLevel;
				DataBundleRecordKey upgradeAlliesFrom = curLevel.upgradeAlliesFrom;
				bool flag = !DataBundleRecordKey.IsNullOrEmpty(upgradeAlliesFrom);
				BuffSchema buffSchema = curLevel.buffSchema;
				bool flag2 = false;
				if (buffSchema != null || flag)
				{
					flag2 = true;
					string text2 = (flag ? DataBundleRuntime.RecordKey(upgradeAlliesFrom) : null);
					for (int j = 0; j < dailyChallengeHelpers.Count; j++)
					{
						string text3 = dailyChallengeHelpers[j];
						if (!string.IsNullOrEmpty(text2) && text2 == text3)
						{
							flag2 = false;
							break;
						}
						if (buffSchema != null)
						{
							HelperSchema helperSchema3 = Singleton<HelpersDatabase>.Instance[text3];
							if (buffSchema.CanBuff(helperSchema3) && helperSchema3 != helperSchema2)
							{
								flag2 = false;
								break;
							}
						}
					}
				}
				if (flag2)
				{
					dailyChallengeHelpers.RemoveAt(num2);
				}
				else
				{
					num2++;
				}
			}
		}
	}

	private void RefreshDailyChallengeAbilities()
	{
		if (dailyChallengeAbilities == null)
		{
			dailyChallengeAbilities = new List<string>(6);
		}
		else
		{
			dailyChallengeAbilities.Clear();
		}
		List<AbilitySchema> list = new List<AbilitySchema>(Singleton<AbilitiesDatabase>.Instance.AllAbilitiesForActiveHero);
		int num = maxSelectedAbilities;
		for (int i = 0; i < num; i++)
		{
			if (list.Count <= 0)
			{
				break;
			}
			int count = list.Count;
			int index = dailyRandomizer.NextRange(0, count - 1, this);
			dailyChallengeAbilities.Add(list[index].id);
			list.RemoveAt(index);
		}
	}

	private void RefreshDailyChallengeEnemies()
	{
		dailyChallengeProceduralWaveSchema.CachedWaveSchema = WaveManager.GetWaveData(dailyChallengeProceduralWaveSchema.wave, dailyRandomizer);
		WaveManager.ApplyDailyChallengeMountainSceneVariant(dailyChallengeProceduralWaveSchema.CachedWaveSchema, GetDailyChallengeDaysSinceStart());
	}

	public static int GetDailyChallengeDaysSinceStart()
	{
		return Mathf.Max(1, (int)(CurrentTime.Date - new DateTime(2013, 1, 1)).TotalDays);
	}

	public void RefreshDailyChallenge()
	{
		if (mRefreshingDailyChallenge)
		{
			return;
		}
		mRefreshingDailyChallenge = true;
		if (Singleton<Profile>.Instance.waveTypeToPlay == WaveManager.WaveType.Wave_DailyChallenge)
		{
			int dailyChallengeDaysSinceStart = GetDailyChallengeDaysSinceStart();
			int num = CurrentTime.Year * 400 + CurrentTime.DayOfYear;
			bool flag = false;
			int num2 = mSavedData.GetValueInt("dailyChallengeUpdateWaveSequenceState");
			if (num2 == 0)
			{
				num2 = ((dailyChallengesCompleted == 5) ? 1 : 3);
				mSavedData.SetValueInt("dailyChallengeUpdateWaveSequenceState", num2);
				flag = true;
			}
			if (dailyRandomizer == null || dailyRandomizer.seed != dailyChallengeDaysSinceStart || dailyChallengeProceduralWaveSchema == null || dailyChallengeHeroSchema == null || dailyChallengeHelpers == null || dailyChallengeAbilities == null)
			{
				dailyRandomizer = new SeededRandomizer(dailyChallengeDaysSinceStart);
				dailyRandomizer.PushRandomSession(this);
				DateTime currentTime = CurrentTime;
				int month = currentTime.Month;
				int day = currentTime.Day;
				DataBundleRecordTable dataBundleRecordTable = new DataBundleRecordTable("DailyChallengeSchedule");
				ProceduralWaveSelectionSchema proceduralWaveSelectionSchema = null;
				foreach (ProceduralWaveSelectionSchema item in dataBundleRecordTable.EnumerateRecords<ProceduralWaveSelectionSchema>())
				{
					int num3 = DynamicEnum.ToIndex(item.startMonth);
					if (num3 >= 0)
					{
						num3++;
					}
					int num4 = DynamicEnum.ToIndex(item.endMonth);
					if (num4 >= 0)
					{
						num4++;
					}
					if (month >= num3 && month <= num4 && day >= item.startDay && day <= item.endDay)
					{
						proceduralWaveSelectionSchema = item;
					}
				}
				DataBundleRecordTable proceduralWavePool = proceduralWaveSelectionSchema.proceduralWavePool;
				ProceduralWaveListSchema[] array = proceduralWavePool.InitializeRecords<ProceduralWaveListSchema>();
				List<ProceduralWaveSchema> list = new List<ProceduralWaveSchema>();
				ProceduralWaveListSchema[] array2 = array;
				ProceduralWaveListSchema[] array3 = array2;
				foreach (ProceduralWaveListSchema proceduralWaveListSchema in array3)
				{
					ProceduralWaveSchema proceduralWaveSchema = proceduralWaveListSchema.proceduralWave.InitializeRecord<ProceduralWaveSchema>();
					if (!proceduralWaveSchema.disabled)
					{
						list.Add(proceduralWaveSchema);
					}
				}
				ProceduralWaveSchema proceduralWaveSchema2 = null;
				switch (num2)
				{
				case 1:
					proceduralWaveSchema2 = DataBundleRuntime.Instance.InitializeRecord<ProceduralWaveSchema>("DailyChallenges", "ReturnOfTheWarlord");
					if (proceduralWaveSchema2 != null && !proceduralWaveSchema2.disabled)
					{
						mSavedData.SetValueInt("dailyChallengeUpdateWaveSequenceState", 2);
						mSavedData.SetValueInt("dailyChallengeUpdateWaveSequenceDay", num);
						flag = true;
					}
					else
					{
						proceduralWaveSchema2 = null;
					}
					break;
				case 2:
				{
					int valueInt = mSavedData.GetValueInt("dailyChallengeUpdateWaveSequenceDay");
					if (valueInt == num)
					{
						proceduralWaveSchema2 = DataBundleRuntime.Instance.InitializeRecord<ProceduralWaveSchema>("DailyChallenges", "ReturnOfTheWarlord");
						break;
					}
					proceduralWaveSchema2 = DataBundleRuntime.Instance.InitializeRecord<ProceduralWaveSchema>("DailyChallenges", "RiseOfTheFallenAllies");
					if (proceduralWaveSchema2 != null && !proceduralWaveSchema2.disabled)
					{
						mSavedData.SetValueInt("dailyChallengeUpdateWaveSequenceState", 3);
						flag = true;
					}
					else
					{
						proceduralWaveSchema2 = null;
					}
					break;
				}
				}
				dailyChallengeProceduralWaveSchema = proceduralWaveSchema2 ?? list[dailyChallengeDaysSinceStart % list.Count];
				RefreshDailyChallengeHero();
				RefreshDailyChallengeHelpers();
				RefreshDailyChallengeAbilities();
				RefreshDailyChallengeEnemies();
				dailyRandomizer.PopRandomSession(this);
				if (flag)
				{
					Save();
				}
			}
		}
		else
		{
			dailyChallengeProceduralWaveSchema = null;
			dailyChallengeHeroSchema = null;
			dailyChallengeHelpers.Clear();
			dailyChallengeHelpers = null;
			dailyChallengeAbilities.Clear();
			dailyChallengeAbilities = null;
			dailyRandomizer = null;
		}
		mRefreshingDailyChallenge = false;
	}

	public static IEnumerator CheckForUpdates()
	{
		SingletonSpawningMonoBehaviour<UpdateSystem>.Instance.DataBundlesModified = false;
		DateTime now = DateTime.Now;
		bool forceUpdate = false;
		if (!timeBetweenUpdateChecks.HasValue)
		{
			string text = ConfigSchema.Entry("CheckForUpdatesMinutes");
			if (!string.IsNullOrEmpty(text))
			{
				timeBetweenUpdateChecks = TimeSpan.FromMinutes(double.Parse(text));
			}
			else
			{
				timeBetweenUpdateChecks = TimeSpan.FromMinutes(60.0);
				forceUpdate = true;
			}
		}
		if (lastUpdateCheck.HasValue && !(now - lastUpdateCheck.Value >= timeBetweenUpdateChecks.Value))
		{
			yield break;
		}
		yield return SingletonSpawningMonoBehaviour<ApplicationUtilities>.Instance.StartCoroutine(SingletonSpawningMonoBehaviour<UpdateSystem>.Instance.BeginUpdate(true));
		if (SingletonSpawningMonoBehaviour<UpdateSystem>.Instance.Error != null)
		{
			UpdateSystem.UpdateError.ErrorType type = SingletonSpawningMonoBehaviour<UpdateSystem>.Instance.Error.type;
			if (type == UpdateSystem.UpdateError.ErrorType.AppBundleAssetMissing || type == UpdateSystem.UpdateError.ErrorType.CacheMissingFile)
			{
				ShowRestartPopup();
				while (true)
				{
					yield return null;
				}
			}
		}
		if (SingletonSpawningMonoBehaviour<UpdateSystem>.Instance.DataBundlesModified || forceUpdate)
		{
			DataBundleRuntime.Instance.Reinitialize();
			ConfigSchema.Init();
		}
	}

	public static void ShowRestartPopup()
	{
	}

	private static void OnRestartAccept(int num)
	{
		Application.Quit();
	}

	public void Save()
	{
		Save(true);
	}

	public void Save(bool saveScore)
	{
		if (Loading)
		{
			return;
		}
		if (SingletonSpawningMonoBehaviour<SaveManager>.Exists)
		{
			lock (_lock)
			{
				SingletonSpawningMonoBehaviour<SaveManager>.Instance.StartCoroutine(SaveInternal());
				AJavaTools.Backup.DataChanged();
			}
		}
		if (AJavaTools.Properties.IsBuildAmazon())
		{
			Amazon.SubmitScore(kPlayerRatingLeaderboard, mPlayerAttackRating);
		}
	}

	private IEnumerator SaveInternal()
	{
		timeStamp = ApplicationUtilities.Now;
		if (SingletonSpawningMonoBehaviour<ApplicationUtilities>.Instance.SNTPTime.SNTPSuccessful)
		{
			sntpTimeStamp = SntpTime.UniversalTime;
		}
		bool flag = mForcingBaseSaveData;
		if (inBonusWave)
		{
			mForcingBaseSaveData = true;
		}
		CalculateAttackRating();
		mForcingBaseSaveData = flag;
		mSavedData.GetDeviceData("local").Current["attackRating"] = playerAttackRating;
		mSavedData.Save("local");
		if (iCloudEnabled)
		{
			mSavedData.GetDeviceData("cloud").Current["attackRating"] = playerAttackRating;
			mSavedData.Save("cloud");
		}
		yield break;
	}

	public void Load()
	{
		Load(null);
	}

	private void Load(Action onComplete)
	{
		Loading = true;
		lock (_lock)
		{
			Load("local", onComplete);
		}
	}

	public void SaveToCloud()
	{
		timeStamp = ApplicationUtilities.Now;
		if (SingletonSpawningMonoBehaviour<ApplicationUtilities>.Instance.SNTPTime.SNTPSuccessful)
		{
			sntpTimeStamp = SntpTime.UniversalTime;
		}
		bool flag = mForcingBaseSaveData;
		if (inBonusWave)
		{
			mForcingBaseSaveData = true;
		}
		CalculateAttackRating();
		mForcingBaseSaveData = flag;
		mSavedData.GetDeviceData("cloud").Current["attackRating"] = playerAttackRating;
		mSavedData.Save("cloud");
		mCloudSavedData.Data = mSavedData.Data.Clone();
	}

	public void LoadCloudSave(Action<SaveProvider.Result> onComplete)
	{
		CloudSaveResult = SaveProvider.Result.None;
		if (GeneralConfig.iCloudEnabled && FileManager.CheckCloudStorageAvailability())
		{
			SetupCloudSave();
			mCloudSavedData.Load("cloud", (SaveProvider.Result result) =>
			{
				CloudSaveResult = result;
				if (onComplete != null)
				{
					onComplete(result);
				}
			});
		}
		else
		{
			CloudSaveResult = SaveProvider.Result.Invalid;
			if (onComplete != null)
			{
				onComplete(SaveProvider.Result.Invalid);
			}
		}
	}

	public void CopyCloudSaveToLocal()
	{
		SetupCloudSave();
		mSavedData.Data = mCloudSavedData.Data.Clone();
		PostLoadSyncing();
	}

	private void ReconcileSaveConflict(DeviceData localDeviceData, DeviceData cloudDeviceData, Action<bool> onComplete)
	{
		DateTime localSaveTime = localDeviceData.Current.SaveTime.ToLocalTime();
		DateTime cloudSaveTime = cloudDeviceData.Latest.SaveTime.ToLocalTime();
		Action localConfirm = () =>
		{
			NUF.PopUpAlert(null, string.Format("Are you sure you want to keep your Local Save?\n\n{0}\n\nYOUR iCLOUD SAVE WILL BE OVERWRITTEN", localSaveTime.ToString()), "Cancel", new string[1] { "OK" }, (int buttonIndex) =>
			{
				if (buttonIndex == 0)
				{
					ReconcileSaveConflict(localDeviceData, cloudDeviceData, onComplete);
				}
				else
				{
					onComplete(true);
				}
			});
		};
		Action cloudConfirm = () =>
		{
			NUF.PopUpAlert(null, string.Format("Are you sure you want to keep your iCloud Save?\n\n{0}\n\nYOUR LOCAL SAVE WILL BE OVERWRITTEN", cloudSaveTime.ToString()), "Cancel", new string[1] { "OK" }, (int buttonIndex) =>
			{
				if (buttonIndex == 0)
				{
					ReconcileSaveConflict(localDeviceData, cloudDeviceData, onComplete);
				}
				else
				{
					onComplete(false);
				}
			});
		};
		NUF.PopUpAlert(null, "Your local save file and your iCloud save file could not be reconciled.\nWhich one would you like to keep?", "Disable iCloud storage", new string[2]
		{
			string.Format("Local @ {0}", localSaveTime.ToString()),
			string.Format("Cloud @ {0}", cloudSaveTime.ToString())
		}, (int buttonIndex) =>
		{
			switch (buttonIndex)
			{
			case 0:
				iCloudEnabled = false;
				onComplete(true);
				break;
			case 2:
				cloudConfirm();
				break;
			default:
				localConfirm();
				break;
			}
		});
	}

	private void Load(string targetName, Action onComplete)
	{
		mSavedData.Load(targetName, (SaveProvider.Result result) =>
		{
			Loading = false;
			if (result == SaveProvider.Result.Failure || result == SaveProvider.Result.Invalid)
			{
				ResetData();
			}
			PostLoadSyncing();
			if (onComplete != null)
			{
				onComplete();
			}
		});
	}

	public void LoadBonusWaveData(SDFTreeNode data)
	{
		if (data == null)
		{
			ClearBonusWaveData();
			return;
		}
		mBonusWaveData = new SDFTreeSaveProvider();
		mBonusWaveData.AutoSaveEnabled = false;
		mBonusWaveData.SaveOnExit = false;
		mBonusWaveData.Data = data.Clone();
	}

	public void ClearBonusWaveData()
	{
		mBonusWaveData = null;
		mForcingBaseSaveData = false;
	}

	public void ForceActiveSaveData(bool bonusWaveData)
	{
		mForcingBaseSaveData = !bonusWaveData;
	}

	public SDFTreeNode CreateBonusWaveProfileData()
	{
		SDFTreeNode sDFTreeNode = mSavedData.Data.Clone();
		string subSection = playModeSubSection;
		int num = Mathf.Max(1, bonusWaveToBeat);
		int val = Mathf.Min(10, 2 + num);
		string[] collection = GetBonusWaveHelpers(num);
		string[] collection2 = GetBonusWaveAbilities(num);
		bool flag = bonusWaveChoiceUnlocked;
		SDFTreeSaveProvider sDFTreeSaveProvider = new SDFTreeSaveProvider();
		sDFTreeSaveProvider.AutoSaveEnabled = false;
		sDFTreeSaveProvider.SaveOnExit = false;
		sDFTreeSaveProvider.Data = sDFTreeNode;
		sDFTreeSaveProvider.SetValue("heroID", "HeroGhost_Bonus", subSection);
		sDFTreeSaveProvider.SetValue("swordID", "Katana", subSection);
		sDFTreeSaveProvider.SetValue("bowID", "Bow", subSection);
		if (!flag)
		{
			sDFTreeSaveProvider.SetValue("selectedCharm", PickBonusWaveCharm(num), subSection);
		}
		sDFTreeSaveProvider.SetValueInt("baseLevel", GetBonusWaveBaseLevel(num), subSection);
		ApplyBonusWaveSharedVillageUpgradeLevels(sDFTreeSaveProvider, num, subSection);
		sDFTreeSaveProvider.SetValueInt(heroStat("HeroGhost_Bonus", "heroLevel"), val, subSection);
		sDFTreeSaveProvider.SetValueInt(heroStat("HeroGhost_Bonus", "initialLeadershipLevel"), GetBonusWaveLeadershipLevel(num), subSection);
		sDFTreeSaveProvider.SetValueInt(heroStat("HeroGhost_Bonus", "swordLevel"), val, subSection);
		sDFTreeSaveProvider.SetValueInt(heroStat("HeroGhost_Bonus", "bowLevel"), val, subSection);
		sDFTreeSaveProvider.SetValueInt(heroStat("HeroGhost_Bonus", "armorLevel"), val, subSection);
		if (!flag)
		{
			sDFTreeSaveProvider.SetSubNodeValueList(heroStat("HeroGhost_Bonus", "selectedHelpers"), new List<string>(collection), subSection);
			sDFTreeSaveProvider.SetSubNodeValueList(heroStat("HeroGhost_Bonus", "selectedAbilities"), new List<string>(collection2), subSection);
			ApplyBonusWaveHelperLevels(sDFTreeSaveProvider, num, subSection);
			ApplyBonusWaveAbilityLevels(sDFTreeSaveProvider, num, subSection);
		}
		else
		{
			ApplyBonusWaveChoiceUnlockedLevels(sDFTreeSaveProvider, subSection);
		}
		return sDFTreeNode;
	}

	private void EnsureBonusWaveChoiceLoadoutDefaults(int sourceBonusWaveIndex)
	{
		string subSection = playModeSubSection;
		if (mSavedData.GetSubNodeValueList(heroStat("HeroGhost_Bonus", "selectedHelpers"), subSection).Count == 0)
		{
			mSavedData.SetSubNodeValueList(heroStat("HeroGhost_Bonus", "selectedHelpers"), new List<string>(GetBonusWaveHelpers(sourceBonusWaveIndex)), subSection);
		}
		List<string> list = mSavedData.GetSubNodeValueList(heroStat("HeroGhost_Bonus", "selectedAbilities"), subSection);
		NormalizeBonusWaveChoiceAbilities(list, false);
		if (list.Count == 0)
		{
			list = new List<string>(GetBonusWaveAbilities(sourceBonusWaveIndex));
			NormalizeBonusWaveChoiceAbilities(list, true);
		}
		if (list.Count == 0)
		{
			list.Add("SummonLightning");
		}
		mSavedData.SetSubNodeValueList(heroStat("HeroGhost_Bonus", "selectedAbilities"), list, subSection);
	}

	private static void ApplyBonusWaveChoiceUnlockedLevels(SDFTreeSaveProvider data, string subSection)
	{
		List<string> bonusWaveChoiceHelperIDs = GetBonusWaveChoiceHelperIDs();
		foreach (string item in bonusWaveChoiceHelperIDs)
		{
			data.SetDictionaryValue("helperLevels", item, 11, subSection);
			data.SetDictionaryValue("helperVisualForms", item, 0, subSection);
		}
		List<string> bonusWaveChoiceAbilityIDs = GetBonusWaveChoiceAbilityIDs();
		foreach (string item2 in bonusWaveChoiceAbilityIDs)
		{
			data.SetDictionaryValue("abilityLevels", item2, 11, subSection);
		}
	}

	private static List<string> GetBonusWaveChoiceHelperIDs()
	{
		List<string> list = new List<string>();
		if (Singleton<HelpersDatabase>.Exists && Singleton<HelpersDatabase>.Instance.allIDs != null)
		{
			AddUniqueIDs(list, Singleton<HelpersDatabase>.Instance.allIDs);
		}
		if (list.Count == 0)
		{
			AddUniqueIDs(list, kBonusWaveHelpers);
			AddUniqueIDs(list, kBonusWave2Helpers);
			AddUniqueIDs(list, kBonusWave3Helpers);
			AddUniqueIDs(list, kBonusWave4Helpers);
			AddUniqueIDs(list, kBonusWave5Helpers);
			AddUniqueIDs(list, kBonusWave6Helpers);
			AddUniqueIDs(list, kBonusWave7Helpers);
			AddUniqueIDs(list, kBonusWave8Helpers);
			AddUniqueIDs(list, kBonusWave9Helpers);
			AddUniqueIDs(list, kBonusWave10Helpers);
			AddUniqueIDs(list, kBonusWave11Helpers);
			AddUniqueIDs(list, kBonusWave12Helpers);
			AddUniqueIDs(list, kBonusWave13Helpers);
			AddUniqueIDs(list, kBonusWave14Helpers);
			AddUniqueIDs(list, kBonusWave15Helpers);
		}
		list.RemoveAll((string helperID) => string.Equals(helperID, "Mount_Balanced", StringComparison.OrdinalIgnoreCase));
		return list;
	}

	private static List<string> GetBonusWaveChoiceAbilityIDs()
	{
		List<string> list = new List<string>();
		if (Singleton<AbilitiesDatabase>.Exists)
		{
			AddUniqueIDs(list, new string[1] { "SummonLightning" });
			AddUniqueIDs(list, Singleton<AbilitiesDatabase>.Instance.GlobalAbilityIDs);
		}
		if (list.Count == 0)
		{
			AddUniqueIDs(list, kBonusWaveAbilities);
			AddUniqueIDs(list, kBonusWave2Abilities);
			AddUniqueIDs(list, kBonusWave3Abilities);
			AddUniqueIDs(list, kBonusWave4Abilities);
			AddUniqueIDs(list, kBonusWave5Abilities);
			AddUniqueIDs(list, kBonusWave6Abilities);
			AddUniqueIDs(list, kBonusWave7Abilities);
			AddUniqueIDs(list, kBonusWave8Abilities);
			AddUniqueIDs(list, kBonusWave9Abilities);
			AddUniqueIDs(list, kBonusWave10Abilities);
			AddUniqueIDs(list, kBonusWave11Abilities);
			AddUniqueIDs(list, kBonusWave12Abilities);
			AddUniqueIDs(list, kBonusWave13Abilities);
			AddUniqueIDs(list, kBonusWave14Abilities);
			AddUniqueIDs(list, kBonusWave15Abilities);
		}
		list.RemoveAll((string abilityID) => string.Equals(abilityID, "KatanaSlash", StringComparison.OrdinalIgnoreCase));
		return list;
	}

	private static void NormalizeBonusWaveChoiceAbilities(List<string> abilities, bool ensureSummonLightning)
	{
		if (abilities == null)
		{
			return;
		}
		abilities.RemoveAll((string abilityID) => string.Equals(abilityID, "KatanaSlash", StringComparison.OrdinalIgnoreCase));
		if (!ensureSummonLightning)
		{
			return;
		}
		bool flag = false;
		foreach (string ability in abilities)
		{
			if (string.Equals(ability, "SummonLightning", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			abilities.Insert(0, "SummonLightning");
		}
	}

	private static void AddUniqueIDs(List<string> ids, IEnumerable<string> sourceIDs)
	{
		if (sourceIDs == null)
		{
			return;
		}
		foreach (string sourceID in sourceIDs)
		{
			if (string.IsNullOrEmpty(sourceID))
			{
				continue;
			}
			bool flag = false;
			foreach (string id in ids)
			{
				if (string.Equals(id, sourceID, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ids.Add(sourceID);
			}
		}
	}

	private static string[] GetBonusWaveHelpers(int bonusWaveIndex)
	{
		string[] result;
		switch (bonusWaveIndex)
		{
		case 15:
			return kBonusWave15Helpers;
		case 14:
			return kBonusWave14Helpers;
		case 13:
			return kBonusWave13Helpers;
		case 12:
			return kBonusWave12Helpers;
		case 11:
			return kBonusWave11Helpers;
		case 10:
			return kBonusWave10Helpers;
		case 9:
			return kBonusWave9Helpers;
		case 8:
			return kBonusWave8Helpers;
		case 7:
			return kBonusWave7Helpers;
		case 6:
			return kBonusWave6Helpers;
		case 5:
			return kBonusWave5Helpers;
		case 4:
			return kBonusWave4Helpers;
		case 3:
			return kBonusWave3Helpers;
		default:
			result = kBonusWaveHelpers;
			break;
		case 2:
			result = kBonusWave2Helpers;
			break;
		}
		return result;
	}

	private static string[] GetBonusWaveAbilities(int bonusWaveIndex)
	{
		string[] result;
		switch (bonusWaveIndex)
		{
		case 15:
			return kBonusWave15Abilities;
		case 14:
			return kBonusWave14Abilities;
		case 13:
			return kBonusWave13Abilities;
		case 12:
			return kBonusWave12Abilities;
		case 11:
			return kBonusWave11Abilities;
		case 10:
			return kBonusWave10Abilities;
		case 9:
			return kBonusWave9Abilities;
		case 8:
			return kBonusWave8Abilities;
		case 7:
			return kBonusWave7Abilities;
		case 6:
			return kBonusWave6Abilities;
		case 5:
			return kBonusWave5Abilities;
		case 4:
			return kBonusWave4Abilities;
		case 3:
			return kBonusWave3Abilities;
		default:
			result = kBonusWaveAbilities;
			break;
		case 2:
			result = kBonusWave2Abilities;
			break;
		}
		return result;
	}

	private static int GetBonusWaveBaseLevel(int bonusWaveIndex)
	{
		switch (bonusWaveIndex)
		{
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
			return 4;
		case 10:
			return 4;
		case 9:
			return 4;
		case 8:
			return 3;
		case 7:
			return 4;
		case 6:
			return 3;
		case 5:
			return 3;
		case 3:
		case 4:
			return 2;
		case 1:
		case 2:
			return 1;
		default:
			return Mathf.Min(10, 1 + bonusWaveIndex);
		}
	}

	private static int GetBonusWaveLeadershipLevel(int bonusWaveIndex)
	{
		switch (bonusWaveIndex)
		{
		case 14:
		case 15:
			return 3;
		case 11:
		case 12:
		case 13:
			return 4;
		case 10:
			return 4;
		case 9:
			return 4;
		case 8:
			return 3;
		case 7:
			return 3;
		case 6:
			return 3;
		case 5:
			return 3;
		case 1:
		case 2:
		case 3:
		case 4:
			return 2;
		default:
			return Mathf.Min(4, 1 + bonusWaveIndex);
		}
	}

	private static void ApplyBonusWaveSharedVillageUpgradeLevels(SDFTreeSaveProvider data, int bonusWaveIndex, string subSection)
	{
		switch (bonusWaveIndex)
		{
		case 15:
			data.SetValueInt("bellLevel", 5, null);
			data.SetValueInt("bellLevel", 5, subSection);
			data.SetValueInt("archerLevel", 10, null);
			data.SetValueInt("archerLevel", 10, subSection);
			break;
		case 14:
			data.SetValueInt("bellLevel", 5, null);
			data.SetValueInt("bellLevel", 5, subSection);
			data.SetValueInt("archerLevel", 9, null);
			data.SetValueInt("archerLevel", 9, subSection);
			break;
		case 13:
			data.SetValueInt("bellLevel", 3, null);
			data.SetValueInt("bellLevel", 3, subSection);
			data.SetValueInt("archerLevel", 9, null);
			data.SetValueInt("archerLevel", 9, subSection);
			break;
		case 12:
			data.SetValueInt("bellLevel", 2, null);
			data.SetValueInt("bellLevel", 2, subSection);
			data.SetValueInt("archerLevel", 6, null);
			data.SetValueInt("archerLevel", 6, subSection);
			break;
		case 11:
			data.SetValueInt("bellLevel", 5, null);
			data.SetValueInt("bellLevel", 5, subSection);
			data.SetValueInt("archerLevel", 7, null);
			data.SetValueInt("archerLevel", 7, subSection);
			break;
		case 10:
			data.SetValueInt("bellLevel", 5, null);
			data.SetValueInt("bellLevel", 5, subSection);
			data.SetValueInt("archerLevel", 10, null);
			data.SetValueInt("archerLevel", 10, subSection);
			break;
		case 9:
			data.SetValueInt("bellLevel", 5, null);
			data.SetValueInt("bellLevel", 5, subSection);
			data.SetValueInt("archerLevel", 10, null);
			data.SetValueInt("archerLevel", 10, subSection);
			break;
		case 3:
			data.SetValueInt("bellLevel", 2, null);
			data.SetValueInt("bellLevel", 2, subSection);
			data.SetValueInt("archerLevel", 4, null);
			data.SetValueInt("archerLevel", 4, subSection);
			break;
		case 4:
			data.SetValueInt("bellLevel", 2, null);
			data.SetValueInt("bellLevel", 2, subSection);
			data.SetValueInt("archerLevel", 5, null);
			data.SetValueInt("archerLevel", 5, subSection);
			break;
		case 5:
			data.SetValueInt("bellLevel", 3, null);
			data.SetValueInt("bellLevel", 3, subSection);
			data.SetValueInt("archerLevel", 8, null);
			data.SetValueInt("archerLevel", 8, subSection);
			break;
		case 6:
			data.SetValueInt("bellLevel", 4, null);
			data.SetValueInt("bellLevel", 4, subSection);
			data.SetValueInt("archerLevel", 7, null);
			data.SetValueInt("archerLevel", 7, subSection);
			break;
		case 7:
			data.SetValueInt("bellLevel", 4, null);
			data.SetValueInt("bellLevel", 4, subSection);
			data.SetValueInt("archerLevel", 8, null);
			data.SetValueInt("archerLevel", 8, subSection);
			break;
		case 8:
			data.SetValueInt("bellLevel", 5, null);
			data.SetValueInt("bellLevel", 5, subSection);
			data.SetValueInt("archerLevel", 8, null);
			data.SetValueInt("archerLevel", 8, subSection);
			break;
		}
	}

	private static void ApplyBonusWaveHelperLevels(SDFTreeSaveProvider data, int bonusWaveIndex, string subSection)
	{
		switch (bonusWaveIndex)
		{
		case 15:
			SetBonusWaveHelperLevel(data, "Farmer", 10, subSection);
			SetBonusWaveHelperLevel(data, "Swordsmith", 5, subSection);
			SetBonusWaveHelperLevel(data, "SamuraiArcher", 10, subSection);
			SetBonusWaveHelperLevel(data, "Rifleman", 5, subSection);
			data.SetDictionaryValue("helperLevels", "Blind_Swordsman", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "Blind_Swordsman", 0, subSection);
			break;
		case 14:
			SetBonusWaveHelperLevel(data, "Samurai", 10, subSection);
			SetBonusWaveHelperLevel(data, "SpearSamurai", 9, subSection);
			SetBonusWaveHelperLevel(data, "SpearHorseman", 8, subSection);
			SetBonusWaveHelperLevel(data, "Nobunaga", 7, subSection);
			SetBonusWaveHelperLevel(data, "Takeda", 7, subSection);
			break;
		case 13:
			SetBonusWaveHelperLevel(data, "SamuraiArcher", 7, subSection);
			SetBonusWaveHelperLevel(data, "IceArcher", 7, subSection);
			SetBonusWaveHelperLevel(data, "Rifleman", 5, subSection);
			SetBonusWaveHelperLevel(data, "Rocky_Tman", 5, subSection);
			SetBonusWaveHelperLevel(data, "HeavySamurai", 5, subSection);
			break;
		case 12:
			SetBonusWaveHelperLevel(data, "Farmer", 8, subSection);
			SetBonusWaveHelperLevel(data, "FarmerOnStilts", 7, subSection);
			SetBonusWaveHelperLevel(data, "SamuraiArcher", 6, subSection);
			SetBonusWaveHelperLevel(data, "Handmaiden", 6, subSection);
			SetBonusWaveHelperLevel(data, "Nobunaga", 4, subSection);
			break;
		case 11:
			SetBonusWaveHelperLevel(data, "Samurai", 9, subSection);
			SetBonusWaveHelperLevel(data, "HeavySamurai", 10, subSection);
			SetBonusWaveHelperLevel(data, "Horse_Archer", 9, subSection);
			SetBonusWaveHelperLevel(data, "SpearHorseman", 10, subSection);
			data.SetDictionaryValue("helperLevels", "SamuraiShield", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "SamuraiShield", 0, subSection);
			break;
		case 10:
			data.SetDictionaryValue("helperLevels", "HeavySamurai", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "HeavySamurai", 0, subSection);
			data.SetDictionaryValue("helperLevels", "Blind_Swordsman", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "Blind_Swordsman", 0, subSection);
			data.SetDictionaryValue("helperLevels", "Nobunaga", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "Nobunaga", 0, subSection);
			data.SetDictionaryValue("helperLevels", "Takeda", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "Takeda", 0, subSection);
			data.SetDictionaryValue("helperLevels", "Horse_Master", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "Horse_Master", 0, subSection);
			break;
		case 9:
			data.SetDictionaryValue("helperLevels", "Farmer", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "Farmer", 0, subSection);
			data.SetDictionaryValue("helperLevels", "Rocket_Farmer", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "Rocket_Farmer", 0, subSection);
			data.SetDictionaryValue("helperLevels", "SamuraiShield", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "SamuraiShield", 0, subSection);
			data.SetDictionaryValue("helperLevels", "SpearHorseman", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "SpearHorseman", 0, subSection);
			data.SetDictionaryValue("helperLevels", "Rocky_Tman", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "Rocky_Tman", 0, subSection);
			break;
		case 8:
			data.SetDictionaryValue("helperLevels", "Samurai", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "Samurai", 0, subSection);
			data.SetDictionaryValue("helperLevels", "Blind_Swordsman", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "Blind_Swordsman", 0, subSection);
			data.SetDictionaryValue("helperLevels", "Priest", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "Priest", 0, subSection);
			data.SetDictionaryValue("helperLevels", "Takeda", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "Takeda", 0, subSection);
			data.SetDictionaryValue("helperLevels", "IceArcher", 11, subSection);
			data.SetDictionaryValue("helperVisualForms", "IceArcher", 0, subSection);
			break;
		case 7:
			SetBonusWaveHelperLevel(data, "Farmer", 8, subSection);
			SetBonusWaveHelperLevel(data, "Swordsmith", 8, subSection);
			SetBonusWaveHelperLevel(data, "Handmaiden", 8, subSection);
			SetBonusWaveHelperLevel(data, "SpearHorseman", 7, subSection);
			SetBonusWaveHelperLevel(data, "Priest", 7, subSection);
			break;
		case 6:
			SetBonusWaveHelperLevel(data, "FarmerOnStilts", 7, subSection);
			SetBonusWaveHelperLevel(data, "NinjaGirl", 8, subSection);
			SetBonusWaveHelperLevel(data, "SamuraiArcher", 8, subSection);
			SetBonusWaveHelperLevel(data, "Rifleman", 5, subSection);
			data.SetDictionaryValue("helperLevels", "SpearSamurai", 8, subSection);
			data.SetDictionaryValue("helperVisualForms", "SpearSamurai", 0, subSection);
			break;
		case 5:
			SetBonusWaveHelperLevel(data, "Farmer", 8, subSection);
			SetBonusWaveHelperLevel(data, "Rocket_Farmer", 8, subSection);
			SetBonusWaveHelperLevel(data, "SamuraiShield", 6, subSection);
			SetBonusWaveHelperLevel(data, "Rocky_Tman", 8, subSection);
			SetBonusWaveHelperLevel(data, "Blind_Swordsman", 9, subSection);
			break;
		case 4:
			SetBonusWaveHelperLevel(data, "HeavySamurai", 8, subSection);
			SetBonusWaveHelperLevel(data, "Horse_Master", 5, subSection);
			SetBonusWaveHelperLevel(data, "Horse_Archer", 6, subSection);
			SetBonusWaveHelperLevel(data, "IceArcher", 7, subSection);
			SetBonusWaveHelperLevel(data, "Takeda", 6, subSection);
			break;
		case 3:
			SetBonusWaveHelperLevel(data, "SamuraiShield", 5, subSection);
			SetBonusWaveHelperLevel(data, "Rocket_Farmer", 8, subSection);
			SetBonusWaveHelperLevel(data, "Handmaiden", 6, subSection);
			SetBonusWaveHelperLevel(data, "Blind_Swordsman", 5, subSection);
			SetBonusWaveHelperLevel(data, "NinjaGirl", 7, subSection);
			break;
		case 2:
			SetBonusWaveHelperLevel(data, "Samurai", 5, subSection);
			SetBonusWaveHelperLevel(data, "SpearSamurai", 4, subSection);
			SetBonusWaveHelperLevel(data, "SpearHorseman", 4, subSection);
			SetBonusWaveHelperLevel(data, "Priest", 4, subSection);
			SetBonusWaveHelperLevel(data, "FarmerOnStilts", 5, subSection);
			break;
		default:
			SetBonusWaveHelperLevel(data, "Farmer", 4 + bonusWaveIndex, subSection);
			SetBonusWaveHelperLevel(data, "Swordsmith", bonusWaveIndex, subSection);
			SetBonusWaveHelperLevel(data, "SamuraiArcher", 3 + bonusWaveIndex, subSection);
			SetBonusWaveHelperLevel(data, "HeavySamurai", 2 + bonusWaveIndex, subSection);
			SetBonusWaveHelperLevel(data, "Nobunaga", 1 + bonusWaveIndex, subSection);
			break;
		}
	}

	private static void ApplyBonusWaveAbilityLevels(SDFTreeSaveProvider data, int bonusWaveIndex, string subSection)
	{
		switch (bonusWaveIndex)
		{
		case 15:
			data.SetDictionaryValue("abilityLevels", "GiantWave", 2, subSection);
			data.SetDictionaryValue("abilityLevels", "SummonTornado", 10, subSection);
			data.SetDictionaryValue("abilityLevels", "Lethargy", 10, subSection);
			break;
		case 14:
			data.SetDictionaryValue("abilityLevels", "Lethargy", 10, subSection);
			data.SetDictionaryValue("abilityLevels", "DivineIntervention", 8, subSection);
			data.SetDictionaryValue("abilityLevels", "GiantWave", 2, subSection);
			break;
		case 13:
			data.SetDictionaryValue("abilityLevels", "Lethargy", 10, subSection);
			data.SetDictionaryValue("abilityLevels", "SummonTornado", 8, subSection);
			break;
		case 12:
			data.SetDictionaryValue("abilityLevels", "ExplosiveCart", 5, subSection);
			data.SetDictionaryValue("abilityLevels", "SummonLightning", 6, subSection);
			break;
		case 11:
			data.SetDictionaryValue("abilityLevels", "SummonLightning", 7, subSection);
			data.SetDictionaryValue("abilityLevels", "SummonTornado", 8, subSection);
			data.SetDictionaryValue("abilityLevels", "Lethargy", 10, subSection);
			break;
		case 10:
			data.SetDictionaryValue("abilityLevels", "Lethargy", 11, subSection);
			data.SetDictionaryValue("abilityLevels", "GiantWave", 5, subSection);
			data.SetDictionaryValue("abilityLevels", "ExplosiveCart", 5, subSection);
			break;
		case 9:
			data.SetDictionaryValue("abilityLevels", "Lethargy", 11, subSection);
			data.SetDictionaryValue("abilityLevels", "DivineIntervention", 11, subSection);
			data.SetDictionaryValue("abilityLevels", "GiantWave", 3, subSection);
			break;
		case 8:
			data.SetDictionaryValue("abilityLevels", "Lethargy", 11, subSection);
			data.SetDictionaryValue("abilityLevels", "SummonTornado", 11, subSection);
			data.SetDictionaryValue("abilityLevels", "ExplosiveCart", 7, subSection);
			break;
		case 7:
			data.SetDictionaryValue("abilityLevels", "SummonLightning", 8, subSection);
			data.SetDictionaryValue("abilityLevels", "ExplosiveCart", 6, subSection);
			data.SetDictionaryValue("abilityLevels", "DivineIntervention", 7, subSection);
			break;
		case 6:
			data.SetDictionaryValue("abilityLevels", "SummonLightning", 7, subSection);
			data.SetDictionaryValue("abilityLevels", "GiantWave", 1, subSection);
			data.SetDictionaryValue("abilityLevels", "DivineIntervention", 6, subSection);
			break;
		case 5:
			data.SetDictionaryValue("abilityLevels", "Lethargy", 8, subSection);
			data.SetDictionaryValue("abilityLevels", "ExplosiveCart", 5, subSection);
			data.SetDictionaryValue("abilityLevels", "GiantWave", 1, subSection);
			break;
		case 4:
			data.SetDictionaryValue("abilityLevels", "Lethargy", 6, subSection);
			data.SetDictionaryValue("abilityLevels", "DivineIntervention", 8, subSection);
			break;
		case 3:
			data.SetDictionaryValue("abilityLevels", "ExplosiveCart", 3, subSection);
			data.SetDictionaryValue("abilityLevels", "Lethargy", 5, subSection);
			break;
		case 2:
			data.SetDictionaryValue("abilityLevels", "DivineIntervention", 3, subSection);
			data.SetDictionaryValue("abilityLevels", "SummonTornado", 3, subSection);
			break;
		default:
			data.SetDictionaryValue("abilityLevels", "SummonLightning", Mathf.Min(10, 2 + bonusWaveIndex), subSection);
			data.SetDictionaryValue("abilityLevels", "Lethargy", Mathf.Min(10, 2 + bonusWaveIndex), subSection);
			break;
		}
	}

	private static void SetBonusWaveHelperLevel(SDFTreeSaveProvider data, string helperID, int level, string subSection)
	{
		data.SetDictionaryValue("helperLevels", helperID, Mathf.Min(10, Mathf.Max(1, level)), subSection);
		data.SetDictionaryValue("helperVisualForms", helperID, 0, subSection);
	}

	private static string PickBonusWaveCharm(int bonusWaveIndex)
	{
		object result;
		switch (bonusWaveIndex)
		{
		case 15:
			return "friendship";
		case 14:
			return "haste";
		case 13:
			return "Destruction";
		case 12:
			return "luck";
		case 11:
			return "haste";
		case 10:
			return "friendship";
		case 9:
			return "luck";
		case 8:
			return "haste";
		case 7:
			return "Destruction";
		case 6:
			return "wealth";
		case 5:
			return "friendship";
		case 4:
			return "TagTeam";
		case 3:
			return "peace";
		default:
			result = "luck";
			break;
		case 2:
			result = "friendship";
			break;
		}
		return (string)result;
	}

	public void ResetData()
	{
		ResetLocalProgress();
		if (multiplayerData != null)
		{
			multiplayerData.Reset();
		}
		Save();
	}

	public void ResetData(Action<bool> onComplete)
	{
		ResetLocalProgress();
		if (multiplayerData != null)
		{
			multiplayerData.Reset();
		}
		Save();
		if (onComplete != null)
		{
			onComplete(true);
		}
	}

	private void ResetLocalProgress()
	{
		int num = purchasedCoins;
		int num2 = purchasedGems;
		int num3 = latestOnlineBundleVersion;
		List<string> achievementsDisplayed = GetAchievementsDisplayed();
		mSavedData.Clear();
		timeStamp = ApplicationUtilities.Now;
		if (SingletonSpawningMonoBehaviour<ApplicationUtilities>.Instance.SNTPTime.SNTPSuccessful)
		{
			sntpTimeStamp = SntpTime.UniversalTime;
		}
		coins = num;
		gems = num2;
		purchasedCoins = num;
		purchasedGems = num2;
		latestOnlineBundleVersion = num3;
		SetAchievementsDisplayed(achievementsDisplayed);
		coins = SingletonSpawningMonoBehaviour<DesignerVariables>.Instance.GetVariable("StartingCoins", 0);
		gems = SingletonSpawningMonoBehaviour<DesignerVariables>.Instance.GetVariable("StartingGems", 0);
		souls = SingletonSpawningMonoBehaviour<DesignerVariables>.Instance.GetVariable("StartingSouls", 0);
		PostLoadSyncing();
	}

	public void LoadFrontEndData()
	{
		upgradeData.Load(DataBundleResourceGroup.FrontEnd, false, null);
		MultiplayerData.LoadFrontEndResourceData();
	}

	public void LoadInGameData()
	{
	}

	public void UnloadData()
	{
		upgradeData.Unload();
		MultiplayerData.UnloadResourceData();
	}

	public int PlayerAttackCategoryRating(EAttackRatingCategory category)
	{
		return mAttackRatingCategory[(int)category];
	}

	private EAttackRatingCategory GetHeroCategory(string heroId)
	{
		switch (heroId)
		{
		case "HeroBalanced":
			return EAttackRatingCategory.kSamurai;
		case "HeroAttack":
			return EAttackRatingCategory.kKunoichi;
		case "HeroDefense":
			return EAttackRatingCategory.kRonin;
		case "HeroAbility":
			return EAttackRatingCategory.kSorceress;
		case "HeroLeadership":
			return EAttackRatingCategory.kDaimyo;
		default:
			return EAttackRatingCategory.kGlobal;
		}
	}

	private void CalculateAttackRating()
	{
		mPlayerAttackRating = globalPlayerRating + dailyRewardRating + multiplayerWinRating - multiplayerLossRating - collectionItemLossRating + achievementRating;
		int num = 0;
		int num2 = 0;
		int[] array = new int[14];
		array[6] += globalPlayerRating;
		array[10] += dailyRewardRating;
		array[8] += multiplayerWinRating;
		array[12] += multiplayerLossRating;
		array[13] += collectionItemLossRating;
		array[9] += achievementRating;
		string[] allIDs = Singleton<HeroesDatabase>.Instance.AllIDs;
		string[] array2 = allIDs;
		foreach (string text in array2)
		{
			int num3 = 0;
			if (!Singleton<HeroesDatabase>.Instance[text].Locked)
			{
				num3 += GetHeroLevel(text) * 10;
				num3 += GetMeleeWeaponLevel(text) * 10;
				num3 += GetRangedWeaponLevel(text) * 10;
				num3 += GetArmorLevel(text) * 10;
				EAttackRatingCategory heroCategory = GetHeroCategory(text);
				array[(int)heroCategory] += num3;
			}
			num2++;
			num += num3;
		}
		string[] allIDs2 = Singleton<HelpersDatabase>.Instance.allIDs;
		string[] array3 = allIDs2;
		foreach (string helperID in array3)
		{
			int num4 = GetHelperLevel(helperID) * 10;
			num += num4;
			array[5] += num4;
		}
		string[] allIDs3 = Singleton<AbilitiesDatabase>.Instance.allIDs;
		string[] array4 = allIDs3;
		foreach (string text2 in array4)
		{
			AbilitySchema abilitySchema = Singleton<AbilitiesDatabase>.Instance[text2];
			if (abilitySchema == null)
			{
				continue;
			}
			EAttackRatingCategory eAttackRatingCategory = EAttackRatingCategory.kGlobal;
			bool flag = abilitySchema.EquipLocked;
			if (!string.IsNullOrEmpty(abilitySchema.exclusiveHero.Key))
			{
				HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance[abilitySchema.exclusiveHero.Key];
				if (heroSchema != null)
				{
					if (heroSchema.Locked)
					{
						flag = true;
					}
					else
					{
						eAttackRatingCategory = GetHeroCategory(heroSchema.id);
					}
				}
			}
			if (!flag)
			{
				int num5 = GetAbilityLevel(text2) * 10;
				array[(int)eAttackRatingCategory] += num5;
				num += num5;
			}
		}
		foreach (CollectionSchema collectionDatum in MultiplayerData.CollectionData)
		{
			int num6 = MultiplayerData.TotalTimesCompletedSet(collectionDatum.id);
			int num7 = 0;
			CollectionItemSchema[] items = collectionDatum.Items;
			CollectionItemSchema[] array5 = items;
			foreach (CollectionItemSchema collectionItemSchema in array5)
			{
				num7 += collectionItemSchema.soulsToAttack;
			}
			int num8 = num6 * num7 / 10;
			array[8] += num8;
			num += num8;
		}
		int num9 = (ModeAvailabilityRules.IsZombieSinglePlayerContext() ? zombieBaseLevel : baseLevel) * 50;
		int num10 = bellLevel * 50;
		int num11 = pitLevel * 50;
		int num12 = initialLeadershipLevel * 50;
		array[6] += num9 + num10 + num12 + num11;
		num += num9 + num10 + num12 + num11;
		int num13 = maxStoryModeWave;
		for (int m = 1; m <= num13; m++)
		{
			int num14 = Mathf.Max(0, GetWaveLevel(m, null) - 1);
			int num15 = Mathf.Max(0, GetWaveAttemptCount(m, null) - num14);
			int num16 = num14 * m;
			int num17 = num15 * 5;
			array[7] += num16;
			array[11] += num17;
			num += num16;
			num -= num17;
		}
		mPlayerAttackRating += num;
		mPlayerAttackRating = Mathf.Max(0, mPlayerAttackRating);
		for (int n = 0; n < 14; n++)
		{
			if (mAttackRatingCategory[n] != array[n])
			{
				mAttackRatingCategory[n] = array[n];
			}
		}
		if (FrontEnd_HUD.Instance != null)
		{
			FrontEnd_HUD.Instance.UpdatePowerRating();
		}
		SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("ATTACK_RATING", StringUtils.FormatAmountString(mPlayerAttackRating));
		Singleton<Achievements>.Instance.CheckThresholdAchievement("PlayerRating1", mPlayerAttackRating);
		Singleton<Achievements>.Instance.CheckThresholdAchievement("PlayerRating2", mPlayerAttackRating);
		Singleton<Achievements>.Instance.CheckThresholdAchievement("PlayerRating3", mPlayerAttackRating);
		Singleton<Achievements>.Instance.CheckThresholdAchievement("PlayerRating4", mPlayerAttackRating);
	}

	public void AddCoins(int amount, string source)
	{
		int num = coins;
		coins += amount;
		int num2 = coins - num;
		if (num2 > 0)
		{
			if (source == "IAP")
			{
				mJustMadeSC_IAP = true;
			}
			Singleton<Analytics>.Instance.KontagentEvent("Source", "SINK_SOURCE", "SC", Singleton<Profile>.Instance.wave_SinglePlayerGame, amount, Analytics.KParam("Source", source));
		}
	}

	public void SpendCoins(int amount)
	{
		coins -= amount;
		lifetimeSCSpent += amount;
	}

	public void AddGems(int amount, string source)
	{
		if (amount > 0)
		{
			gems += amount;
		}
		int num = gems;
		if (num > 0)
		{
			Singleton<Analytics>.Instance.LogEvent("HC_Received", Analytics.Param("Source", source), Analytics.Param("HC_Amount", num), Analytics.Param("PlayerLevel", Singleton<Profile>.Instance.playerLevel), Analytics.Param("WaveNumber", Singleton<Profile>.Instance.wave_SinglePlayerGame), Analytics.Param("MPWavesWon", Singleton<Profile>.Instance.mpWavesWon));
			string st = "HC_GAME";
			if (source == "IAP")
			{
				st = "HC_IAP";
				mJustMadeHC_IAP = true;
			}
			else if (source == "TAPJOY")
			{
				st = "HC_TAPJOY";
			}
			Singleton<Analytics>.Instance.KontagentEvent("Source", "SINK_SOURCE", st, Singleton<Profile>.Instance.wave_SinglePlayerGame, amount, Analytics.KParam("Source", source));
		}
	}

	public void SpendGems(int amount)
	{
		gems -= amount;
		lifetimeHCSpent += amount;
	}

	public int GetMaxSouls()
	{
		UpgradesSchema upgradesSchema = GetUpgradeData("SoulJar");
		if (upgradesSchema == null)
		{
			return 0;
		}
		switch (GetUpgradeLevel("SoulJar"))
		{
		case 0:
			return Mathf.CeilToInt(upgradesSchema.startingAmount);
		case 1:
			return Mathf.CeilToInt(upgradesSchema.amountLevel1);
		case 2:
			return Mathf.CeilToInt(upgradesSchema.amountLevel2);
		case 3:
			return Mathf.CeilToInt(upgradesSchema.amountLevel3);
		default:
			return Mathf.CeilToInt(upgradesSchema.amountLevel4);
		}
	}

	public int GetHeroLevel(string id)
	{
		return Mathf.Max(1, GetProgressionValueInt(heroStat(id, "heroLevel"), GetStoreProgressionSubSectionForHero(id)));
	}

	public int SetHeroLevel(string id, int value)
	{
		int num = Mathf.Max(0, value);
		activeSavedData.SetValueInt(heroStat(id, "heroLevel"), num, GetStoreProgressionSubSectionForHero(id));
		CalculateAttackRating();
		return num;
	}

	public bool GetHeroPurchased(string id)
	{
		return GetProgressionValueBool(heroStat(id, "purchased"), GetClassicHeroUnlockProgressSubSection());
	}

	public void SetHeroPurchased(string id, bool purchased)
	{
		mSavedData.SetValueBool(heroStat(id, "purchased"), purchased, GetClassicHeroUnlockProgressSubSection());
		CalculateAttackRating();
	}

	public int GetLeadershipLevel(string heroID)
	{
		return Mathf.Max(0, GetProgressionValueInt(heroStat(heroID, "initialLeadershipLevel"), GetStoreProgressionSubSectionForHero(heroID)));
	}

	public int SetLeadershipLevel(string heroID, int value)
	{
		int num = Mathf.Max(0, value);
		activeSavedData.SetValueInt(heroStat(heroID, "initialLeadershipLevel"), num, GetStoreProgressionSubSectionForHero(heroID));
		CalculateAttackRating();
		return num;
	}

	public int GetMeleeWeaponLevel(string heroID)
	{
		return Mathf.Max(1, GetProgressionValueInt(heroStat(heroID, "swordLevel"), GetStoreProgressionSubSectionForHero(heroID)));
	}

	public int SetMeleeWeaponLevel(string heroID, int value)
	{
		int num = Mathf.Max(0, value);
		activeSavedData.SetValueInt(heroStat(heroID, "swordLevel"), num, GetStoreProgressionSubSectionForHero(heroID));
		CalculateAttackRating();
		return num;
	}

	public int GetRangedWeaponLevel(string heroID)
	{
		return Mathf.Max(1, GetProgressionValueInt(heroStat(heroID, "bowLevel"), GetStoreProgressionSubSectionForHero(heroID)));
	}

	public int SetRangedWeaponLevel(string heroID, int value)
	{
		int num = Mathf.Max(0, value);
		activeSavedData.SetValueInt(heroStat(heroID, "bowLevel"), num, GetStoreProgressionSubSectionForHero(heroID));
		CalculateAttackRating();
		return num;
	}

	public int GetArmorLevel(string heroID)
	{
		return Mathf.Max(1, GetProgressionValueInt(heroStat(heroID, "armorLevel"), GetStoreProgressionSubSectionForHero(heroID)));
	}

	public int SetArmorLevel(string heroID, int value)
	{
		int num = Mathf.Max(0, value);
		HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance[heroID];
		if (heroSchema != null && heroSchema.ArmorLevels != null)
		{
			num = Mathf.Min(heroSchema.ArmorLevels.Length, num);
		}
		activeSavedData.SetValueInt(heroStat(heroID, "armorLevel"), num, GetStoreProgressionSubSectionForHero(heroID));
		CalculateAttackRating();
		return num;
	}

	public void AddSeenEnemies(List<string> enemies)
	{
		List<string> simpleList = mSavedData.GetSimpleList("seenEnemies");
		bool flag = false;
		foreach (string enemy in enemies)
		{
			if (!simpleList.Contains(enemy))
			{
				simpleList.Add(enemy);
				flag = true;
			}
		}
		if (flag)
		{
			mSavedData.SetSimpleList("seenEnemies", simpleList);
		}
	}

	public bool IsEventRewardsGiven(string eventRewardID)
	{
		return activeSavedData.GetDictionaryValue<bool>("eventRewards", eventRewardID);
	}

	public void SetEventRewardsGiven(string eventRewardID)
	{
		activeSavedData.SetDictionaryValue("eventRewards", eventRewardID, true);
	}

	public int GetHelperLevel(string helperID)
	{
		return Mathf.Clamp(GetProgressionDictInt("helperLevels", helperID, GetStoreProgressionSubSectionForHelper(helperID)), 0, Singleton<HelpersDatabase>.Instance.GetMaxLevel(helperID));
	}

	public int GetMultiplayerDefenseHelperLevel(string helperID)
	{
		string multiplayerDefenseHelperLevelSource = GetMultiplayerDefenseHelperLevelSource(helperID);
		return Mathf.Clamp(GetProgressionDictInt("helperLevels", multiplayerDefenseHelperLevelSource, GetMultiplayerDefenseHelperStoreSubSection(multiplayerDefenseHelperLevelSource)), 0, Singleton<HelpersDatabase>.Instance.GetMaxLevel(multiplayerDefenseHelperLevelSource));
	}

	private string GetMultiplayerDefenseHelperLevelSource(string helperID)
	{
		if (Singleton<HelpersDatabase>.Exists)
		{
			HelperSchema multiplayerHelper = Singleton<HelpersDatabase>.Instance.GetMultiplayerHelper(helperID);
			if (multiplayerHelper != null && !DataBundleRecordKey.IsNullOrEmpty(multiplayerHelper.levelMatchOtherHelper))
			{
				return multiplayerHelper.levelMatchOtherHelper.Key;
			}
		}
		return helperID;
	}

	private string GetMultiplayerDefenseHelperStoreSubSection(string helperID)
	{
		return IsZombieOnlyHelperForStoreProgression(helperID) ? GetZombieModeStoreSubSection() : null;
	}

	public int GetRawHelperLevel(string helperID)
	{
		return GetProgressionDictInt("helperLevels", helperID, GetStoreProgressionSubSectionForHelper(helperID));
	}

	public void SetHelperLevel(string helperID, int val, bool autoFillSelectedHelpers = true)
	{
		string storeProgressionSubSectionForHelper = GetStoreProgressionSubSectionForHelper(helperID);
		val = Mathf.Clamp(val, 0, Singleton<HelpersDatabase>.Instance.GetMaxLevel(helperID));
		if (autoFillSelectedHelpers && storeProgressionSubSectionForHelper == progressionSubSection && GetHelperLevel(helperID) == 0 && val > 0)
		{
			List<string> selectedHelpers = GetSelectedHelpers();
			if (selectedHelpers.Count < maxSelectedHelpers)
			{
				selectedHelpers.Add(helperID);
				SetSelectedHelpers(selectedHelpers);
			}
		}
		activeSavedData.SetDictionaryValue("helperLevels", helperID, val, storeProgressionSubSectionForHelper);
		if (val == 0)
		{
			activeSavedData.SetDictionaryValue("helperVisualForms", helperID, 0, storeProgressionSubSectionForHelper);
		}
		CalculateAttackRating();
	}

	public int GetHelperVisualFormSelection(string helperID)
	{
		if (string.IsNullOrEmpty(helperID))
		{
			return -1;
		}
		string storeProgressionSubSectionForHelper = GetStoreProgressionSubSectionForHelper(helperID);
		int progressionDictInt = GetProgressionDictInt("helperVisualForms", helperID, storeProgressionSubSectionForHelper);
		if (progressionDictInt <= 0 && IsZombieOnlyHelperForStoreProgression(helperID))
		{
			string zombieModeStoreSubSection = GetZombieModeStoreSubSection();
			if (!string.Equals(storeProgressionSubSectionForHelper, zombieModeStoreSubSection, StringComparison.OrdinalIgnoreCase))
			{
				progressionDictInt = GetProgressionDictInt("helperVisualForms", helperID, zombieModeStoreSubSection);
			}
		}
		return progressionDictInt - 1;
	}

	public void SetHelperVisualFormSelection(string helperID, int visualFormIndex)
	{
		if (string.IsNullOrEmpty(helperID))
		{
			return;
		}
		int val = ((visualFormIndex >= 0) ? (visualFormIndex + 1) : 0);
		string storeProgressionSubSectionForHelper = GetStoreProgressionSubSectionForHelper(helperID);
		activeSavedData.SetDictionaryValue("helperVisualForms", helperID, val, storeProgressionSubSectionForHelper);
		if (IsZombieOnlyHelperForStoreProgression(helperID))
		{
			string zombieModeStoreSubSection = GetZombieModeStoreSubSection();
			if (!string.Equals(storeProgressionSubSectionForHelper, zombieModeStoreSubSection, StringComparison.OrdinalIgnoreCase))
			{
				activeSavedData.SetDictionaryValue("helperVisualForms", helperID, val, zombieModeStoreSubSection);
			}
		}
	}

	public List<string> GetSelectedHelpers()
	{
		if (ChangingDefenseLoadout)
		{
			return GetSelectedDefendHelpers();
		}
		if (inDailyChallenge)
		{
			if (dailyChallengeHelpers != null)
			{
				return FilterSelectedHelpersForCurrentMode(new List<string>(dailyChallengeHelpers));
			}
			return FilterSelectedHelpersForCurrentMode(activeSavedData.GetSubNodeValueList("dailychallenge_selectedHelpers", playModeSubSection));
		}
		return FilterSelectedHelpersForCurrentMode(activeSavedData.GetSubNodeValueList(heroStat(heroID, "selectedHelpers"), playModeSubSection));
	}

	public void SetSelectedHelpers(List<string> helpers)
	{
		if (ChangingDefenseLoadout)
		{
			SetSelectedDefendHelpers(helpers);
			multiplayerData.LocalPlayerLoadout.UpdateLocalProfile();
		}
		else if (inDailyChallenge)
		{
			if (dailyChallengeHelpers != null)
			{
				helpers = new List<string>(dailyChallengeHelpers);
			}
			helpers = FilterSelectedHelpersForCurrentMode(helpers);
			activeSavedData.SetSubNodeValueList("dailychallenge_selectedHelpers", helpers, playModeSubSection);
		}
		else
		{
			helpers = FilterSelectedHelpersForCurrentMode(helpers);
			activeSavedData.SetSubNodeValueList(heroStat(heroID, "selectedHelpers"), helpers, playModeSubSection);
		}
	}

	public List<string> GetSelectedDefendHelpers()
	{
		return FilterSelectedHelpersForMultiplayerDefense(activeSavedData.GetSubNodeValueList("defendHelpers"), SelectedDefendHero);
	}

	public void SetSelectedDefendHelpers(List<string> helpers)
	{
		helpers = FilterSelectedHelpersForMultiplayerDefense(helpers, SelectedDefendHero);
		activeSavedData.SetSubNodeValueList("defendHelpers", helpers);
	}

	public bool GetGoldenHelperUnlocked(string helperID)
	{
		string storeProgressionSubSectionForHelper = GetStoreProgressionSubSectionForHelper(helperID);
		if (GetProgressionDictBool("goldenHelperUnlocked", helperID, storeProgressionSubSectionForHelper))
		{
			return true;
		}
		if (IsZombieOnlyHelperForStoreProgression(helperID))
		{
			string zombieModeStoreSubSection = GetZombieModeStoreSubSection();
			if (!string.Equals(storeProgressionSubSectionForHelper, zombieModeStoreSubSection, StringComparison.OrdinalIgnoreCase) && GetProgressionDictBool("goldenHelperUnlocked", helperID, zombieModeStoreSubSection))
			{
				return true;
			}
			if (storeProgressionSubSectionForHelper != null && GetProgressionDictBool("goldenHelperUnlocked", helperID, null))
			{
				return true;
			}
		}
		return false;
	}

	public void SetGoldenHelperUnlocked(string helperID, bool unlocked)
	{
		string storeProgressionSubSectionForHelper = GetStoreProgressionSubSectionForHelper(helperID);
		activeSavedData.SetDictionaryValue("goldenHelperUnlocked", helperID, unlocked, storeProgressionSubSectionForHelper);
		if (IsZombieOnlyHelperForStoreProgression(helperID))
		{
			string zombieModeStoreSubSection = GetZombieModeStoreSubSection();
			if (!string.Equals(storeProgressionSubSectionForHelper, zombieModeStoreSubSection, StringComparison.OrdinalIgnoreCase))
			{
				activeSavedData.SetDictionaryValue("goldenHelperUnlocked", helperID, unlocked, zombieModeStoreSubSection);
			}
			if (!unlocked && storeProgressionSubSectionForHelper != null)
			{
				activeSavedData.SetDictionaryValue("goldenHelperUnlocked", helperID, false, null);
			}
		}
		CalculateAttackRating();
	}

	public int GetAbilityLevel(string abilityID)
	{
		return GetZombieModeInitialAbilityLevel(abilityID, GetStoredAbilityLevel(abilityID));
	}

	public int GetStoredAbilityLevel(string abilityID)
	{
		string storeProgressionSubSectionForAbility = GetStoreProgressionSubSectionForAbility(abilityID);
		string key = NormalizeSharedAbilityProgressionID(abilityID);
		int progressionDictInt = GetProgressionDictInt("abilityLevels", key, storeProgressionSubSectionForAbility);
		if (progressionDictInt <= 0 && IsZombieHeroExclusiveAbility(abilityID) && !string.IsNullOrEmpty(storeProgressionSubSectionForAbility))
		{
			progressionDictInt = GetProgressionDictInt("abilityLevels", key, null);
		}
		return progressionDictInt;
	}

	public void SetAbilityLevel(string abilityID, int val)
	{
		string storeProgressionSubSectionForAbility = GetStoreProgressionSubSectionForAbility(abilityID);
		abilityID = NormalizeSharedAbilityProgressionID(abilityID);
		activeSavedData.SetDictionaryValue("abilityLevels", abilityID, val, storeProgressionSubSectionForAbility);
		CalculateAttackRating();
	}

	public List<string> GetSelectedAbilities()
	{
		if (ChangingDefenseLoadout)
		{
			return GetSelectedDefendAbilities();
		}
		List<string> list = ((!inDailyChallenge) ? activeSavedData.GetSubNodeValueList(heroStat(heroID, "selectedAbilities"), playModeSubSection) : ((dailyChallengeAbilities != null) ? new List<string>(dailyChallengeAbilities) : activeSavedData.GetSubNodeValueList("dailychallenge_selectedAbilities", playModeSubSection)));
		NormalizeSelectedAbilitiesForCurrentMode(list);
		return FilterOutDuplicateIDs(list);
	}

	public void SetSelectedAbilities(List<string> abilities)
	{
		NormalizeSelectedAbilitiesForCurrentMode(abilities);
		if (ChangingDefenseLoadout)
		{
			SetSelectedDefendAbilities(abilities);
			multiplayerData.LocalPlayerLoadout.UpdateLocalProfile();
		}
		else if (inDailyChallenge)
		{
			if (dailyChallengeAbilities != null)
			{
				abilities = new List<string>(dailyChallengeAbilities);
				NormalizeSelectedAbilitiesForCurrentMode(abilities);
			}
			activeSavedData.SetSubNodeValueList("dailychallenge_selectedAbilities", FilterOutDuplicateIDs(abilities), playModeSubSection);
		}
		else
		{
			activeSavedData.SetSubNodeValueList(heroStat(heroID, "selectedAbilities"), FilterOutDuplicateIDs(abilities), playModeSubSection);
		}
	}

	public List<string> GetSelectedDefendAbilities()
	{
		return FilterSelectedAbilitiesForHero(activeSavedData.GetSubNodeValueList("defendAbilities"), SelectedDefendHero);
	}

	public void SetSelectedDefendAbilities(List<string> abilities)
	{
		activeSavedData.SetSubNodeValueList("defendAbilities", FilterSelectedAbilitiesForHero(abilities, SelectedDefendHero));
	}

	public void AutoEquipNewAbilities(int waveIndex, string heroJustUnlocked = null)
	{
		string[] allIDs = Singleton<AbilitiesDatabase>.Instance.allIDs;
		string[] array = allIDs;
		foreach (string text in array)
		{
			AbilitySchema abilitySchema = Singleton<AbilitiesDatabase>.Instance[text];
			if ((abilitySchema.levelToUnlock != (float)waveIndex && abilitySchema.levelToUnlock != 0f) || (abilitySchema.levelToUnlock == 0f && heroJustUnlocked == null) || !Singleton<AbilitiesDatabase>.Instance.IsAbilityAvailableForCurrentMode(text))
			{
				continue;
			}
			List<HeroSchema> list = Singleton<AbilitiesDatabase>.Instance.HeroesUsingAbility(text);
			if (list.Count <= 0)
			{
				continue;
			}
			string text2 = heroID;
			foreach (HeroSchema item in list)
			{
				if (item != null && Singleton<HeroesDatabase>.Instance.IsHeroAvailableForCurrentMode(item))
				{
					heroID = item.id;
					List<string> selectedAbilities = GetSelectedAbilities();
					if ((abilitySchema.levelToUnlock != 0f || !(heroID != heroJustUnlocked)) && selectedAbilities.Count < maxSelectedAbilities)
					{
						selectedAbilities.Add(text);
						SetSelectedAbilities(selectedAbilities);
					}
				}
			}
			heroID = text2;
		}
	}

	public int GetNumCharms(string charmID)
	{
		return mSavedData.GetDictionaryValue<int>("numCharms", charmID, charmInventorySubSection);
	}

	public void SetNumCharms(string charmID, int val)
	{
		mSavedData.SetDictionaryValue("numCharms", charmID, val, charmInventorySubSection);
	}

	public int GetNumPotions(string potionID)
	{
		if (potionID.Equals("souls"))
		{
			return souls;
		}
		return mSavedData.GetDictionaryValue<int>("numPotions", potionID);
	}

	public void SetNumPotions(string potionID, int val)
	{
		if (potionID.Equals("souls"))
		{
			souls = val;
			return;
		}
		mSavedData.SetDictionaryValue("numPotions", potionID, val);
		if (SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Exists && (potionID.Equals("revivePotion") || potionID.Equals("revivePotion_ZM")))
		{
			SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save(potionID, val);
		}
	}

	public bool IsChapterAvailable(string chapterID)
	{
		return mSavedData.GetDictionaryValue<bool>("chapterUnlock", chapterID, playModeSubSection);
	}

	public void SetChapterAvailable(string chapterID, bool val)
	{
		mSavedData.SetDictionaryValue("chapterUnlock", chapterID, val, playModeSubSection);
	}

	public int GetWaveLevel(int waveIndex)
	{
		return (!inBonusWave) ? mSavedData.GetDictionaryValue<int>("waves", "w" + waveIndex, playModeSubSection) : 0;
	}

	public int GetWaveLevel(int waveIndex, string playMode)
	{
		return (!inBonusWave) ? mSavedData.GetDictionaryValue<int>("waves", "w" + waveIndex, playMode) : 0;
	}

	public void SetWaveLevel(int waveIndex, int level)
	{
		string text = playModeSubSection;
		if (GetWaveLevel(waveIndex, text) < level)
		{
			level = Mathf.Clamp(level, 0, 99);
			mSavedData.SetDictionaryValue("waves", "w" + waveIndex, level, text);
			if (waveIndex == 50 && level >= 2 && string.IsNullOrEmpty(text))
			{
				wave50RewardGranted = true;
			}
			if (waveIndex == maxBaseWave && level == 2)
			{
				ApplicationUtilities.MakePlayHavenContentRequest("wave_won_50");
			}
			if (IsHighestWaveCacheForSubSection(text) && waveIndex > mHighestUnlockedWave && level > 0)
			{
				mHighestUnlockedWave = waveIndex;
			}
		}
	}

	private void CalcHighestWave()
	{
		CalcHighestWave(playModeSubSection);
	}

	private void CalcHighestWave(string subSection)
	{
		mHighestUnlockedWave = 1;
		mHighestUnlockedWaveSubSection = subSection;
		mHighestUnlockedWaveCacheValid = true;
		for (int i = 1; i <= 999; i++)
		{
			if (GetWaveLevel(i, subSection) == 0)
			{
				mHighestUnlockedWave = Mathf.Max(1, i - 1);
				return;
			}
		}
		mHighestUnlockedWave = 999;
	}

	private void EnsureHighestWaveMatchesCurrentMode()
	{
		string subSection = playModeSubSection;
		if (!IsHighestWaveCacheForSubSection(subSection))
		{
			CalcHighestWave(subSection);
		}
	}

	private bool IsHighestWaveCacheForSubSection(string subSection)
	{
		return mHighestUnlockedWaveCacheValid && string.Equals(mHighestUnlockedWaveSubSection, subSection, StringComparison.OrdinalIgnoreCase);
	}

	public int GetWaveAttemptCount(int waveIndex)
	{
		return mSavedData.GetDictionaryValue<int>("waves", "count" + waveIndex, playModeSubSection);
	}

	public int GetWaveAttemptCount(int waveIndex, string playMode)
	{
		return mSavedData.GetDictionaryValue<int>("waves", "count" + waveIndex, playMode);
	}

	public void IncrementWaveAttemptCount(int waveIndex)
	{
		mSavedData.SetDictionaryValue("waves", "count" + waveIndex, GetWaveAttemptCount(waveIndex) + 1, playModeSubSection);
	}

	public int GetMPWaveAttemptCount(string mpMission)
	{
		return mSavedData.GetDictionaryValue<int>("multiplayer_waves", "count_" + mpMission, playModeSubSection);
	}

	public void IncrementMPWaveAttemptCount(string mpMission)
	{
		mSavedData.SetDictionaryValue("multiplayer_waves", "count_" + mpMission, GetMPWaveAttemptCount(mpMission) + 1, playModeSubSection);
	}

	public bool IsTutorialDone(string module, string id)
	{
		return mSavedData.GetDictionaryValue<bool>("tutorials", module + "_" + id);
	}

	public void SetTutorialDone(string module, string id)
	{
		mSavedData.SetDictionaryValue("tutorials", module + "_" + id, true);
		if (id.Equals("Store", StringComparison.OrdinalIgnoreCase))
		{
			Singleton<Profile>.Instance.ForceOnboardingStage("OnboardingStep9_StoreMain1");
		}
	}

	public void ClearTutorialDone(string module, string id)
	{
		mSavedData.SetDictionaryValue("tutorials", module + "_" + id, false);
	}

	public List<string> GetAchievementsDisplayed()
	{
		return mSavedData.GetSubNodeValueList("achievementsDisplayed");
	}

	public void SetAchievementsDisplayed(List<string> achievementsDisplayed)
	{
		mSavedData.SetSubNodeValueList("achievementsDisplayed", achievementsDisplayed);
	}

	public void IncNumKillsOfEnemyType(string enemyID)
	{
		switch (enemyID)
		{
		case "Chochinobake":
		case "Chochinobake_alt":
			Singleton<Achievements>.Instance.IncrementAchievement("KillLanterns", 1);
			break;
		case "Harionago":
			Singleton<Achievements>.Instance.IncrementAchievement("KillHarionago", 1);
			break;
		}
	}

	public UpgradesSchema GetUpgradeData(string id)
	{
		if (upgradeData != null && upgradeData.Data != null)
		{
			return Array.Find(upgradeData.Data, (UpgradesSchema s) => string.Equals(id, s.id));
		}
		return null;
	}

	public int GetUpgradeLevel(string id)
	{
		return mSavedData.GetDictionaryValue<int>("upgrades", id);
	}

	public void SetUpgradeLevel(string id, int level)
	{
		level = Mathf.Clamp(level, 0, GetUpgradeData(id).numUpgradeLevels);
		mSavedData.SetDictionaryValue("upgrades", id, level);
		CalculateAttackRating();
		if (id == "SoulCollectionRate")
		{
			float currentUpgradeAmount = Singleton<Profile>.Instance.GetCurrentUpgradeAmount("SoulCollectionRate");
			DecayTimer decayTimer = SingletonSpawningMonoBehaviour<DecaySystem>.Instance.Timers.Find((DecayTimer t) => t.Data.name == "Souls");
			decayTimer.Data.minutesPerTick = currentUpgradeAmount;
		}
	}

	public float GetCurrentUpgradeAmount(string id)
	{
		int upgradeLevel = GetUpgradeLevel(id);
		UpgradesSchema upgradesSchema = GetUpgradeData(id);
		switch (upgradeLevel)
		{
		case 0:
			return upgradesSchema.startingAmount;
		case 1:
			return upgradesSchema.amountLevel1;
		case 2:
			return upgradesSchema.amountLevel2;
		case 3:
			return upgradesSchema.amountLevel3;
		default:
			return upgradesSchema.amountLevel4;
		}
	}

	public bool GetMysteryBoxPurchased()
	{
		return mSavedData.GetValueBool("mysteryBoxPurchased");
	}

	public void SetMysteryBoxPurchased(bool purchased)
	{
		mSavedData.SetValueBool("mysteryBoxPurchased", purchased);
	}

	public void NotifyUniqueIAPPurchase(IAPSchema s)
	{
		if (s.unique)
		{
			List<string> subNodeValueList = activeSavedData.GetSubNodeValueList("specialIAPPurchased");
			subNodeValueList.Add(s.productId);
			activeSavedData.SetSubNodeValueList("specialIAPPurchased", FilterOutDuplicateIDs(subNodeValueList));
			Save();
		}
	}

	public bool IsUniqueIAPItemAlreadyPurchased(IAPSchema s)
	{
		if (s.unique)
		{
			if (activeSavedData.GetSubNodeValueList("specialIAPPurchased").Contains(s.productId))
			{
				return true;
			}
			if (!string.IsNullOrEmpty(s.items))
			{
				string[] array = s.items.Split(',');
				string[] array2 = array;
				string[] array3 = array2;
				foreach (string id in array3)
				{
					if (Singleton<HeroesDatabase>.Instance.Contains(id) && Singleton<Profile>.Instance.GetHeroLevel(id) == 0)
					{
						return false;
					}
				}
			}
		}
		return false;
	}

	public DateTime GetIAPExpireTime(IAPSchema s)
	{
		if (s.hoursToExpire > 0)
		{
			string attrib = "specialIAPExpireTime~" + s.productId;
			string value = activeSavedData.GetValue(attrib);
			DateTime result;
			if (!string.IsNullOrEmpty(value) && DateTime.TryParse(value, out result))
			{
				return result;
			}
		}
		return DateTime.MaxValue;
	}

	public void SetIAPExpireTimeIfNeeded(IAPSchema s)
	{
		if (s.hoursToExpire > 0)
		{
			string attrib = "specialIAPExpireTime~" + s.productId;
			string value = activeSavedData.GetValue(attrib);
			if (string.IsNullOrEmpty(value))
			{
				value = SntpTime.UniversalTime.AddHours(s.hoursToExpire).ToString();
				activeSavedData.SetValue(attrib, value);
				Save();
			}
		}
	}

	public bool HasIAPExpired(IAPSchema s)
	{
		return s.hoursToExpire > 0 && GetIAPExpireTime(s) < SntpTime.UniversalTime;
	}

	public void UpdateIAPTimers()
	{
		if (SingletonSpawningMonoBehaviour<ApplicationUtilities>.Instance.SNTPTime == null || !SingletonSpawningMonoBehaviour<ApplicationUtilities>.Instance.SNTPTime.SNTPSuccessful)
		{
			return;
		}
		foreach (IAPSchema product in SingletonSpawningMonoBehaviour<GluIap>.Instance.Products)
		{
			Singleton<Profile>.Instance.SetIAPExpireTimeIfNeeded(product);
		}
	}

	public void PostLoadSyncing()
	{
		if (waveTypeToPlay == WaveManager.WaveType.Wave_SinglePlayer)
		{
			wave_SinglePlayerGame = ValidateWaveIndex(wave_SinglePlayerGame);
			if (GetWaveLevel(1) == 0)
			{
				SetWaveLevel(1, 1);
			}
		}
		MigrateBonusWaveSequenceProgressIfNeeded();
		MigrateBonusWave15SequenceProgressIfNeeded();
		CalcHighestWave();
		RestoreWaveToBeatFromProgressIfNeeded();
		AwardMissingWave50RewardIfNeeded();
		if (highestUnlockedWave == 50 && GetWaveLevel(50) > 1)
		{
			wave_SinglePlayerGame = 51;
		}
		SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("coins", StringUtils.FormatAmountString(Singleton<Profile>.Instance.coins));
		SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("gems", StringUtils.FormatAmountString(Singleton<Profile>.Instance.gems));
		SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("revivePotion", StringUtils.FormatAmountString(Singleton<Profile>.Instance.GetNumPotions("revivePotion")));
		SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("revivePotion_ZM", StringUtils.FormatAmountString(Singleton<Profile>.Instance.GetNumPotions("revivePotion_ZM")));
		Singleton<Profile>.Instance.souls = Singleton<Profile>.Instance.souls;
		SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("pachinkoBalls", StringUtils.FormatAmountString(Singleton<Profile>.Instance.pachinkoBalls));
		CalculateAttackRating();
		FlurrySession.StartSession();
		UpdateIAPTimers();
		Singleton<Achievements>.Instance.Initialize();
		string value = mSavedData.GetValue("mpShieldTime");
		DateTime result;
		if (DateTime.TryParseExact(value, "O", null, DateTimeStyles.None, out result))
		{
			mMultiplayerShieldExpireTime = result.ToUniversalTime();
		}
	}

	private void MigrateBonusWaveSequenceProgressIfNeeded()
	{
		if (!mSavedData.GetValueBool("bonusWaveSequenceMigrated"))
		{
			mSavedData.SetValueInt("bonusWaveToBeat", 1);
			mSavedData.SetValueInt("wavesSinceLastBonusWave", 0);
			mSavedData.SetValueBool("bonusWaveChoiceUnlocked", false);
			mSavedData.SetValueBool("bonusWaveSequenceMigrated", true);
		}
	}

	private void MigrateBonusWave15SequenceProgressIfNeeded()
	{
		if (!mSavedData.GetValueBool("bonusWave15SequenceMigrated"))
		{
			if (bonusWaveChoiceUnlocked)
			{
				mSavedData.SetValueBool("bonusWaveChoiceUnlocked", false);
				bonusWaveToBeat = 11;
			}
			mSavedData.SetValueBool("bonusWave15SequenceMigrated", true);
		}
	}

	private void RestoreWaveToBeatFromProgressIfNeeded()
	{
		if (!inBonusWave && !inDailyChallenge && !inMultiplayerWave && Singleton<PlayModesManager>.Exists && Singleton<PlayModesManager>.Instance.selectedModeData != null && wave_SinglePlayerGame <= 1 && highestUnlockedWave > 1)
		{
			wave_SinglePlayerGame = highestUnlockedWave;
		}
	}

	private void AwardMissingWave50RewardIfNeeded()
	{
		if (!wave50RewardGranted && GetWaveLevel(50, null) > 1)
		{
			wave50RewardGranted = true;
			LegacyWave50RewardPopupPending = true;
			AddGems(100, "Wave50LegacyReward");
			Save();
		}
	}

	public void StartDecaySystem()
	{
		if (!SingletonSpawningMonoBehaviour<DecaySystem>.Instance.Initialized && SingletonSpawningMonoBehaviour<ApplicationUtilities>.Instance.SNTPTime.SNTPSuccessful)
		{
			DateTime value = sntpTimeStamp;
			TimeSpan timeSpan = SntpTime.UniversalTime.Subtract(value);
			SingletonSpawningMonoBehaviour<DecaySystem>.Instance.Initialize();
			float currentUpgradeAmount = Singleton<Profile>.Instance.GetCurrentUpgradeAmount("SoulCollectionRate");
			DecayTimer decayTimer = SingletonSpawningMonoBehaviour<DecaySystem>.Instance.Timers.Find((DecayTimer t) => t.Data.name == "Souls");
			decayTimer.Data.minutesPerTick = currentUpgradeAmount;
			SingletonSpawningMonoBehaviour<DecaySystem>.Instance.FastForward((uint)timeSpan.TotalSeconds, true);
			UnityEngine.Object.DontDestroyOnLoad(SingletonSpawningMonoBehaviour<DecaySystem>.Instance.gameObject);
		}
	}

	private int ValidateWaveIndex(int index)
	{
		if (index < 1)
		{
			return 1;
		}
		if (index > 999)
		{
			index = 1;
		}
		else if (string.IsNullOrEmpty(Singleton<PlayModesManager>.Instance.selectedModeData.endlessWaves) && string.IsNullOrEmpty(Singleton<PlayModesManager>.Instance.selectedModeData.endlessBonusWaves))
		{
			string item = index.ToString();
			List<string> recordKeys = DataBundleRuntime.Instance.GetRecordKeys(typeof(WaveSchema), Singleton<PlayModesManager>.Instance.selectedModeData.waves.RecordTable, false);
			if (!recordKeys.Contains(item))
			{
				index = 1;
			}
		}
		return index;
	}

	private int ValidateBonusWaveIndex(int index)
	{
		if (index < 1)
		{
			return 1;
		}
		if (DataBundleRuntime.Instance == null || !DataBundleRuntime.Instance.Initialized)
		{
			return index;
		}
		int bonusWaveRecordCount = GetBonusWaveRecordCount();
		if (bonusWaveRecordCount <= 0)
		{
			return 1;
		}
		return (index - 1) % bonusWaveRecordCount + 1;
	}

	private int GetBonusWaveRecordCount()
	{
		if (DataBundleRuntime.Instance == null || !DataBundleRuntime.Instance.Initialized)
		{
			return 0;
		}
		return DataBundleRuntime.Instance.GetRecordTableLength(typeof(WaveSchema), "BonusWaves");
	}

	public static void UpdatePlayMode()
	{
		switch (Singleton<Profile>.Instance.waveTypeToPlay)
		{
		case WaveManager.WaveType.Wave_Multiplayer:
			Singleton<PlayModesManager>.Instance.selectedMode = Singleton<Profile>.Instance.MultiplayerData.MultiplayerGameSessionData.playMode;
			break;
		case WaveManager.WaveType.Wave_DailyChallenge:
			Singleton<PlayModesManager>.Instance.selectedMode = "challenge";
			break;
		default:
			Singleton<PlayModesManager>.Instance.selectedMode = Singleton<Profile>.Instance.singlePlayerMode;
			break;
		}
	}

	private void UpgradeWaveRecycling()
	{
		int num = wave_SinglePlayerGame;
		int valueInt = mSavedData.GetValueInt("waveRecycle");
		if (GetWaveLevel(num) != 0)
		{
			return;
		}
		for (int i = 1; i <= 20; i++)
		{
			if (i < num)
			{
				SetWaveLevel(i, valueInt + 2);
			}
			else if (i == num)
			{
				SetWaveLevel(i, valueInt + 1);
			}
			else if (valueInt > 0)
			{
				SetWaveLevel(i, valueInt + 1);
			}
		}
		if (valueInt > 0)
		{
			mSavedData.SetValueInt("waveRecycle", 0);
			wave_SinglePlayerGame = 21;
		}
	}

	public void UpgradeToExtraWaves()
	{
		int num = highestUnlockedWave;
		if (GetWaveLevel(num) > 1)
		{
			int recordTableLength = DataBundleRuntime.Instance.GetRecordTableLength(typeof(WaveSchema), "Waves");
			if (num + 1 < recordTableLength)
			{
				SetWaveLevel(num + 1, 1);
				wave_SinglePlayerGame = num + 1;
			}
		}
	}

	public string PrintToString()
	{
		using (StringWriter stringWriter = new StringWriter())
		{
			SDFTree.Save(mSavedData.Data, stringWriter);
			return stringWriter.ToString();
		}
	}

	public void ScheduleNotifications()
	{
		if (!Initialized || !PushNotification.IsEnabled())
		{
			return;
		}
		NUF.CancelAllLocalNotification();
		int num = GetMaxSouls() - souls;
		string stringFromStringRef = StringUtils.GetStringFromStringRef("LocalizedStrings", "tapjoy_awarded_gems_button");
		string stringFromStringRef2;
		if (num > 0 && mMinutesPerSoulTick > 0f)
		{
			float currentUpgradeAmount = GetCurrentUpgradeAmount("SoulCollectionRate");
			int b = (int)((float)num * currentUpgradeAmount);
			b = Mathf.Max(1, b);
			stringFromStringRef2 = StringUtils.GetStringFromStringRef("LocalizedStrings", "Notification_SoulJarFull");
			if (!string.IsNullOrEmpty(stringFromStringRef2))
			{
				NUF.ScheduleNotification(b * 60, stringFromStringRef2, stringFromStringRef, "SvZ2_Custom_Notification.aif");
			}
		}
		stringFromStringRef2 = StringUtils.GetStringFromStringRef("LocalizedStrings", "Notification_ComeBack01");
		if (!string.IsNullOrEmpty(stringFromStringRef2))
		{
			NUF.ScheduleNotification(172800, stringFromStringRef2, stringFromStringRef, "SvZ2_Custom_Notification.aif");
		}
		stringFromStringRef2 = StringUtils.GetStringFromStringRef("LocalizedStrings", "Notification_ComeBack02");
		if (!string.IsNullOrEmpty(stringFromStringRef2))
		{
			NUF.ScheduleNotification(432000, stringFromStringRef2, stringFromStringRef, "SvZ2_Custom_Notification.aif");
		}
		if (MultiplayerData == null || MultiplayerData.CollectionStatus == null)
		{
			return;
		}
		int shortestDefenseDuration = MultiplayerData.CollectionStatus.GetShortestDefenseDuration();
		if (shortestDefenseDuration > 0)
		{
			stringFromStringRef2 = StringUtils.GetStringFromStringRef("LocalizedStrings", "Notification_DefenseRunOut");
			if (!string.IsNullOrEmpty(stringFromStringRef2))
			{
				shortestDefenseDuration = Mathf.Max(15, shortestDefenseDuration - 360);
				NUF.ScheduleNotification(shortestDefenseDuration, stringFromStringRef2, stringFromStringRef, "SvZ2_Custom_Notification.aif");
			}
		}
	}

	private static string heroStat(string heroID, string statID)
	{
		return string.Format("{0}.{1}", NormalizeHeroProgressionID(heroID), statID);
	}

	private static string NormalizeHeroProgressionID(string heroID)
	{
		return (!ModeAvailabilityRules.IsZombieExclusiveHeroId(heroID)) ? heroID : "HeroZombie";
	}

	private static string NormalizeSharedAbilityProgressionID(string abilityID)
	{
		return abilityID;
	}

	private int GetZombieModeInitialAbilityLevel(string abilityID, int currentLevel)
	{
		if (!ModeAvailabilityRules.IsZombieSinglePlayerContext() || !Singleton<AbilitiesDatabase>.Exists)
		{
			return currentLevel;
		}
		AbilitySchema abilitySchema = Singleton<AbilitiesDatabase>.Instance[abilityID];
		if (abilitySchema == null || DataBundleRecordKey.IsNullOrEmpty(abilitySchema.exclusiveHero) || !ModeAvailabilityRules.IsBaseZombieHeroId(abilitySchema.exclusiveHero.Key))
		{
			return currentLevel;
		}
		if ((float)GetStoreUnlockProgressHighestWaveForAbility(abilityID) < abilitySchema.levelToUnlock)
		{
			return 0;
		}
		return Mathf.Max(1, currentLevel);
	}

	private static List<string> FilterOutDuplicateIDs(List<string> lst)
	{
		for (int num = lst.Count - 1; num >= 0; num--)
		{
			for (int i = 0; i < num; i++)
			{
				if (lst[num] == lst[i])
				{
					lst.RemoveAt(num);
					break;
				}
			}
		}
		return lst;
	}

	private static List<string> FilterSelectedAbilitiesForHero(List<string> abilities, string heroId)
	{
		if (abilities == null)
		{
			return new List<string>();
		}
		abilities = FilterOutDuplicateIDs(abilities);
		if (string.IsNullOrEmpty(heroId) || !Singleton<HeroesDatabase>.Exists || !Singleton<AbilitiesDatabase>.Exists)
		{
			return abilities;
		}
		abilities.RemoveAll((string abilityId) => !Singleton<AbilitiesDatabase>.Instance.CanHeroUseAbilityForMultiplayer(heroId, abilityId));
		return abilities;
	}

	private void NormalizeSelectedAbilitiesForCurrentMode(List<string> abilities)
	{
		if (abilities == null)
		{
			return;
		}
		if (readyToStartBonusWave)
		{
			NormalizeBonusWaveChoiceAbilities(abilities, false);
		}
		else
		{
			if (!ModeAvailabilityRules.IsZombieSinglePlayerContext() || !ModeAvailabilityRules.IsBaseZombieHeroId(heroID) || !Singleton<AbilitiesDatabase>.Exists)
			{
				return;
			}
			for (int i = 0; i < abilities.Count; i++)
			{
				if (Singleton<AbilitiesDatabase>.Instance.Contains("LifeSteal") && string.Equals(abilities[i], "KatanaSlash", StringComparison.OrdinalIgnoreCase))
				{
					abilities[i] = "LifeSteal";
				}
				else if (Singleton<AbilitiesDatabase>.Instance.Contains("LethargyZM") && string.Equals(abilities[i], "Lethargy", StringComparison.OrdinalIgnoreCase))
				{
					abilities[i] = "LethargyZM";
				}
				else if (Singleton<AbilitiesDatabase>.Instance.Contains("DivineInterventionZM") && string.Equals(abilities[i], "DivineIntervention", StringComparison.OrdinalIgnoreCase))
				{
					abilities[i] = "DivineInterventionZM";
				}
			}
			abilities.RemoveAll((string abilityID) => string.Equals(abilityID, "KatanaSlash", StringComparison.OrdinalIgnoreCase) || string.Equals(abilityID, "SummonLightning", StringComparison.OrdinalIgnoreCase) || string.Equals(abilityID, "DivineIntervention", StringComparison.OrdinalIgnoreCase) || string.Equals(abilityID, "ExplosiveCart", StringComparison.OrdinalIgnoreCase) || string.Equals(abilityID, "SummonTornado", StringComparison.OrdinalIgnoreCase) || string.Equals(abilityID, "GiantWave", StringComparison.OrdinalIgnoreCase));
		}
	}

	private static List<string> FilterSelectedHelpersForCurrentMode(List<string> helpers)
	{
		helpers = FilterOutDuplicateIDs(helpers);
		if (Singleton<Profile>.Exists && (Singleton<Profile>.Instance.readyToStartBonusWave || Singleton<Profile>.Instance.inBonusWave))
		{
			helpers.RemoveAll((string helperID) => string.Equals(helperID, "Mount_Balanced", StringComparison.OrdinalIgnoreCase));
		}
		if (!Singleton<HelpersDatabase>.Exists)
		{
			return helpers;
		}
		string activeHeroID = ((!Singleton<Profile>.Exists) ? string.Empty : Singleton<Profile>.Instance.heroID);
		helpers.RemoveAll((string helperID) => !Singleton<HelpersDatabase>.Instance.IsHelperAvailableForCurrentMode(helperID) || !Singleton<HelpersDatabase>.Instance.IsHelperAllowedForHero(helperID, activeHeroID));
		return helpers;
	}

	private static List<string> FilterSelectedHelpersForMultiplayerDefense(List<string> helpers, string heroID)
	{
		helpers = FilterOutDuplicateIDs(helpers);
		if (!Singleton<HelpersDatabase>.Exists)
		{
			return helpers;
		}
		helpers.RemoveAll((string helperID) => !Singleton<HelpersDatabase>.Instance.IsHelperAvailableForMultiplayer(helperID, heroID));
		return helpers;
	}

	public void SetMultiplayerShieldTime(DateTime time)
	{
		DateTime dateTime = time.ToUniversalTime();
		if (dateTime != mMultiplayerShieldExpireTime)
		{
			mMultiplayerShieldExpireTime = dateTime;
			multiplayerData.UpdateShieldTime();
			mSavedData.SetValue("mpShieldTime", time.ToString("O"));
		}
	}

	public void CheckOnboardingStage(string stageName)
	{
		if (onboardingStage < onboardingEvents.Length && !saveData.GetValueBool(stageName))
		{
			string text = onboardingEvents[onboardingStage];
			if (text == stageName)
			{
				Singleton<Analytics>.Instance.LogEvent(stageName);
				onboardingStage++;
				saveData.SetValueBool(stageName, true);
				Singleton<Profile>.Instance.Save();
			}
		}
	}

	public void ForceOnboardingStage(string stageName)
	{
		if (onboardingStage >= onboardingEvents.Length || saveData.GetValueBool(stageName))
		{
			return;
		}
		for (int i = 0; i < onboardingEvents.Length; i++)
		{
			if (onboardingEvents[i] == stageName)
			{
				Singleton<Analytics>.Instance.LogEvent(stageName);
				Singleton<Analytics>.Instance.KontagentEvent(stageName, "Tutorial_step_completed", onboardingStage, 0);
				if (onboardingStage <= i)
				{
					onboardingStage = i + 1;
				}
				saveData.SetValueBool(stageName, true);
				Singleton<Profile>.Instance.Save();
				break;
			}
		}
	}

	public bool IsOnboardingStageComplete(string stageName)
	{
		return saveData.GetValueBool(stageName);
	}

	public bool UnlockedDailyChallenge()
	{
		return classicModeHighestUnlockedWave >= 11;
	}

	public bool JustUnlockedDailyChallenge()
	{
		return classicModeHighestUnlockedWave == 11;
	}

	public bool JustUnlockedZombieMode()
	{
		return classicModeHighestUnlockedWave == 11;
	}

	public bool JustUnlockedCoinGemExchange()
	{
		if (!Singleton<PlayStatistics>.Exists || Singleton<PlayStatistics>.Instance.data == null || Singleton<PlayStatistics>.Instance.data.waveTypePlayed != WaveManager.WaveType.Wave_SinglePlayer || !Singleton<PlayStatistics>.Instance.data.victory || Singleton<PlayStatistics>.Instance.data.wavePlayed != 50 || GetWaveLevel(50) != 2)
		{
			return false;
		}
		string text = playModeSubSection;
		return IsCoinGemExchangeUnlockSubSection(text) && !IsCoinGemExchangeUnlockedInOtherSubSection(text);
	}

	public bool UnlockedCoinGemExchange()
	{
		return IsCoinGemExchangeUnlockedInSubSection(null) || IsCoinGemExchangeUnlockedInSubSection(GetZombieModeStoreSubSection());
	}

	private bool IsCoinGemExchangeUnlockSubSection(string subSection)
	{
		return string.IsNullOrEmpty(subSection) || string.Equals(subSection, GetZombieModeStoreSubSection(), StringComparison.OrdinalIgnoreCase);
	}

	private bool IsCoinGemExchangeUnlockedInSubSection(string subSection)
	{
		return GetWaveLevel(50, subSection) > 1;
	}

	private bool IsCoinGemExchangeUnlockedInOtherSubSection(string currentSubSection)
	{
		if (!IsCoinGemExchangeUnlockSubSection(currentSubSection))
		{
			return UnlockedCoinGemExchange();
		}
		if (string.Equals(currentSubSection, GetZombieModeStoreSubSection(), StringComparison.OrdinalIgnoreCase))
		{
			return IsCoinGemExchangeUnlockedInSubSection(null);
		}
		return IsCoinGemExchangeUnlockedInSubSection(GetZombieModeStoreSubSection());
	}

	public bool CanUseCoinGemExchange()
	{
		return UnlockedCoinGemExchange() && RemainingCoinGemExchangesToday > 0;
	}

	public void RegisterCoinGemExchangeUse()
	{
		RefreshCoinGemExchangeDailyState();
		coinGemExchangeLastDate = CurrentTime.Date;
		coinGemExchangeUsesToday++;
	}

	private void RefreshCoinGemExchangeDailyState()
	{
		DateTime date = CurrentTime.Date;
		if (!coinGemExchangeLastDate.HasValue || coinGemExchangeLastDate.Value.Date != date)
		{
			coinGemExchangeLastDate = date;
			coinGemExchangeUsesToday = 0;
		}
	}

	public SDFTreeSaveProvider gameSaveData()
	{
		return mSavedData;
	}

	public void syncCloudDataToLocal(SDFTreeSaveProvider _cloudSaveData)
	{
	}
}
