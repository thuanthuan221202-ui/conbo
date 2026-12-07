using System.Collections.Generic;
using UnityEngine;

public class EnemyLeadership : Leadership
{
	public enum EPositionPriority
	{
		kAttackEnemyHero = 0,
		kDefendGate = 1,
		kAttackGate = 2,
		kAttackWithHelpers = 3,
		kRecover = 4
	}

	public class SpawnGroup
	{
		public List<int> unitsToSpawn = new List<int>();

		public bool spawnBoss;

		public bool levelUp;

		public float leadershipCost;
	}

	private const float kLegendaryStrikeCycleTime = 3f;

	private const int kMaxLegendaryStrikeUses = 5;

	private float mPositionPriorityAdjustTimer;

	private EPositionPriority mPositionPriority;

	private Character mFurthestEnemy;

	private Character mFurthestHelper;

	private int mMoveDir;

	private float[] mAbilityCooldown;

	private float[] mMaxAbilityCooldown;

	private int mAbilityCount;

	private int mAbilityToUse;

	private float[] mHelperCooldown;

	private string mSpecialBossName;

	private Character mBossCharacter;

	private bool mNoOffense;

	private float mNoOffenseTimer;

	private float mDesiredPositionOffset;

	private float mMaxPositionOffset;

	private float mMinPositionOffset;

	private float mPositionBuffer;

	private float mAbilityCooldownFactor;

	private List<SpawnGroup> mSpawnList;

	private List<int> mCurrentSpawnGroup;

	private int mTotalSpawnCount;

	private int mUnitsKilled;

	private int mSpawnGroupIndex;

	private bool mLevelingUp;

	private float mSpawnDelay;

	private bool mDelayingGroup;

	private bool mAllowHelperSpawning = true;

	private class CustomReinforcement
	{
		public string id;
		public HelperSchema helper;
		public float cost;
		public float readyAt;
	}

	private readonly List<CustomReinforcement> mCustomReinforcements = new List<CustomReinforcement>();
	private readonly List<CustomReinforcement> mAffordableReinforcements = new List<CustomReinforcement>();
	private float mNextCustomReinforcementTime;

	private bool mUsedEnemyActiveCharm;

	private float mEnemyActiveCharmDelay = 3f;

	private float mLegendaryStrikeAccumulatedDamage;

	private float mLegendaryStrikeDamageThreshold;

	private float mLegendaryStrikeDecayRate;

	private float mLegendaryStrikeCycleTimer;

	private int mLegendaryStrikeIndex;

	private int mLegendaryStrikeUses;

	private static float sCustomEnemyLSDamage;

	private static float sCustomEnemyLSCooldown;

	private bool LegendaryStrikeAvailable
	{
		get
		{
			bool unlimited = CustomWaveConfig.IsCustomWaveActive && CustomWaveConfig.EnableEnemyLegendaryStrike;
			return (unlimited || mLegendaryStrikeUses < 5) && mLegendaryStrikeAccumulatedDamage >= mLegendaryStrikeDamageThreshold;
		}
	}

	private static bool IsEnemyLegendaryStrikeEnabled()
	{
		if (!Singleton<Profile>.Exists)
		{
			return false;
		}
		if (Singleton<Profile>.Instance.inVSMultiplayerWave && Singleton<PlayModesManager>.Instance.Attacking)
		{
			return true;
		}
		return CustomWaveConfig.IsCustomWaveActive && CustomWaveConfig.EnableEnemyLegendaryStrike;
	}

	public static void ResetCustomEnemyLegendaryStrike()
	{
		sCustomEnemyLSDamage = 0f;
		sCustomEnemyLSCooldown = 0f;
	}

	public static void UpdateStandaloneCustomLegendaryStrike(float deltaTime)
	{
		if (!CustomWaveConfig.IsCustomWaveActive || !CustomWaveConfig.EnableEnemyLegendaryStrike || WeakGlobalMonoBehavior<InGameImpl>.Instance == null || WeakGlobalMonoBehavior<InGameImpl>.Instance.gameOver)
		{
			return;
		}
		if (WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(1) is EnemyLeadership)
		{
			return;
		}
		if (sCustomEnemyLSCooldown > 0f)
		{
			sCustomEnemyLSCooldown = Mathf.Max(0f, sCustomEnemyLSCooldown - deltaTime);
		}
		float threshold = Mathf.Max(1f, SingletonSpawningMonoBehaviour<DesignerVariables>.Instance.GetVariable("LegendaryStrikeAccumDamage", 1f));
		if (sCustomEnemyLSDamage >= threshold && sCustomEnemyLSCooldown <= 0f)
		{
			if (WeakGlobalMonoBehavior<BannerManager>.Instance != null)
			{
				WeakGlobalMonoBehavior<BannerManager>.Instance.OpenBanner(new LSTriggerBanner(3f));
			}
			int randIdx = UnityEngine.Random.Range(0, PlayerWaveEventData.LegendaryStrikeID.Length);
			Hero.DoLegendaryStrike(PlayerWaveEventData.LegendaryStrikeID[randIdx], 1);
			sCustomEnemyLSDamage = 0f;
			sCustomEnemyLSCooldown = 6f;
		}
	}

	public EnemyLeadership(int playerIndex)
	{
		mOwnerId = playerIndex;
		mAllowHelperSpawning = !CustomWaveConfig.IsCustomWaveActive;
		mIsLeftToRightGameplay = Singleton<PlayModesManager>.Instance.gameDirection == PlayModesManager.GameDirection.RightToLeft;
		string oppHeroId = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.heroId;
		if (ModeAvailabilityRules.IsBonusWaveHeroId(oppHeroId)) oppHeroId = "HeroBalanced";
		mLeadershipData = DataBundleUtils.InitializeRecord<LeadershipSchema>(new DataBundleRecordKey(Leadership.UdamanTable, oppHeroId));
		mMaxLevel = mLeadershipData.maxLevel;
		SetLeadershipLevel(Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.leadershipLevel);
		if (mAllowHelperSpawning)
		{
			string[] selectedHelperIDs = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.GetSelectedHelperIDs();
			string[] array = selectedHelperIDs;
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!string.IsNullOrEmpty(text))
				{
					HelperTypeData item = LoadHelperData(text);
					mHelperTypes.Add(item);
				}
			}
			ApplySelectedHelperLeadershipCostBuffs();
		}
		string[] array3 = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.abilityIdList.ToArray();
		mResources = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.bannersCollected * 10;
		mResourcesSpentOnHelpers = 0f;
		mResourcesSpentOnUpgrades = 0f;
		mAbilityCooldownFactor = 1f;
		if (Singleton<Profile>.Instance.MultiplayerData.TweakValues != null)
		{
			mResources += Singleton<Profile>.Instance.MultiplayerData.TweakValues.startingLeadership;
			mAbilityCooldownFactor *= Singleton<Profile>.Instance.MultiplayerData.TweakValues.heroAbilityFrequency;
		}
		if (CustomWaveConfig.IsCustomWaveActive && WeakGlobalMonoBehavior<InGameImpl>.Exists && WeakGlobalMonoBehavior<InGameImpl>.Instance != null && WeakGlobalMonoBehavior<InGameImpl>.Instance.HasEnemyMagicCharm())
		{
			CharmSchema magicCharm = Singleton<CharmsDatabase>.Instance[WeakGlobalMonoBehavior<InGameImpl>.Instance.activeEnemyCharm];
			if (magicCharm != null && magicCharm.abilityCooldownReduction > 0f)
			{
				mAbilityCooldownFactor *= 1f / Mathf.Clamp(1f - magicCharm.abilityCooldownReduction * 0.01f, 0.25f, 1f);
			}
		}
		mLegendaryStrikeDamageThreshold = Mathf.Max(1f, SingletonSpawningMonoBehaviour<DesignerVariables>.Instance.GetVariable("LegendaryStrikeAccumDamage", 1f));
		mLegendaryStrikeDecayRate = SingletonSpawningMonoBehaviour<DesignerVariables>.Instance.GetVariable("LegendaryStrikeDamageDecayRate", HUDLegendaryStrike.sDecayRate);
		mLegendaryStrikeAccumulatedDamage = 0f;
		mLegendaryStrikeCycleTimer = 0f;
		mLegendaryStrikeIndex = 0;
		mLegendaryStrikeUses = 0;
		mAbilityCooldown = new float[MultiplayerProfileLoadout.kMaxAbilities];
		mMaxAbilityCooldown = new float[MultiplayerProfileLoadout.kMaxAbilities];
		mAbilityCount = 0;
		mAbilityToUse = -1;
		for (int j = 0; j < array3.Length; j++)
		{
			string text2 = array3[j];
			if (!string.IsNullOrEmpty(text2))
			{
				AbilitySchema schema = Singleton<AbilitiesDatabase>.Instance.GetSchema(text2);
				if (schema != null)
				{
					mMaxAbilityCooldown[j] = schema.cooldown;
					if (CustomWaveConfig.IsCustomWaveActive)
					{
						mAbilityCooldown[j] = schema.cooldown * Random.Range(0.55f, 0.85f);
					}
					mAbilityCount++;
					continue;
				}
				break;
			}
			break;
		}
		int num = (Singleton<Profile>.Instance.MultiplayerData.MultiplayerGameSessionData != null) ? Singleton<Profile>.Instance.MultiplayerData.MultiplayerGameSessionData.defensiveBuffs[0] : 0;
		string text3 = string.Empty;
		if (Singleton<PlayModesManager>.Instance.Attacking)
		{
			text3 = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.heroId;
		}
		else if (Singleton<Profile>.Instance.MultiplayerData.LocalPlayerLoadout != null)
		{
			text3 = Singleton<Profile>.Instance.MultiplayerData.LocalPlayerLoadout.heroId;
		}
		if (string.IsNullOrEmpty(text3))
		{
			text3 = Singleton<Profile>.Instance.SelectedDefendHero;
		}
		mSpecialBossName = WaveManager.SpecialBossName(num, text3);
		mNoOffenseTimer = -1f;
		if (mSpecialBossName != string.Empty)
		{
			Singleton<EnemiesDatabase>.Instance.LoadInGameData(mSpecialBossName);
			mNoOffense = true;
		}
		if (Singleton<PlayModesManager>.Instance.Attacking || CustomWaveConfig.IsCustomReverseActive)
		{
			mNoOffenseTimer = 120f;
		}
		BuildSpawnList();
		if (CustomWaveConfig.HasEnemyCombatHero)
		{
			LoadCustomReinforcements();
		}
	}

	private void LoadCustomReinforcements()
	{
		EnemiesDatabase enemies = Singleton<EnemiesDatabase>.Instance;
		HelpersDatabase helpers = Singleton<HelpersDatabase>.Instance;
		foreach (KeyValuePair<string, int> selection in CustomWaveConfig.EnemyCounts)
		{
			EnemySchema enemy = selection.Value > 0 ? enemies[selection.Key] : null;
			if (enemy == null)
			{
				continue;
			}
			HelperSchema helper = !string.IsNullOrEmpty(enemy.enemyAllyId)
				? helpers.GetAnyMode(enemy.enemyAllyId)
				: helpers.GetAnyMode("MonsterAlly_" + selection.Key) ?? helpers.GetAnyMode(selection.Key);
			if (helper != null && helper.resourcesCost > 0f)
			{
				mCustomReinforcements.Add(new CustomReinforcement { id = selection.Key, helper = helper });
			}
		}
	}

	private void UpdateCustomReinforcementCosts(InGameImpl game, CharactersManager characters)
	{
		CharmSchema command = game.HasEnemyCommandCharm() ? Singleton<CharmsDatabase>.Instance[game.activeEnemyCharm] : null;
		foreach (CustomReinforcement option in mCustomReinforcements)
		{
			option.cost = option.helper.resourcesCost;
			if (command != null)
			{
				option.cost = Mathf.Max(3f, option.cost - command.leadershipReduction);
			}
		}
		HelpersDatabase helpers = Singleton<HelpersDatabase>.Instance;
		Profile profile = Singleton<Profile>.Instance;
		foreach (Character ally in characters.GetPlayerCharacters(mOwnerId))
		{
			if (ally.health <= 0f || !ally.isActive || ally.charData == null)
			{
				continue;
			}
			string helperId = string.IsNullOrEmpty(ally.charData.enemyAllyId) ? ally.charData.id : ally.charData.enemyAllyId;
			HelperSchema source = helpers.GetAnyMode(helperId);
			if (source == null || source.Levels == null || source.Levels.Length == 0)
			{
				continue;
			}
			HelperLevelSchema level = source.GetLevel(Mathf.Max(1, profile.GetHelperLevel(source.id)));
			BuffSchema buff = level != null ? level.buffSchema : null;
			if (buff == null || buff.leadershipCostModifier == 0)
			{
				continue;
			}
			foreach (CustomReinforcement option in mCustomReinforcements)
			{
				if (option.helper != source && buff.CanBuff(option.helper))
				{
					option.cost += buff.leadershipCostModifier;
				}
			}
		}
	}

	private void UpdateCustomReinforcements()
	{
		WaveManager wave = WeakGlobalInstance<WaveManager>.Instance;
		if (wave == null || mCustomReinforcements.Count == 0 || Time.time < mNextCustomReinforcementTime ||
			WeakGlobalMonoBehavior<InGameImpl>.Instance.gameOver)
		{
			return;
		}
		mNextCustomReinforcementTime = Time.time + Random.Range(CustomWaveConfig.SpawnDelayMin, CustomWaveConfig.SpawnDelayMax);
		mAffordableReinforcements.Clear();
		CharactersManager characters = WeakGlobalInstance<CharactersManager>.Instance;
		UpdateCustomReinforcementCosts(WeakGlobalMonoBehavior<InGameImpl>.Instance, characters);
		bool needsLeadershipUpgrade = false;
		// Leave one slot for the scripted wave so paid units cannot hold it up.
		bool hasRoom = characters.enemiesCount < 9;
		foreach (CustomReinforcement option in mCustomReinforcements)
		{
			option.cost = Mathf.Max(1f, option.cost);
			needsLeadershipUpgrade |= option.cost > mMaxResources;
			if (option.cost > 0f && option.readyAt <= Time.time && option.cost <= mResources && (hasRoom || option.id == CustomWaveConfig.EnemyMountId))
			{
				mAffordableReinforcements.Add(option);
			}
		}
		if (needsLeadershipUpgrade && mResources >= mMaxResources && isUpgradable)
		{
			LevelUp();
			return;
		}
		while (mAffordableReinforcements.Count > 0)
		{
			int index = Random.Range(0, mAffordableReinforcements.Count);
			CustomReinforcement option = mAffordableReinforcements[index];
			mAffordableReinforcements.RemoveAt(index);
			bool spawned = option.id == CustomWaveConfig.EnemyMountId
				? wave.TrySendPaidEnemyMount()
				: wave.SpawnCustomReinforcement(option.id);
			if (spawned)
			{
				resources -= option.cost;
				mResourcesSpentOnHelpers += option.cost;
				option.readyAt = Time.time + option.helper.cooldownTimer;
				return;
			}
		}
	}

	private static bool IsSelfCastAbility(AbilitySchema schema)
	{
		return schema != null && schema.AIMinRange <= 0f && schema.AIMaxRange <= 0f;
	}

	public override void Update()
	{
		base.Update();
		if (!mAllowHelperSpawning && (base.hero == null || base.hero.health <= 0f))
		{
			return;
		}
		if (CustomWaveConfig.IsCustomWaveActive)
		{
			UpdateCustomReinforcements();
		}
		UpdateLegendaryStrike(Time.deltaTime);
		if (base.hero != null && base.hero.health == 0f && !Singleton<PlayModesManager>.Instance.Attacking && !CustomWaveConfig.IsCustomReverseActive)
		{
			base.resources += Time.deltaTime * mIncreaseRate * 3f;
		}
		if (mNoOffense && mBossCharacter != null && mBossCharacter.health <= 0f)
		{
			mNoOffense = false;
		}
		mNoOffenseTimer -= Time.deltaTime;
		Hero hero = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetHero(1 - mOwnerId);
		for (int i = 0; i < mHelperTypes.Count; i++)
		{
			mHelperCooldown[i] += Time.deltaTime;
		}
		if (mAllowHelperSpawning && mLevelingUp)
		{
			if (base.isUpgradable)
			{
				LevelUp();
				mLevelingUp = false;
			}
			else if (mLevel == mMaxLevel)
			{
				mLevelingUp = false;
			}
			else if ((Singleton<PlayModesManager>.Instance.Attacking || CustomWaveConfig.IsCustomReverseActive) && hero != null && hero.health > 0f)
			{
				int num = 0;
				foreach (Character playerCharacter in WeakGlobalInstance<CharactersManager>.Instance.GetPlayerCharacters(mOwnerId))
				{
					if (playerCharacter.health > 0f && playerCharacter.position.z < hero.position.z && !playerCharacter.isBase)
					{
						num++;
					}
				}
				float enemyAdvancePct = (mFurthestEnemy != null) ? GetEnemyAdvancePct() : 0f;
				if ((enemyAdvancePct > 0.5f && num == 0) || (enemyAdvancePct > 0.9f && num < 3))
				{
					mLevelingUp = false;
					MaybeSpawnBoss();
				}
			}
		}
		else if (mAllowHelperSpawning && mSpawnGroupIndex < mSpawnList.Count)
		{
			mSpawnDelay -= Time.deltaTime;
			if (mDelayingGroup && (Singleton<PlayModesManager>.Instance.Attacking || CustomWaveConfig.IsCustomReverseActive || mResources >= mSpawnList[mSpawnGroupIndex].leadershipCost || mResources == mMaxResources))
			{
				mDelayingGroup = false;
			}
			if (mSpawnDelay <= 0f && !mDelayingGroup)
			{
				int num2 = 0;
				int num3 = mCurrentSpawnGroup[num2];
				bool flag = true;
				while (num2 < mCurrentSpawnGroup.Count)
				{
					if (mHelperCooldown[num3] < mHelperTypes[num3].data.totalCooldown)
					{
						num2++;
						if (num2 < mCurrentSpawnGroup.Count)
						{
							num3 = mCurrentSpawnGroup[num2];
						}
						continue;
					}
					bool uniqueLimited;
					if (IsAvailable(num3, out uniqueLimited))
					{
						break;
					}
					flag = false;
					int num4 = num3;
					if (uniqueLimited || mHelperTypes[num3].data.leadershipCost.leadership > mMaxResources || mHelperTypes[num3].data.isMount)
					{
						do
						{
							if (--num3 < 0)
							{
								num3 = mHelperTypes.Count - 1;
							}
							if (num3 >= 0 && num3 < mHelperTypes.Count && IsAvailable(num3, out uniqueLimited))
							{
								flag = true;
								break;
							}
						}
						while (num3 != num4);
					}
					if (num3 == num4 && !flag && mLevel < mMaxLevel)
					{
						mLevelingUp = true;
					}
					break;
				}
				if (num2 >= mCurrentSpawnGroup.Count)
				{
					flag = false;
				}
				if (flag)
				{
					Character character = Spawn(num3);
					if (character != null)
					{
						mHelperCooldown[num3] = 0f;
						mCurrentSpawnGroup.RemoveAt(num2);
						mSpawnDelay = Random.Range(0.15f, 0.5f);
						if (mCurrentSpawnGroup.Count == 0)
						{
							if (mSpawnGroupIndex < mSpawnList.Count - 1 || (!Singleton<PlayModesManager>.Instance.Attacking && !CustomWaveConfig.IsCustomReverseActive))
							{
								mSpawnGroupIndex++;
							}
							if (mSpawnGroupIndex < mSpawnList.Count)
							{
								BeginSpawnGroup(mSpawnGroupIndex);
								mLevelingUp = mSpawnList[mSpawnGroupIndex].levelUp && mLevel < mMaxLevel;
								if (mSpawnList[mSpawnGroupIndex].spawnBoss)
								{
									MaybeSpawnBoss();
								}
							}
						}
					}
				}
			}
		}
		else if (!CustomWaveConfig.IsCustomWaveActive)
		{
			CheckForLivingEnemies();
		}
		if (base.hero == null || base.hero.health <= 0f)
		{
			return;
		}
		mPositionPriorityAdjustTimer -= Time.deltaTime;
		if (mPositionPriorityAdjustTimer <= 0f)
		{
			UpdatePositionPriorities();
		}
		float z = base.hero.transform.position.z;
		float num5 = z;
		float num6 = z + 1f;
		float num7 = z - 1f;
		switch (mPositionPriority)
		{
		case EPositionPriority.kAttackWithHelpers:
			num5 = (hero != null) ? hero.transform.position.z : z;
			if (mAbilityToUse < 0)
			{
				if (mFurthestHelper != null)
				{
					num5 = Mathf.Clamp(num5, mFurthestHelper.transform.position.z - 3f, mFurthestHelper.transform.position.z + 3f);
				}
				else if (!CustomWaveConfig.IsCustomWaveActive || CustomWaveConfig.IsCustomReverseActive)
				{
					num5 = GetGateDefendPosition();
				}
				else if (mFurthestEnemy != null)
				{
					num5 = mFurthestEnemy.transform.position.z;
				}
			}
			break;
		case EPositionPriority.kAttackEnemyHero:
			num5 = (hero != null) ? hero.transform.position.z : ((mFurthestEnemy != null) ? mFurthestEnemy.transform.position.z : z);
			break;
		case EPositionPriority.kDefendGate:
			num5 = GetGateDefendPosition();
			break;
		case EPositionPriority.kAttackGate:
		{
			Gate gate = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetGate(1 - mOwnerId);
			if (gate != null)
			{
				num5 = gate.transform.position.z;
			}
			break;
		}
		case EPositionPriority.kRecover:
			if (mFurthestEnemy != null)
			{
				num5 = mFurthestEnemy.transform.position.z;
			}
			break;
		}
		if (base.hero.LeftToRight)
		{
			if (mNoOffense || mNoOffenseTimer > 0f)
			{
				float num8 = base.helperSpawnArea.transform.position.z + 15f;
				if (hero != null && hero.transform.position.z - 2f * hero.bowAttackRange < num8)
				{
					num8 = hero.transform.position.z;
				}
				num5 = Mathf.Min(num5, num8);
			}
			num7 = num5 - mMaxPositionOffset;
			num6 = num5 - mMinPositionOffset;
		}
		else
		{
			if (mNoOffense || mNoOffenseTimer > 0f)
			{
				float num9 = base.helperSpawnArea.transform.position.z - 15f;
				if (hero != null && hero.transform.position.z + 2f * hero.bowAttackRange > num9)
				{
					num9 = hero.transform.position.z;
				}
				num5 = Mathf.Max(num5, num9);
			}
			num6 = num5 + mMaxPositionOffset;
			num7 = num5 + mMinPositionOffset;
		}
		num7 = Mathf.Clamp(num7, base.hero.controller.constraintLeft, base.hero.controller.constraintRight);
		num6 = Mathf.Clamp(num6, base.hero.controller.constraintLeft, base.hero.controller.constraintRight);
		bool flag2 = z < base.hero.controller.constraintRight - 0.01f;
		bool flag3 = z > base.hero.controller.constraintLeft + 0.01f;
		if ((num7 > z || (mMoveDir == 1 && num7 > z - mPositionBuffer)) && flag2)
		{
			if (base.hero.isEffectivelyIdle)
			{
				base.hero.onMoveRight();
			}
			mMoveDir = 1;
		}
		else if ((num6 < z || (mMoveDir == -1 && num6 < z + mPositionBuffer)) && flag3)
		{
			if (base.hero.isEffectivelyIdle)
			{
				base.hero.onMoveLeft();
			}
			mMoveDir = -1;
		}
		else
		{
			base.hero.onDontMove();
			mMoveDir = 0;
		}
		TryUseLegendaryStrike();
		if (mAbilityToUse >= 0 && mMoveDir == 0 && mPositionPriority != EPositionPriority.kRecover && !base.hero.isInKnockback && base.hero.canMove && base.hero.isEffectivelyIdle)
		{
			string text = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.abilityIdList[mAbilityToUse];
			AbilitySchema schema = Singleton<AbilitiesDatabase>.Instance.GetSchema(text);
			bool flag4 = IsSelfCastAbility(schema);
			float num10 = 0f;
			if (mFurthestEnemy != null)
			{
				num10 = Mathf.Abs(mFurthestEnemy.transform.position.z - base.hero.transform.position.z);
			}
			if ((flag4 || (mFurthestEnemy != null && num10 < mMaxPositionOffset && num10 > mMinPositionOffset)) && base.hero.DoAbility(text))
			{
				mAbilityCooldown[mAbilityToUse] = 0f;
				mAbilityToUse = -1;
			}
		}
		TryActivateEnemyActiveCharm();
		for (int j = 0; j < mAbilityCount; j++)
		{
			mAbilityCooldown[j] += Time.deltaTime * mAbilityCooldownFactor;
		}
	}

	private void TryActivateEnemyActiveCharm()
	{
		if (mUsedEnemyActiveCharm || !CustomWaveConfig.IsCustomWaveActive || string.IsNullOrEmpty(CustomWaveConfig.EnemyCharm) || !Singleton<CharmsDatabase>.Exists)
		{
			return;
		}
		if (mEnemyActiveCharmDelay > 0f)
		{
			mEnemyActiveCharmDelay -= Time.deltaTime;
			return;
		}
		CharmSchema charm = Singleton<CharmsDatabase>.Instance[CustomWaveConfig.EnemyCharm];
		if (charm == null || DataBundleRecordKey.IsNullOrEmpty(charm.abilityToActivate))
		{
			mUsedEnemyActiveCharm = true;
			return;
		}
		string abilityName = DataBundleRuntime.RecordKey(charm.abilityToActivate.Key.ToString());
		if (string.IsNullOrEmpty(abilityName))
		{
			mUsedEnemyActiveCharm = true;
			return;
		}
		bool shouldTrigger = false;
		float enemyDist = (mFurthestEnemy != null) ? Mathf.Abs(mFurthestEnemy.transform.position.z - base.hero.transform.position.z) : 999f;
		if (string.Equals(charm.id, "friendship", System.StringComparison.OrdinalIgnoreCase))
		{
			shouldTrigger = true;
		}
		else if (string.Equals(charm.id, "Invincibility", System.StringComparison.OrdinalIgnoreCase))
		{
			shouldTrigger = base.hero.health < base.hero.maxHealth * 0.72f && enemyDist < 6f;
		}
		else if (string.Equals(charm.id, "Destruction", System.StringComparison.OrdinalIgnoreCase))
		{
			shouldTrigger = enemyDist < 5f;
		}
		else if (string.Equals(charm.id, "TagTeam", System.StringComparison.OrdinalIgnoreCase))
		{
			shouldTrigger = enemyDist < 8f || base.hero.health < base.hero.maxHealth * 0.75f;
		}
		if (shouldTrigger && base.hero.DoAbility(abilityName))
		{
			mUsedEnemyActiveCharm = true;
		}
	}

	public void AccumulateLegendaryStrikeDamage(float damage)
	{
		if (damage > 0f)
		{
			mLegendaryStrikeAccumulatedDamage += damage;
		}
	}

	public static void TryAccumulateLegendaryStrikeDamage(Character attacker, float damage)
	{
		if (damage <= 0f || attacker == null || WeakGlobalMonoBehavior<InGameImpl>.Instance == null || !IsEnemyLegendaryStrikeEnabled())
		{
			return;
		}
		bool isCustomEnemyLS = CustomWaveConfig.IsCustomWaveActive && CustomWaveConfig.EnableEnemyLegendaryStrike;
		Hero hero = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetHero(1);
		bool validAttacker = (attacker == hero) || (isCustomEnemyLS && attacker.ownerId == 1);
		if (!validAttacker)
		{
			return;
		}
		EnemyLeadership enemyLeadership = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(1) as EnemyLeadership;
		if (enemyLeadership != null)
		{
			enemyLeadership.AccumulateLegendaryStrikeDamage(damage);
		}
		else if (isCustomEnemyLS)
		{
			sCustomEnemyLSDamage += damage;
		}
	}

	private void UpdateLegendaryStrike(float deltaTime)
	{
		if (IsEnemyLegendaryStrikeEnabled())
		{
			mLegendaryStrikeCycleTimer += deltaTime;
			while (mLegendaryStrikeCycleTimer >= 3f)
			{
				mLegendaryStrikeCycleTimer -= 3f;
				mLegendaryStrikeIndex = (mLegendaryStrikeIndex + 1) % PlayerWaveEventData.LegendaryStrikeID.Length;
			}
			float num = mLegendaryStrikeAccumulatedDamage / mLegendaryStrikeDamageThreshold;
			if (num > 1f)
			{
				num = Mathf.Max(1f, num - mLegendaryStrikeDecayRate * deltaTime);
			}
			else if (num > 0f)
			{
				float a = Mathf.Floor(Mathf.Clamp01(num) * 4f) / 4f;
				num = Mathf.Max(a, num - mLegendaryStrikeDecayRate * deltaTime);
			}
			mLegendaryStrikeAccumulatedDamage = num * mLegendaryStrikeDamageThreshold;
		}
	}

	private void TryUseLegendaryStrike()
	{
		if (!IsEnemyLegendaryStrikeEnabled() || !LegendaryStrikeAvailable || WeakGlobalMonoBehavior<InGameImpl>.Instance.gameOver || mLegendaryStrikeAccumulatedDamage < mLegendaryStrikeDamageThreshold)
		{
			return;
		}
		bool isCustomEnemyLS = CustomWaveConfig.IsCustomWaveActive && CustomWaveConfig.EnableEnemyLegendaryStrike;
		if (!isCustomEnemyLS && (base.hero == null || base.hero.health <= 0f || base.hero.isInKnockback))
		{
			return;
		}
		if (WeakGlobalMonoBehavior<BannerManager>.Instance != null)
		{
			WeakGlobalMonoBehavior<BannerManager>.Instance.OpenBanner(new LSTriggerBanner(3f));
		}
		int strikeIndex = isCustomEnemyLS ? UnityEngine.Random.Range(0, PlayerWaveEventData.LegendaryStrikeID.Length) : mLegendaryStrikeIndex;
		Hero.DoLegendaryStrike(PlayerWaveEventData.LegendaryStrikeID[strikeIndex], mOwnerId);
		mLegendaryStrikeUses++;
		mLegendaryStrikeAccumulatedDamage = 0f;
	}

	private void CheckForLivingEnemies()
	{
		bool flag = false;
		foreach (Character playerCharacter in WeakGlobalInstance<CharactersManager>.Instance.GetPlayerCharacters(mOwnerId))
		{
			if (playerCharacter.health > 0f && !playerCharacter.isMount)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			mUnitsKilled = mTotalSpawnCount;
		}
	}

	private void MaybeSpawnBoss()
	{
		if (!string.IsNullOrEmpty(mSpecialBossName))
		{
			string text = mSpecialBossName;
			HelperTypeData data = new HelperTypeData(text, 1, true);
			mBossCharacter = SpawnHelper(data, mHelperSpawnArea.size.x, mHelperSpawnArea.transform.position);
			mSpecialBossName = string.Empty;
			if (mBossCharacter != null)
			{
				WeakGlobalMonoBehavior<BannerManager>.Instance.OpenBanner(new BannerBoss(3f, text));
				mBossCharacter.BlocksHeroMovement = SingletonSpawningMonoBehaviour<DesignerVariables>.Instance.GetVariable("BossBlockMovement", true);
			}
		}
	}

	private float GetGateDefendPosition()
	{
		float z = base.hero.transform.position.z;
		if (mFurthestEnemy != null)
		{
			z = mFurthestEnemy.transform.position.z;
		}
		if (base.hero.LeftToRight)
		{
			return Mathf.Min(z, base.helperSpawnArea.transform.position.z + 15f);
		}
		return Mathf.Max(z, base.helperSpawnArea.transform.position.z - 15f);
	}

	private void AddToGroup(int helperIndex, int groupIndex, int[] spawnCount)
	{
		mTotalSpawnCount++;
		mSpawnList[groupIndex].unitsToSpawn.Insert(0, helperIndex);
		spawnCount[helperIndex]--;
		mSpawnList[groupIndex].leadershipCost += mHelperTypes[helperIndex].data.leadershipCost.leadership;
		if (mHelperTypes[helperIndex].linkedHelper >= 0)
		{
			AddToGroup(mHelperTypes[helperIndex].linkedHelper, groupIndex, spawnCount);
		}
	}

	private void BuildSpawnList()
	{
		mHelperTypes.Sort((HelperTypeData x, HelperTypeData y) => x.data.leadershipCost.leadership.CompareTo(y.data.leadershipCost.leadership));
		mHelperCooldown = new float[mHelperTypes.Count];
		foreach (HelperTypeData mHelperType in mHelperTypes)
		{
			if (string.IsNullOrEmpty(mHelperType.data.upgradeAlliesFrom))
			{
				continue;
			}
			for (int num = 0; num < mHelperTypes.Count; num++)
			{
				if (mHelperTypes[num].data.id == mHelperType.data.upgradeAlliesFrom)
				{
					mHelperType.linkedHelper = num;
					break;
				}
			}
		}
		mSpawnList = new List<SpawnGroup>();
		if (!mAllowHelperSpawning)
		{
			mTotalSpawnCount = 1;
			mCurrentSpawnGroup = new List<int>();
			return;
		}
		float num2 = mLeadershipData.resourcesPerSeconds0 + mLeadershipData.resourcesPerSeconds1 + mLeadershipData.resourcesPerSeconds2 + mLeadershipData.resourcesPerSeconds3;
		num2 /= 4f;
		float poolBase = (Singleton<Profile>.Instance.MultiplayerData.TweakValues != null) ? Singleton<Profile>.Instance.MultiplayerData.TweakValues.attackLeadershipPool : (220f + mLevel * 60f);
		float num3 = Mathf.Max(100f, poolBase);
		float num4 = mHelperTypes.Count;
		float num5 = num3 / num4;
		int[] array = new int[mHelperTypes.Count];
		mTotalSpawnCount = 0;
		for (int num6 = 0; num6 < mHelperTypes.Count; num6++)
		{
			array[num6] = 1 + (int)(num5 / mHelperTypes[num6].data.leadershipCost.leadership);
			mTotalSpawnCount += array[num6];
		}
		int num7 = mTotalSpawnCount / 4;
		int num8 = 2;
		for (int num9 = 0; num9 < num7; num9++)
		{
			SpawnGroup spawnGroup = new SpawnGroup();
			num8--;
			int num10 = 0;
			if (num8 <= 0)
			{
				spawnGroup.levelUp = true;
				num8 = 2;
				num10++;
			}
			if (num9 == num7 - 1)
			{
				spawnGroup.spawnBoss = true;
			}
			mSpawnList.Add(spawnGroup);
		}
		int num11 = num7 - 1;
		int num12 = mHelperTypes.Count - 1;
		bool flag = mHelperTypes.Count == 0;
		mTotalSpawnCount = 1;
		while (!flag)
		{
			AddToGroup(num12, num11, array);
			do
			{
				num11--;
				if (num11 < 0)
				{
					num11 = num7 - 1;
					break;
				}
			}
			while (num11 != 0 && mSpawnList[num11].unitsToSpawn.Count > mSpawnList[num11 - 1].unitsToSpawn.Count);
			int num13 = num12;
			do
			{
				num12--;
				if (num12 < 0)
				{
					num12 = mHelperTypes.Count - 1;
				}
				if (num12 == num13 && array[num12] <= 0)
				{
					flag = true;
				}
			}
			while (array[num12] == 0 && !flag);
		}
		int num14 = 0;
		while (num14 < mSpawnList.Count)
		{
			if (mSpawnList[num14].unitsToSpawn.Count == 0)
			{
				mSpawnList.RemoveAt(num14);
			}
			else
			{
				num14++;
			}
		}
		if (mSpecialBossName != string.Empty)
		{
			mTotalSpawnCount++;
		}
		mTotalSpawnCount = Mathf.Max(1, mTotalSpawnCount);
		mCurrentSpawnGroup = new List<int>();
		BeginSpawnGroup(0);
	}

	private void BeginSpawnGroup(int index)
	{
		mDelayingGroup = true;
		mCurrentSpawnGroup.Clear();
		if (index >= mSpawnList.Count)
		{
			return;
		}
		foreach (int item in mSpawnList[index].unitsToSpawn)
		{
			mCurrentSpawnGroup.Add(item);
		}
	}

	private float GetEnemyAdvancePct()
	{
		if (mFurthestEnemy == null)
		{
			return 0f;
		}
		Leadership oppLead = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(1 - mOwnerId);
		if (oppLead == null || oppLead.helperSpawnArea == null)
		{
			return 0f;
		}
		float num = Mathf.Abs(mFurthestEnemy.transform.position.z - base.helperSpawnArea.transform.position.z);
		float num2 = Mathf.Abs(oppLead.helperSpawnArea.transform.position.z - base.helperSpawnArea.transform.position.z);
		return (num2 > 0.01f) ? (1f - num / num2) : 0f;
	}

	private void UpdatePositionPriorities()
	{
		EPositionPriority prevPriority = mPositionPriority;
		mPositionPriority = EPositionPriority.kAttackWithHelpers;
		Character character = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetHero(1 - base.hero.ownerId);
		if (base.hero.health < base.hero.maxHealth * 0.30f || (prevPriority == EPositionPriority.kRecover && base.hero.health < base.hero.maxHealth * 0.45f))
		{
			mMinPositionOffset = 6f;
			mMaxPositionOffset = 8f;
			mPositionPriority = EPositionPriority.kRecover;
		}
		else if (base.hero.health > base.hero.maxHealth * 0.5f || (CustomWaveConfig.IsCustomReverseActive && GetEnemyAdvancePct() > 0.9f))
		{
			mMaxPositionOffset = base.hero.meleeAttackRange;
			mMinPositionOffset = 0f;
			if (character != null)
			{
				float num = Mathf.Abs(character.transform.position.z - base.hero.transform.position.z);
				if (character.health < character.maxHealth * 0.4f || character.bowAttackRange > num)
				{
					mPositionPriority = EPositionPriority.kAttackEnemyHero;
				}
			}
		}
		else
		{
			mMaxPositionOffset = (base.hero.bowAttackRange > 0f) ? base.hero.bowAttackRange : base.hero.meleeAttackRange;
			mMinPositionOffset = Mathf.Max(0f, Mathf.Min(mMaxPositionOffset - 0.5f, base.hero.meleeAttackRange + 0.5f));
		}
		mPositionPriorityAdjustTimer = 1.5f;
		Character[] array = base.characterManagerRef.GetPlayerCharacters(1 - mOwnerId).ToArray();
		float num2 = -10000f;
		if (base.hero.LeftToRight)
		{
			num2 = 10000f;
		}
		mFurthestEnemy = null;
		Character[] array2 = array;
		Character[] array3 = array2;
		foreach (Character character2 in array3)
		{
			if (character2.health > 0f && ((base.hero.LeftToRight && character2.transform.position.z < num2) || (!base.hero.LeftToRight && character2.transform.position.z > num2)) && character2.controller != null)
			{
				mFurthestEnemy = character2;
				num2 = character2.transform.position.z;
			}
		}
		if ((Singleton<PlayModesManager>.Instance.Attacking || CustomWaveConfig.IsCustomReverseActive) && mFurthestEnemy != null && mFurthestEnemy != WeakGlobalMonoBehavior<InGameImpl>.Instance.GetHero(1 - mOwnerId) && mPositionPriority != EPositionPriority.kRecover)
		{
			mPositionPriority = EPositionPriority.kDefendGate;
		}
		if (mFurthestEnemy != null && mFurthestEnemy.isBase && mPositionPriority != EPositionPriority.kRecover && !CustomWaveConfig.IsCustomReverseActive)
		{
			mPositionPriority = EPositionPriority.kAttackGate;
		}
		if (mFurthestEnemy != null && mPositionPriority != EPositionPriority.kRecover)
		{
			List<int> readyAbilities = new List<int>();
			for (int j = 0; j < mAbilityCount; j++)
			{
				if (mAbilityCooldown[j] >= mMaxAbilityCooldown[j])
				{
					readyAbilities.Add(j);
				}
			}
			if (readyAbilities.Count > 0)
			{
				int chosenIdx = readyAbilities[Random.Range(0, readyAbilities.Count)];
				string abilityID = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.abilityIdList[chosenIdx];
				AbilitySchema schema = Singleton<AbilitiesDatabase>.Instance.GetSchema(abilityID);
				if (schema != null)
				{
					mAbilityToUse = chosenIdx;
					if (schema.AIMaxRange > 0f)
					{
						mMaxPositionOffset = schema.AIMaxRange;
						mMinPositionOffset = schema.AIMinRange;
					}
					else
					{
						mMaxPositionOffset = 4.5f;
						mMinPositionOffset = 0f;
					}
				}
			}
		}
		mDesiredPositionOffset = (mMaxPositionOffset + mMinPositionOffset) / 2f;
		float num3 = mDesiredPositionOffset - mMinPositionOffset;
		mPositionBuffer = Mathf.Min(num3 * 0.4f, 1f);
		Character[] array4 = base.characterManagerRef.GetPlayerCharacters(mOwnerId).ToArray();
		num2 = 10000f;
		mFurthestHelper = null;
		if (base.hero.LeftToRight)
		{
			num2 = -10000f;
		}
		Character[] array5 = array4;
		Character[] array6 = array5;
		foreach (Character character3 in array6)
		{
			if (character3.health > 0f && character3 != base.hero && character3 != WeakGlobalMonoBehavior<InGameImpl>.Instance.GetGate(base.hero.ownerId) && ((base.hero.LeftToRight && character3.transform.position.z > num2) || (!base.hero.LeftToRight && character3.transform.position.z < num2)))
			{
				mFurthestHelper = character3;
				num2 = character3.transform.position.z;
			}
		}
	}

	public override void UnitKilled()
	{
		mUnitsKilled = Mathf.Min(mTotalSpawnCount - 1, mUnitsKilled + 1);
	}

	public override float GetPercentDoneWithWave()
	{
		return Mathf.Clamp((float)mUnitsKilled / (float)mTotalSpawnCount, 0f, 1f);
	}
}
