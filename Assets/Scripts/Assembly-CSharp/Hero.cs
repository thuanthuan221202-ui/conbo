using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hero : Character
{
	private const string kSceneWalledFortressDay = "WalledFortress";

	private const string kSceneWalledFortressNight = "WalledFortress_Night";

	private const float kChickenSwordDuration = 15f;

	private const string kWeaponsCollectionsGlowName = "WeaponsCollectionsGlow";

	private const float kHeroBalancedWeaponUpgradeGlowZ = 0.25f;

	private const float kHeroAttackWeaponUpgradeGlowZ = 0.435f;

	private const float kHeroAbilityWeaponUpgradeGlowZ = 0.508f;

	private const float kSorceressStaffUpgradeWeaponUpgradeGlowZ = 0.937f;

	private const float kSorceressStaffWeaponUpgradeGlowZ = 0.756f;

	private const float kDaimyoSwordWeaponUpgradeGlowZ = 0.9f;

	private const float kHeroDefenseWeaponUpgradeGlowY = 0.045f;

	private const float kHeroDefenseWeaponUpgradeGlowZ = 0.78f;

	private const float kHeroDefenseUpgradeGlowLeftToRightX = -0.59f;

	private const float kHeroDefenseUpgradeGlowLeftToRightZ = -0.18f;

	private const string kZombieHeroArmorUnlockMaterialPath = "characters/zombiehero/materials/zombiehero_goldD";

	private const string kBonusGhostMaterialPath = "characters/herobalanced/materials/herob_ghostD";

	private const float kBonusGhostIdleSpeed = 2.5f;

	private const string kZombieHeroStunClipResourcePath = "Characters/zombiehero/stun";

	private const float kHeroDefenseUpgrade1GlowRightToLeftX = 0.33f;

	private const string kHeroDefenseUpgrade1FxName = "HeroDefenseUpgrade1";

	private const string kHeroDefenseUpgrade3FxName = "HeroDefenseUpgrade3";

	private const string kGlowTransformName = "Glow";

	private const float kHeroLeadershipWeaponUpgradeGlowZ = 0.505f;

	private const float kZombieHeroWeaponUpgradeGlowZ = 37.64f;

	private const float kMinLevel = 0.4f;

	private const float kMaxLevel = 0.6f;

	private const float kPulseSpeed = 1f;

	private static readonly float kEnemyHeroKeepDist = 0.9f;

	private GluiSprite mBloodEffectSprite;

	private GameObject mHudBloodEffect;

	private bool mBloodEffectActive;

	private float FSBloodEffectFadeLevel;

	private float mPulseDir = 1f;

	private HeroControls mPlayerControls;

	private bool mPerformingSpecialAttack;

	private string mHealthBarToShow = "Sprites/HUD/life_bar_green";

	private HeroSchema mainData;

	private GameObject mMPMeleeWeaponUpgradePrefab;

	private GameObject mMPRangedWeaponUpgradePrefab;

	private ArmorLevelSchema mCharacterArmorSchema;

	private ArmorLevelSchema mCollectionArmorSchema;

	private float mLeftConstraint;

	private float mRightConstraint;

	private bool mZombieReviveAttackResolved;

	private DataBundleRecordHandle<MaterialLookupSchema> matLookupHandle { get; set; }

	public GameObject HUDBloodEffect
	{
		get
		{
			return mHudBloodEffect;
		}
		set
		{
			mHudBloodEffect = value;
			mBloodEffectSprite = mHudBloodEffect.GetComponent<GluiSprite>();
			mHudBloodEffect.SetActive(false);
		}
	}

	public string healthBarFileToUse
	{
		get
		{
			return mHealthBarToShow;
		}
	}

	public bool canUseSpecialAttack
	{
		get
		{
			return base.health > 0f && !mPerformingSpecialAttack && !base.controller.isInHurtState;
		}
	}

	private float meleeDamageModifier { get; set; }

	private float rangedDamageModifier { get; set; }

	public override float meleeDamage
	{
		get
		{
			return base.meleeDamage * meleeDamageModifier;
		}
	}

	public override float bowDamage
	{
		get
		{
			return base.bowDamage * rangedDamageModifier;
		}
	}

	public GameObject mountObject { get; private set; }

	public GameObject horseModel { get; private set; }

	public GameObject heroModel { get; private set; }

	public GameObject heroObject { get; private set; }

	public float mountedHealRate { get; private set; }

	public bool NoAttack { get; set; }

	public override bool UseNegativeRootScaleX
	{
		get
		{
			return IsZombieHeroModel() && ShouldUseNegativeZombieHeroRootScale();
		}
	}

	public Hero(Transform spawnPoint, int playerId)
	{
		string heroID = Singleton<Profile>.Instance.heroID;
		if (playerId != 0)
		{
			heroID = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.heroId;
		}
		Init(spawnPoint.position, playerId, heroID, playerId == 0);
	}

	public Hero(Vector3 spawnPoint, int playerId, string heroID, bool isLocalPlayer)
	{
		Init(spawnPoint, playerId, heroID, isLocalPlayer);
	}

	public static CharacterStats GetHeroStats(HeroSchema mainData, int ownerId)
	{
		if (mainData == null)
		{
			mainData = Singleton<HeroesDatabase>.Instance[Singleton<Profile>.Instance.heroID];
		}
		int heroLevel = Singleton<Profile>.Instance.GetHeroLevel(mainData.id);
		int level = Singleton<Profile>.Instance.GetMeleeWeaponLevel(mainData.id);
		int level2 = Singleton<Profile>.Instance.GetRangedWeaponLevel(mainData.id);
		if (ownerId != 0)
		{
			heroLevel = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.heroLevel;
			level = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.meleeLevel;
			level2 = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.bowLevel;
		}
		CharacterStats result = default(CharacterStats);
		result.isPlayer = true;
		result.knockbackResistance = 100;
		result.maxHealth = mainData.MaxHealth(heroLevel);
		result.health = result.maxHealth;
		result.autoHealthRecovery = mainData.HealthRecovery(heroLevel);
		result.speed = mainData.GetLevel(heroLevel).speed;
		WeaponSchema meleeWeapon = mainData.MeleeWeapon;
		result.meleeWeaponIsABlade = meleeWeapon.isBladeWeapon;
		result.meleeAttackRange = meleeWeapon.GetLevel(level).attackRange;
		result.meleeAttackDamage += meleeWeapon.Damage(level);
		result.meleeAttackFrequency = meleeWeapon.GetLevel(level).attackFrequency;
		if (mainData.id == BossRoomActor.RogueId) result.meleeAttackFrequency *= .5f;
		result.knockbackPower = meleeWeapon.GetLevel(level).knockbackPower;
		switch ((ownerId == 0) ? Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Sword") : Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.swordsCollected)
		{
		case 1:
			result.meleeAttackDamage *= 1.05f;
			break;
		case 2:
			result.meleeAttackDamage *= 1.1f;
			break;
		case 3:
			result.meleeAttackDamage *= 1.2f;
			break;
		}
		bool flag = BossRoomActor.IsGuest(mainData.id) || Singleton<PlayModesManager>.Instance.selectedModeData.allowBowOnFirstWave1;
		if (!flag && ModeAvailabilityRules.IsZombieSinglePlayerContext() && ModeAvailabilityRules.IsZombieExclusiveHeroId(mainData.id))
		{
			flag = true;
		}
		if (!flag)
		{
			flag = Singleton<Profile>.Instance.waveAllowBow || CustomWaveConfig.IsCustomWaveActive;
		}
		if (flag)
		{
			WeaponSchema rangedWeapon = mainData.RangedWeapon;
			result.bowAttackRange = rangedWeapon.GetLevel(level2).attackRange;
			result.bowAttackDamage = rangedWeapon.Damage(level2);
			result.bowAttackFrequency = rangedWeapon.GetLevel(level2).attackFrequency;
			if (mainData.id == BossRoomActor.RogueId)
			{
				result.bowAttackRange *= 1.5f;
				result.bowAttackFrequency /= 3f;
			}
			result.projectile = rangedWeapon.GetLevel(level2).projectile.Key;
			result.knockbackPowerRanged = rangedWeapon.GetLevel(level2).knockbackPower;
			result.dotInfo = new DOTInfo
			{
				ratio = rangedWeapon.GetLevel(level2).DOTDamageRatio,
				duration = rangedWeapon.GetLevel(level2).DOTDuration,
				interval = rangedWeapon.GetLevel(level2).DOTInterval
			};
			switch ((ownerId == 0) ? Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("bow") : Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.bowsCollected)
			{
			case 1:
				result.bowAttackDamage *= 1.05f;
				break;
			case 2:
				result.bowAttackDamage *= 1.1f;
				break;
			case 3:
				result.bowAttackDamage *= 1.2f;
				break;
			}
		}
		if (ownerId == 0 && WeakGlobalMonoBehavior<InGameImpl>.Instance != null && WeakGlobalMonoBehavior<InGameImpl>.Instance.HasPowerCharm())
		{
			CharmSchema charmSchema = Singleton<CharmsDatabase>.Instance[WeakGlobalMonoBehavior<InGameImpl>.Instance.activeCharm];
			result.criticalChance = charmSchema.criticalChance;
			result.criticalMultiplier = charmSchema.multiplier;
		}
		else if (ownerId != 0 && WeakGlobalMonoBehavior<InGameImpl>.Instance != null && WeakGlobalMonoBehavior<InGameImpl>.Instance.HasEnemyPowerCharm())
		{
			CharmSchema enemyPowerCharm = Singleton<CharmsDatabase>.Instance[WeakGlobalMonoBehavior<InGameImpl>.Instance.activeEnemyCharm];
			if (enemyPowerCharm != null)
			{
				result.criticalChance = enemyPowerCharm.criticalChance;
				result.criticalMultiplier = enemyPowerCharm.multiplier;
			}
		}
		else
		{
			result.criticalChance = Singleton<Config>.Instance.data.GetFloat(TextDBSchema.ChildKey("DefaultCriticals", "chance"));
			result.criticalMultiplier = Singleton<Config>.Instance.data.GetFloat(TextDBSchema.ChildKey("DefaultCriticals", "multiplier"));
		}
		if (ownerId == 0 && WeakGlobalMonoBehavior<InGameImpl>.Instance != null && WeakGlobalMonoBehavior<InGameImpl>.Instance.HasEnemyPeaceCharm())
		{
			CharmSchema enemyPeaceCharm = Singleton<CharmsDatabase>.Instance[WeakGlobalMonoBehavior<InGameImpl>.Instance.activeEnemyCharm];
			if (enemyPeaceCharm != null && enemyPeaceCharm.multiplier > 0f)
			{
				result.meleeAttackDamage *= enemyPeaceCharm.multiplier;
				result.bowAttackDamage *= enemyPeaceCharm.multiplier;
			}
		}
		result.canMeleeFliers = mainData.canMeleeFliers;
		if (ownerId != 0)
		{
			if (WeakGlobalMonoBehavior<InGameImpl>.Instance != null && WeakGlobalMonoBehavior<InGameImpl>.Instance.HasEnemyHasteCharm())
			{
				CharmSchema enemyHasteCharm = Singleton<CharmsDatabase>.Instance[WeakGlobalMonoBehavior<InGameImpl>.Instance.activeEnemyCharm];
				if (enemyHasteCharm != null && enemyHasteCharm.multiplier > 0f)
				{
					result.speed *= enemyHasteCharm.multiplier;
					result.meleeAttackFrequency /= enemyHasteCharm.multiplier;
					result.bowAttackFrequency /= enemyHasteCharm.multiplier;
				}
			}
			if (Singleton<Profile>.Instance.MultiplayerData.TweakValues != null)
			{
				result.meleeAttackDamage *= Singleton<Profile>.Instance.MultiplayerData.TweakValues.heroMeleeDamage;
				result.bowAttackDamage *= Singleton<Profile>.Instance.MultiplayerData.TweakValues.heroRangedDamage;
				result.speed *= Singleton<Profile>.Instance.MultiplayerData.TweakValues.heroMoveSpeed;
				result.health *= Singleton<Profile>.Instance.MultiplayerData.TweakValues.heroHealth;
				result.maxHealth *= Singleton<Profile>.Instance.MultiplayerData.TweakValues.heroHealth;
				result.autoHealthRecovery *= Singleton<Profile>.Instance.MultiplayerData.TweakValues.heroHealthRegen;
			}
			if (CustomWaveConfig.IsCustomWaveActive)
			{
				float strength = CustomWaveConfig.HasEnemyHero && mainData.id == CustomWaveConfig.SelectedEnemyHeroId
					? CustomWaveConfig.EnemyCommanderStrengthMultiplier : 1f;
				result.health *= strength;
				result.maxHealth *= strength;
				result.autoHealthRecovery *= strength;
				result.meleeAttackDamage *= strength;
				result.bowAttackDamage *= strength;
			}
		}
		return result;
	}

	public static string MaterialKey(string heroID, int collectionLevel)
	{
		heroID = ModeAvailabilityRules.GetSharedHeroResourceId(heroID);
		switch (collectionLevel)
		{
		case 1:
		case 2:
		case 3:
			return DataBundleRuntime.TableRecordKey("HeroMaterials", heroID + "_ArmorSet");
		default:
			return DataBundleRuntime.TableRecordKey("HeroMaterials", heroID + "_Normal");
		}
	}

	private int GetPreferredArmorMaterialCollectionLevel(string heroID, int collectionLevel)
	{
		if (base.ownerId == 0 && collectionLevel > 0 && Singleton<Profile>.Instance.GetHeroUseOriginalArmorMaterial(heroID))
		{
			return 0;
		}
		return collectionLevel;
	}

	private Material GetArmorUnlockMaterialOverride(string heroID, int collectionLevel)
	{
		if (collectionLevel > 0 && ModeAvailabilityRules.IsBaseZombieHeroId(ModeAvailabilityRules.GetSharedHeroResourceId(heroID)))
		{
			return Resources.Load("characters/zombiehero/materials/zombiehero_goldD") as Material;
		}
		return null;
	}

	private void AddExtraAnims(string id, GameObject character)
	{
		if (ModeAvailabilityRules.IsBaseZombieHeroId(ModeAvailabilityRules.GetSharedHeroResourceId(id)))
		{
			AddStunClipToCharacter(character, Resources.Load("Characters/zombiehero/stun") as AnimationClip);
		}
		else
		{
			if (!Singleton<Profile>.Instance.inMultiplayerWave && !CustomWaveConfig.HasEnemyCombatHero)
			{
				return;
			}
			string text = string.Empty;
			switch (id)
			{
			case "HeroAttack":
				text = "heroa";
				break;
			case "HeroBalanced":
				text = "herob";
				break;
			case "HeroDefense":
				text = "herod";
				break;
			case "HeroLeadership":
				text = "herol";
				break;
			case "HeroAbility":
				id = "HeroAbilities";
				text = "heroab";
				break;
			}
			GameObject gameObject = Resources.Load("Characters/" + id + "/" + text + "@stun") as GameObject;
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
				if (clip.name == "stun")
				{
					AddStunClipToCharacter(character, clip);
				}
			}
			AddMountedStunClipIfNeeded(id, character);
		}
	}

	private void AddStunClipToCharacter(GameObject character, AnimationClip clip)
	{
		AddClipToCharacter(character, clip, "stun");
	}

	private void AddMountedStunClipIfNeeded(string id, GameObject character)
	{
		if (string.Equals(id, "HeroBalanced", StringComparison.OrdinalIgnoreCase))
		{
			AddClipFromPrefab(character, "characters/herobalanced/herob@horsestun", "horsestun");
		}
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
			if (clip != null && string.Equals(clip.name, clipName, StringComparison.OrdinalIgnoreCase))
			{
				AddClipToCharacter(character, clip, clipName);
			}
		}
	}

	private void AddClipToCharacter(GameObject character, AnimationClip clip, string clipName)
	{
		if (character == null || clip == null)
		{
			return;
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

	public void ApplyHeroSkeletonMirroring()
	{
		if (IsZombieHeroModel())
		{
			SetMirroredSkeleton(false);
			ApplyZombieHeroRootScale();
		}
		else
		{
			SetMirroredSkeleton(base.controller.facing == FacingType.Left);
		}
	}

	private bool IsZombieHeroModel()
	{
		return mainData != null && ModeAvailabilityRules.IsZombieExclusiveHeroId(mainData.id);
	}

	public bool IsZombieHero()
	{
		return IsZombieHeroModel();
	}

	private bool ShouldUseNegativeZombieHeroRootScale()
	{
		if (IsTagTeamZombieHero())
		{
			return base.LeftToRight;
		}
		if (ModeAvailabilityRules.IsZombieSinglePlayerContext())
		{
			return false;
		}
		return base.LeftToRight;
	}

	private bool IsTagTeamZombieHero()
	{
		if (base.controlledObject == null)
		{
			return false;
		}
		TagTeamAbilityComponent component = base.controlledObject.GetComponent<TagTeamAbilityComponent>();
		return component != null && ModeAvailabilityRules.IsZombieExclusiveHeroId(component.TagHeroID);
	}

	private void ApplyZombieHeroRootScale()
	{
		if (IsZombieHeroModel() && !(base.rootObject == null))
		{
			Vector3 localScale = base.rootObject.transform.localScale;
			localScale.x = ((!UseNegativeRootScaleX) ? Mathf.Abs(localScale.x) : (0f - Mathf.Abs(localScale.x)));
			base.rootObject.transform.localScale = localScale;
		}
	}

	private void Init(Vector3 spawnPoint, int playerId, string heroID, bool isLocalPlayer)
	{
		if (ModeAvailabilityRules.IsMultiplayerContext())
		{
			heroID = ModeAvailabilityRules.GetMultiplayerSafeHeroId(heroID);
		}
		base.isPlayer = true;
		base.ownerId = playerId;
		mIsLeftToRightGameplay = Singleton<PlayModesManager>.Instance.gameDirection == PlayModesManager.GameDirection.LeftToRight;
		if (playerId == 1)
		{
			mIsLeftToRightGameplay = !mIsLeftToRightGameplay;
		}
		meleeDamageModifier = 1f;
		rangedDamageModifier = 1f;
		bool includeSounds = playerId != 0 || isLocalPlayer;
		Singleton<HeroesDatabase>.Instance.LoadInGameData(heroID, playerId);
		mainData = Singleton<HeroesDatabase>.Instance[heroID];
		DataBundleRecordKey record = ((!Singleton<Profile>.Instance.inBonusWave || DataBundleRecordKey.IsNullOrEmpty(mainData.resourcesGhost)) ? mainData.resources : mainData.resourcesGhost);
		base.controlledObject = CharacterSchema.Deserialize(record, includeSounds);
		base.controller.position = spawnPoint;
		base.controller.updatesNoSnap = 0;
		base.controller.MaxBackPedalTime = mainData.backPedalTime;
		heroObject = base.controlledObject;
		base.controller.CollectionFxCharacterId = ((mainData == null) ? heroObject.name : mainData.id);
		base.controller.CollectionFxOwnerId = base.ownerId;
		RepairMissingJointAnimationFromNestedPrefab();
		ApplyBonusGhostSoundTheme();
		Animation assignedJointAnimation = GetAssignedJointAnimation(base.controller.animPlayer);
		heroModel = ((!(assignedJointAnimation != null)) ? heroObject : assignedJointAnimation.gameObject);
		AddExtraAnims(heroID, heroObject);
		CheckForUpgradeFXArmor(heroID);
		ApplyBonusGhostMaterial();
		ResetController();
		SetDefaultFacing();
		ApplyHeroSkeletonMirroring();
		ApplyBonusGhostIdleAnimation();
		base.stats = GetHeroStats(mainData, base.ownerId);
		ApplyBonusGhostNonAttackingStats();
		ApplyBonusWaveEnemyIgnore();
		if (WeakGlobalMonoBehavior<InGameImpl>.Exists && playerId == 0 && isLocalPlayer)
		{
			mPlayerControls = new HeroControls();
			mPlayerControls.onMoveLeft = onMoveLeft;
			mPlayerControls.onMoveRight = onMoveRight;
			mPlayerControls.onDontMove = onDontMove;
		}
		CheckForUpgradeFXSword();
		RestoreMeleeWeapon();
		if (BossRoomActor.IsGuest(heroID)) BossRoomActor.Attach(this, false, heroID == BossRoomActor.RogueId);
		if (base.ownerId != 0 && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null)
		{
			base.resourceDrops.guaranteedCoinsAward = 25 * (Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.heroLevel + Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.meleeLevel + Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.bowLevel);
		}
		CheckForUpgradeFXBow();
		RestoreRangedWeapon();
		ApplyBonusGhostWeaponlessLoadout();
		SetRangeAttackMode(false);
		NoAttack = true;
		if (WeakGlobalMonoBehavior<InGameImpl>.Instance != null && WeakGlobalMonoBehavior<InGameImpl>.Instance.HasWealthCharm())
		{
			SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource("Assets/Game/Resources/FX/Magnet.prefab", 1);
			if (cachedResource != null)
			{
				base.controller.SpawnEffectAtJoint(cachedResource.Resource as GameObject, "body_effect", true);
			}
		}
		if (base.ownerId != 0)
		{
			ActivateHealthBar();
		}
		base.BlocksHeroMovement = mainData.blocksHeroMovement || SingletonSpawningMonoBehaviour<DesignerVariables>.Instance.GetVariable("HeroBlockMovement", false);
		if (!WeakGlobalMonoBehavior<InGameImpl>.Exists)
		{
			return;
		}
		mLeftConstraint = WeakGlobalMonoBehavior<InGameImpl>.Instance.heroWalkLeftEdge.position.z;
		mRightConstraint = WeakGlobalMonoBehavior<InGameImpl>.Instance.heroWalkRightConstraintZ;
		if (!Singleton<Profile>.Instance.inVSMultiplayerWave && !CustomWaveConfig.HasEnemyLeadershipAI)
		{
			return;
		}
		if (base.LeftToRight)
		{
			mLeftConstraint--;
			if (!ShouldUseClassicRightEdgeInMultiplayer())
			{
				mRightConstraint = WeakGlobalMonoBehavior<InGameImpl>.Instance.enemiesSpawnAreaRight.transform.position.z - 0.288f;
			}
		}
		else
		{
			if (!ShouldUseClassicRightEdgeInMultiplayer())
			{
				mRightConstraint++;
			}
			mLeftConstraint = WeakGlobalMonoBehavior<InGameImpl>.Instance.helpersSpawnAreaLeft.transform.position.z + 0.288f;
		}
		if (WeakGlobalInstance<CollectableManager>.Instance != null && base.ownerId == 0)
		{
			WeakGlobalInstance<CollectableManager>.Instance.LeftEdge = mLeftConstraint + 0.16f;
			WeakGlobalInstance<CollectableManager>.Instance.RightEdge = mRightConstraint - 0.16f;
		}
	}

	private void ApplyBonusWaveEnemyIgnore()
	{
		base.enemyIgnoresMe = Singleton<Profile>.Exists && Singleton<Profile>.Instance.inBonusWave && base.ownerId == 0 && mainData != null && ModeAvailabilityRules.IsBonusWaveHeroId(mainData.id);
	}

	private void RepairMissingJointAnimationFromNestedPrefab()
	{
		if (base.controller == null || base.controller.animPlayer == null || GetAssignedJointAnimation(base.controller.animPlayer) != null || base.controlledObject == null)
		{
			return;
		}
		TaggedAnimPlayer[] componentsInChildren = base.controlledObject.GetComponentsInChildren<TaggedAnimPlayer>(true);
		TaggedAnimPlayer[] array = componentsInChildren;
		foreach (TaggedAnimPlayer taggedAnimPlayer in array)
		{
			Animation assignedJointAnimation = GetAssignedJointAnimation(taggedAnimPlayer);
			if (taggedAnimPlayer != null && taggedAnimPlayer != base.controller.animPlayer && assignedJointAnimation != null)
			{
				base.controller.animPlayer.jointAnimation = assignedJointAnimation;
				return;
			}
		}
		Animation component = base.controller.animPlayer.GetComponent<Animation>();
		Animation[] componentsInChildren2 = base.controlledObject.GetComponentsInChildren<Animation>(true);
		Animation[] array2 = componentsInChildren2;
		foreach (Animation animation in array2)
		{
			if (animation != null && animation != component)
			{
				base.controller.animPlayer.jointAnimation = animation;
				break;
			}
		}
	}

	private void ApplyBonusGhostSoundTheme()
	{
		if (mainData == null || !ModeAvailabilityRules.IsBonusWaveHeroId(mainData.id) || base.controlledObject == null)
		{
			return;
		}
		DataBundleRecordKey dataBundleRecordKey = new DataBundleRecordKey("Themes", "HeroBalanced");
		ApplyBonusGhostSoundTheme(base.controlledObject, dataBundleRecordKey);
		if (base.controller != null)
		{
			ApplyBonusGhostSoundTheme(base.controller.gameObject, dataBundleRecordKey);
			if (base.controller.SoundPlayer != null)
			{
				base.controller.SoundPlayer.soundThemeKey = dataBundleRecordKey;
			}
			if (base.controller.animPlayer != null)
			{
				ApplyBonusGhostSoundTheme(base.controller.animPlayer.gameObject, dataBundleRecordKey);
				Animation assignedJointAnimation = GetAssignedJointAnimation(base.controller.animPlayer);
				if (assignedJointAnimation != null)
				{
					ApplyBonusGhostSoundTheme(assignedJointAnimation.gameObject, dataBundleRecordKey);
				}
			}
		}
		if (SingletonSpawningMonoBehaviour<USoundThemeManager>.Exists)
		{
			SingletonSpawningMonoBehaviour<USoundThemeManager>.Instance.GetSoundTheme(dataBundleRecordKey);
		}
	}

	private void ApplyBonusGhostSoundTheme(GameObject target, DataBundleRecordKey heroBalancedTheme)
	{
		if (!(target == null))
		{
			UdamanSoundThemePlayer udamanSoundThemePlayer = target.GetComponent<UdamanSoundThemePlayer>();
			if (udamanSoundThemePlayer == null)
			{
				udamanSoundThemePlayer = target.AddComponent<UdamanSoundThemePlayer>();
			}
			udamanSoundThemePlayer.soundThemeKey = heroBalancedTheme;
		}
	}

	private void ApplyBonusGhostMaterial()
	{
		if (mainData == null || !ModeAvailabilityRules.IsBonusWaveHeroId(mainData.id))
		{
			return;
		}
		Material material = null;
		CharacterSchema characterSchema = CharacterSchema.Initialize(mainData.resources);
		if (characterSchema != null)
		{
			material = BundleUtils.ValidateMaterial(characterSchema.material);
		}
		if (material == null)
		{
			material = BundleUtils.ValidateMaterial(Resources.Load("characters/herobalanced/materials/herob_ghostD") as Material);
		}
		if (material == null)
		{
			return;
		}
		GameObject gameObject = ((!(heroModel != null)) ? base.controlledObject : heroModel);
		if (gameObject == null)
		{
			return;
		}
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(true);
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer != null)
			{
				renderer.sharedMaterial = material;
			}
		}
	}

	private void ApplyBonusGhostIdleAnimation()
	{
		if (mainData == null || !ModeAvailabilityRules.IsBonusWaveHeroId(mainData.id) || base.controller == null || base.controller.animPlayer == null)
		{
			return;
		}
		ConfigureIdleAnimationState(base.controller.animPlayer.GetComponent<Animation>());
		ConfigureIdleAnimationState(GetAssignedJointAnimation(base.controller.animPlayer));
		if (base.controlledObject != null)
		{
			Animation[] componentsInChildren = base.controlledObject.GetComponentsInChildren<Animation>(true);
			Animation[] array = componentsInChildren;
			foreach (Animation animation in array)
			{
				ConfigureIdleAnimationState(animation);
			}
		}
		base.controller.animPlayer.ClearBaseAnim();
		if (base.controller.HasAnim("idle"))
		{
			base.controller.SetBaseAnim("idle");
			base.controller.animPlayer.baseAnimSpeed = 2.5f;
		}
	}

	private static void ConfigureIdleAnimationState(Animation animation)
	{
		if (animation == null)
		{
			return;
		}
		AnimationState animationState = animation["idle"];
		if (!(animationState == null))
		{
			if (animationState.clip != null)
			{
				animationState.clip.wrapMode = WrapMode.Loop;
			}
			animationState.wrapMode = WrapMode.Loop;
			animationState.speed = 2.5f;
		}
	}

	private static Animation GetAssignedJointAnimation(TaggedAnimPlayer animPlayer)
	{
		if (animPlayer == null)
		{
			return null;
		}
		try
		{
			return animPlayer.jointAnimation;
		}
		catch (UnassignedReferenceException)
		{
			return null;
		}
		catch (MissingReferenceException)
		{
			return null;
		}
	}

	private bool ShouldUseClassicRightEdgeInMultiplayer()
	{
		string loadedLevelName = Application.loadedLevelName;
		return loadedLevelName == "WalledFortress" || loadedLevelName == "WalledFortress_Night";
	}

	private void CheckForUpgradeFXSword()
	{
		if (!IsBonusGhostHero() && ((base.ownerId == 0 && Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Sword") > 0) || (base.ownerId != 0 && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.swordsCollected > 0)))
		{
			SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource("Assets/Game/Resources/FX/WeaponsCollectionsGlow.prefab", 1);
			if (cachedResource != null)
			{
				mMPMeleeWeaponUpgradePrefab = cachedResource.Resource as GameObject;
			}
		}
	}

	private void CheckForUpgradeFXBow()
	{
		if (!IsBonusGhostHero() && ((base.ownerId == 0 && Mathf.Max(Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Bow"), Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("bow")) > 0) || (base.ownerId != 0 && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.bowsCollected > 0)))
		{
			SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource("Assets/Game/Resources/FX/WeaponsCollectionsGlow.prefab", 1);
			if (cachedResource != null)
			{
				mMPRangedWeaponUpgradePrefab = cachedResource.Resource as GameObject;
			}
		}
	}

	private void ApplyModeAndCustomSkin(string heroID, Renderer targetRenderer)
	{
		if (targetRenderer == null || string.IsNullOrEmpty(heroID))
		{
			return;
		}
		int desiredSkin = -1;
		if (CustomWaveConfig.IsCustomWaveActive)
		{
			desiredSkin = (base.ownerId == 0) ? CustomWaveConfig.PlayerHeroSkin : CustomWaveConfig.EnemyHeroSkin;
		}
		else if (ModeAvailabilityRules.IsZombieSinglePlayerContext())
		{
			// In Zombies Rising: HeroZombie wears its zombie skin; other heroes wear their Alt/Zombie recolor
			desiredSkin = string.Equals(heroID, "HeroZombie", StringComparison.OrdinalIgnoreCase) ? -1 : 1;
		}
		else
		{
			// Normal Story/Classic wave: keep normal skin
			desiredSkin = 0;
		}
		if (desiredSkin < 0)
		{
			return;
		}
		if (desiredSkin == 0)
		{
			// Normal base material
			string normKey = DataBundleRuntime.TableRecordKey("HeroMaterials", heroID + "_Normal");
			DataBundleRecordHandle<MaterialLookupSchema> hNorm = new DataBundleRecordHandle<MaterialLookupSchema>(new DataBundleRecordKey(normKey));
			hNorm.Load(null);
			if (hNorm.Data != null && hNorm.Data.material != null)
			{
				Material m = SchemaFieldAdapter.Deserialize(hNorm.Data.material);
				if (m != null)
				{
					targetRenderer.sharedMaterial = m;
				}
			}
			return;
		}
		if (desiredSkin == 2)
		{
			// Gold / Purple (ArmorSet) skin
			if (string.Equals(heroID, "HeroZombie", StringComparison.OrdinalIgnoreCase))
			{
				ApplyCustomSkinTexture(targetRenderer, "characters/custom_skins/hero_zombie_purple");
				return;
			}
			string armorKey = DataBundleRuntime.TableRecordKey("HeroMaterials", heroID + "_ArmorSet");
			DataBundleRecordHandle<MaterialLookupSchema> hArmor = new DataBundleRecordHandle<MaterialLookupSchema>(new DataBundleRecordKey(armorKey));
			hArmor.Load(null);
			if (hArmor.Data != null && hArmor.Data.material != null)
			{
				Material m = SchemaFieldAdapter.Deserialize(hArmor.Data.material);
				if (m != null)
				{
					targetRenderer.sharedMaterial = m;
				}
			}
			return;
		}
		// desiredSkin == 1: Alt / Zombie / Recolor skin
		if (string.Equals(heroID, "HeroZombie", StringComparison.OrdinalIgnoreCase))
		{
			ApplyCustomSkinTexture(targetRenderer, "characters/custom_skins/hero_zombie_purple");
		}
		else if (string.Equals(heroID, "HeroAttack", StringComparison.OrdinalIgnoreCase))
		{
			ApplyCustomSkinTexture(targetRenderer, "characters/custom_skins/hero_attack_green");
		}
		else if (string.Equals(heroID, "HeroDefense", StringComparison.OrdinalIgnoreCase))
		{
			ApplyCustomSkinTexture(targetRenderer, "characters/custom_skins/hero_defense_red");
		}
		else if (string.Equals(heroID, "HeroAbility", StringComparison.OrdinalIgnoreCase))
		{
			ApplyCustomSkinTexture(targetRenderer, "characters/custom_skins/hero_ability_green");
		}
		else if (string.Equals(heroID, "HeroLeadership", StringComparison.OrdinalIgnoreCase))
		{
			ApplyCustomSkinTexture(targetRenderer, "characters/custom_skins/hero_leadership_purple");
		}
		else if (string.Equals(heroID, "HeroBalanced", StringComparison.OrdinalIgnoreCase))
		{
			Material ghostMat = BundleUtils.ValidateMaterial(Resources.Load("characters/herobalanced/materials/herob_ghostD") as Material);
			if (ghostMat != null)
			{
				targetRenderer.sharedMaterial = ghostMat;
			}
		}
	}

	private static void ApplyCustomSkinTexture(Renderer targetRenderer, string texResourcePath)
	{
		Texture2D tex = Resources.Load<Texture2D>(texResourcePath);
		if (tex == null || targetRenderer == null || targetRenderer.sharedMaterial == null)
		{
			return;
		}
		Material inst = new Material(targetRenderer.sharedMaterial);
		inst.mainTexture = tex;
		targetRenderer.material = inst;
	}

	private void CheckForUpgradeFXArmor(string heroID)
	{
		int num = -1;
		if (base.ownerId == 0)
		{
			num = Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Armor");
		}
		else if (Singleton<Profile>.Instance.MultiplayerData != null && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout != null)
		{
			num = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.armorCollected;
		}
		else
		{
			num = 0;
		}
		Renderer componentInChildren = heroModel.GetComponentInChildren<Renderer>();
		if (componentInChildren != null)
		{
			int preferredArmorMaterialCollectionLevel = GetPreferredArmorMaterialCollectionLevel(heroID, num);
			string key = MaterialKey(heroID, preferredArmorMaterialCollectionLevel);
			DataBundleRecordKey dataBundleRecordKey = new DataBundleRecordKey(key);
			matLookupHandle = new DataBundleRecordHandle<MaterialLookupSchema>(dataBundleRecordKey);
			matLookupHandle.Load(null);
			Material material = null;
			if (matLookupHandle.Data != null && matLookupHandle.Data.material != null)
			{
				material = SchemaFieldAdapter.Deserialize(matLookupHandle.Data.material);
			}
			Material armorUnlockMaterialOverride = GetArmorUnlockMaterialOverride(heroID, preferredArmorMaterialCollectionLevel);
			if (armorUnlockMaterialOverride != null)
			{
				material = armorUnlockMaterialOverride;
			}
			if (material != null)
			{
				componentInChildren.sharedMaterial = material;
			}
			ApplyModeAndCustomSkin(heroID, componentInChildren);
		}
		if (num > 0)
		{
			DataBundleRecordKey dataBundleRecordKey2 = new DataBundleRecordKey("CollectionSet", num.ToString());
			mCollectionArmorSchema = DataBundleRuntime.Instance.InitializeRecord<ArmorLevelSchema>(dataBundleRecordKey2);
			if (mCollectionArmorSchema != null)
			{
				GameObject visualFX = mCollectionArmorSchema.visualFX;
				if (visualFX != null && !BossRoomActor.IsGuest(heroID))
				{
					AdjustHeroDefenseArmorGlowForRightToLeft(base.controller.SpawnEffectAtJoint(visualFX, "body_effect", true), visualFX);
				}
			}
		}
		int armorLevel = Singleton<Profile>.Instance.GetArmorLevel(mainData.id);
		if (base.ownerId != 0 && Singleton<Profile>.Instance.MultiplayerData != null && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout != null)
		{
			armorLevel = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.armorLevel;
		}
		mCharacterArmorSchema = mainData.GetArmorLevel(armorLevel);
		if (mCharacterArmorSchema != null)
		{
			GameObject visualFX2 = mCharacterArmorSchema.visualFX;
			if (visualFX2 != null && !BossRoomActor.IsGuest(heroID))
			{
				AdjustHeroDefenseArmorGlowForRightToLeft(base.controller.SpawnEffectAtJoint(visualFX2, "body_effect", true), visualFX2);
			}
		}
	}

	private void UpdateFSBloodEffect()
	{
		if (HUDBloodEffect == null)
		{
			return;
		}
		if (base.health == 0f)
		{
			FSBloodEffectFadeLevel = Mathf.Max(0f, FSBloodEffectFadeLevel - Time.deltaTime * 1f);
		}
		else if (WeakGlobalMonoBehavior<InGameImpl>.Instance.gate.health > 0f && base.isInLeniencyMode)
		{
			if (!mBloodEffectActive)
			{
				mBloodEffectActive = true;
				mBloodEffectSprite.gameObject.SetActive(mBloodEffectActive);
			}
			if (FSBloodEffectFadeLevel == 0f)
			{
				FSBloodEffectFadeLevel = 0.6f;
				mPulseDir = -1f;
			}
			else
			{
				FSBloodEffectFadeLevel = Mathf.Clamp(FSBloodEffectFadeLevel + mPulseDir * (Time.deltaTime * 1f), 0.4f, 0.6f);
				if (FSBloodEffectFadeLevel == 0.4f)
				{
					mPulseDir = 1f;
				}
				else if (FSBloodEffectFadeLevel == 0.6f)
				{
					mPulseDir = -1f;
				}
			}
		}
		else
		{
			FSBloodEffectFadeLevel = 0f;
		}
		if (mBloodEffectActive)
		{
			if (FSBloodEffectFadeLevel == 0f)
			{
				mBloodEffectActive = false;
				mBloodEffectSprite.gameObject.SetActive(mBloodEffectActive);
			}
			else
			{
				mBloodEffectSprite.Color = new Color(1f, 1f, 1f, FSBloodEffectFadeLevel);
			}
		}
	}

	public override void Update()
	{
		base.Update();
		ApplyZombieHeroRootScale();
		if (base.health > 0f)
		{
			UpdateConstraints();
			if (mPlayerControls != null)
			{
				mPlayerControls.Update();
			}
		}
		UpdateAttacks();
		UpdateMount();
		UpdateFSBloodEffect();
	}

	private void UpdateConstraints()
	{
		Character[] array = WeakGlobalMonoBehavior<InGameImpl>.Instance.CharacterMgr.GetPlayerCharacters(1 - base.ownerId).ToArray();
		float num = -10000f;
		if (base.LeftToRight)
		{
			num = 10000f;
		}
		Character character = null;
		Character[] array2 = array;
		Character[] array3 = array2;
		foreach (Character character2 in array3)
		{
			if (character2.health > 0f && character2.BlocksHeroMovement && ((base.LeftToRight && character2.transform.position.z < num && character2.transform.position.z > base.transform.position.z) || (!base.LeftToRight && character2.transform.position.z > num && character2.transform.position.z < base.transform.position.z)))
			{
				character = character2;
				num = character2.transform.position.z;
			}
		}
		if (character != null)
		{
			if (mIsLeftToRightGameplay)
			{
				base.controller.constraintRight = Mathf.Min(mRightConstraint, character.position.z - kEnemyHeroKeepDist);
			}
			else
			{
				base.controller.constraintLeft = Mathf.Max(mLeftConstraint, character.position.z + kEnemyHeroKeepDist);
			}
		}
		else
		{
			base.controller.constraintLeft = mLeftConstraint;
			base.controller.constraintRight = mRightConstraint;
		}
	}

	public override void Destroy()
	{
		RemoveCustomMount();
		if (mPlayerControls != null)
		{
			mPlayerControls.Dispose();
			mPlayerControls = null;
		}
		if (WeakGlobalMonoBehavior<InGameImpl>.Instance == null)
		{
			UnityEngine.Object.Destroy(base.controlledObject);
		}
		if (matLookupHandle != null)
		{
			matLookupHandle.Unload();
		}
		base.Destroy();
	}

	public void UpdateAttacks()
	{
		InGameImpl instance = WeakGlobalMonoBehavior<InGameImpl>.Instance;
		if (instance != null && instance.enemiesWon && base.ownerId != 0)
		{
			if (base.health > 0f)
			{
				base.controller.ClearStun();
				base.controller.PlayVictoryAnim();
			}
		}
		else
		{
			if (!base.isEffectivelyIdle || base.controller.isMoving)
			{
				return;
			}
			if (IsBonusGhostHero())
			{
				UpdateBonusGhostNonAttackingState();
				if (WeakGlobalMonoBehavior<InGameImpl>.Instance.playerWon && base.ownerId == 0)
				{
					base.controller.PlayVictoryAnim();
				}
			}
			else if (WeakGlobalMonoBehavior<InGameImpl>.Instance.playerWon && base.ownerId == 0)
			{
				base.controller.PlayVictoryAnim();
			}
			else if (IsInMeleeRangeOfOpponent(true))
			{
				SetRangeAttackMode(false);
				if (base.canMeleeAttack)
				{
					StartMeleeAttackDelayTimer();
					base.controller.Attack(mainData.id == BossRoomActor.RogueId ? base.meleeAttackFrequency * .85f : base.meleeAttackFrequency);
					NoAttack = false;
				}
			}
			else if (IsInBowRangeOfOpponent())
			{
				SetRangeAttackMode(true);
				if (base.canUseRangedAttack)
				{
					StartRangedAttackDelayTimer();
					base.singleAttackTarget = WeakGlobalInstance<CharactersManager>.Instance.GetBestRangedAttackTarget(this, base.bowAttackGameRange);
					if (base.singleAttackTarget != null)
					{
						NoAttack = false;
						// Let the hidden rig finish before the crossbow cooldown expires.
						base.controller.RangeAttack(mainData.id == BossRoomActor.RogueId ? base.bowAttackFrequency * .6f : base.bowAttackFrequency);
						if (BossRoomActor.IsGuest(mainData.id)) controlledObject.GetComponent<BossRoomActor>()?.BeginShot();
					}
				}
			}
			else if (base.controller.currentAnimation == "rangedattackidle" && base.controller.animPlayer.currAnimTime > 2f)
			{
				SetRangeAttackMode(false);
			}
		}
	}

	private float CalcDamageRemoved(EAttackType attackType, float damage, Character attacker, ArmorLevelSchema armorSchema, bool canReflect)
	{
		float num = damage;
		if (armorSchema != null)
		{
			switch (attackType)
			{
			case EAttackType.Blade:
			case EAttackType.BladeCritical:
			case EAttackType.Blunt:
			case EAttackType.BluntCritical:
			case EAttackType.Slice:
			case EAttackType.Trample:
			case EAttackType.Stomp:
				if (UnityEngine.Random.Range(0f, 1f) <= armorSchema.meleeBlockRatio)
				{
					damage = 0f;
					if (armorSchema.blockFX != null)
					{
						base.controller.SpawnEffectAtJoint(armorSchema.blockFX, "impact_target", false);
					}
				}
				else
				{
					damage *= armorSchema.meleeDamageModifier;
				}
				break;
			case EAttackType.Arrow:
			case EAttackType.Shuriken:
			case EAttackType.FireArrow:
			case EAttackType.Explosion:
			case EAttackType.Bullet:
				if (UnityEngine.Random.Range(0f, 1f) <= armorSchema.rangedBlockRatio)
				{
					damage = 0f;
					if (armorSchema.blockFX != null)
					{
						base.controller.SpawnEffectAtJoint(armorSchema.blockFX, "impact_target", false);
					}
				}
				else
				{
					damage *= armorSchema.rangedDamageModifier;
				}
				break;
			}
			if (canReflect && armorSchema.reflectDamageRatio > 0f && attacker != null)
			{
				attacker.RecievedAttack(attackType, num, this, false);
			}
		}
		return num - damage;
	}

	public override void RecievedAttack(EAttackType attackType, float damage, Character attacker, bool canReflect)
	{
		if (base.invuln)
		{
			return;
		}
		float num = base.health;
		float num2 = CalcDamageRemoved(attackType, damage, attacker, mCharacterArmorSchema, canReflect);
		float num3 = CalcDamageRemoved(attackType, damage, attacker, mCollectionArmorSchema, canReflect);
		damage -= num2;
		damage -= num3;
		if (!HasCustomMount && base.mountedHealth > 0f)
		{
			base.mountedHealth -= damage;
			if (!(base.mountedHealth <= 0f))
			{
				RecievedAttackFX(attackType, damage, attacker);
				return;
			}
			damage = 0f - base.mountedHealth;
			DoDismount();
		}
		base.RecievedAttack(attackType, damage, attacker, canReflect);
		if (base.health > 0f && !mPerformingSpecialAttack)
		{
			float num4 = base.maxHealth / 3f * 2f;
			if (num > num4 && base.health <= num4)
			{
				SetRangeAttackMode(false);
				ForceKnockback(Vector3.zero);
			}
		}
	}

	public override void RecievedHealing(float healAmount)
	{
		RecievedHealing(healAmount, null);
	}

	public override void RecievedHealing(float healAmount, string impactFxPath)
	{
		base.RecievedHealing(healAmount, impactFxPath);
		if (base.mountedHealthMax > 0f)
		{
			base.mountedHealth += healAmount;
			base.mountedHealth = Mathf.Min(base.mountedHealth, base.mountedHealthMax);
		}
	}

	public void UpdateMount()
	{
		if (base.ownerId == 1 && CustomWaveConfig.HasEnemyMount)
		{
			return;
		}
		Character mount = WeakGlobalInstance<CharactersManager>.Instance.GetMount(base.ownerId);
		if (base.health <= 0f)
		{
			if (mount != null && mount.health > 0f && mountObject == null)
			{
				mount.health = 0f;
			}
			return;
		}
		if (mount != null && mount.isActive && mountObject == null && mount.health > 0f)
		{
			float f = mount.position.z - base.position.z;
			if (Mathf.Abs(f) < 0.1f)
			{
				Renderer[] componentsInChildren = mount.controlledObject.GetComponentsInChildren<Renderer>();
				Renderer[] array = componentsInChildren;
				foreach (Renderer renderer in array)
				{
					if (renderer.enabled)
					{
						DoMount(mount);
						break;
					}
				}
			}
		}
		if (base.mountedHealthMax > 0f && base.isHealing)
		{
			base.mountedHealth += mountedHealRate * Time.deltaTime;
			base.mountedHealth = Mathf.Min(base.mountedHealth, base.mountedHealthMax);
		}
	}

	private void ResetController()
	{
		if (WeakGlobalMonoBehavior<InGameImpl>.Instance != null)
		{
			base.controller.constraintLeft = WeakGlobalMonoBehavior<InGameImpl>.Instance.heroWalkLeftEdge.position.z;
			base.controller.constraintRight = WeakGlobalMonoBehavior<InGameImpl>.Instance.heroWalkRightConstraintZ;
			if (Singleton<Profile>.Instance.inVSMultiplayerWave || CustomWaveConfig.HasEnemyCombatHero)
			{
				Hero hero = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetHero(1 - base.ownerId);
				if (hero != null && hero.health > 0f)
				{
					if (mIsLeftToRightGameplay)
					{
						base.controller.constraintRight = hero.position.z - kEnemyHeroKeepDist;
					}
					else
					{
						base.controller.constraintLeft = hero.position.z + kEnemyHeroKeepDist;
					}
				}
			}
		}
		base.controller.StopWalking();
	}

	private void SetAttachedToCharacter(Character newMount, string jointName)
	{
		if (newMount != null)
		{
			if (base.health == 0f)
			{
				return;
			}
			mountObject = newMount.controlledObject;
			mountObject.transform.parent = heroObject.transform;
			mountObject.transform.localPosition = Vector3.zero;
			horseModel = newMount.controller.animPlayer.jointAnimation.gameObject;
			Transform[] componentsInChildren = horseModel.GetComponentsInChildren<Transform>(true);
			Transform[] array = componentsInChildren;
			foreach (Transform transform in array)
			{
				if (transform.name.Equals(jointName))
				{
					heroModel.transform.parent = transform;
					break;
				}
			}
			heroModel.transform.localPosition = Vector3.zero;
			base.controller.SetMountedAnimation(horseModel.GetComponent<Animation>());
		}
		else
		{
			Vector3 vector = base.position;
			heroModel.transform.parent = heroObject.transform;
			heroModel.transform.localPosition = Vector3.zero;
			heroModel.transform.localRotation = Quaternion.identity;
			heroModel.transform.localScale = Vector3.one;
			heroObject.transform.position = vector;
			base.controller.SetMountedAnimation(null);
			horseModel.transform.parent = mountObject.transform;
			horseModel.transform.localPosition = Vector3.zero;
			mountObject.transform.position = vector;
			mountObject.transform.parent = null;
			mountObject.SetActive(true);
			mountObject = null;
		}
		ResetController();
	}

	private void DoPostMount(Character newMount)
	{
		SetAttachedToCharacter(newMount, "warriorhorse:horse_midsection_jnt");
		base.controller.SetBaseAnim("idle");
		mPerformingSpecialAttack = false;
		base.controller.animPlayer.actionAnimFadeOutSpeed = base.controller.animPlayer.defaultBlendSpeed;
		ResetInvulnToDefault();
	}

	private void DoMount(Character newMount)
	{
		base.invuln = true;
		mPerformingSpecialAttack = true;
		base.mountedHealthMax = newMount.health;
		base.mountedHealth = base.mountedHealthMax;
		mountedHealRate = newMount.knockbackResistance;
		meleeDamageModifier = 1f + newMount.meleeDamage * 0.01f;
		rangedDamageModifier = 1f + newMount.bowDamage * 0.01f;
		base.controller.speed = base.stats.speed * (1f + (float)newMount.knockbackPower * 0.01f);
		WeakGlobalInstance<CharactersManager>.Instance.SetMountActive(false, base.ownerId);
		if (base.controller.HasAnim("mount"))
		{
			base.controller.animPlayer.actionAnimFadeOutSpeed = 0f;
			base.controller.PerformSpecialActionNoAttack("mount", () => DoPostMount(newMount));
		}
		else
		{
			DoPostMount(newMount);
		}
		newMount.buffIcon.Clear();
	}

	private void DoPostDismount()
	{
		mPerformingSpecialAttack = false;
		SetAttachedToCharacter(null, null);
		meleeDamageModifier = 1f;
		rangedDamageModifier = 1f;
		WeakGlobalInstance<CharactersManager>.Instance.SetMountActive(true, base.ownerId);
		WeakGlobalInstance<CharactersManager>.Instance.KillMount(base.ownerId);
	}

	private void DoDismount()
	{
		mPerformingSpecialAttack = true;
		base.mountedHealth = 0f;
		base.mountedHealthMax = 0f;
		meleeDamageModifier = 0f;
		rangedDamageModifier = 0f;
		base.controller.speed = base.stats.speed;
		DoPostDismount();
	}

	public void Revive()
	{
		if ((Singleton<Profile>.Instance.inVSMultiplayerWave || CustomWaveConfig.HasEnemyLeadershipAI) && base.BlocksHeroMovement && !IsHeroDefenseForCurrentPlayer())
		{
			if (mIsLeftToRightGameplay)
			{
				base.controlledObject.transform.position = WeakGlobalMonoBehavior<InGameImpl>.Instance.heroSpawnPointLeft.position;
			}
			else
			{
				base.controlledObject.transform.position = WeakGlobalMonoBehavior<InGameImpl>.Instance.heroSpawnPointRight.position;
			}
		}
		Renderer[] componentsInChildren = base.controlledObject.GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			renderer.enabled = true;
		}
		ProceduralShaderManager.StopShaderEvents((ShaderEvent se) => se.gameObject == base.controlledObject);
		mHasDOT = false;
		SetRangeAttackMode(false);
		mZombieReviveAttackResolved = false;
		if (base.mountedHealth > 0f)
		{
			OnReviveAttack(null);
			return;
		}
		mPerformingSpecialAttack = true;
		base.invuln = true;
		base.controller.PerformSpecialAction("revive", () =>
		{
			OnReviveAttack(null);
		});
		base.controller.animEndedCallback = OnReviveDone;
	}

	private bool IsHeroDefenseForCurrentPlayer()
	{
		if (mainData != null && !string.IsNullOrEmpty(mainData.id) && mainData.id.IndexOf("HeroDefense", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		if (!Singleton<Profile>.Exists)
		{
			return false;
		}
		Profile instance = Singleton<Profile>.Instance;
		if (base.ownerId == 0)
		{
			if (string.Equals(instance.heroID, "HeroDefense", StringComparison.OrdinalIgnoreCase) || string.Equals(instance.SelectedDefendHero, "HeroDefense", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return instance.MultiplayerData != null && instance.MultiplayerData.LocalPlayerLoadout != null && string.Equals(instance.MultiplayerData.LocalPlayerLoadout.heroId, "HeroDefense", StringComparison.OrdinalIgnoreCase);
		}
		return instance.MultiplayerData != null && instance.MultiplayerData.CurrentOpponent != null && instance.MultiplayerData.CurrentOpponent.loadout != null && string.Equals(instance.MultiplayerData.CurrentOpponent.loadout.heroId, "HeroDefense", StringComparison.OrdinalIgnoreCase);
	}

	public void ResetInvulnToDefault()
	{
		WeakGlobalMonoBehavior<InGameImpl>.Instance.ResetHeroInvulnToDefault(base.ownerId);
	}

	public AbilitySchema[] GetPotentialAbilities()
	{
		return mainData.Abilities;
	}

	public void DoGraveHands(string abilityID)
	{
	}

	public void DoNightOfTheDead(string abilityID)
	{
	}

	public void DoGroundShock(string abilityID)
	{
	}

	private void DoAbility(string animName, AbilitiesDatabase.OnAbilityActivateFunc abilityActivateFunction, AbilitiesDatabase.OnAbilityExecuteFunc abilityExecutionFunction)
	{
		mPerformingSpecialAttack = true;
		SetRangeAttackMode(false);
		if (abilityActivateFunction != null)
		{
			abilityActivateFunction(this);
		}
		if (!string.IsNullOrEmpty(animName))
		{
			base.controller.PerformSpecialAction(animName, () =>
			{
				abilityExecutionFunction(this);
			});
			base.controller.animEndedCallback = OnSpecialAttackDone;
			SetDefaultFacing();
			ApplyHeroSkeletonMirroring();
		}
		else
		{
			abilityExecutionFunction(this);
			mPerformingSpecialAttack = false;
		}
	}

	public bool CanUseAbility()
	{
		return base.health > 0f && !base.isInKnockback && !base.controller.isInHurtState;
	}

	public bool DoAbility(string abilityName)
	{
		return DoAbility(abilityName, false);
	}

	public bool DoAbility(string abilityName, bool bForce)
	{
		if (!bForce && (!CanUseAbility() || mPerformingSpecialAttack))
		{
			return false;
		}
		string animName = string.Empty;
		AbilitiesDatabase.OnAbilityActivateFunc activateFunc = null;
		AbilitiesDatabase.OnAbilityExecuteFunc execFunc = null;
		Singleton<AbilitiesDatabase>.Instance.GetAbilityInfoByName(abilityName, out animName, out activateFunc, out execFunc);
		DoAbility(animName, activateFunc, execFunc);
		if (BossRoomActor.IsGuest(mainData.id)) controlledObject.GetComponent<BossRoomActor>()?.Cast(abilityName);
		AbilitySchema schema = Singleton<AbilitiesDatabase>.Instance.GetSchema(abilityName);
		if (schema != null && schema.soundTheme != null)
		{
			UdamanSoundThemePlayer soundPlayer = base.controller.SoundPlayer;
			if (soundPlayer != null)
			{
				if (schema.SoundEvent != null)
				{
					soundPlayer.PlaySoundEvent(schema.SoundEvent, schema.soundTheme);
				}
				else
				{
					soundPlayer.PlaySoundEvent("Spawn", schema.soundTheme);
				}
			}
		}
		return true;
	}

	public static void DoLegendaryStrike(string abilityName, int playerId)
	{
		string animName = string.Empty;
		AbilitiesDatabase.OnAbilityActivateFunc activateFunc = null;
		AbilitiesDatabase.OnAbilityExecuteFunc execFunc = null;
		Singleton<AbilitiesDatabase>.Instance.GetAbilityInfoByName(abilityName, out animName, out activateFunc, out execFunc);
		Character character = null;
		if (playerId >= 0)
		{
			character = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetHero(playerId);
		}
		if (execFunc != null)
		{
			execFunc(character);
		}
		AbilitySchema schema = Singleton<AbilitiesDatabase>.Instance.GetSchema(abilityName);
		if (schema == null || !(schema.soundTheme != null))
		{
			return;
		}
		Hero hero = character as Hero;
		UdamanSoundThemePlayer udamanSoundThemePlayer = ((hero != null && !(hero.controller == null)) ? hero.controller.SoundPlayer : WeakGlobalMonoBehavior<InGameImpl>.Instance.hero.controller.SoundPlayer);
		if (udamanSoundThemePlayer != null)
		{
			if (schema.SoundEvent != null)
			{
				udamanSoundThemePlayer.PlaySoundEvent(schema.SoundEvent, schema.soundTheme);
			}
			else
			{
				udamanSoundThemePlayer.PlaySoundEvent("Spawn", schema.soundTheme);
			}
		}
	}

	private void OnGraveHandsAttack(string abilityID)
	{
	}

	private void OnNightOfTheDeadAttack(string abilityID)
	{
	}

	private void OnReviveAttack(string abilityID)
	{
		if (mainData != null && ModeAvailabilityRules.IsBaseZombieHeroId(mainData.id))
		{
			if (mZombieReviveAttackResolved)
			{
				return;
			}
			mZombieReviveAttackResolved = true;
		}
		base.health = base.maxHealth;
		if (WeakGlobalMonoBehavior<InGameImpl>.Instance.GetGate(base.ownerId) != null)
		{
			WeakGlobalMonoBehavior<InGameImpl>.Instance.GetGate(base.ownerId).Revive();
		}
		base.controller.startedDieAnim = false;
		List<Character> playerCharacters = WeakGlobalInstance<CharactersManager>.Instance.GetPlayerCharacters(1 - base.ownerId);
		foreach (Character item in playerCharacters)
		{
			if (!(item is Gate) && !(item is Hero))
			{
				if (item.isBoss)
				{
					item.RecievedAttack(EAttackType.Holy, Mathf.Floor(item.health * 0.5f), this);
				}
				else
				{
					item.RecievedAttack(EAttackType.Holy, item.maxHealth, this);
				}
			}
		}
	}

	public void SwitchToCursedWeapon(GameObject weaponPrefab)
	{
		if (IsBonusGhostHero())
		{
			ApplyBonusGhostWeaponlessLoadout();
		}
		else if (weaponPrefab != null)
		{
			WeakGlobalMonoBehavior<InGameImpl>.Instance.RunAfterDelay(RestoreMeleeWeapon, 15f);
			DestroyMeleeWeaponPrefabs();
			base.meleeWeaponPrefab = weaponPrefab;
		}
	}

	private void OnGroundShockAttack(string abilityID)
	{
		float num = float.Parse(Singleton<AbilitiesDatabase>.Instance.GetAttribute(abilityID, "spawnOffset"));
		Vector3 value = base.position;
		value.z += num;
		value.y = WeakGlobalInstance<RailManager>.Instance.GetY(value.z);
		SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource(string.Format("Assets/Game/Resources/{0}.prefab", Singleton<AbilitiesDatabase>.Instance.GetAttribute(abilityID, "fx")), 1);
		if (cachedResource != null)
		{
			GameObjectPool.DefaultObjectPool.Acquire(cachedResource.Resource as GameObject, value, Quaternion.identity);
		}
	}

	private void OnReviveDone()
	{
		ResetInvulnToDefault();
		OnSpecialAttackDone();
	}

	private void OnSpecialAttackDone()
	{
		mPerformingSpecialAttack = false;
	}

	private void RestoreMeleeWeapon()
	{
		DestroyMeleeWeaponPrefabs();
		if (BossRoomActor.IsGuest(mainData.id)) return;
		if (!IsBonusGhostHero())
		{
			WeaponSchema meleeWeapon = mainData.MeleeWeapon;
			List<GameObject> list = new List<GameObject>();
			int level = Singleton<Profile>.Instance.GetMeleeWeaponLevel(mainData.id);
			if (base.ownerId != 0)
			{
				level = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.meleeLevel;
			}
			WeaponLevelSchema level2 = meleeWeapon.GetLevel(level);
			list.Add(level2.prefab);
			if (meleeWeapon.isDualWield)
			{
				list.Add((!(level2.prefab2 != null)) ? level2.prefab : level2.prefab2);
			}
			base.meleeWeaponPrefabAsList = list;
			AdjustHeroBalancedWeaponUpgradeGlow();
			AdjustHeroAttackWeaponUpgradeGlow();
			AdjustHeroAbilityWeaponUpgradeGlow();
			AdjustHeroDefenseWeaponUpgradeGlow();
			AdjustHeroLeadershipWeaponUpgradeGlow();
			AdjustZombieHeroWeaponUpgradeGlow();
		}
	}

	private bool IsBonusGhostHero()
	{
		return mainData != null && ModeAvailabilityRules.IsBonusWaveHeroId(mainData.id);
	}

	private void ApplyBonusGhostNonAttackingStats()
	{
		if (IsBonusGhostHero())
		{
			base.meleeAttackRange = 0f;
			base.meleeDamage = 0f;
			base.meleeAttackFrequency = 0f;
			base.bowAttackRange = 0f;
			base.bowDamage = 0f;
			base.bowAttackFrequency = 0f;
			base.bowProjectile = "None";
			base.knockbackPower = 0;
			base.knockbackPowerRanged = 0;
			base.singleAttackTarget = null;
			NoAttack = true;
		}
	}

	private void UpdateBonusGhostNonAttackingState()
	{
		NoAttack = true;
		base.singleAttackTarget = null;
		SetRangeAttackMode(false);
		SetMeleeWeaponTrailVisible(false);
		ApplyBonusGhostWeaponlessLoadout();
	}

	private void ApplyBonusGhostWeaponlessLoadout()
	{
		if (IsBonusGhostHero())
		{
			mMPMeleeWeaponUpgradePrefab = null;
			mMPRangedWeaponUpgradePrefab = null;
			DestroyMeleeWeaponPrefabs();
			DestroyRangedWeaponPrefab();
			SetMeleeWeaponTrailVisible(false);
			RemoveBonusGhostWeaponJointChildren();
		}
	}

	private void RemoveBonusGhostWeaponJointChildren()
	{
		if (!(base.controller == null) && !(base.controller.autoPaperdoll == null))
		{
			RemoveBonusGhostWeaponJointChildren("melee_weapon");
			RemoveBonusGhostWeaponJointChildren("melee_weapon_2");
			RemoveBonusGhostWeaponJointChildren("ranged_weapon");
		}
	}

	private void RemoveBonusGhostWeaponJointChildren(string jointLabel)
	{
		AutoPaperdoll.LabeledJoint jointData = base.controller.autoPaperdoll.GetJointData(jointLabel);
		if (jointData == null || jointData.joint == null)
		{
			return;
		}
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < jointData.joint.childCount; i++)
		{
			Transform child = jointData.joint.GetChild(i);
			if (ShouldRemoveBonusGhostWeaponJointChild(child))
			{
				list.Add(child.gameObject);
			}
		}
		foreach (GameObject item in list)
		{
			if (item != null)
			{
				GameObjectPool.DefaultObjectPool.Release(item);
			}
		}
	}

	private bool ShouldRemoveBonusGhostWeaponJointChild(Transform child)
	{
		if (child == null)
		{
			return false;
		}
		string name = child.name;
		return name.IndexOf("Weapon", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Glow", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Katana", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Bow", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Sword", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Dagger", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Staff", StringComparison.OrdinalIgnoreCase) >= 0 || child.GetComponent<MeleeWeaponTrail>() != null || child.GetComponent<ParticleSystem>() != null;
	}

	private void RestoreRangedWeapon()
	{
		if (HasRifleUpgrade)
		{
			return;
		}
		DestroyRangedWeaponPrefab();
		if (BossRoomActor.IsGuest(mainData.id)) return;
		if (!IsBonusGhostHero())
		{
			WeaponSchema rangedWeapon = mainData.RangedWeapon;
			int level = Singleton<Profile>.Instance.GetRangedWeaponLevel(mainData.id);
			if (base.ownerId != 0)
			{
				level = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.bowLevel;
			}
			base.rangedWeaponPrefab = rangedWeapon.GetLevel(level).prefab;
			AdjustHeroBalancedWeaponUpgradeGlow();
			AdjustHeroDefenseWeaponUpgradeGlow();
			AdjustHeroLeadershipWeaponUpgradeGlow();
		}
	}

	private void AdjustHeroBalancedWeaponUpgradeGlow()
	{
		if (mainData == null || !string.Equals(mainData.id, "HeroBalanced"))
		{
			return;
		}
		foreach (GameObject meleeWeaponPrefabAs in base.meleeWeaponPrefabAsList)
		{
			AdjustWeaponUpgradeGlow(meleeWeaponPrefabAs, 0.25f);
		}
		AdjustWeaponUpgradeGlow(base.rangedWeaponPrefab, 0.25f);
	}

	private void AdjustHeroAttackWeaponUpgradeGlow()
	{
		if (mainData == null || !string.Equals(mainData.id, "HeroAttack"))
		{
			return;
		}
		foreach (GameObject meleeWeaponPrefabAs in base.meleeWeaponPrefabAsList)
		{
			AdjustWeaponUpgradeGlow(meleeWeaponPrefabAs, 0.435f);
		}
	}

	private void AdjustHeroDefenseWeaponUpgradeGlow()
	{
		if (mainData == null || !string.Equals(mainData.id, "HeroDefense"))
		{
			return;
		}
		foreach (GameObject meleeWeaponPrefabAs in base.meleeWeaponPrefabAsList)
		{
			AdjustWeaponUpgradeGlow(meleeWeaponPrefabAs, 0.045f, 0.78f);
		}
		AdjustWeaponUpgradeGlow(base.rangedWeaponPrefab, 0.045f, 0.78f);
	}

	private void AdjustHeroAbilityWeaponUpgradeGlow()
	{
		if (mainData == null || !string.Equals(mainData.id, "HeroAbility"))
		{
			return;
		}
		foreach (GameObject meleeWeaponPrefabAs in base.meleeWeaponPrefabAsList)
		{
			AdjustWeaponUpgradeGlow(meleeWeaponPrefabAs, 0.508f);
		}
	}

	private void AdjustHeroLeadershipWeaponUpgradeGlow()
	{
		if (mainData == null || !string.Equals(mainData.id, "HeroLeadership"))
		{
			return;
		}
		foreach (GameObject meleeWeaponPrefabAs in base.meleeWeaponPrefabAsList)
		{
			AdjustWeaponUpgradeGlow(meleeWeaponPrefabAs, 0.505f);
		}
		AdjustWeaponUpgradeGlow(base.rangedWeaponPrefab, 0.505f);
	}

	private void AdjustZombieHeroWeaponUpgradeGlow()
	{
		if (mainData == null || !ModeAvailabilityRules.IsZombieExclusiveHeroId(mainData.id))
		{
			return;
		}
		foreach (GameObject meleeWeaponPrefabAs in base.meleeWeaponPrefabAsList)
		{
			AdjustWeaponUpgradeGlow(meleeWeaponPrefabAs, 37.64f);
		}
	}

	private void AdjustHeroDefenseArmorGlowForRightToLeft(GameObject spawnedFx, GameObject sourceFx)
	{
		if (spawnedFx == null || sourceFx == null || mainData == null || !string.Equals(mainData.id, "HeroDefense") || (!sourceFx.name.StartsWith("HeroDefenseUpgrade1") && !sourceFx.name.StartsWith("HeroDefenseUpgrade3")))
		{
			return;
		}
		Transform transform = spawnedFx.transform.Find("Glow");
		if (!(transform == null))
		{
			Vector3 localPosition = transform.localPosition;
			if (Singleton<Profile>.Exists && Singleton<Profile>.Instance.inMultiplayerWave && base.LeftToRight)
			{
				localPosition.x = -0.59f;
				localPosition.z = -0.18f;
				transform.localPosition = localPosition;
			}
			else if (Singleton<Profile>.Exists && Singleton<Profile>.Instance.inMultiplayerWave && !base.LeftToRight)
			{
				localPosition.x = 0.33f;
				transform.localPosition = localPosition;
			}
		}
	}

	private void AdjustWeaponUpgradeGlow(GameObject gameObject, float zOffset)
	{
		AdjustWeaponUpgradeGlow(gameObject, float.NaN, zOffset);
	}

	private void AdjustWeaponUpgradeGlow(GameObject gameObject, float yOffset, float zOffset)
	{
		if (gameObject == null)
		{
			return;
		}
		if (IsSorceressStaffUpgradeWeapon(gameObject))
		{
			zOffset = 0.937f;
		}
		else if (IsSorceressStaffWeapon(gameObject))
		{
			zOffset = 0.756f;
		}
		else if (IsDaimyoSwordWeapon(gameObject))
		{
			zOffset = 0.9f;
		}
		Transform transform = null;
		Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(true);
		Transform[] array = componentsInChildren;
		foreach (Transform transform2 in array)
		{
			if (transform2 != null && transform2.name.StartsWith("WeaponsCollectionsGlow"))
			{
				transform = transform2;
				break;
			}
			if (transform == null && transform2 != null && string.Equals(transform2.name, "Glow") && transform2.GetComponent<ParticleSystem>() != null)
			{
				transform = transform2;
			}
		}
		if (transform != null)
		{
			Vector3 localPosition = transform.localPosition;
			if (!float.IsNaN(yOffset))
			{
				localPosition.y = yOffset;
			}
			localPosition.z = zOffset;
			transform.localPosition = localPosition;
		}
	}

	private bool IsSorceressStaffUpgradeWeapon(GameObject gameObject)
	{
		string name = gameObject.name;
		return name.StartsWith("SorceressStaffUpgrade1PF") || name.StartsWith("SorceressStaffUpgrade2PF") || name.StartsWith("SorceressStaffUpgrade3PF");
	}

	private bool IsSorceressStaffWeapon(GameObject gameObject)
	{
		string name = gameObject.name;
		return name.StartsWith("SorceressStaffPF") || name.StartsWith("SorceressStaffUpgrade1PF") || name.StartsWith("SorceressStaffUpgrade2PF") || name.StartsWith("SorceressStaffUpgrade3PF");
	}

	private bool IsDaimyoSwordWeapon(GameObject gameObject)
	{
		string name = gameObject.name;
		return name.StartsWith("DiamyoSwordUpgrade2PF") || name.StartsWith("DiamyoSwordUpgrade3PF");
	}

	public void onMoveLeft()
	{
		if (base.health > 0f && !mPerformingSpecialAttack)
		{
			if (base.controller.walkDirection == FacingType.Right)
			{
				base.controller.StopWalking();
			}
			else
			{
				base.controller.StartWalkLeft();
			}
			if (base.controller.IsRunningBack)
			{
				SetRangeAttackMode(false);
			}
		}
	}

	public void onMoveRight()
	{
		if (base.health > 0f && !mPerformingSpecialAttack)
		{
			if (base.controller.walkDirection == FacingType.Left)
			{
				base.controller.StopWalking();
			}
			else
			{
				base.controller.StartWalkRight();
			}
			if (base.controller.IsRunningBack)
			{
				SetRangeAttackMode(false);
			}
		}
	}

	public void onDontMove()
	{
		if (base.health > 0f && base.controller.isMoving)
		{
			base.controller.StopWalking();
		}
	}

	private GameObject FindChildWithTag(GameObject go, string tagName)
	{
		return TraverseHierarchy(go.transform, tagName);
	}

	private GameObject TraverseHierarchy(Transform root, string tagName)
	{
		foreach (Transform item in root)
		{
			if (item.gameObject.tag == tagName)
			{
				return item.gameObject;
			}
			GameObject gameObject = TraverseHierarchy(item, tagName);
			if (gameObject != null)
			{
				return gameObject;
			}
		}
		return null;
	}

	public List<Character> GetEnemiesAhead(float range)
	{
		if (mIsLeftToRightGameplay)
		{
			return WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRange(base.controller.position.z, base.controller.position.z + range, 1 - base.ownerId);
		}
		return WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRange(base.controller.position.z - range, base.controller.position.z, 1 - base.ownerId);
	}

	public List<Character> GetEnemiesAheadMaxCount(float range, int maxCount)
	{
		if (mIsLeftToRightGameplay)
		{
			return WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRangeMaxCount(base.controller.position.z, base.controller.position.z + range, 1 - base.ownerId, maxCount);
		}
		return WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRangeMaxCount(base.controller.position.z - range, base.controller.position.z, 1 - base.ownerId, maxCount);
	}

	public List<Character> GetEnemiesAround(float range)
	{
		return WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRange(base.controller.position.z - range, base.controller.position.z + range, 1 - base.ownerId);
	}

	private bool CheckAbilitySelected(string abilityID)
	{
		string[] array = ((base.ownerId == 0) ? Singleton<Profile>.Instance.GetSelectedAbilities().ToArray() : Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.abilityIdList.ToArray());
		string[] array2 = array;
		string[] array3 = array2;
		foreach (string text in array3)
		{
			if (abilityID == text)
			{
				return true;
			}
		}
		return false;
	}

	protected override GameObject GetMeleeUpgradeEffect()
	{
		if (IsBonusGhostHero())
		{
			return null;
		}
		return mMPMeleeWeaponUpgradePrefab;
	}

	protected override GameObject GetRangedUpgradeEffect()
	{
		if (IsBonusGhostHero())
		{
			return null;
		}
		return mMPRangedWeaponUpgradePrefab;
	}

	public override void PerformKnockback(Character target, int knockbackPower, bool force, Vector3 positionAdjust)
	{
		if (base.LeftToRight && !target.isPlayer && !target.isBase && !target.isBoss && WeakGlobalMonoBehavior<InGameImpl>.Exists)
		{
			Pit pit = WeakGlobalMonoBehavior<InGameImpl>.Instance.Pit;
			if (pit != null && pit.TryTaking(target))
			{
				BoxCollider area = pit.Area;
				positionAdjust.x = area.transform.position.x - target.position.x;
				float value = target.transform.position.z + (positionAdjust.z + 1f) * (0f - (float)target.controller.facing);
				value = Mathf.Clamp(value, pit.Range.left, pit.Range.right);
				if (target.LeftToRight)
				{
					positionAdjust.z = Mathf.Min(value - target.transform.position.z, 0f);
				}
				else
				{
					positionAdjust.z = Mathf.Max(value - target.transform.position.z, 0f);
				}
				positionAdjust.y = Mathf.Max(positionAdjust.y, 4f);
				if (target.TryKnockback(knockbackPower, force, positionAdjust))
				{
					pit.CatchTarget(target);
				}
				return;
			}
		}
		positionAdjust.z = (positionAdjust.z + 1f) * (0f - (float)target.controller.facing);
		target.TryKnockback(knockbackPower, force, positionAdjust);
	}
}
