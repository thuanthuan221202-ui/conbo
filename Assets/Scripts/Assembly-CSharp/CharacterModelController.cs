using System;
using System.Collections.Generic;
using UnityEngine;

public class CharacterModelController : TaggedAnimPlayerController
{
	public enum EPostDeathAction
	{
		vanish = 0,
		melt = 1,
		ascend = 2,
		stay = 3
	}

	public delegate void ChargeMoveAction(float oldZPos, float newZPos);

	private const string kHeroBalancedId = "HeroBalanced";

	private const string kOniId = "Oni";

	private const string kOniBlueId = "Oni_Blue";

	private const string kOniSmallId = "OniSmall";

	private const string kTengushingenAirId = "TengushingenAir";

	private const string kWayundoId = "Wayundo";

	private const string kWayundoFireId = "WayundoFire";

	private const string kWayundoMetalId = "WayundoMetal";

	private const string kFarmerBigId = "FarmerBig";

	private const string kFemaleWarriorBigId = "FemaleWarriorBig";

	private const string kHSamuraiId = "HSamurai";

	private const string kHSamuraiBigId = "HSamuraiBig";

	private const string kHSamuraiSilverId = "HSamuraiSilver";

	private const string kHandmaidenId = "Handmaiden";

	private const string kHarionagoId = "Harionago";

	private const string kNobunagaBigId = "NobunagaBig";

	private const string kOnmorakiId = "Onmoraki";

	private const string kOnmorakiAltId = "OnmorakiAlt";

	private const string kChochinobakeRedId = "ChochinobakeRed";

	private const string kNobusumaId = "Nobusuma";

	private const string kNobusumaAltId = "NobusumaAlt";

	private const string kSamuraiShieldId = "SamuraiShield";

	private const string kSamuraiShieldGreen1Id = "SamuraiShield_Green1";

	private const string kSamuraiShiledIce2Id = "SamuraiShiled_Ice2";

	private const string kSamuraiRiflemanId = "SamuraiRifleman";

	private const string kSwordsmithId = "Swordsmith";

	private const string kSuperFarmerId = "SuperFarmer";

	private const string kSuperFarmerPlatinumId = "SuperFarmer_Platinum";

	private const string kAkanameId = "Akaname";

	private const string kNecromancerId = "Necromancer";

	private const string kZombieHero2Id = "ZombieHero_2";

	private const string kZombieHeroId = "ZombieHero";

	private const string kBuffIconJointLabel = "buff_icon";

	private const string kKatanaSlashJointLabel = "katana_slash_fx";

	private const string kKatanaSlashEffectName = "KatanaSlash";

	private const string kLifeStealEffectName = "LifeSteal";

	private const float kLifeStealRuntimeParticleScale = 0.35f;

	private const float kLifeStealRuntimeMaxParticleSize = 0.35f;

	private static readonly Vector3 kKatanaSlashEffectOffset = new Vector3(-1.6f, 0.100000024f, 0.9575274f);

	private const float kZombieHeroRightToLeftLifeStealYOffset = 0.6f;

	private const float kZombieHeroRightToLeftLifeStealZOffset = -2.5f;

	private const float kZombieHeroLeftToRightLifeStealExtraZOffset = 3f;

	private const float kZombieHeroBackpedalArrowLocalX = -0.08f;

	private const float kZombieHeroBackpedalArrowLocalY = -15f;

	private const float kZombieHeroWalkArrowLocalX = -0.08f;

	private const float kZombieHeroWalkArrowLocalY = -10f;

	private static readonly Vector3 kOniSmallBuffIconExtraOffset = new Vector3(0f, 2.62f, 0.18f);

	private static readonly Vector3 kOniSmallBuffIconScale = new Vector3(2.5f, 2.5f, 2.5f);

	private static readonly Vector3 kOniBuffIconExtraOffset = new Vector3(0f, 1.92f, 0.36f);

	private static readonly Vector3 kOniBuffIconScale = new Vector3(2f, 2f, 2f);

	private const float kOniBlueBuffIconY = 3.61f;

	private const float kOniBlueBuffIconZ = 0.23f;

	private static readonly Vector3 kOniBlueBuffIconScale = new Vector3(1.5f, 1.5f, 1.5f);

	private static readonly Vector3 kTengushingenAirBuffIconExtraOffset = new Vector3(0f, 0.94f, 0.23f);

	private static readonly Vector3 kWayundoBuffIconExtraOffset = new Vector3(0f, 0.79f, 0f);

	private static readonly Vector3 kWayundoBuffIconScale = new Vector3(1.5f, 1.5f, 1.5f);

	private static readonly Vector3 kFarmerBigBuffIconExtraOffset = new Vector3(-0.471f, 0.012f, 0f);

	private static readonly Vector3 kFemaleWarriorBigBuffIconExtraOffset = new Vector3(0.034f, 0.278f, 0.227f);

	private static readonly Vector3 kHSamuraiBuffIconExtraOffset = new Vector3(0.233f, -0.74f, 0.23f);

	private static readonly Vector3 kHSamuraiBigBuffIconExtraOffset = new Vector3(-0.103f, 0.684f, 0.052f);

	private static readonly Vector3 kHandmaidenBuffIconExtraOffset = new Vector3(0f, -0.2f, 0f);

	private const float kHarionagoBuffIconY = 2.02f;

	private const float kHarionagoBuffIconZ = 0.35f;

	private static readonly Vector3 kNobunagaBigBuffIconExtraOffset = new Vector3(0f, 0f, 0.298f);

	private static readonly Vector3 kOnmorakiBuffIconExtraOffset = new Vector3(0f, 1.52f, 0.16f);

	private static readonly Vector3 kOnmorakiBuffIconScale = new Vector3(1.5f, 1.5f, 1.5f);

	private static readonly Vector3 kChochinobakeRedBuffIconExtraOffset = new Vector3(0f, 1.24f, 0f);

	private static readonly Vector3 kNobusumaBuffIconExtraOffset = new Vector3(0f, 1.07f, -0.03f);

	private static readonly Vector3 kSamuraiShieldBuffIconExtraOffset = new Vector3(0.25f, 0f, 0.272f);

	private static readonly Vector3 kSamuraiRiflemanBuffIconExtraOffset = new Vector3(0f, 0f, 0.07f);

	private static readonly Vector3 kSwordsmithBuffIconExtraOffset = new Vector3(-0.241f, 1.572f, 0f);

	private static readonly Vector3 kSuperFarmerBuffIconExtraOffset = new Vector3(-0.137f, 0.897f, 0.09f);

	private const float kAkanameBuffIconY = 1.46f;

	private const float kAkanameBuffIconZ = 0.18f;

	private static readonly Vector3 kAkanameBuffIconScale = new Vector3(0.8f, 0.8f, 0.8f);

	private const float kNecromancerBuffIconY = 3.25f;

	private const float kNecromancerBuffIconZ = 0.21f;

	private static readonly Vector3 kNecromancerBuffIconScale = new Vector3(1.5f, 1.5f, 1.5f);

	private const float kZombieHeroBuffIconY = 195.5f;

	private const float kZombieHeroBuffIconZ = 6.64f;

	private static readonly Vector3 kZombieHeroBuffIconScale = new Vector3(90f, 90f, 90f);

	public const float kSpeedDefault = 1f;

	private const float kAimRotationSpeed = 150f;

	private const float kAimResetSpeed = 150f;

	private const float kKnockbackSpeed = 2f;

	private const float kKnockbackArcHeight = 0.62f;

	private const float kSimulatedKnockbackLandTime = 0.25f;

	private const float kKnockbackLandSmoothSpeed = 7f;

	private const float kJumpTime = 0.75f;

	private const float kJumpSpeed = 3f;

	private const float kJumpArcHeight = 1.25f;

	private const float kSimulatedJumpLandTime = 0f;

	private const float kMaxBackpedalTime = 1.3f;

	private const float kFacingTowardTurnSpeed = 180f;

	private const float kResetFacingTurnSpeed = 180f;

	private const float kKnockbackGravityAccel = 9.8f;

	public const float kKnockbackDistance = 1f;

	public bool attackActive;

	public float animatedWalkSpeed = 1f;

	public GameObject arrowImpactEffect;

	public GameObject bladeImpactEffect;

	public GameObject bladeCriticalImpactEffect;

	public GameObject bluntImpactEffect;

	public GameObject bluntCriticalImpactEffect;

	public bool snapToGround = true;

	private float mMaxBackPedalTime = 1.3f;

	public Action onMeleeAttackDelivery;

	public Action onRangedAttackDelivery;

	public Action<bool> onMeleeAttack;

	private Transform mCachedTransform;

	private float mSpeed;

	private float mConstraintLeft;

	private float mConstraintRight;

	private float mSpeedModifier = 1f;

	private bool mUseDefaultIdleAnimationSpeed;

	private float mImpactPauseTime;

	private FacingType mWalkDirection;

	private FacingType mFacing;

	private bool mAttackDeliveryTriggered;

	private int mUpdatesNoSnap = 1;

	private int mUpdatesUntilNextSnap;

	private bool mUseRangedAttackIdle;

	private bool mUseCowerIdle;

	private bool mPlayingHurtAnim;

	private bool mPlayingVictoryAnim;

	private bool mZombieHeroArrowPoseOffsetApplied;

	private bool mFirstUpdate;

	private bool mAttacking;

	private float mStunnedTimer;

	private string mStunAnimName = "stun";

	private float mKnockbackTime;

	private float mTotalKnockbackTime;

	private float mKnockbackAcceleration;

	private Vector3 mKnockbackVelocity;

	private float mJumpTime;

	private AutoPaperdoll mAutoPaperdoll;

	private UdamanSoundThemePlayer mSoundPlayer;

	private GameObject mProjectileInstance;

	private Action mOnAttackDelivery;

	private EPostDeathAction mPostDeathAction;

	private bool mStartedPostDeathAction;

	private float? mAimAngle;

	private float? mHeadAngle;

	private List<GameObject> mMaterialSwitchIgnoreObjects = new List<GameObject>(1);

	private float mScaleTarget = 1f;

	private float mScaleRate;

	private float mOldScale = 1f;

	private float mScale = 1f;

	private CharacterModelController mAttachedCharacter;

	private Transform mAttachedToXForm;

	public Material materialOverride { get; set; }

	public float MaxBackPedalTime
	{
		get
		{
			return mMaxBackPedalTime;
		}
		set
		{
			mMaxBackPedalTime = value;
		}
	}

	public Vector3 KnockbackTargetPoint { get; private set; }

	public float KnockbackTime
	{
		get
		{
			return mKnockbackTime;
		}
		private set
		{
			mKnockbackTime = value;
		}
	}

	public Vector3 KnockbackVelocity
	{
		get
		{
			return mKnockbackVelocity;
		}
		private set
		{
			mKnockbackVelocity = value;
		}
	}

	public AutoPaperdoll autoPaperdoll
	{
		get
		{
			return mAutoPaperdoll;
		}
	}

	public Vector3 position
	{
		get
		{
			return mCachedTransform.position;
		}
		set
		{
			mCachedTransform.position = value;
		}
	}

	public float speed
	{
		get
		{
			return mSpeed;
		}
		set
		{
			mSpeed = value;
		}
	}

	public float constraintLeft
	{
		get
		{
			return mConstraintLeft;
		}
		set
		{
			mConstraintLeft = value;
		}
	}

	public float constraintRight
	{
		get
		{
			return mConstraintRight;
		}
		set
		{
			mConstraintRight = value;
		}
	}

	public FacingType facing
	{
		get
		{
			return mFacing;
		}
		set
		{
			SetFacing(value);
		}
	}

	public float baseFacingAngle
	{
		get
		{
			return (mFacing == FacingType.Left) ? 180 : 0;
		}
	}

	public override float speedModifier
	{
		get
		{
			return mSpeedModifier;
		}
		set
		{
			if (mWalkDirection == FacingType.Unchanged)
			{
				base.baseAnimSpeed = value;
				if (value < mSpeedModifier)
				{
					base.currAnimSpeed = value;
				}
			}
			if (value >= 0f)
			{
				mSpeedModifier = value;
			}
			else
			{
				mSpeedModifier = 1f;
			}
		}
	}

	public float impactPauseTime
	{
		get
		{
			return mImpactPauseTime;
		}
		set
		{
			mImpactPauseTime = value;
		}
	}

	public Action animEndedCallback
	{
		set
		{
			base.currAnimChangedCallback = (Action)Delegate.Combine(base.currAnimChangedCallback, value);
		}
	}

	public string ProjectileType { get; private set; }

	public bool startedDieAnim { get; set; }

	public bool readyToVanish
	{
		get
		{
			return startedDieAnim && !isAnimationPlaying && mPostDeathAction == EPostDeathAction.vanish;
		}
	}

	public bool isMoving
	{
		get
		{
			return mWalkDirection != FacingType.Unchanged;
		}
	}

	public bool isEffectivelyIdle
	{
		get
		{
			return !isInHurtState && !isPitThrown && (base.actionAnimState == null || base.actionAnim == "backpedalturn" || mPlayingVictoryAnim);
		}
	}

	public bool isInKnockback
	{
		get
		{
			return mKnockbackTime > 0f;
		}
	}

	public bool isPitThrown { get; set; }

	public bool isInJump
	{
		get
		{
			return mJumpTime > 0f;
		}
	}

	public bool isInHurtState
	{
		get
		{
			return mKnockbackTime != 0f || mPlayingHurtAnim || mStunnedTimer > 0f || startedDieAnim;
		}
	}

	public string currentAnimation
	{
		get
		{
			if (base.actionAnimState == null)
			{
				return base.baseAnim;
			}
			return base.currAnim;
		}
	}

	public bool isAnimationPlaying
	{
		get
		{
			return !IsDone();
		}
	}

	public float currentAnimationLength
	{
		get
		{
			return base.currAnimState.length;
		}
	}

	public float xPos { get; set; }

	public float stunnedTimer
	{
		get
		{
			return mStunnedTimer;
		}
		set
		{
			if (value > 0f && IsStunImmune())
			{
				ClearStun();
				return;
			}
			mStunnedTimer = value;
			if (mStunnedTimer > 0f)
			{
				ForceHeavyZombieArcherStunTransition();
			}
		}
	}

	public bool stunImmune { get; set; }

	public Character ownerCharacter { get; set; }

	public UdamanSoundThemePlayer SoundPlayer
	{
		get
		{
			return mSoundPlayer;
		}
	}

	public ChargeMoveAction onChargeMove { get; set; }

	public int updatesNoSnap
	{
		get
		{
			return mUpdatesNoSnap;
		}
		set
		{
			mUpdatesNoSnap = value;
		}
	}

	public FacingType walkDirection
	{
		get
		{
			return mWalkDirection;
		}
	}

	public bool isCharging { get; set; }

	public CharacterModelController target { get; set; }

	public string CollectionFxCharacterId { get; set; }

	public int CollectionFxOwnerId { get; set; }

	public bool isAttacking
	{
		get
		{
			return mAttacking;
		}
		private set
		{
			mAttacking = value;
		}
	}

	private static string NormalizeProjectileHolderName(string rawName)
	{
		if (!string.IsNullOrEmpty(rawName) && rawName.StartsWith("Golden", StringComparison.OrdinalIgnoreCase))
		{
			return rawName.Substring("Golden".Length);
		}
		return rawName ?? string.Empty;
	}

	private static bool IsLZombieArcherName(string normalizedName)
	{
		return !string.IsNullOrEmpty(normalizedName) && normalizedName.StartsWith("lzombiearcher", StringComparison.OrdinalIgnoreCase);
	}

	private bool IsPlayingVictoryOrVictoryLoopAnim()
	{
		string a = currentAnimation;
		return string.Equals(a, "victory", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "victoryloop", StringComparison.OrdinalIgnoreCase);
	}

	private bool ShouldSkipLZombieArcherArrowForce()
	{
		return IsPlayingVictoryOrVictoryLoopAnim();
	}

	private bool HasArrowProjectileInstance()
	{
		return mProjectileInstance != null && mProjectileInstance.name.IndexOf("Arrow", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private void ResetLZombieArcherArrowForVictoryAnim()
	{
		if (HasArrowProjectileInstance() && IsLZombieArcherName(NormalizeProjectileHolderName(mCachedTransform.name)) && ShouldSkipLZombieArcherArrowForce())
		{
			mAutoPaperdoll.AttachObjectToJoint(mProjectileInstance, "arrow", true);
		}
	}

	private void ApplyLZombieArcherArrowForce()
	{
		if (mProjectileInstance != null)
		{
			mProjectileInstance.transform.localPosition = new Vector3(-0.171f, 0.301f, 0.106f);
			mProjectileInstance.transform.localEulerAngles = new Vector3(12.63f, 105.84f, -114.23f);
		}
	}

	private bool ShouldForceZombieHeroArrowPose()
	{
		float localX;
		float localY;
		return TryGetZombieHeroArrowPoseOffset(out localX, out localY);
	}

	private bool TryGetZombieHeroArrowPoseOffset(out float localX, out float localY)
	{
		localX = 0f;
		localY = 0f;
		if (!IsZombieHeroController())
		{
			return false;
		}
		if (IsPlayingBackpedalAnim())
		{
			localX = -0.08f;
			localY = -15f;
			return true;
		}
		if (IsPlayingWalkAnim())
		{
			localX = -0.08f;
			localY = -10f;
			return true;
		}
		return false;
	}

	private bool IsPlayingBackpedalAnim()
	{
		return IsBackpedalAnimName(currentAnimation) || IsBackpedalAnimName(base.baseAnim);
	}

	private bool IsPlayingWalkAnim()
	{
		return IsWalkAnimName(currentAnimation) || IsWalkAnimName(base.baseAnim);
	}

	private static bool IsBackpedalAnimName(string animName)
	{
		return string.Equals(animName, "backpedal", StringComparison.OrdinalIgnoreCase) || string.Equals(animName, "backpedalturn", StringComparison.OrdinalIgnoreCase) || string.Equals(animName, "runback", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsWalkAnimName(string animName)
	{
		return string.Equals(animName, "walk", StringComparison.OrdinalIgnoreCase);
	}

	private void ApplyZombieHeroArrowPoseForce()
	{
		float localX;
		float localY;
		if (HasArrowProjectileInstance() && TryGetZombieHeroArrowPoseOffset(out localX, out localY))
		{
			Vector3 localPosition = mProjectileInstance.transform.localPosition;
			AutoPaperdoll.LabeledJoint jointData = mAutoPaperdoll.GetJointData("arrow");
			if (jointData != null && jointData.transformOffset != null)
			{
				localPosition.x = jointData.transformOffset.position.x + localX;
				localPosition.y = jointData.transformOffset.position.y + localY;
			}
			else
			{
				localPosition.x = localX;
				localPosition.y = localY;
			}
			mProjectileInstance.transform.localPosition = localPosition;
			mZombieHeroArrowPoseOffsetApplied = true;
		}
	}

	private void RemoveZombieHeroArrowPoseForce()
	{
		if (!mZombieHeroArrowPoseOffsetApplied)
		{
			return;
		}
		if (HasArrowProjectileInstance() && IsZombieHeroController())
		{
			AutoPaperdoll.LabeledJoint jointData = mAutoPaperdoll.GetJointData("arrow");
			if (jointData != null && jointData.transformOffset != null)
			{
				Vector3 localPosition = mProjectileInstance.transform.localPosition;
				localPosition.x = jointData.transformOffset.position.x;
				localPosition.y = jointData.transformOffset.position.y;
				mProjectileInstance.transform.localPosition = localPosition;
			}
		}
		mZombieHeroArrowPoseOffsetApplied = false;
	}

	private void UpdateZombieHeroArrowPoseForce()
	{
		if (ShouldForceZombieHeroArrowPose())
		{
			ApplyZombieHeroArrowPoseForce();
		}
		else
		{
			RemoveZombieHeroArrowPoseForce();
		}
	}

	private bool IsHeavyZombieArcher()
	{
		string text = NormalizeProjectileHolderName(base.gameObject.name);
		if (text.EndsWith("(Clone)", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(0, text.Length - "(Clone)".Length);
		}
		return string.Equals(text, "HZombieArcher", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "heavyzombiearcher", StringComparison.OrdinalIgnoreCase);
	}

	private bool IsWarriorHorse()
	{
		string text = NormalizeProjectileHolderName(base.gameObject.name);
		if (text.EndsWith("(Clone)", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(0, text.Length - "(Clone)".Length);
		}
		return string.Equals(text, "warriorhorse", StringComparison.OrdinalIgnoreCase);
	}

	private void ForceHeavyZombieArcherStunTransition()
	{
		if (IsHeavyZombieArcher() && !startedDieAnim)
		{
			string text = (HasAnim(mStunAnimName) ? mStunAnimName : ((!HasAnim("stun")) ? string.Empty : "stun"));
			if (!string.IsNullOrEmpty(text))
			{
				StopWalking();
				attackActive = false;
				mAttackDeliveryTriggered = false;
				base.currAnimDoneCallback = null;
				mOnAttackDelivery = null;
				isAttacking = false;
				LoopStunAnim(text);
			}
		}
	}

	public void SetUseDefaultIdleAnimationSpeed(bool enabled)
	{
		mUseDefaultIdleAnimationSpeed = enabled;
	}

	private bool IsStunImmune()
	{
		return stunImmune || (ownerCharacter != null && ownerCharacter.IsProtectedByNightOfTheDead);
	}

	public void ClearStun()
	{
		if (!(mStunnedTimer <= 0f))
		{
			mStunnedTimer = 0f;
			SetBaseAnimToIdle();
		}
	}

	public void Awake()
	{
		startedDieAnim = false;
		xPos = 0f;
		mFirstUpdate = true;
		mConstraintLeft = 0f;
		mConstraintRight = 0f;
		mSpeedModifier = 1f;
		mImpactPauseTime = 0f;
		mWalkDirection = FacingType.Unchanged;
		mAttackDeliveryTriggered = false;
		mUpdatesNoSnap = 1;
		mUpdatesUntilNextSnap = 0;
		mUseRangedAttackIdle = false;
		mUseCowerIdle = false;
		mPlayingHurtAnim = false;
		mPlayingVictoryAnim = false;
		attackActive = false;
		mAttacking = false;
		mStartedPostDeathAction = false;
		mZombieHeroArrowPoseOffsetApplied = false;
		mStunnedTimer = 0f;
		stunImmune = false;
		mStunAnimName = "stun";
		mKnockbackTime = 0f;
		mProjectileInstance = null;
		riflePose = null;
		horseArcherRoot = horseArcherHead = null;
		saddlePose = null;
		ProjectileType = string.Empty;
		mOnAttackDelivery = null;
		mPostDeathAction = EPostDeathAction.vanish;
		mAimAngle = null;
		mHeadAngle = null;
		mScaleTarget = 1f;
		mScaleRate = 0f;
		mOldScale = 1f;
		mScale = 1f;
		base.transform.localScale = GetControllerScale(1f);
		base.transform.localRotation = Quaternion.identity;
		mAttachedCharacter = null;
		mSpeed = 1f;
		mCachedTransform = base.transform;
		SetFacing(FacingType.Right);
		if (mAutoPaperdoll == null)
		{
			mAutoPaperdoll = GetComponent<AutoPaperdoll>();
		}
		ClearStaleProjectileAttachments();
		if (mSoundPlayer == null)
		{
			mSoundPlayer = GetComponent<UdamanSoundThemePlayer>();
		}
		UpdateRandomAnimSets();
		isCharging = false;
		mMaterialSwitchIgnoreObjects.Clear();
		Init();
		ResetAnimGroups();
		if (base.animPlayer != null)
		{
			base.paused = false;
		}
	}

	public void ResetPaperdoll()
	{
		mAutoPaperdoll = GetComponent<AutoPaperdoll>();
	}

	public void Start()
	{
		xPos = mCachedTransform.position.x;
		if (snapToGround && WeakGlobalInstance<RailManager>.Instance != null)
		{
			mCachedTransform.position = new Vector3(Mathf.Clamp(xPos, WeakGlobalInstance<RailManager>.Instance.GetMinX(mCachedTransform.position.z), WeakGlobalInstance<RailManager>.Instance.GetMaxX(mCachedTransform.position.z)), WeakGlobalInstance<RailManager>.Instance.GetY(mCachedTransform.position.z), mCachedTransform.position.z);
		}
		Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			renderer.enabled = false;
			if (materialOverride != null)
			{
				renderer.sharedMaterial = materialOverride;
			}
		}
		isPitThrown = false;
	}

	public void Update()
	{
		if (mFirstUpdate)
		{
			mFirstUpdate = false;
			PlaySoundEvent("Spawn");
			Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>();
			Renderer[] array = componentsInChildren;
			foreach (Renderer renderer in array)
			{
				renderer.enabled = true;
			}
		}
		if (startedDieAnim)
		{
			mStunnedTimer = 0f;
			mWalkDirection = FacingType.Unchanged;
		}
		else if (mStunnedTimer > 0f)
		{
			mStunnedTimer = Mathf.Max(0f, mStunnedTimer - Time.deltaTime);
			if (mStunnedTimer <= 0f)
			{
				SetBaseAnimToIdle();
			}
		}
		UpdateScale();
		if (mAttachedCharacter != null)
		{
			mAttachedCharacter.transform.localPosition = Vector3.zero;
		}
		UpdateZombieHeroArrowPoseForce();
		if (impactPauseTime > 0f)
		{
			base.paused = true;
			impactPauseTime -= Time.deltaTime;
			if (!(impactPauseTime <= 0f))
			{
				return;
			}
			impactPauseTime = 0f;
		}
		else if (base.paused)
		{
			base.paused = false;
		}
		if (startedDieAnim)
		{
			if (mKnockbackTime != 0f)
			{
				UpdateKnockback();
			}
			else if (mJumpTime != 0f)
			{
				UpdateJump();
			}
			if (!isAnimationPlaying && mKnockbackTime == 0f && mJumpTime == 0f && mPostDeathAction != EPostDeathAction.vanish && mPostDeathAction != EPostDeathAction.stay)
			{
				StartPostDeathAction();
			}
			UpdateAttackDelivery();
		}
		else if (isCharging)
		{
			UpdateCharging();
		}
		else
		{
			UpdateWalking();
			UpdateAttackDelivery();
		}
	}

	public override void PlayAnimation(string anim)
	{
		mPlayingVictoryAnim = false;
		base.PlayAnimation(anim);
	}

	public void ShowRoomWalk()
	{
		SetBaseAnim("walk");
		if (base.animPlayer.baseAnimState != null)
		{
			base.animPlayer.baseAnimTime = UnityEngine.Random.Range(0f, base.animPlayer.baseAnimState.length);
		}
		facing = mWalkDirection;
	}

	public void StartWalkLeft()
	{
		if (!isInHurtState)
		{
			mWalkDirection = FacingType.Left;
			StartWalkAnim();
		}
	}

	public void StartWalkRight()
	{
		if (!isInHurtState)
		{
			mWalkDirection = FacingType.Right;
			StartWalkAnim();
		}
	}

	private void StartWalkAnim()
	{
		mPlayingVictoryAnim = false;
		if (mWalkDirection != facing && HasResolvedAnimation("backpedal"))
		{
			if (base.baseAnim == "backpedal" && HasResolvedAnimation("runback") && base.currAnimTime >= MaxBackPedalTime)
			{
				if (base.baseAnim != "runback")
				{
					SetBaseAnim("runback");
					PlayAnimation("backpedalturn");
				}
			}
			else if (base.baseAnim != "runback")
			{
				SetBaseAnim("backpedal");
			}
		}
		else
		{
			SetBaseAnim("walk");
			facing = mWalkDirection;
		}
		if (currentAnimation != "backpedalturn")
		{
			RevertToBaseAnim();
		}
	}

	public void StopWalking()
	{
		mWalkDirection = FacingType.Unchanged;
		SetBaseAnimToIdle();
	}

	public void Idle()
	{
		StopWalking();
		if (!isInHurtState)
		{
			RevertToBaseAnim();
		}
	}

	public void PlayVictoryAnim()
	{
		if (mPlayingVictoryAnim)
		{
			return;
		}
		if (!HasAnim("victory"))
		{
			if (HasAnim("idle"))
			{
				StopWalking();
				PlayAnimGroupRandom("idle", WrapMode.Loop);
				mPlayingVictoryAnim = true;
			}
			return;
		}
		bool flag = HasAnim("victoryloop");
		StopWalking();
		PlayAnimGroupRandom("victory", flag ? WrapMode.Once : WrapMode.Loop);
		ResetLZombieArcherArrowForVictoryAnim();
		if (flag)
		{
			base.currAnimDoneCallback = (TaggedAnimPlayer.TaggedAnimCallback)Delegate.Combine(base.currAnimDoneCallback, (TaggedAnimPlayer.TaggedAnimCallback)delegate
			{
				PlayAnimGroup("victoryloop", WrapMode.Loop);
				ResetLZombieArcherArrowForVictoryAnim();
			});
		}
		mPlayingVictoryAnim = true;
	}

	public void Attack(float inMaxTime)
	{
		StopWalking();
		PlayAnimation("attack", inMaxTime);
		attackActive = false;
		mAttackDeliveryTriggered = false;
		animEndedCallback = ClearAttackCallback;
		mOnAttackDelivery = onMeleeAttackDelivery;
		isAttacking = true;
		if (onMeleeAttack != null)
		{
			onMeleeAttack(true);
		}
	}

	private static AnimationClip rifleAttackTag;
	private CombatRigPose riflePose;
	private Transform horseArcherRoot, horseArcherHead;
	private CombatRigPose saddlePose;

	internal bool IsRunningBack
	{
		get { return base.baseAnim == "runback"; }
	}

	internal void BindHorseArcher()
	{
		Animation model = animPlayer != null ? animPlayer.jointAnimation : null;
		Transform root = model ? model.transform.Find("horsearcherhorse:skeleton_root_joint") : null;
		if (!root || root == horseArcherRoot) return;
		horseArcherRoot = root;
		foreach (Transform joint in root.GetComponentsInChildren<Transform>(true))
			if (joint.name == "horsearcher:Sam_head_a_jnt") horseArcherHead = joint;
	}

	internal void SetRiflePose(GameObject weapon)
	{
		Animation model = animPlayer != null ? animPlayer.jointAnimation : null;
		riflePose = weapon != null && model != null ? CombatRigPose.ForRifle(model.transform, weapon.transform) : null;
		if (riflePose != null)
		{
			riflePose.Apply(horseArcherRoot ? "rangedattack" : "idle", 0f);
		}
	}

	internal void SetMountedAnimation(Animation horse)
	{
		animPlayer.SetMountedAnimation(horse);
		animNamePrefix = horse != null ? "horse" : string.Empty;
		allowUnprefixedAnimations = horse != null;
		saddlePose = horse != null && animPlayer.jointAnimation != null ? CombatRigPose.ForSaddle(animPlayer.jointAnimation.transform) : null;
	}

	internal Vector3 FireRifle(Vector3 fallback)
	{
		Vector3 position = fallback;
		if (riflePose != null)
		{
			riflePose.Apply("rangedattack", CombatRigPose.RifleFirePhase);
			position = riflePose.GetMuzzlePosition(fallback);
		}
		GameObject prefab = Resources.Load<GameObject>("fx/GunFire");
		if (prefab != null)
		{
			GameObject effect = GameObjectPool.DefaultObjectPool.Acquire(prefab);
			effect.transform.SetPositionAndRotation(position, transform.rotation);
			EffectKiller.AddKiller(effect, GameObjectPool.DefaultObjectPool);
		}
		return position;
	}

	private bool PlayRifleAttack(float inMaxTime)
	{
		if (riflePose == null)
		{
			return false;
		}
		if (rifleAttackTag == null)
		{
			AnimationClip original = Resources.Load<AnimationClip>("characters/samurairifleman/samurairifleman_anim_tags/rangedattack");
			if (original == null)
			{
				return false;
			}
			rifleAttackTag = Instantiate(original);
			rifleAttackTag.name = "riflefire";
			// FireRifle spawns the same effect at the retargeted muzzle.
			rifleAttackTag.events = Array.FindAll(original.events, entry => entry.functionName != "SpawnEffectPrefab");
		}
		animPlayer.AddTaggedClip(rifleAttackTag);
		mPlayingVictoryAnim = false;
		base.currAnim = "rangedattack";
		float playbackSpeed = Mathf.Max(speedModifier, rifleAttackTag.length / Mathf.Max(0.01f, inMaxTime));
		animPlayer.PlayAnim(rifleAttackTag.name, animPlayer.defaultBlendSpeed, WrapMode.Once, playbackSpeed);
		return true;
	}

	private void UpdateEquipmentPoses()
	{
		if (saddlePose != null && animPlayer.baseAnimState != null &&
			(currentAnimation == "backpedal" || !HasAnim("horse" + currentAnimation)))
		{
			bool turning = currentAnimation == "backpedalturn" && animPlayer.actionAnimState != null;
			string movement = turning ? "backpedalturn" : base.baseAnim;
			AnimationState timing = turning ? animPlayer.actionAnimState : animPlayer.baseAnimState;
			// The stock horsebackpedal rig clip only animates horse joints.
			string ride = turning || movement == "runback" || movement == "walk" ? "horse" + movement : "horseidle";
			float phase = turning ? Mathf.Clamp01(timing.normalizedTime) : Mathf.Repeat(timing.normalizedTime, 1f);
			saddlePose.Apply(ride, phase, alignMountedTorso: IsBackpedalAnimName(currentAnimation));
		}
		if (riflePose == null || startedDieAnim || isInHurtState)
		{
			return;
		}
		AnimationState shot = animPlayer.actionAnimState;
		if (shot != null && shot.clip == rifleAttackTag)
		{
			riflePose.Apply("rangedattack", shot.normalizedTime);
		}
		else if (horseArcherRoot)
		{
			// The foot soldier parks the prop off-screen in idle. Hold the
			// ready frame and let the horse animate underneath the rider.
			riflePose.Apply("rangedattack", 0f);
		}
		else if (isMoving && animPlayer.baseAnimState != null)
		{
			riflePose.Apply("walk", Mathf.Repeat(animPlayer.baseAnimState.normalizedTime, 1f));
		}
		else if (currentAnimation == "idle" || currentAnimation == "rangedattackidle")
		{
			riflePose.Apply("idle", 0f);
		}
	}

	public void RangeAttack(float inMaxTime)
	{
		if (!PlayRifleAttack(inMaxTime))
		{
			SetArrowVisible(true);
			if (HasAnim("rangedattack"))
			{
				PlayAnimation("rangedattack", inMaxTime);
			}
			else if (HasAnim("cast"))
			{
				PlayAnimation("cast", inMaxTime);
			}
		}
		StopWalking();
		SetBaseAnim("rangedattackidle");
		attackActive = false;
		mAttackDeliveryTriggered = false;
		animEndedCallback = ClearAttackCallback;
		mOnAttackDelivery = onRangedAttackDelivery;
		base.currAnimDoneCallback = DeliverAttackOnAnimDone;
	}

	public void SetUseRangedAttackIdle(bool useRangedIdle)
	{
		mUseRangedAttackIdle = useRangedIdle;
		if (isEffectivelyIdle && !isMoving)
		{
			SetBaseAnimToIdle();
		}
	}

	public void SetUseCowerIdle(bool useCowerIdle)
	{
		if (mUseCowerIdle != useCowerIdle)
		{
			mUseCowerIdle = useCowerIdle;
			if (isEffectivelyIdle && !isMoving)
			{
				SetBaseAnimToIdle();
			}
		}
	}

	public void PlaySoundEvent(string theSoundEvent)
	{
		if (WeakGlobalMonoBehavior<InGameImpl>.Exists && (bool)mSoundPlayer)
		{
			mSoundPlayer.PlaySoundEvent(theSoundEvent);
		}
	}

	private void AdjustHeroBalancedKatanaSlashForRightToLeft(GameObject spawnedEffect, GameObject effectPrefab, string theJointLabel)
	{
		if (spawnedEffect == null || effectPrefab == null || !string.Equals(theJointLabel, "katana_slash_fx", StringComparison.Ordinal))
		{
			return;
		}
		bool flag = effectPrefab.name.StartsWith("KatanaSlash", StringComparison.OrdinalIgnoreCase);
		bool flag2 = effectPrefab.name.StartsWith("LifeSteal", StringComparison.OrdinalIgnoreCase);
		if (!flag && !flag2)
		{
			return;
		}
		bool flag3 = Singleton<PlayModesManager>.Exists && Singleton<PlayModesManager>.Instance.gameDirection == PlayModesManager.GameDirection.RightToLeft;
		if (flag2)
		{
			if (IsZombieHeroController())
			{
				Vector3 vector = spawnedEffect.transform.position;
				vector.y += 0.6f;
				vector.z += -2.5f;
				if (!flag3)
				{
					vector.z += 3f;
				}
				spawnedEffect.transform.position = vector;
			}
			else
			{
				Vector3 vector2 = kKatanaSlashEffectOffset;
				if (flag3)
				{
					vector2.x = 0f - vector2.x;
				}
				spawnedEffect.transform.position = base.transform.position + vector2;
			}
		}
		if (((flag && string.Equals(base.gameObject.name, "HeroBalanced", StringComparison.Ordinal)) || flag2) && ShouldFlipAdjustedEffectScale(flag, flag2, flag3))
		{
			Vector3 localScale = spawnedEffect.transform.localScale;
			localScale.x = 0f - Mathf.Abs(localScale.x);
			spawnedEffect.transform.localScale = localScale;
		}
	}

	private bool ShouldFlipAdjustedEffectScale(bool isKatanaSlash, bool isLifeSteal, bool isRightToLeft)
	{
		if (isLifeSteal)
		{
			return !isRightToLeft;
		}
		return isKatanaSlash && isRightToLeft;
	}

	private bool IsZombieHeroController()
	{
		if (!(ownerCharacter is Hero))
		{
			return false;
		}
		string text = NormalizeProjectileHolderName(base.gameObject.name);
		if (text.EndsWith("(Clone)", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(0, text.Length - "(Clone)".Length);
		}
		return string.Equals(text, "ZombieHero_2", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "ZombieHero", StringComparison.OrdinalIgnoreCase);
	}

	private bool ShouldDestroySpawnedEffectAfterCleanup(GameObject effectPrefab, string theJointLabel)
	{
		return effectPrefab != null && string.Equals(theJointLabel, "katana_slash_fx", StringComparison.Ordinal) && effectPrefab.name.StartsWith("LifeSteal", StringComparison.OrdinalIgnoreCase);
	}

	private GameObject InstantiateEffectAtJoint(GameObject effectPrefab, string theJointLabel, bool andAttach, out bool destroyAfterCleanup)
	{
		destroyAfterCleanup = ShouldDestroySpawnedEffectAfterCleanup(effectPrefab, theJointLabel);
		if (!destroyAfterCleanup)
		{
			return mAutoPaperdoll.InstantiateObjectOnJoint(effectPrefab, theJointLabel, andAttach);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(effectPrefab);
		mAutoPaperdoll.ApplyObjectToJoint(gameObject, null, theJointLabel, andAttach, andAttach, true);
		ScaleLifeStealLegacyParticles(gameObject);
		return gameObject;
	}

	private static void ScaleLifeStealLegacyParticles(GameObject spawnedEffect)
	{
		if (spawnedEffect == null)
		{
			return;
		}
		if (spawnedEffect.GetComponentInChildren<ParticleSystem>() != null)
		{
			return;
		}
		Material mat = Resources.Load<Material>("fx/materials/lifesteal_main");
		if (mat == null)
		{
			mat = Resources.Load<Material>("fx/materials/purple_burst");
		}
		if (mat == null)
		{
			return;
		}
		GameObject psObj = new GameObject("LifeStealShurikenFX");
		psObj.transform.SetParent(spawnedEffect.transform, false);
		ParticleSystem ps = psObj.AddComponent<ParticleSystem>();
		var main = ps.main;
		main.duration = 0.6f;
		main.loop = false;
		main.startLifetime = 0.45f;
		main.startSpeed = 2.2f;
		main.startSize = 0.85f;
		main.startColor = new Color(0.75f, 0.25f, 1f, 0.95f);
		main.maxParticles = 24;
		var emission = ps.emission;
		emission.rateOverTime = 0f;
		emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 14) });
		var shape = ps.shape;
		shape.shapeType = ParticleSystemShapeType.Sphere;
		shape.radius = 0.5f;
		ParticleSystemRenderer psr = psObj.GetComponent<ParticleSystemRenderer>();
		if (psr != null)
		{
			psr.material = mat;
		}
		ps.Play();
	}

	private void AdjustCharacterSpecificJointSpawn(GameObject spawnedObject, string theJointLabel)
	{
		if (!(spawnedObject == null) && string.Equals(theJointLabel, "buff_icon", StringComparison.Ordinal))
		{
			if (string.Equals(base.gameObject.name, "Oni_Blue", StringComparison.OrdinalIgnoreCase))
			{
				Vector3 localPosition = spawnedObject.transform.localPosition;
				localPosition.y = 3.61f;
				localPosition.z = 0.23f;
				spawnedObject.transform.localPosition = localPosition;
				spawnedObject.transform.localScale = kOniBlueBuffIconScale;
			}
			else if (string.Equals(base.gameObject.name, "Oni", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kOniBuffIconExtraOffset;
				spawnedObject.transform.localScale = kOniBuffIconScale;
			}
			else if (string.Equals(base.gameObject.name, "OniSmall", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kOniSmallBuffIconExtraOffset;
				spawnedObject.transform.localScale = kOniSmallBuffIconScale;
			}
			else if (string.Equals(base.gameObject.name, "TengushingenAir", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kTengushingenAirBuffIconExtraOffset;
			}
			else if (string.Equals(base.gameObject.name, "Wayundo", StringComparison.OrdinalIgnoreCase) || string.Equals(base.gameObject.name, "WayundoFire", StringComparison.OrdinalIgnoreCase) || string.Equals(base.gameObject.name, "WayundoMetal", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kWayundoBuffIconExtraOffset;
				spawnedObject.transform.localScale = kWayundoBuffIconScale;
			}
			else if (string.Equals(base.gameObject.name, "FarmerBig", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kFarmerBigBuffIconExtraOffset;
			}
			else if (string.Equals(base.gameObject.name, "FemaleWarriorBig", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kFemaleWarriorBigBuffIconExtraOffset;
			}
			else if (string.Equals(base.gameObject.name, "HSamurai", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kHSamuraiBuffIconExtraOffset;
			}
			else if (string.Equals(base.gameObject.name, "HSamuraiBig", StringComparison.OrdinalIgnoreCase) || string.Equals(base.gameObject.name, "HSamuraiSilver", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kHSamuraiBigBuffIconExtraOffset;
			}
			else if (string.Equals(base.gameObject.name, "Handmaiden", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kHandmaidenBuffIconExtraOffset;
			}
			else if (string.Equals(base.gameObject.name, "Harionago", StringComparison.OrdinalIgnoreCase))
			{
				Vector3 localPosition2 = spawnedObject.transform.localPosition;
				localPosition2.y = 2.02f;
				localPosition2.z = 0.35f;
				spawnedObject.transform.localPosition = localPosition2;
			}
			else if (string.Equals(base.gameObject.name, "NobunagaBig", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kNobunagaBigBuffIconExtraOffset;
			}
			else if (string.Equals(base.gameObject.name, "ChochinobakeRed", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kChochinobakeRedBuffIconExtraOffset;
			}
			else if (string.Equals(base.gameObject.name, "Onmoraki", StringComparison.OrdinalIgnoreCase) || string.Equals(base.gameObject.name, "OnmorakiAlt", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kOnmorakiBuffIconExtraOffset;
				spawnedObject.transform.localScale = kOnmorakiBuffIconScale;
			}
			else if (string.Equals(base.gameObject.name, "Nobusuma", StringComparison.OrdinalIgnoreCase) || string.Equals(base.gameObject.name, "NobusumaAlt", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kNobusumaBuffIconExtraOffset;
			}
			else if (string.Equals(base.gameObject.name, "SamuraiShield", StringComparison.OrdinalIgnoreCase) || string.Equals(base.gameObject.name, "SamuraiShield_Green1", StringComparison.OrdinalIgnoreCase) || string.Equals(base.gameObject.name, "SamuraiShiled_Ice2", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kSamuraiShieldBuffIconExtraOffset;
			}
			else if (string.Equals(base.gameObject.name, "SamuraiRifleman", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kSamuraiRiflemanBuffIconExtraOffset;
			}
			else if (string.Equals(base.gameObject.name, "Swordsmith", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kSwordsmithBuffIconExtraOffset;
			}
			else if (string.Equals(base.gameObject.name, "SuperFarmer", StringComparison.OrdinalIgnoreCase) || string.Equals(base.gameObject.name, "SuperFarmer_Platinum", StringComparison.OrdinalIgnoreCase))
			{
				spawnedObject.transform.localPosition += kSuperFarmerBuffIconExtraOffset;
			}
			else if (string.Equals(base.gameObject.name, "Akaname", StringComparison.OrdinalIgnoreCase))
			{
				Vector3 localPosition3 = spawnedObject.transform.localPosition;
				localPosition3.y = 1.46f;
				localPosition3.z = 0.18f;
				spawnedObject.transform.localPosition = localPosition3;
				spawnedObject.transform.localScale = kAkanameBuffIconScale;
			}
			else if (string.Equals(base.gameObject.name, "Necromancer", StringComparison.OrdinalIgnoreCase))
			{
				Vector3 localPosition4 = spawnedObject.transform.localPosition;
				localPosition4.y = 3.25f;
				localPosition4.z = 0.21f;
				spawnedObject.transform.localPosition = localPosition4;
				spawnedObject.transform.localScale = kNecromancerBuffIconScale;
			}
			else if (string.Equals(base.gameObject.name, "ZombieHero_2", StringComparison.OrdinalIgnoreCase))
			{
				Vector3 localPosition5 = spawnedObject.transform.localPosition;
				localPosition5.y = 195.5f;
				localPosition5.z = 6.64f;
				spawnedObject.transform.localPosition = localPosition5;
				spawnedObject.transform.localScale = kZombieHeroBuffIconScale;
			}
		}
	}

	public GameObject SpawnEffectAtJoint(GameObject effectPrefab, string theJointLabel, bool andAttach)
	{
		if (!WeakGlobalMonoBehavior<InGameImpl>.Exists)
		{
			return null;
		}
		bool destroyAfterCleanup;
		GameObject gameObject = InstantiateEffectAtJoint(effectPrefab, theJointLabel, andAttach, out destroyAfterCleanup);
		ResetSpawnedParticleSystems(gameObject);
		AdjustHeroBalancedKatanaSlashForRightToLeft(gameObject, effectPrefab, theJointLabel);
		AdjustCharacterSpecificJointSpawn(gameObject, theJointLabel);
		EffectKiller effectKiller = EffectKiller.AddKiller(gameObject, GameObjectPool.DefaultObjectPool);
		if (destroyAfterCleanup && effectKiller != null)
		{
			effectKiller.effectPool = null;
		}
		AddMaterialSwitchIgnoreObj(gameObject);
		return gameObject;
	}

	public GameObject SpawnEffectAtJoint(GameObject effectPrefab, string theJointLabel, bool andAttach, float maxTime)
	{
		if (!WeakGlobalMonoBehavior<InGameImpl>.Exists)
		{
			return null;
		}
		bool destroyAfterCleanup;
		GameObject gameObject = InstantiateEffectAtJoint(effectPrefab, theJointLabel, andAttach, out destroyAfterCleanup);
		ResetSpawnedParticleSystems(gameObject);
		AdjustHeroBalancedKatanaSlashForRightToLeft(gameObject, effectPrefab, theJointLabel);
		AdjustCharacterSpecificJointSpawn(gameObject, theJointLabel);
		EffectKiller effectKiller = EffectKiller.AddKiller(gameObject, GameObjectPool.DefaultObjectPool);
		if (destroyAfterCleanup && effectKiller != null)
		{
			effectKiller.effectPool = null;
		}
		effectKiller.maxLifetime = maxTime;
		AddMaterialSwitchIgnoreObj(gameObject);
		return gameObject;
	}

	public GameObject SpawnEffectAt(GameObject effectPrefab, Vector3 location)
	{
		if (!WeakGlobalMonoBehavior<InGameImpl>.Exists)
		{
			return null;
		}
		GameObject gameObject = GameObjectPool.DefaultObjectPool.Acquire(effectPrefab);
		gameObject.transform.position = location;
		ResetSpawnedParticleSystems(gameObject);
		EffectKiller.AddKiller(gameObject, GameObjectPool.DefaultObjectPool);
		AddMaterialSwitchIgnoreObj(gameObject);
		return gameObject;
	}

	private static void ResetSpawnedParticleSystems(GameObject spawnedEffect)
	{
		if (spawnedEffect == null)
		{
			return;
		}
		ParticleSystem[] componentsInChildren = spawnedEffect.GetComponentsInChildren<ParticleSystem>(true);
		ParticleSystem[] array = componentsInChildren;
		ParticleSystem[] array2 = array;
		foreach (ParticleSystem particleSystem in array2)
		{
			if (particleSystem != null)
			{
				particleSystem.Stop();
				particleSystem.Clear();
				particleSystem.Play();
			}
		}
	}

	public GameObject InstantiateObjectOnJoint(GameObject prefab, string theJointLabel)
	{
		GameObject gameObject = mAutoPaperdoll.InstantiateObjectOnJoint(prefab, theJointLabel, true);
		AdjustCharacterSpecificJointSpawn(gameObject, theJointLabel);
		return gameObject;
	}

	public void PerformSpecialAction(string theAnimName, Action onAttackDelivery)
	{
		StopWalking();
		PlayAnimation(theAnimName);
		attackActive = false;
		mAttackDeliveryTriggered = false;
		animEndedCallback = ClearAttackCallback;
		mOnAttackDelivery = onAttackDelivery;
		base.currAnimDoneCallback = DeliverAttackOnAnimDone;
	}

	public void PerformSpecialAction(string theAnimName, Action onAttackDelivery, float inMaxTime)
	{
		StopWalking();
		PlayAnimation(theAnimName, inMaxTime);
		attackActive = false;
		mAttackDeliveryTriggered = false;
		animEndedCallback = ClearAttackCallback;
		mOnAttackDelivery = onAttackDelivery;
		base.currAnimDoneCallback = DeliverAttackOnAnimDone;
	}

	public void PerformSpecialActionNoAttack(string theAnimName, Action onEndAnim)
	{
		StopWalking();
		PlayAnimation(theAnimName);
		attackActive = false;
		mAttackDeliveryTriggered = false;
		animEndedCallback = onEndAnim;
		mOnAttackDelivery = null;
	}

	public void PlayHurtAnim(string theAnimName)
	{
		if (HasAnim(theAnimName))
		{
			StopWalking();
			float num = speedModifier;
			mSpeedModifier = 1f;
			PlayAnimation(theAnimName);
			mSpeedModifier = num;
			mPlayingHurtAnim = true;
			animEndedCallback = ClearPlayingHurtAnim;
		}
	}

	public void LoopStunAnim(string theAnimName)
	{
		if (IsStunImmune())
		{
			ClearStun();
			return;
		}
		string theAnimName2 = theAnimName;
		if (!HasAnim(theAnimName2) && HasAnim("stun"))
		{
			theAnimName2 = "stun";
		}
		if (HasAnim(theAnimName2))
		{
			mStunAnimName = theAnimName2;
			StopWalking();
			SetBaseAnim(theAnimName2);
			RevertToBaseAnim(0f);
		}
	}

	public void Knockback(Vector3 addedTranslation)
	{
		StopWalking();
		if (HasAnim("knockback"))
		{
			float num = speedModifier;
			mSpeedModifier = 1f;
			PlayAnimation("knockback");
			mSpeedModifier = num;
		}
		else
		{
			RevertToBaseAnim();
		}
		Vector3 vector = addedTranslation;
		float num2 = addedTranslation.y + 0.62f;
		vector.y = 0f;
		KnockbackTargetPoint = base.transform.position + vector;
		float magnitude = vector.magnitude;
		float num3 = (mTotalKnockbackTime = magnitude / 2f);
		mKnockbackTime = mTotalKnockbackTime;
		mKnockbackVelocity = vector / magnitude * 2f;
		float num4 = 2f * num2 / num3;
		mKnockbackAcceleration = 4f * (num2 - num4 * num3) / (num3 * num3);
		mKnockbackVelocity.y = num4;
	}

	public void Jump()
	{
		StopWalking();
		mJumpTime = 0.75f;
	}

	public void DeliverAttack()
	{
		mAttackDeliveryTriggered = true;
		if (mOnAttackDelivery != null)
		{
			mOnAttackDelivery();
		}
	}

	public void Die()
	{
		Die("die", EPostDeathAction.vanish);
	}

	public void Die(string animName, EPostDeathAction postDeathAction)
	{
		if (startedDieAnim || mPlayingHurtAnim)
		{
			return;
		}
		startedDieAnim = true;
		mStartedPostDeathAction = false;
		mStunnedTimer = 0f;
		mWalkDirection = FacingType.Unchanged;
		StopWalking();
		ClearBaseAnim();
		speedModifier = 1f;
		if (mProjectileInstance != null)
		{
			HeroProjectileCollectionGlow.Release(mProjectileInstance);
			string text = NormalizeProjectileHolderName(mCachedTransform.name);
			bool flag = text.StartsWith("samuraiarcherice", StringComparison.OrdinalIgnoreCase) || text.StartsWith("Corrupt_SamuraiArcherIce", StringComparison.OrdinalIgnoreCase) || text.StartsWith("SamuraiArcherIceZombie", StringComparison.OrdinalIgnoreCase) || text.StartsWith("PFSamuraiarcherice2", StringComparison.OrdinalIgnoreCase) || text.StartsWith("PFSamuraiarchericePlat", StringComparison.OrdinalIgnoreCase);
			bool flag2 = IsLZombieArcherName(text);
			if (((text.StartsWith("samuraiarcher", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("samuraiarcherice", StringComparison.OrdinalIgnoreCase)) || text.StartsWith("PFSamuraiarcher2", StringComparison.OrdinalIgnoreCase) || text.StartsWith("PFSamuraiArcherPlat", StringComparison.OrdinalIgnoreCase)) && !flag)
			{
				mProjectileInstance.transform.localPosition = new Vector3(-0.07f, 0.05f, -0.03f);
				mProjectileInstance.transform.localEulerAngles = Vector3.zero;
			}
			else if (flag2)
			{
				mProjectileInstance.transform.localPosition = new Vector3(-0.029f, 0.096f, -0.091f);
				mProjectileInstance.transform.localEulerAngles = new Vector3(-37.6f, -9.6f, 142.2f);
			}
			else if (flag)
			{
				Vector3 localPosition = mProjectileInstance.transform.localPosition;
				mProjectileInstance.transform.localPosition = new Vector3(0.03f, localPosition.y, localPosition.z);
				Vector3 localEulerAngles = mProjectileInstance.transform.localEulerAngles;
				mProjectileInstance.transform.localEulerAngles = new Vector3(92.09f, localEulerAngles.y, localEulerAngles.z);
			}
		}
		if (HasAnim(animName))
		{
			PlayAnimation(animName);
			if (animName != null && animName == "dieexplode")
			{
				postDeathAction = EPostDeathAction.vanish;
			}
		}
		else if (animName == "die" && HasAnim("horsedie"))
		{
			PlayAnimation("horsedie");
			if (IsWarriorHorse() && postDeathAction == EPostDeathAction.ascend)
			{
				mPostDeathAction = EPostDeathAction.stay;
				base.currAnimDoneCallback = OnWarriorHorseDeathAnimDone;
				return;
			}
		}
		else
		{
			PlayAnimation("die");
		}
		mPostDeathAction = postDeathAction;
	}

	public void StartPostDeathAction()
	{
		if (!mStartedPostDeathAction)
		{
			mStartedPostDeathAction = true;
			switch (mPostDeathAction)
			{
			case EPostDeathAction.melt:
				mPostDeathAction = EPostDeathAction.stay;
				ModelMelter.MeltGameObject(base.gameObject, OnDieMeltDone);
				break;
			case EPostDeathAction.ascend:
				mPostDeathAction = EPostDeathAction.stay;
				ModelMelter.AscendGameObject(base.gameObject, OnDieMeltDone);
				break;
			}
		}
	}

	private void OnDieMeltDone()
	{
		mPostDeathAction = EPostDeathAction.vanish;
	}

	private void OnWarriorHorseDeathAnimDone(string animName)
	{
		ModelMelter.AscendGameObject(base.gameObject, OnDieMeltDone);
	}

	public void ShowArrow()
	{
		SetArrowVisible(true);
	}

	public void HideArrow()
	{
		SetArrowVisible(false);
	}

	internal void ClearAimingProjectile()
	{
		SetArrowVisible(false);
		ProjectileType = string.Empty;
	}

	public void SetArrowVisible(bool v, string type)
	{
		if (WeakGlobalInstance<ProjectileManager>.Instance.ProjectileShownWhileAiming(type))
		{
			ProjectileType = type;
			SetArrowVisible(v);
		}
	}

	public void SetArrowVisible(bool v)
	{
		if (BossRoomActor.IsGuest(CollectionFxCharacterId)) v = false;
		if (string.IsNullOrEmpty(ProjectileType))
		{
			return;
		}
		if (!v && mProjectileInstance != null)
		{
			HeroProjectileCollectionGlow.Release(mProjectileInstance);
			UnityEngine.Object.Destroy(mProjectileInstance);
			mProjectileInstance = null;
			mZombieHeroArrowPoseOffsetApplied = false;
		}
		else if (v && HasArrowProjectileInstance() && ShouldForceZombieHeroArrowPose())
		{
			ApplyZombieHeroArrowPoseForce();
		}
		else if (v && HasArrowProjectileInstance() && IsLZombieArcherName(NormalizeProjectileHolderName(mCachedTransform.name)) && !ShouldSkipLZombieArcherArrowForce())
		{
			ApplyLZombieArcherArrowForce();
		}
		else
		{
			if (!v || !(mProjectileInstance == null) || !mAutoPaperdoll.HasJoint("arrow"))
			{
				return;
			}
			ProjectileSchema projectileSchema = WeakGlobalInstance<ProjectileManager>.Instance[ProjectileType];
			mProjectileInstance = mAutoPaperdoll.InstantiateObjectOnJoint(projectileSchema.prefab, projectileSchema.material, "arrow");
			ProjectileAttachmentMarker.Mark(mProjectileInstance);
			string text = NormalizeProjectileHolderName(mCachedTransform.name);
			if (projectileSchema.prefab != null && projectileSchema.prefab.name.IndexOf("Arrow", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				bool flag = text.StartsWith("samuraiarcherice", StringComparison.OrdinalIgnoreCase) || text.StartsWith("Corrupt_SamuraiArcherIce", StringComparison.OrdinalIgnoreCase) || text.StartsWith("SamuraiArcherIceZombie", StringComparison.OrdinalIgnoreCase) || text.StartsWith("PFSamuraiarcherice2", StringComparison.OrdinalIgnoreCase) || text.StartsWith("PFSamuraiarchericePlat", StringComparison.OrdinalIgnoreCase);
				bool flag2 = IsLZombieArcherName(text);
				if (flag)
				{
					mProjectileInstance.transform.localPosition = new Vector3(-0.016f, 0.015f, 0.033f);
					mProjectileInstance.transform.localEulerAngles = new Vector3(-5.5f, 107f, -11.2f);
				}
				else if (flag2 && !ShouldSkipLZombieArcherArrowForce())
				{
					ApplyLZombieArcherArrowForce();
				}
				else if (((text.StartsWith("samuraiarcher", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("samuraiarcherice", StringComparison.OrdinalIgnoreCase)) || text.StartsWith("PFSamuraiArcher2", StringComparison.OrdinalIgnoreCase) || text.StartsWith("PFSamuraiArcherPlat", StringComparison.OrdinalIgnoreCase)) && !flag)
				{
					mProjectileInstance.transform.localEulerAngles = new Vector3(0f, 95.22f, 55.08f);
					mProjectileInstance.transform.localPosition = new Vector3(-0.067f, 0.062f, -0.002f);
				}
			}
			ApplyZombieHeroArrowPoseForce();
			HeroProjectileCollectionGlow.Attach(mProjectileInstance, CollectionFxCharacterId, CollectionFxOwnerId);
		}
	}

	private void ClearStaleProjectileAttachments()
	{
		ProjectileAttachmentMarker[] componentsInChildren = GetComponentsInChildren<ProjectileAttachmentMarker>(true);
		ProjectileAttachmentMarker[] array = componentsInChildren;
		foreach (ProjectileAttachmentMarker projectileAttachmentMarker in array)
		{
			if (!(projectileAttachmentMarker == null))
			{
				GameObject gameObject = projectileAttachmentMarker.gameObject;
				if (!(gameObject == null))
				{
					HeroProjectileCollectionGlow.Release(gameObject);
					gameObject.transform.parent = null;
					gameObject.SetActive(false);
					UnityEngine.Object.Destroy(gameObject);
				}
			}
		}
	}

	public void AimTowards(string projectileType, Vector3 targetPos)
	{
		if (isPitThrown)
		{
			return;
		}
		AutoPaperdoll.LabeledJoint jointData = autoPaperdoll.GetJointData("aim_angle");
		if (jointData == null || jointData.joint == null)
		{
			return;
		}
		Transform joint = jointData.joint;
		Vector3 vector = WeakGlobalInstance<ProjectileManager>.Instance.ProjectileAimPosForTarget(projectileType, autoPaperdoll.GetJointPosition("projectile_spawn"), targetPos);
		Vector3 vector2 = vector - joint.position;
		Vector3 vector3 = vector2;
		vector3.y = 0f;
		float num = Vector3.Angle(vector3, vector2);
		if (vector2.y < 0f)
		{
			num = 0f - num;
		}
		if (!mAimAngle.HasValue)
		{
			mAimAngle = 0f;
		}
		mAimAngle = Mathf.MoveTowardsAngle(mAimAngle.Value, num, 150f * Time.deltaTime);
		jointData = autoPaperdoll.GetJointData("aim_angle_2");
		if (jointData != null && !(jointData.joint == null))
		{
			Transform joint2 = jointData.joint;
			vector2 = targetPos - joint2.position;
			vector3 = vector2;
			vector3.y = 0f;
			float num2 = Vector3.Angle(vector3, vector2);
			if (vector2.y < 0f)
			{
				num2 = 0f - num2;
			}
			if (joint2.IsChildOf(joint))
			{
				num2 -= num;
			}
			if (!mHeadAngle.HasValue)
			{
				mHeadAngle = 0f;
			}
			mHeadAngle = Mathf.MoveTowardsAngle(mHeadAngle.Value, num2, 150f * Time.deltaTime);
		}
	}

	public void ResetAimAngle()
	{
		if (isPitThrown)
		{
			return;
		}
		if (mAimAngle.HasValue)
		{
			mAimAngle = Mathf.MoveTowardsAngle(mAimAngle.Value, 0f, 150f * Time.deltaTime);
			if (mAimAngle == 0f)
			{
				mAimAngle = null;
			}
		}
		if (mHeadAngle.HasValue)
		{
			mHeadAngle = Mathf.MoveTowardsAngle(mHeadAngle.Value, 0f, 150f * Time.deltaTime);
			if (mHeadAngle == 0f)
			{
				mHeadAngle = null;
			}
		}
	}

	public void FaceTowards(Vector3 targetPos)
	{
		if (isPitThrown)
		{
			return;
		}
		Vector2 to = new Vector2(targetPos.z - mCachedTransform.position.z, targetPos.x - mCachedTransform.position.x);
		float num = Mathf.Abs(Vector2.Angle(Vector2.right, to));
		Vector3 eulerAngles = mCachedTransform.eulerAngles;
		if (num != eulerAngles.y)
		{
			if (targetPos.x < mCachedTransform.position.x)
			{
				num = 0f - num;
			}
			eulerAngles.y = Mathf.MoveTowardsAngle(eulerAngles.y, num, 180f * Time.deltaTime);
			mCachedTransform.eulerAngles = eulerAngles;
		}
	}

	public void ResetFacingAngle()
	{
		if (isPitThrown)
		{
			return;
		}
		float num = baseFacingAngle;
		Vector3 eulerAngles = mCachedTransform.eulerAngles;
		if (eulerAngles.y != num)
		{
			eulerAngles.y = Mathf.MoveTowardsAngle(eulerAngles.y, num, 180f * Time.deltaTime);
			if (isInHurtState)
			{
				eulerAngles.y = num;
			}
			mCachedTransform.eulerAngles = eulerAngles;
		}
	}

	public void Destroy()
	{
	}

	private void UpdateWalking()
	{
		if (impactPauseTime > 0f)
		{
			return;
		}
		if (mKnockbackTime != 0f)
		{
			UpdateKnockback();
			return;
		}
		float num = mSpeed * mSpeedModifier;
		if (base.baseAnim == "runback")
		{
			num *= Singleton<Config>.Instance.data.GetFloat(TextDBSchema.ChildKey("Game", "runbackspeedmult"));
		}
		float walkDenom = (animatedWalkSpeed > 25f) ? (animatedWalkSpeed * 0.01f) : Mathf.Max(0.1f, animatedWalkSpeed);
		if (mWalkDirection != FacingType.Unchanged)
		{
			num *= (float)mWalkDirection;
			MoveBy(num * Time.deltaTime);
			base.baseAnimSpeed = Mathf.Abs(num / walkDenom);
		}
		else if (mUseDefaultIdleAnimationSpeed)
		{
			base.baseAnimSpeed = mSpeedModifier;
		}
		else
		{
			base.baseAnimSpeed = Mathf.Abs(num / walkDenom);
		}
	}

	private void UpdateAttackDelivery()
	{
		if (mOnAttackDelivery == null)
		{
			return;
		}
		if (mAttackDeliveryTriggered || impactPauseTime > 0f)
		{
			if (!attackActive)
			{
				mAttackDeliveryTriggered = false;
			}
		}
		else if (attackActive)
		{
			DeliverAttack();
		}
	}

	private void UpdateCharging()
	{
		if (mJumpTime != 0f)
		{
			UpdateJump();
			return;
		}
		float z = base.transform.position.z;
		float num = 5f * Time.deltaTime * (float)facing;
		if (onChargeMove != null)
		{
			onChargeMove(z, z + num);
		}
		MoveBy(num);
	}

	private void MoveBy(float zDelta)
	{
		float z = mCachedTransform.position.z;
		float num = Mathf.Clamp(mCachedTransform.position.z + zDelta, mConstraintLeft, mConstraintRight);
		if ((impactPauseTime > 0f || zDelta == 0f) && z == num)
		{
			return;
		}
		mUpdatesUntilNextSnap--;
		if (snapToGround && mUpdatesUntilNextSnap <= 0 && WeakGlobalInstance<RailManager>.Instance != null)
		{
			mCachedTransform.position = new Vector3(Mathf.Clamp(xPos, WeakGlobalInstance<RailManager>.Instance.GetMinX(num), WeakGlobalInstance<RailManager>.Instance.GetMaxX(num)), WeakGlobalInstance<RailManager>.Instance.GetY(num), num);
			mUpdatesUntilNextSnap = mUpdatesNoSnap;
		}
		else
		{
			mCachedTransform.position = new Vector3(mCachedTransform.position.x, mCachedTransform.position.y, num);
		}
		if (facing == FacingType.Unchanged)
		{
			if (zDelta > 0f)
			{
				facing = FacingType.Right;
			}
			else if (zDelta < 0f)
			{
				facing = FacingType.Left;
			}
		}
	}

	private void UpdateKnockback()
	{
		if (mKnockbackTime < 0f)
		{
			float z = mCachedTransform.position.z;
			float y = mCachedTransform.position.y;
			if (snapToGround && WeakGlobalInstance<RailManager>.Instance != null)
			{
				float y2 = WeakGlobalInstance<RailManager>.Instance.GetY(z);
				y = Mathf.MoveTowards(y, y2, 7f * Time.deltaTime);
				mCachedTransform.position = new Vector3(mCachedTransform.position.x, y, z);
				if (Mathf.Abs(y - y2) <= 0.001f)
				{
					mKnockbackTime = 0f;
					ResumeStunAfterKnockbackIfNeeded();
					return;
				}
			}
			mKnockbackTime += Time.deltaTime;
			if (mKnockbackTime > 0f)
			{
				mKnockbackTime = 0f;
				ResumeStunAfterKnockbackIfNeeded();
			}
			return;
		}
		mKnockbackTime -= Time.deltaTime;
		float z2 = Mathf.Clamp(mCachedTransform.position.z + mKnockbackVelocity.z * Time.deltaTime, mConstraintLeft, mConstraintRight);
		float a = ((snapToGround && WeakGlobalInstance<RailManager>.Instance != null) ? WeakGlobalInstance<RailManager>.Instance.GetY(z2) : mCachedTransform.position.y);
		float y3 = mCachedTransform.position.y;
		if (mKnockbackTime <= 0f)
		{
			if (HasAnim("knockbackland") && !startedDieAnim && !mPlayingHurtAnim)
			{
				PlayAnimation("knockbackland");
			}
			mKnockbackTime = -0.25f;
			y3 = Mathf.Max(a, y3);
		}
		else
		{
			y3 += mKnockbackVelocity.y * Time.deltaTime;
			mKnockbackVelocity.y += mKnockbackAcceleration * Time.deltaTime;
			y3 = Mathf.Max(a, y3);
		}
		float x = mCachedTransform.position.x + mKnockbackVelocity.x * Time.deltaTime;
		mCachedTransform.position = new Vector3(x, y3, z2);
	}

	private void ResumeStunAfterKnockbackIfNeeded()
	{
		if (mStunnedTimer > 0f && !startedDieAnim && !mPlayingHurtAnim)
		{
			LoopStunAnim(mStunAnimName);
		}
	}

	private void UpdateJump()
	{
		if (mJumpTime < 0f)
		{
			mJumpTime += Time.deltaTime;
			if (mJumpTime > 0f)
			{
				mJumpTime = 0f;
			}
			return;
		}
		mJumpTime -= Time.deltaTime;
		float z = Mathf.Clamp(mCachedTransform.position.z + 3f * Time.deltaTime * (float)facing, mConstraintLeft, mConstraintRight);
		float num = ((snapToGround && WeakGlobalInstance<RailManager>.Instance != null) ? WeakGlobalInstance<RailManager>.Instance.GetY(z) : mCachedTransform.position.y);
		if (mJumpTime <= 0f)
		{
			if (HasAnim("jumpland") && !startedDieAnim && !mPlayingHurtAnim)
			{
				PlayAnimation("jumpland");
				mJumpTime = 0f;
			}
			else
			{
				mJumpTime = -0f;
			}
		}
		else
		{
			float num2 = mJumpTime / 0.75f - 0.5f;
			num += 1.25f - 5f * (num2 * num2);
		}
		float x = Mathf.Clamp(xPos, WeakGlobalInstance<RailManager>.Instance.GetMinX(z), WeakGlobalInstance<RailManager>.Instance.GetMaxX(z));
		mCachedTransform.position = new Vector3(x, num, z);
	}

	private void SetFacing(FacingType newFacing)
	{
		if (mFacing != newFacing)
		{
			Vector3 eulerAngles = mCachedTransform.eulerAngles;
			eulerAngles.y = ((newFacing == FacingType.Left) ? 180 : 0);
			mCachedTransform.eulerAngles = eulerAngles;
			mFacing = newFacing;
		}
	}

	private void SetBaseAnimToIdle()
	{
		if (mUseCowerIdle && HasAnim("cower"))
		{
			SetBaseAnim("cower");
		}
		else if (mUseRangedAttackIdle && HasAnim("rangedattackidle"))
		{
			SetBaseAnim("rangedattackidle");
		}
		else
		{
			SetBaseAnim("idle");
		}
	}

	private void LateUpdate()
	{
		if (!base.paused)
		{
			UpdateEquipmentPoses();
		}
		if (mAimAngle.HasValue && !base.paused && !(horseArcherRoot && riflePose != null))
		{
			AutoPaperdoll.LabeledJoint jointData = autoPaperdoll.GetJointData("aim_angle");
			if (jointData != null && !(jointData.joint == null))
			{
				Vector3 axis = mCachedTransform.rotation * Vector3.right;
				Quaternion quaternion = Quaternion.AngleAxis(0f - mAimAngle.Value, axis);
				Transform joint = jointData.joint;
				joint.rotation = quaternion * joint.rotation;
				jointData = autoPaperdoll.GetJointData("aim_angle_2");
				if (jointData != null && !(jointData.joint == null) && mHeadAngle.HasValue)
				{
					quaternion = Quaternion.AngleAxis(0f - mHeadAngle.Value, axis);
					joint = jointData.joint;
					joint.rotation = quaternion * joint.rotation;
				}
			}
		}
		UpdateZombieHeroArrowPoseForce();
		if (horseArcherRoot && !base.paused)
		{
			// This rig has a second skeleton parented to the saddle. Reflect
			// both together using the current facing, even in Rising.
			Vector3 scale = horseArcherRoot.localScale;
			scale.x = (facing == FacingType.Left ? -1f : 1f) * Mathf.Abs(scale.x);
			horseArcherRoot.localScale = scale;
			if (horseArcherHead && riflePose == null && !startedDieAnim)
				horseArcherHead.rotation = Quaternion.AngleAxis(facing == FacingType.Left ? -30f : 30f, Vector3.up) * horseArcherHead.rotation;
		}
	}

	private void ClearAttackCallback()
	{
		if (mAttacking && !isInHurtState && mOnAttackDelivery != null && !mAttackDeliveryTriggered && base.IsDone())
		{
			DeliverAttack();
		}
		base.currAnimDoneCallback = null;
		mOnAttackDelivery = null;
		isAttacking = false;
		if (onMeleeAttack != null)
		{
			onMeleeAttack(false);
		}
	}

	private void DeliverAttackOnAnimDone(string animName)
	{
		if (mOnAttackDelivery != null && !mAttackDeliveryTriggered && !startedDieAnim)
		{
			DeliverAttack();
		}
	}

	private void ClearPlayingHurtAnim()
	{
		mPlayingHurtAnim = false;
	}

	public void ChargeWithAnim(string animName)
	{
		Jump();
		SetBaseAnim(animName);
		isCharging = true;
	}

	public void AddMaterialSwitchIgnoreObj(GameObject objToIgnore)
	{
		if (objToIgnore == null || mMaterialSwitchIgnoreObjects.Contains(objToIgnore))
		{
			return;
		}
		for (int num = mMaterialSwitchIgnoreObjects.Count - 1; num >= 0; num--)
		{
			if (mMaterialSwitchIgnoreObjects[num] == null || !mMaterialSwitchIgnoreObjects[num].activeSelf)
			{
				mMaterialSwitchIgnoreObjects.RemoveAt(num);
			}
		}
		mMaterialSwitchIgnoreObjects.Add(objToIgnore);
	}

	public List<GameObject> GetMaterialSwitchIgnoreObjects()
	{
		return mMaterialSwitchIgnoreObjects;
	}

	public void AttachCharacterToJoint(CharacterModelController toAttach, AutoPaperdoll.LabeledJoint jointData)
	{
		mAttachedCharacter = toAttach;
		Transform transform = mAttachedCharacter.gameObject.transform;
		mAttachedToXForm = jointData.joint.transform;
		transform.parent = jointData.joint.transform;
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
	}

	public void DetachTarget()
	{
		if (mAttachedCharacter != null)
		{
			Transform transform = mAttachedCharacter.gameObject.transform;
			if (transform.parent == mAttachedToXForm)
			{
				transform.parent = null;
			}
			mAttachedCharacter = null;
			mAttachedToXForm = null;
		}
	}

	public void SetScaleOverTime(float targetScale, float scaleTime)
	{
		mScaleTarget = targetScale;
		if (scaleTime <= 0f)
		{
			mScale = targetScale;
			mScaleRate = 0f;
			if (mScale != mOldScale)
			{
				mOldScale = mScale;
				base.transform.localScale = GetControllerScale(mScale);
			}
		}
		else
		{
			mScaleRate = (mScaleTarget - mScale) / scaleTime;
		}
	}

	private void UpdateScale()
	{
		float num = mScaleRate * Time.deltaTime;
		float f = mScaleTarget - mScale;
		if (Mathf.Abs(f) <= Mathf.Abs(num))
		{
			mScale = mScaleTarget;
			mScaleRate = 0f;
		}
		else
		{
			mScale += num;
		}
		if (mScale != mOldScale)
		{
			mOldScale = mScale;
			base.transform.localScale = GetControllerScale(mScale);
		}
	}

	private Vector3 GetControllerScale(float scale)
	{
		float num = Mathf.Abs(scale);
		float x = ((ownerCharacter == null || !ownerCharacter.UseNegativeRootScaleX) ? num : (0f - num));
		return new Vector3(x, num, num);
	}

	public Vector3 GetRelativeJointPosition(string theJointLabel)
	{
		if (mAutoPaperdoll != null)
		{
			return mAutoPaperdoll.GetRelativeJointPosition(theJointLabel);
		}
		return Vector3.zero;
	}
}
