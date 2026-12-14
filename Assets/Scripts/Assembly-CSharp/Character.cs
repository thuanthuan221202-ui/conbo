using System;
using System.Collections.Generic;
using UnityEngine;

public class Character : Weakable
{
	private struct HealthTextInfo
	{
		public float lifetime;

		public GameObject obj;

		public HealthTextInfo(GameObject o)
		{
			obj = o;
			lifetime = 0f;
		}
	}

	private struct BuffInfo
	{
		public float percentDamageToAdd;

		public float speedModifier;

		public float duration;

		public object source;

		public GameObject effect;
	}

	public delegate float ExplosionRangeDelegate();

	private const string kNightOfTheDeadExcludedCartOfDoomId = "CartOfDoom";

	private const string kNightOfTheDeadExcludedDragonDamageId = "DragonDamage";

	private const string kNightOfTheDeadExcludedDragonDamageHelperId = "DragonDamageHelper";

	private int mNightOfTheDeadProtectionBypassDepth;

	private const float kAutoRecoveryDelay = 2f;

	private const float kImpactPauseTime = 0.12f;

	private const int kMinKnockbackChance = 1;

	private const float kAttackRangeLeeway = 1.3f;

	private const float kMaxMoveDelay = 0.5f;

	private const float kLeniencyTimer = 1.2f;

	private const float kLeniencyTreshold = 0.1f;

	private const float kExplosionRange = 2.5f;

	private const string kNightOfTheDeadBuffIconPath = "Assets/Game/Resources/FX/BuffNightOfDeadIcon.prefab";

	protected const float kKnockbackTime = 0.5f;

	private const float kMaxHealthPercentToPreferFrontLine = 0.4f;

	private const float kMaxHealthPercentToPreferWeaker = 0.2f;

	private const float kCloseDistRange = 35f;

	private const string kHZombieArcherId = "HZombieArcher";

	private const string kLZombieArcherId = "LZombieArcher";

	private const string kHealAuraFxPath = "Assets/Game/Resources/FX/HealAura.prefab";

	private const string kEvilHealAuraFxPath = "Assets/Game/Resources/FX/EvilHealAura.prefab";

	private const string kHealCastFxPath = "Assets/Game/Resources/FX/HealCast.prefab";

	private const string kEvilHealCastFxPath = "Assets/Game/Resources/FX/EvilHealCast.prefab";

	private const string kPriestHelperId = "Priest";

	private const string kOnibabaHelperId = "onibaba";

	private const string kHealerCastFxJointLabel = "impact_target";

	private const float kIceEffectSoundCooldown = 5f;

	public ExplosionRangeDelegate explosionRange = () => 2.5f;

	private static GameObjectPool sObjectPool = new GameObjectPool();

	private List<HealthTextInfo> healthTextObjects = new List<HealthTextInfo>();

	private Camera mObjectCamera;

	private Camera mGluiCamera;

	private bool? mAcceptsBuffs;

	private bool mActive = true;

	private float mSpeedBuffModifier = 1f;

	private CharacterModelController mCtrl;

	private CharacterStats mStats;

	private float mMeleeAttackDelay;

	private float mRangedAttackDelay;

	private float mMoveDelay;

	private bool mMeleeAttackDelivered;

	protected bool mRangedAttackDelivered;

	private ResourceDrops mResourceDrops;

	private float mAutoRecoveryDelay;

	private float? mLeniencyTimer;

	private bool mInMeleeAttackCycle;

	private bool mInRangedAttackCycle;

	private BuffIconClient mBuffIconClient;

	private float mNextIceEffectSoundTime;

	private List<GameObject> mPaperDollMeleeWeapon = new List<GameObject>();

	private GameObject mPaperDollRangedWeapon;

	protected List<MeleeWeaponTrail> mMeleeWeaponTrail;

	protected bool mHasDOT;

	protected float mDOTdamage;

	protected float mDOTfrequency;

	protected float mDOTduration;

	protected float mDOTcurrentTime;

	protected float mDOTpauseTime;

	protected Color? mDOTColorTint;

	protected Character mDOTAttacker;

	protected bool supportColorFlash = true;

	protected Dictionary<int, Color> mOriginalMaterialColors = new Dictionary<int, Color>(3);

	private List<BuffInfo> mBuffReceievedInfos = new List<BuffInfo>();

	private bool mBuffChanged;

	protected float mDamageBuffPercent;

	private WeakPtr<Character> mSingleAttackTarget;

	private List<WeakPtr<Character>> mTargetedAttackers = new List<WeakPtr<Character>>();

	private string[] kMeleeJointIDs = new string[2] { "melee_weapon", "melee_weapon_2" };

	protected bool mIsLeftToRightGameplay = true;

	public Transform transform { get; private set; }

	public bool acceptsBuffs
	{
		get
		{
			if (!mAcceptsBuffs.HasValue)
			{
				mAcceptsBuffs = !isPlayer && !isBase;
			}
			return mAcceptsBuffs.Value;
		}
	}

	public bool IsProtectedByNightOfTheDead
	{
		get
		{
			if (mNightOfTheDeadProtectionBypassDepth > 0 || !AllowsNightOfTheDeadProtection)
			{
				return false;
			}
			bool flag = !isBase && ShouldProtectNightOfTheDeadUnit();
			bool flag2 = ShouldProtectGateWithNightOfTheDead();
			return (flag || flag2) && autoHealthRecovery >= 0f && WeakGlobalMonoBehavior<InGameImpl>.Exists && WeakGlobalMonoBehavior<InGameImpl>.Instance.IsNightOfTheDeadActiveForOwner(ownerId);
		}
	}

	private bool ShouldUseMultiplayerZombieHeroNightOfTheDeadTeamProtection
	{
		get
		{
			return Singleton<Profile>.Exists && Singleton<Profile>.Instance.inMultiplayerWave && WeakGlobalMonoBehavior<InGameImpl>.Exists && WeakGlobalMonoBehavior<InGameImpl>.Instance.zombieHeroNightOfTheDeadBypassActive;
		}
	}

	public virtual bool AllowsNightOfTheDeadProtection
	{
		get
		{
			return true;
		}
	}

	private bool IsExcludedFromNightOfTheDeadProtection
	{
		get
		{
			return IsNightOfTheDeadExcludedCharacterId(id) || IsNightOfTheDeadExcludedCharacterId(uniqueID) || (charData != null && IsNightOfTheDeadExcludedCharacterId(charData.id));
		}
	}

	private static bool ShouldBypassZombieHeroNightOfTheDeadProtection
	{
		get
		{
			return WeakGlobalMonoBehavior<InGameImpl>.Exists && WeakGlobalMonoBehavior<InGameImpl>.Instance.zombieHeroNightOfTheDeadBypassActive;
		}
	}

	public bool IsProtectedFromSlowEffects
	{
		get
		{
			return IsProtectedByNightOfTheDead || (isPlayer && invuln);
		}
	}

	public BuffIconClient buffIcon
	{
		get
		{
			return mBuffIconClient;
		}
	}

	public Dictionary<int, Color> OriginalMaterialColors
	{
		get
		{
			if (mOriginalMaterialColors.Count <= 0)
			{
				Renderer[] componentsInChildren = controlledObject.GetComponentsInChildren<Renderer>(true);
				Renderer[] array = componentsInChildren;
				Renderer[] array2 = array;
				foreach (Renderer renderer in array2)
				{
					if (renderer == null)
					{
						continue;
					}
					Material[] materials = renderer.materials;
					Material[] array3 = materials;
					foreach (Material material in array3)
					{
						if (material != null)
						{
							int instanceID = material.GetInstanceID();
							Color value = (material.HasProperty("_RimColor") ? material.GetColor("_RimColor") : (material.HasProperty("_Color") ? material.GetColor("_Color") : (material.HasProperty("_MainColor") ? material.GetColor("_MainColor") : Color.white)));
							mOriginalMaterialColors[instanceID] = value;
						}
					}
				}
			}
			return mOriginalMaterialColors;
		}
	}

	public bool invuln { get; set; }

	public float timeSinceDamaged { get; set; }

	public bool impactPauseSuspended { get; set; }

	public GameObject meleeWeaponPrefab
	{
		get
		{
			if (mPaperDollMeleeWeapon.Count > 0)
			{
				return mPaperDollMeleeWeapon[0];
			}
			return null;
		}
		set
		{
			List<GameObject> list = new List<GameObject>(1);
			list.Add(value);
			meleeWeaponPrefabAsList = list;
		}
	}

	public List<GameObject> meleeWeaponPrefabAsList
	{
		get
		{
			return mPaperDollMeleeWeapon;
		}
		set
		{
			DestroyMeleeWeaponPrefabs();
			mMeleeWeaponTrail = new List<MeleeWeaponTrail>();
			int weaponCount = value == null ? 0 : Mathf.Min(kMeleeJointIDs.Length, value.Count);
			for (int i = 0; i < weaponCount; i++)
			{
				GameObject gameObject = value[i];
				GameObject attachedWeapon = controller.InstantiateObjectOnJoint(gameObject, kMeleeJointIDs[i]);
				mPaperDollMeleeWeapon.Add(attachedWeapon);
				if (attachedWeapon == null)
				{
					continue;
				}
				RestorePaperDollMaterialsFromPrefab(attachedWeapon, gameObject);
				mMeleeWeaponTrail.AddRange(attachedWeapon.GetComponentsInChildren<MeleeWeaponTrail>());
				SetMeleeWeaponTrailVisible(false);
				GameObject meleeUpgradeEffect = GetMeleeUpgradeEffect();
				if (meleeUpgradeEffect != null)
				{
					GameObject gameObject2 = controller.SpawnEffectAtJoint(meleeUpgradeEffect, kMeleeJointIDs[i], true);
					if ((bool)gameObject2)
					{
						gameObject2.transform.parent = mPaperDollMeleeWeapon[i].transform;
					}
				}
			}
		}
	}

	public GameObject rangedWeaponPrefab
	{
		get
		{
			return mPaperDollRangedWeapon;
		}
		set
		{
			DestroyRangedWeaponPrefab();
			mPaperDollRangedWeapon = controller.InstantiateObjectOnJoint(value, "ranged_weapon");
			if (mPaperDollRangedWeapon == null)
			{
				return;
			}
			RestorePaperDollMaterialsFromPrefab(mPaperDollRangedWeapon, value);
			ApplyCharacterSpecificRangedWeaponScale();
			if (mPaperDollRangedWeapon != null && mPaperDollRangedWeapon.name.IndexOf("swordsmithrifle", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				Animation[] componentsInChildren = mPaperDollRangedWeapon.GetComponentsInChildren<Animation>(true);
				Animation[] array = componentsInChildren;
				Animation[] array2 = array;
				foreach (Animation animation in array2)
				{
					if (animation != null)
					{
						animation.Stop();
						animation.enabled = false;
					}
				}
			}
			GameObject rangedUpgradeEffect = GetRangedUpgradeEffect();
			if (rangedUpgradeEffect != null)
			{
				GameObject gameObject = controller.SpawnEffectAtJoint(rangedUpgradeEffect, "ranged_weapon", true);
				if (gameObject != null)
				{
					gameObject.transform.parent = mPaperDollRangedWeapon.transform;
				}
			}
		}
	}

	public CharacterStats stats
	{
		get
		{
			return mStats;
		}
		set
		{
			mStats = value;
			controller.speed = mStats.speed;
		}
	}

	public bool isInLeniencyMode
	{
		get
		{
			float? num = mLeniencyTimer;
			return num.HasValue;
		}
	}

	public float health
	{
		get
		{
			return mStats.health;
		}
		set
		{
			if (value < mStats.health)
			{
				if (IsProtectedByNightOfTheDead)
				{
					return;
				}
				if (isPlayer)
				{
					mAutoRecoveryDelay = 2f;
				}
			}
			mStats.health = Mathf.Clamp(value, 0f, mStats.maxHealth);
			if (isPlayer)
			{
				if (mStats.health <= 0.1f)
				{
					float? num = mLeniencyTimer;
					if (!num.HasValue)
					{
						mLeniencyTimer = 1.2f;
						mStats.health = 0.1f;
					}
					else
					{
						float? num2 = mLeniencyTimer;
						if (num2.HasValue && num2.Value > 0f)
						{
							mStats.health = 0.1f;
						}
					}
				}
				else
				{
					mLeniencyTimer = null;
				}
			}
			if (mStats.health <= 0f)
			{
				Die();
			}
		}
	}

	public float maxHealth
	{
		get
		{
			return mStats.maxHealth;
		}
		set
		{
			mStats.maxHealth = Mathf.Max(0f, value);
			mStats.health = Mathf.Min(mStats.health, mStats.maxHealth);
		}
	}

	public float autoHealthRecovery
	{
		get
		{
			return mStats.autoHealthRecovery;
		}
		set
		{
			mStats.autoHealthRecovery = value;
		}
	}

	public float criticalChance
	{
		get
		{
			return mStats.criticalChance;
		}
		set
		{
			mStats.criticalChance = value;
		}
	}

	public float criticalMultiplier
	{
		get
		{
			return mStats.criticalMultiplier;
		}
		set
		{
			mStats.criticalMultiplier = value;
		}
	}

	public virtual bool isOver
	{
		get
		{
			return health <= 0f && controller.readyToVanish;
		}
	}

	public virtual CharacterModelController.EPostDeathAction postDeathAction
	{
		get
		{
			if (spawnedByZombieHeroRaiseDead && Singleton<Profile>.Exists && Singleton<Profile>.Instance.inMultiplayerWave)
			{
				return CharacterModelController.EPostDeathAction.ascend;
			}
			if (ModeAvailabilityRules.IsZombieSinglePlayerContext())
			{
				if (isEnemy)
				{
					return CharacterModelController.EPostDeathAction.ascend;
				}
				if (!isPlayer && !isBase)
				{
					return CharacterModelController.EPostDeathAction.melt;
				}
			}
			return isEnemy ? CharacterModelController.EPostDeathAction.melt : ((!isPlayer) ? ((!isBase) ? CharacterModelController.EPostDeathAction.ascend : CharacterModelController.EPostDeathAction.vanish) : CharacterModelController.EPostDeathAction.vanish);
		}
	}

	public CharacterModelController controller
	{
		get
		{
			return mCtrl;
		}
		private set
		{
			mCtrl = value;
		}
	}

	public GameObject controlledObject
	{
		get
		{
			if (controller == null)
			{
				return null;
			}
			return controller.gameObject;
		}
		set
		{
			if (mCtrl != null && mCtrl.gameObject != null)
			{
				mCtrl.ownerCharacter = null;
				UnityEngine.Object.Destroy(mCtrl.gameObject);
				mCtrl = null;
			}
			if (value != null)
			{
				controller = value.GetComponent<CharacterModelController>();
				if (!controller)
				{
					controller = value.AddComponent<CharacterModelController>();
				}
				controller.ownerCharacter = this;
				controller.onMeleeAttackDelivery = OnAttackDelivery;
				controller.onRangedAttackDelivery = OnRangedAttackDelivery;
				controller.onMeleeAttack = OnMeleeAttack;
				transform = controller.transform;
				mBuffIconClient = new BuffIconClient(this, controller);
				mObjectCamera = ObjectUtils.FindFirstCamera(controller.gameObject.layer);
			}
			mGluiCamera = ObjectUtils.FindFirstCamera(LayerMask.NameToLayer("GLUI"));
		}
	}

	public GameObject mountPrototype { get; private set; }

	public string uniqueID
	{
		get
		{
			return mStats.uniqueID;
		}
		set
		{
			mStats.uniqueID = value;
		}
	}

	public bool isUnique
	{
		get
		{
			return mStats.isUnique;
		}
		set
		{
			mStats.isUnique = value;
		}
	}

	public bool isEnemy
	{
		get
		{
			return mStats.isEnemy;
		}
		set
		{
			mStats.isEnemy = value;
		}
	}

	public bool isPlayer
	{
		get
		{
			return mStats.isPlayer;
		}
		set
		{
			mStats.isPlayer = value;
		}
	}

	public bool isBase
	{
		get
		{
			return mStats.isBase;
		}
		set
		{
			mStats.isBase = value;
		}
	}

	public bool isGateRusher
	{
		get
		{
			return mStats.isGateRusher;
		}
		set
		{
			mStats.isGateRusher = value;
		}
	}

	public bool isFlying
	{
		get
		{
			return mStats.isFlying;
		}
		set
		{
			mStats.isFlying = value;
		}
	}

	public string spawnFriendID
	{
		get
		{
			return mStats.spawnFriendID;
		}
		set
		{
			mStats.spawnFriendID = value;
		}
	}

	public bool exploseOnMelee
	{
		get
		{
			return mStats.exploseOnMelee;
		}
		set
		{
			mStats.exploseOnMelee = value;
		}
	}

	public bool enemyIgnoresMe
	{
		get
		{
			return mStats.enemyIgnoresMe;
		}
		set
		{
			mStats.enemyIgnoresMe = value;
		}
	}

	public float meleeFreeze
	{
		get
		{
			return mStats.meleeFreeze;
		}
		set
		{
			mStats.meleeFreeze = value;
		}
	}

	public bool isBoss
	{
		get
		{
			return mStats.isBoss;
		}
		set
		{
			mStats.isBoss = value;
		}
	}

	public bool isMount
	{
		get
		{
			return mStats.isMount;
		}
		set
		{
			mStats.isMount = value;
		}
	}

	public bool isMounted
	{
		get
		{
			return mStats.isMounted;
		}
		set
		{
			mStats.isMounted = value;
		}
	}

	public bool isActive
	{
		get
		{
			return mActive && controller != null;
		}
		set
		{
			mActive = value;
			if (controller != null)
			{
				controller.enabled = value;
			}
		}
	}

	public bool canMeleeAttack
	{
		get
		{
			return isEffectivelyIdle && meleeAttackRange > 0f && (mInMeleeAttackCycle || meleePreAttackDelay <= 0f) && (mMeleeAttackDelay <= 0f || !mMeleeAttackDelivered);
		}
	}

	public bool canMeleeFliers
	{
		get
		{
			return mStats.canMeleeFliers;
		}
		set
		{
			mStats.canMeleeFliers = value;
		}
	}

	public bool canMeleeProjectiles
	{
		get
		{
			return mStats.canMeleeProjectiles;
		}
		set
		{
			mStats.canMeleeProjectiles = value;
		}
	}

	public bool canUseRangedAttack
	{
		get
		{
			return isEffectivelyIdle && bowAttackRange > 0f && bowProjectile != "None" && !string.IsNullOrEmpty(bowProjectile) && (mInRangedAttackCycle || rangedPreAttackDelay <= 0f) && (mRangedAttackDelay <= 0f || !mRangedAttackDelivered);
		}
	}

	public float meleePreAttackDelay
	{
		get
		{
			return isPlayer ? 0f : (isEnemy ? WeakGlobalInstance<CharactersManager>.Instance.enemyMeleePreAttackDelay : WeakGlobalInstance<CharactersManager>.Instance.allyMeleePreAttackDelay);
		}
	}

	public float rangedPreAttackDelay
	{
		get
		{
			return isPlayer ? 0f : (isEnemy ? WeakGlobalInstance<CharactersManager>.Instance.enemyRangedPreAttackDelay : WeakGlobalInstance<CharactersManager>.Instance.allyRangedPreAttackDelay);
		}
	}

	public bool isSpellCasterOnAllies
	{
		get
		{
			return (mStats.projectile == "HealBolt" || mStats.projectile == "EvilHealBolt") && bowAttackRange > 0f;
		}
	}

	public bool onlyCorruptibleTargets
	{
		get
		{
			return mStats.projectile == "Corruption";
		}
	}

	public string corruptionID { get; protected set; }

	public bool hasRangedAttack
	{
		get
		{
			return bowAttackRange > 0f && mStats.projectile != "HealBolt" && mStats.projectile != "None" && !string.IsNullOrEmpty(mStats.projectile);
		}
	}

	public bool isEffectivelyIdle
	{
		get
		{
			return controller.isEffectivelyIdle;
		}
	}

	public bool canMove
	{
		get
		{
			if (!isEffectivelyIdle)
			{
				return false;
			}
			UpdateMoveDelay();
			return mMoveDelay <= 0f;
		}
	}

	public bool isInKnockback
	{
		get
		{
			return controller.isInKnockback;
		}
	}

	public bool isInJump
	{
		get
		{
			return controller.isInJump;
		}
	}

	public EAttackType lastAttackTypeHitWith { get; protected set; }

	public Character lastAttacker { get; protected set; }

	public Action onDeathEvent { get; set; }

	public float meleeAttackRange
	{
		get
		{
			return mStats.meleeAttackRange;
		}
		set
		{
			mStats.meleeAttackRange = Mathf.Abs(value);
		}
	}

	public GameRange meleeAttackGameRange
	{
		get
		{
			if (controller.facing == FacingType.Right)
			{
				return new GameRange(position.z, position.z + mStats.meleeAttackRange);
			}
			return new GameRange(position.z - mStats.meleeAttackRange, position.z);
		}
	}

	public GameRange meleeAttackHitGameRange
	{
		get
		{
			if (BossRoomActor.IsImp(id)) return meleeAttackGameRange;
			if (controller.facing == FacingType.Right)
			{
				return new GameRange(position.z, position.z + mStats.meleeAttackRange * 1.3f);
			}
			return new GameRange(position.z - mStats.meleeAttackRange * 1.3f, position.z);
		}
	}

	public float meleeAttackFrequency
	{
		get
		{
			return mStats.meleeAttackFrequency;
		}
		set
		{
			mStats.meleeAttackFrequency = Mathf.Abs(value);
		}
	}

	public bool meleeWeaponIsABlade
	{
		get
		{
			return mStats.meleeWeaponIsABlade;
		}
		set
		{
			mStats.meleeWeaponIsABlade = value;
		}
	}

	public int knockbackPower
	{
		get
		{
			return mStats.knockbackPower;
		}
		set
		{
			mStats.knockbackPower = value;
		}
	}

	public int knockbackPowerRanged
	{
		get
		{
			return mStats.knockbackPowerRanged;
		}
		set
		{
			mStats.knockbackPowerRanged = value;
		}
	}

	public int knockbackResistance
	{
		get
		{
			return mStats.knockbackResistance;
		}
		set
		{
			mStats.knockbackResistance = value;
		}
	}

	public float bowAttackRange
	{
		get
		{
			return mStats.bowAttackRange;
		}
		set
		{
			mStats.bowAttackRange = Mathf.Abs(value);
		}
	}

	public GameRange bowAttackGameRange
	{
		get
		{
			if (controller.facing == FacingType.Left)
			{
				return new GameRange(position.z - mStats.bowAttackRange, position.z - mStats.meleeAttackRange);
			}
			return new GameRange(position.z + mStats.meleeAttackRange, position.z + mStats.bowAttackRange);
		}
	}

	public GameRange bowAttackExtGameRange
	{
		get
		{
			if (controller.facing == FacingType.Left)
			{
				return new GameRange(position.z - mStats.bowAttackRange * 1.3f, position.z - mStats.meleeAttackRange);
			}
			return new GameRange(position.z + mStats.meleeAttackRange, position.z + mStats.bowAttackRange * 1.3f);
		}
	}

	public GameRange bowAttackHitGameRange
	{
		get
		{
			if (controller.facing == FacingType.Left)
			{
				return new GameRange(position.z - mStats.bowAttackRange * 1.3f, position.z);
			}
			return new GameRange(position.z, position.z + mStats.bowAttackRange * 1.3f);
		}
	}

	public GameRange buffEffectGameRange
	{
		get
		{
			return new GameRange(position.z - mStats.bowAttackRange, position.z + mStats.bowAttackRange);
		}
	}

	public float bowAttackFrequency
	{
		get
		{
			return mStats.bowAttackFrequency;
		}
		set
		{
			mStats.bowAttackFrequency = Mathf.Abs(value);
		}
	}

	public virtual float bowDamage
	{
		get
		{
			return mStats.bowAttackDamage * (1f + mDamageBuffPercent) * (customMount == null ? 1f : 1f + customMount.bowDamage * 0.01f);
		}
		set
		{
			mStats.bowAttackDamage = value;
		}
	}

	public string bowProjectile
	{
		get
		{
			return mStats.projectile;
		}
		set
		{
			mStats.projectile = value;
		}
	}

	public DOTInfo dotInfo
	{
		get
		{
			return mStats.dotInfo;
		}
		set
		{
			mStats.dotInfo = value;
		}
	}

	public bool usesFocusedFire
	{
		get
		{
			return bowProjectile != "IceArrow";
		}
	}

	public List<WeakPtr<Character>> targetedAttackers
	{
		get
		{
			return mTargetedAttackers;
		}
	}

	public virtual float meleeDamage
	{
		get
		{
			return mStats.meleeAttackDamage * (1f + mDamageBuffPercent) * (customMount == null ? 1f : 1f + customMount.meleeDamage * 0.01f);
		}
		set
		{
			mStats.meleeAttackDamage = Mathf.Max(0f, value);
		}
	}

	public float damageBuffPercent
	{
		get
		{
			return mStats.damageBuffPercent;
		}
		set
		{
			mStats.damageBuffPercent = Mathf.Max(0f, value);
		}
	}

	public GameObject damageBuffEffect { get; set; }

	public float speedBuffModifier
	{
		get
		{
			return mSpeedBuffModifier;
		}
		set
		{
			mSpeedBuffModifier = value;
		}
	}

	public float buffFrequency { get; set; }

	public bool buffAffectsSelf { get; set; }

	public int leadershipCostModifierBuff
	{
		get
		{
			return mStats.leadershipCostModifierBuff;
		}
		set
		{
			mStats.leadershipCostModifierBuff = value;
		}
	}

	public string upgradeAlliesFrom
	{
		get
		{
			return mStats.upgradeAlliesFrom;
		}
		set
		{
			mStats.upgradeAlliesFrom = value;
		}
	}

	public string upgradeAlliesTo
	{
		get
		{
			return mStats.upgradeAlliesTo;
		}
		set
		{
			mStats.upgradeAlliesTo = value;
		}
	}

	public CanBuffFunc canBuffFunc
	{
		get
		{
			return mStats.canBuffFunc;
		}
		set
		{
			mStats.canBuffFunc = value;
		}
	}

	public float postAttackMoveDelay
	{
		get
		{
			float num = Mathf.Max(meleeAttackRange, bowAttackRange);
			num -= 150f;
			if (num <= 0f || isSpellCasterOnAllies)
			{
				return 0f;
			}
			return Mathf.Min(num / controller.speed, 0.5f);
		}
	}

	public Vector3 position
	{
		get
		{
			return controller.position;
		}
		set
		{
			controller.position = value;
		}
	}

	public ResourceDrops resourceDrops
	{
		get
		{
			return mResourceDrops;
		}
	}

	public bool soundEnabled
	{
		get
		{
			if (controlledObject != null)
			{
				SoundThemePlayer component = controlledObject.GetComponent<SoundThemePlayer>();
				if (component != null)
				{
					return component.enabled;
				}
			}
			return false;
		}
		set
		{
			if (!(controlledObject != null))
			{
				return;
			}
			SoundThemePlayer component = controlledObject.GetComponent<SoundThemePlayer>();
			if (component != null)
			{
				component.enabled = value;
				if (!value && component.GetComponent<AudioSource>() != null && component.GetComponent<AudioSource>().isPlaying)
				{
					component.GetComponent<AudioSource>().enabled = false;
					component.GetComponent<AudioSource>().Stop();
				}
			}
		}
	}

	public GameObject rootObject
	{
		get
		{
			return (controller != null) ? controller.gameObject : null;
		}
	}

	protected bool isHealing { get; private set; }

	public HUDHealthBarMini healthBarMini { get; set; }

	protected Character singleAttackTarget
	{
		get
		{
			return (mSingleAttackTarget != null) ? mSingleAttackTarget.ptr : null;
		}
		set
		{
			if (singleAttackTarget == value)
			{
				return;
			}
			if (singleAttackTarget != null)
			{
				singleAttackTarget.targetedAttackers.RemoveAll((WeakPtr<Character> item) => item == null || item.ptr == null || item.ptr == this || item.ptr.health <= 0f);
			}
			if (value == null)
			{
				mSingleAttackTarget = null;
				return;
			}
			mSingleAttackTarget = new WeakPtr<Character>(value);
			value.targetedAttackers.Add(new WeakPtr<Character>(this));
		}
	}

	private float randomCriticalDamage
	{
		get
		{
			if (mStats.criticalMultiplier > 1f && UnityEngine.Random.value < mStats.criticalChance)
			{
				return mStats.meleeAttackDamage * mStats.criticalMultiplier - mStats.meleeAttackDamage;
			}
			return 0f;
		}
	}

	public bool dynamicSpawn { get; set; }

	public bool spawnedByRaiseDead { get; set; }

	public bool spawnedByZombieHeroRaiseDead { get; set; }

	public bool suppressDeathSideEffects { get; set; }

	public string id { get; set; }

	public int ownerId { get; set; }

	private Character customMount;
	private Transform customRiderModel;
	private Transform customRiderParent;
	private Vector3 customRiderLocalPosition;
	private Quaternion customRiderLocalRotation;
	private Vector3 customRiderLocalScale;
	private float customUnmountedSpeed;

	public bool HasCustomMount
	{
		get { return customMount != null; }
	}

	public bool isCustomReinforcement { get; set; }

	public bool TryRideCustomMount(Character horse)
	{
		Animation riderAnimation = controller.animPlayer.jointAnimation;
		Animation horseAnimation = horse.controller.animPlayer.jointAnimation;
		if (riderAnimation == null || horseAnimation == null || riderAnimation.transform == controlledObject.transform)
		{
			return false;
		}
		Transform saddle = ObjectUtils.FindTransformInChildren(horseAnimation.transform, "warriorhorse:horse_midsection_jnt");
		if (saddle == null)
		{
			return false;
		}

		customMount = horse;
		customRiderModel = riderAnimation.transform;
		customRiderParent = customRiderModel.parent;
		customRiderLocalPosition = customRiderModel.localPosition;
		customRiderLocalRotation = customRiderModel.localRotation;
		customRiderLocalScale = customRiderModel.localScale;
		customUnmountedSpeed = controller.speed;

		Transform horseRoot = horse.controlledObject.transform;
		horseRoot.SetParent(customRiderParent, false);
		horseRoot.localPosition = customRiderLocalPosition;
		horseRoot.localRotation = customRiderLocalRotation;
		horseRoot.localScale = customRiderLocalScale;
		horse.controller.StopWalking();
		horse.controller.enabled = false;
		customRiderModel.SetParent(saddle, false);
		customRiderModel.localPosition = Vector3.zero;
		customRiderModel.localRotation = Quaternion.identity;
		customRiderModel.localScale = Vector3.one;
		controller.SetMountedAnimation(horseAnimation);
		controller.speed *= 1f + horse.knockbackPower * 0.01f;
		mountedHealth = mountedHealthMax = horse.health;
		controller.Idle();
		return true;
	}

	protected void RemoveCustomMount()
	{
		if (customMount == null)
		{
			return;
		}
		customRiderModel.SetParent(customRiderParent, false);
		customRiderModel.localPosition = customRiderLocalPosition;
		customRiderModel.localRotation = customRiderLocalRotation;
		customRiderModel.localScale = customRiderLocalScale;
		controller.SetMountedAnimation(null);
		controller.speed = customUnmountedSpeed;
		customMount.Destroy();
		customMount = null;
		mountedHealth = mountedHealthMax = 0f;
	}

	public float mountedHealth { get; protected set; }

	public float mountedHealthMax { get; protected set; }

	public CharacterData charData { get; private set; }

	public bool isBlastoffFlyer { get; protected set; }

	public bool LeftToRight
	{
		get
		{
			return mIsLeftToRightGameplay;
		}
		set
		{
			mIsLeftToRightGameplay = value;
		}
	}

	public virtual bool UseNegativeRootScaleX
	{
		get
		{
			return false;
		}
	}

	public bool BlocksHeroMovement { get; set; }

	public Character()
	{
		mResourceDrops = new ResourceDrops();
	}

	private bool ShouldProtectNightOfTheDeadUnit()
	{
		if (ShouldUseMultiplayerZombieHeroNightOfTheDeadTeamProtection)
		{
			return WeakGlobalMonoBehavior<InGameImpl>.Instance.IsZombieHeroNightOfTheDeadOwner(ownerId) && (isPlayer || !isEnemy || spawnedByRaiseDead || spawnedByZombieHeroRaiseDead || isBoss);
		}
		return isPlayer || !isEnemy;
	}

	private bool ShouldProtectGateWithNightOfTheDead()
	{
		if (!isBase)
		{
			return false;
		}
		if (ShouldUseMultiplayerZombieHeroNightOfTheDeadTeamProtection)
		{
			return WeakGlobalMonoBehavior<InGameImpl>.Instance.IsZombieHeroNightOfTheDeadOwner(ownerId);
		}
		return ownerId == 0;
	}

	public void RunWithoutNightOfTheDeadProtection(Action action)
	{
		if (action == null)
		{
			return;
		}
		mNightOfTheDeadProtectionBypassDepth++;
		try
		{
			action();
		}
		finally
		{
			mNightOfTheDeadProtectionBypassDepth--;
		}
	}

	private static bool IsNightOfTheDeadExcludedCharacterId(string characterId)
	{
		return string.Equals(characterId, "CartOfDoom", StringComparison.OrdinalIgnoreCase) || string.Equals(characterId, "DragonDamage", StringComparison.OrdinalIgnoreCase) || string.Equals(characterId, "DragonDamageHelper", StringComparison.OrdinalIgnoreCase);
	}

	private void RestorePaperDollMaterialsFromPrefab(GameObject instance, GameObject prefab)
	{
		if (instance == null || prefab == null)
		{
			return;
		}
		Renderer[] componentsInChildren = instance.GetComponentsInChildren<Renderer>(true);
		Renderer[] componentsInChildren2 = prefab.GetComponentsInChildren<Renderer>(true);
		int num = Math.Min(componentsInChildren.Length, componentsInChildren2.Length);
		for (int i = 0; i < num; i++)
		{
			if (componentsInChildren[i] != null && componentsInChildren2[i] != null)
			{
				componentsInChildren[i].sharedMaterials = componentsInChildren2[i].sharedMaterials;
			}
		}
		BundleUtils.ValidateMaterials(instance);
	}

	private void ApplyCharacterSpecificRangedWeaponScale()
	{
		if (!(mPaperDollRangedWeapon == null) && Singleton<Profile>.Exists && Singleton<Profile>.Instance.inMultiplayerWave && LeftToRight && (string.Equals(id, "HZombieArcher", StringComparison.OrdinalIgnoreCase) || string.Equals(id, "LZombieArcher", StringComparison.OrdinalIgnoreCase)))
		{
			Vector3 localScale = mPaperDollRangedWeapon.transform.localScale;
			mPaperDollRangedWeapon.transform.localScale = new Vector3(0f - Mathf.Abs(localScale.x), localScale.y, localScale.z);
		}
	}

	public virtual void Update()
	{
		mBuffIconClient.Update();
		float? num = mLeniencyTimer;
		if (num.HasValue)
		{
			float? num2 = mLeniencyTimer;
			mLeniencyTimer = (num2.HasValue ? new float?(num2.Value - Time.deltaTime) : ((float?)null));
		}
		if (health > 0f)
		{
			UpdateBuffsAndAfflictions();
			UpdateAutoRecovery();
			if (customMount != null && isHealing)
			{
				mountedHealth = Mathf.Min(mountedHealthMax, mountedHealth + customMount.knockbackResistance * Time.deltaTime);
			}
			UpdateAttack();
		}
		else
		{
			Die();
		}
		UpdateAiming();
		if (healthBarMini != null)
		{
			healthBarMini.Update();
		}
		timeSinceDamaged += Time.deltaTime;
		UpdateHealthTexts();
	}

	public virtual void Destroy()
	{
		GameObject go = controlledObject;
		ProceduralShaderManager.StopShaderEvents((ShaderEvent se) => se.gameObject == go);
		RestoreOriginalMaterialColors();
		if (isUnique && WeakGlobalMonoBehavior<InGameImpl>.Instance != null && WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(ownerId) != null)
		{
			WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(ownerId).RegisterUnique(uniqueID, false);
		}
		DestroyMeleeWeaponPrefabs();
		DestroyRangedWeaponPrefab();
		mPaperDollMeleeWeapon.Clear();
		if (controller != null)
		{
			controller.Destroy();
			controller = null;
		}
		if (healthBarMini != null)
		{
			healthBarMini.Destroy();
			healthBarMini = null;
		}
		foreach (HealthTextInfo healthTextObject in healthTextObjects)
		{
			sObjectPool.Release(healthTextObject.obj);
		}
		EffectKiller[] componentsInChildren = go.GetComponentsInChildren<EffectKiller>(true);
		if (componentsInChildren != null)
		{
			EffectKiller[] array = componentsInChildren;
			EffectKiller[] array2 = array;
			foreach (EffectKiller effectKiller in array2)
			{
				effectKiller.transform.parent = null;
				effectKiller.Cleanup();
			}
		}
		ClearBuffs();
		BreakWeakLinks();
	}

	protected void RestoreOriginalMaterialColors()
	{
		if (controlledObject == null || mOriginalMaterialColors == null || mOriginalMaterialColors.Count == 0)
		{
			return;
		}
		Renderer[] componentsInChildren = controlledObject.GetComponentsInChildren<Renderer>(true);
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer == null)
			{
				continue;
			}
			Material[] materials = renderer.materials;
			Material[] array2 = materials;
			foreach (Material material in array2)
			{
				Color value;
				if (material != null && mOriginalMaterialColors.TryGetValue(material.GetInstanceID(), out value))
				{
					if (material.HasProperty("_Color"))
					{
						material.SetColor("_Color", value);
					}
					if (material.HasProperty("_MainColor"))
					{
						material.SetColor("_MainColor", value);
					}
					if (material.HasProperty("_RimColor"))
					{
						material.SetColor("_RimColor", value);
					}
				}
			}
		}
		mOriginalMaterialColors.Clear();
	}

	private void CalcHealthTextPos(ref Vector3 currentPos, float lifetime)
	{
		currentPos.y += 1.5f + lifetime * 0.5f;
		currentPos = mObjectCamera.WorldToScreenPoint(currentPos);
		currentPos = mGluiCamera.ScreenToWorldPoint(currentPos);
		currentPos.z += 1000f;
	}

	private void AddHealthText(float damage)
	{
		SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource("Assets/Game/Resources/UI/Prefabs/HUD/HealthTextPF.prefab", 1);
		GameObject gameObject = sObjectPool.Acquire(cachedResource.Resource as GameObject);
		Vector3 currentPos = controlledObject.transform.position;
		CalcHealthTextPos(ref currentPos, 0f);
		gameObject.transform.position = currentPos;
		GluiText component = gameObject.GetComponent<GluiText>();
		component.Text = damage.ToString();
		component.Color = Color.red;
		gameObject.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
		HealthTextInfo item = new HealthTextInfo(gameObject);
		healthTextObjects.Add(item);
	}

	private void UpdateHealthTexts()
	{
		Vector3 vector = controlledObject.transform.position;
		for (int num = healthTextObjects.Count - 1; num >= 0; num--)
		{
			HealthTextInfo value = healthTextObjects[num];
			GameObject obj = value.obj;
			value.lifetime += Time.deltaTime;
			if (obj == null)
			{
				healthTextObjects.RemoveAt(num);
			}
			else if (value.lifetime > 2f)
			{
				sObjectPool.Release(obj);
				healthTextObjects.RemoveAt(num);
			}
			else
			{
				Vector3 currentPos = vector;
				float lifetime = value.lifetime;
				CalcHealthTextPos(ref currentPos, lifetime);
				Transform transform = obj.transform;
				transform.position = currentPos;
				value.lifetime += Time.deltaTime;
				healthTextObjects[num] = value;
			}
		}
	}

	public void ApplyBuff(float damagePercent, float speedModifier, float duration, object source, GameObject effect, string jointForAttach)
	{
		ApplyBuff(damagePercent, speedModifier, duration, source, effect, jointForAttach, false);
	}

	public void ApplyBuff(float damagePercent, float speedModifier, float duration, object source, GameObject effect, string jointForAttach, bool suppressEffectSound)
	{
		if (IsProtectedFromSlowEffects && speedModifier < 1f)
		{
			return;
		}
		int num = mBuffReceievedInfos.FindIndex((BuffInfo n) => n.source == source);
		BuffInfo buffInfo = new BuffInfo
		{
			percentDamageToAdd = damagePercent,
			speedModifier = speedModifier,
			duration = duration,
			source = source
		};
		if (num < 0)
		{
			if (effect != null)
			{
				if (suppressEffectSound)
				{
					SoundThemePlayer.SuppressAutoPlayOnNextAcquire(effect.name);
				}
				buffInfo.effect = controller.InstantiateObjectOnJoint(effect, jointForAttach);
			}
			mBuffReceievedInfos.Add(buffInfo);
			mBuffChanged = true;
		}
		else
		{
			buffInfo.effect = mBuffReceievedInfos[num].effect;
			mBuffReceievedInfos[num] = buffInfo;
			mBuffChanged = true;
		}
		controller.AddMaterialSwitchIgnoreObj(buffInfo.effect);
	}

	private void ClearBuffs()
	{
		foreach (BuffInfo mBuffReceievedInfo in mBuffReceievedInfos)
		{
			GameObjectPool.DefaultObjectPool.Release(mBuffReceievedInfo.effect);
		}
		mBuffReceievedInfos.Clear();
	}

	private float nextRifleUpgrade;
	private float originalIceArrowDuration;

	internal RifleUpgrade? AppliedRifleUpgrade { get; private set; }

	internal bool HasRifleUpgrade
	{
		get { return AppliedRifleUpgrade.HasValue; }
	}

	internal struct RifleUpgrade
	{
		public readonly float healthMultiplier;
		public readonly float damageMultiplier;
		public readonly float attackIntervalMultiplier;
		public readonly float speedMultiplier;
		public readonly float range;
		public readonly int knockbackResistance;

		public RifleUpgrade(float healthMultiplier, float damageMultiplier, float attackIntervalMultiplier, float speedMultiplier, float range, int knockbackResistance)
		{
			this.healthMultiplier = Mathf.Max(1f, healthMultiplier);
			this.damageMultiplier = Mathf.Max(1f, damageMultiplier);
			this.attackIntervalMultiplier = Mathf.Min(1f, attackIntervalMultiplier);
			this.speedMultiplier = Mathf.Max(1f, speedMultiplier);
			this.range = range;
			this.knockbackResistance = knockbackResistance;
		}
	}

	internal float IceArrowDuration
	{
		get { return HasRifleUpgrade ? originalIceArrowDuration : bowAttackFrequency; }
	}

	private bool IsRiflesmith()
	{
		if (uniqueID == "Rifleman" || uniqueID == "Rifleman_2" || uniqueID == "taiko_drummer_2")
		{
			return true;
		}
		if (charData == null || DataBundleRecordKey.IsNullOrEmpty(charData.record))
		{
			return false;
		}
		string model = charData.record.Key;
		return model == "Riflesmith" || model == "Riflesmith_Zombie" || model == "Corrupt_Riflesmith";
	}

	private void UpgradeNearbyArchers()
	{
		if (Time.time < nextRifleUpgrade || !isActive)
		{
			return;
		}
		nextRifleUpgrade = Time.time + Mathf.Max(0.25f, bowAttackFrequency);
		RifleUpgrade? upgrade = GetRifleUpgrade();
		if (!upgrade.HasValue)
		{
			return;
		}
		foreach (Character ally in WeakGlobalInstance<CharactersManager>.Instance.GetAlliesInRange(buffEffectGameRange, ownerId))
		{
			if (ally != this && ally.TryEquipRifle(upgrade.Value) && ownerId == 0)
			{
				Singleton<Achievements>.Instance.IncrementAchievement("RiflesmithSwap", 1);
			}
		}
	}

	private RifleUpgrade? GetRifleUpgrade()
	{
		if (charData == null || DataBundleRecordKey.IsNullOrEmpty(charData.record))
		{
			return null;
		}
		string model = charData.record.Key;
		bool enemyCopyOfHelper = !string.IsNullOrEmpty(charData.enemyAllyId);
		HelpersDatabase helpers = Singleton<HelpersDatabase>.Instance;
		HelperSchema smith = enemyCopyOfHelper ? helpers.GetAnyMode(charData.enemyAllyId)
			: (this is Helper ? helpers.GetAnyMode(charData.id) : null);
		if (smith != null && smith.Levels != null && smith.Levels.Length > 0)
		{
			HelperLevelSchema smithLevel = smith.GetLevel(charData.helperLevel);
			string archerId = DataBundleRecordKey.IsNullOrEmpty(smithLevel.upgradeAlliesFrom)
				? "SamuraiArcher_Corrupt" : smithLevel.upgradeAlliesFrom.Key;
			string riflemanId = DataBundleRecordKey.IsNullOrEmpty(smithLevel.upgradeAlliesTo)
				? "SamuraiRifleman_Corrupt" : smithLevel.upgradeAlliesTo.Key;
			HelperSchema archer = helpers.GetAnyMode(archerId);
			HelperSchema rifleman = helpers.GetAnyMode(riflemanId);
			if (archer != null && archer.Levels != null && archer.Levels.Length > 0 &&
				rifleman != null && rifleman.Levels != null && rifleman.Levels.Length > 0)
			{
				HelperLevelSchema from = archer.GetLevel(1);
				HelperLevelSchema to = rifleman.GetLevel(charData.helperLevel);
				float fromInterval = from.attackFrequency > 0f ? from.attackFrequency : archer.attackFrequency;
				float toInterval = to.attackFrequency > 0f ? to.attackFrequency : rifleman.attackFrequency;
				return new RifleUpgrade(
					RifleStatRatio(to.health, from.health),
					RifleStatRatio(to.bowDamage, from.bowDamage),
					RifleStatRatio(toInterval, fromInterval),
					RifleStatRatio(to.speedMin + to.speedMax, from.speedMin + from.speedMax),
					to.bowRange, to.knockbackResistance);
			}
		}

		EnemiesDatabase enemies = Singleton<EnemiesDatabase>.Instance;
		bool zombieSmith = model == "Riflesmith_Zombie";
		EnemySchema enemyArcher = enemies[zombieSmith ? "evil_zombie_bow" : "SamuraiArcher"];
		string enemyRiflemanId = zombieSmith ? "evil_zombie_gun" : (uniqueID == "Rifleman_2" ? "SamuraiRifleman_2" : "SamuraiRifleman");
		EnemySchema enemyRifleman = enemies[enemyRiflemanId];
		if (enemyArcher == null || enemyRifleman == null)
		{
			return null;
		}
		return new RifleUpgrade(
			RifleStatRatio(enemyRifleman.health, enemyArcher.health),
			RifleStatRatio(enemyRifleman.bowDamage, enemyArcher.bowDamage),
			RifleStatRatio(enemyRifleman.attackFrequency, enemyArcher.attackFrequency),
			RifleStatRatio(enemyRifleman.speedMin + enemyRifleman.speedMax, enemyArcher.speedMin + enemyArcher.speedMax),
			enemyRifleman.bowRange, enemyRifleman.knockbackResistance);
	}

	private static float RifleStatRatio(float upgraded, float original)
	{
		return upgraded > 0f && original > 0f ? upgraded / original : 1f;
	}

	internal bool TryEquipRifle(RifleUpgrade upgrade)
	{
		string projectile = bowProjectile;
		if (HasRifleUpgrade || !isActive || health <= 0f || bowAttackRange <= 0f ||
			string.IsNullOrEmpty(projectile) ||
			(!projectile.EndsWith("Arrow", StringComparison.Ordinal) && projectile != "BoneArrowUpgraded" && projectile != "ZombieHeroBoneArrowUpgraded") ||
			controller.autoPaperdoll == null || controller.autoPaperdoll.GetJointData("ranged_weapon") == null)
		{
			return false;
		}

		SharedResourceLoader.SharedResource weapon = ResourceCache.GetCachedResource("Assets/Resources/props/weapons/swordsmithrifle.prefab", 1);
		GameObject riflePrefab = weapon != null ? weapon.Resource as GameObject : null;
		if (riflePrefab == null)
		{
			return false;
		}
		rangedWeaponPrefab = riflePrefab;
		if (rangedWeaponPrefab == null)
		{
			return false;
		}

		AppliedRifleUpgrade = upgrade;
		rangedWeaponPrefab.SetActive(true);
		controller.SetRiflePose(rangedWeaponPrefab);
		controller.ClearAimingProjectile();
		originalIceArrowDuration = bowAttackFrequency;
		float healthFraction = health / maxHealth;
		maxHealth *= upgrade.healthMultiplier;
		health = maxHealth * healthFraction;
		mStats.bowAttackDamage *= upgrade.damageMultiplier;
		bowAttackFrequency *= upgrade.attackIntervalMultiplier;
		bowAttackRange = Mathf.Max(bowAttackRange, upgrade.range);
		knockbackResistance = Mathf.Max(knockbackResistance, upgrade.knockbackResistance);
		mStats.speed *= upgrade.speedMultiplier;
		controller.speed *= upgrade.speedMultiplier;
		customUnmountedSpeed *= upgrade.speedMultiplier;
		return true;
	}

	// Keep electricity independent of poison and burns. Recasting refreshes it.
	private Character shockSource;
	private float shockDamage, nextShock;
	private int shockTicks;

	internal void Electrify(Character source, float damagePerSecond)
	{
		shockSource = source;
		shockDamage = damagePerSecond;
		shockTicks = 3;
		nextShock = 1f;
	}

	private void UpdateBuffsAndAfflictions()
	{
		float deltaTime = Time.deltaTime;
		if (shockTicks > 0)
		{
			nextShock -= deltaTime;
			while (nextShock <= 0f && shockTicks > 0 && health > 0f)
			{
				nextShock += 1f;
				shockTicks--;
				RecievedAttack(EAttackType.DOT, shockDamage, shockSource);
				if (health > 0f) MaterialColorFlicker(Color.cyan, 0f, .03f, 0f, .2f);
			}
			if (shockTicks == 0) shockSource = null;
		}
		if (mHasDOT)
		{
			if (mDOTduration > 0f)
			{
				mDOTduration -= deltaTime;
				mDOTcurrentTime -= deltaTime;
				if (mDOTcurrentTime <= 0f)
				{
					lastAttackTypeHitWith = EAttackType.DOT;
					lastAttacker = mDOTAttacker;
					if (mDOTAttacker == WeakGlobalMonoBehavior<InGameImpl>.Instance.hero)
					{
						Singleton<PlayerWaveEventData>.Instance.AccumulateDamage(Mathf.Min(health, mDOTdamage));
					}
					EnemyLeadership.TryAccumulateLegendaryStrikeDamage(mDOTAttacker, Mathf.Min(health, mDOTdamage));
					if (!invuln && !enemyIgnoresMe)
					{
						health -= mDOTdamage;
					}
					mDOTcurrentTime = mDOTfrequency;
					if (mDOTpauseTime > 0f)
					{
						controller.impactPauseTime = mDOTpauseTime;
					}
					if (mDOTColorTint.HasValue)
					{
						MaterialColorFlicker(mDOTColorTint.Value, 0f, 0.03f, 0f, mDOTfrequency);
					}
				}
			}
			else
			{
				mDOTduration = 0f;
				mDOTdamage = 0f;
				mDOTcurrentTime = 0f;
				mDOTfrequency = 0f;
				mDOTAttacker = null;
				mHasDOT = false;
			}
		}
		if (health <= 0f)
		{
			buffIcon.Hide("Assets/Game/Resources/FX/BuffIcon.prefab");
			ClearBuffs();
		}
		else
		{
			for (int num = mBuffReceievedInfos.Count - 1; num >= 0; num--)
			{
				BuffInfo value = mBuffReceievedInfos[num];
				if (IsProtectedFromSlowEffects && value.speedModifier < 1f)
				{
					GameObjectPool.DefaultObjectPool.Release(value.effect);
					value.effect = null;
					mBuffReceievedInfos.RemoveAt(num);
					mBuffChanged = true;
				}
				else
				{
					float num2 = Mathf.Max(0f, value.duration - deltaTime);
					if (num2 <= 0f)
					{
						GameObjectPool.DefaultObjectPool.Release(value.effect);
						value.effect = null;
						mBuffReceievedInfos.RemoveAt(num);
						mBuffChanged = true;
					}
					else
					{
						value.duration = num2;
						mBuffReceievedInfos[num] = value;
					}
				}
			}
			if (mBuffChanged)
			{
				float num3 = 0f;
				float num4 = 1f;
				bool flag = false;
				for (int num5 = mBuffReceievedInfos.Count - 1; num5 >= 0; num5--)
				{
					BuffInfo buffInfo = mBuffReceievedInfos[num5];
					if (buffInfo.effect == null && buffInfo.percentDamageToAdd > 0f)
					{
						flag = true;
					}
					num3 += buffInfo.percentDamageToAdd;
					num4 += buffInfo.speedModifier - 1f;
				}
				if (!flag)
				{
					buffIcon.Hide("Assets/Game/Resources/FX/BuffIcon.prefab");
				}
				else
				{
					buffIcon.Show("Assets/Game/Resources/FX/BuffIcon.prefab");
				}
				mDamageBuffPercent = num3;
				controller.speedModifier = Mathf.Clamp(num4, 0.3f, 2f);
				mBuffChanged = false;
			}
		}
		buffFrequency -= deltaTime;
		if ((damageBuffPercent != 0f || speedBuffModifier != 1f) && buffFrequency <= bowAttackFrequency * 0.5f)
		{
			buffFrequency = Mathf.Max(bowAttackFrequency, 1f);
			List<Character> alliesInRange = WeakGlobalInstance<CharactersManager>.Instance.GetAlliesInRange(buffEffectGameRange, ownerId);
			foreach (Character item in alliesInRange)
			{
				bool flag2 = canBuffFunc == null || canBuffFunc(item);
				bool flag3 = item.acceptsBuffs || (item.isPlayer && canBuffFunc != null && flag2);
				if ((buffAffectsSelf || (item != this && flag3)) && flag2)
				{
					item.ApplyBuff(damageBuffPercent, speedBuffModifier, buffFrequency, this, damageBuffEffect, "body_effect");
				}
			}
		}
		if (IsProtectedByNightOfTheDead && (acceptsBuffs || isPlayer))
		{
			if (controller != null)
			{
				controller.ClearStun();
			}
			if (buffIcon != null)
			{
				buffIcon.Show("Assets/Game/Resources/FX/BuffNightOfDeadIcon.prefab", 0f, 10);
			}
		}
		else if (buffIcon != null)
		{
			buffIcon.Hide("Assets/Game/Resources/FX/BuffNightOfDeadIcon.prefab");
		}
		if (IsRiflesmith())
		{
			UpgradeNearbyArchers();
			return;
		}
		if (string.IsNullOrEmpty(upgradeAlliesFrom) || !(mRangedAttackDelay <= 0f) || string.IsNullOrEmpty(upgradeAlliesTo))
		{
			return;
		}
		mRangedAttackDelay = bowAttackFrequency;
		List<Character> charactersInRange = WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRange(buffEffectGameRange, ownerId);
		foreach (Character item2 in charactersInRange)
		{
			if (CheckIfTargetValid(item2) && item2.uniqueID == upgradeAlliesFrom)
			{
				Helper cToChange = item2 as Helper;
				if (uniqueID == "Swordsmith")
				{
					Singleton<Achievements>.Instance.IncrementAchievement("SwordsmithSwap", 1);
					WeakGlobalMonoBehavior<InGameImpl>.Instance.CanDoRevolutionAchievement = true;
				}
				else if (uniqueID == "Horse_Master")
				{
					Singleton<Achievements>.Instance.IncrementAchievement("HorsemasterSwap", 1);
				}
				CharactersManager instance = WeakGlobalInstance<CharactersManager>.Instance;
				instance.postUpdateFunc = (Action)Delegate.Combine(instance.postUpdateFunc, (Action)(() =>
				{
					WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(ownerId).ReplaceHelperWith(cToChange, upgradeAlliesTo);
				}));
			}
		}
	}

	public void DoExplosionBodyFX(GameObject go)
	{
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			renderer.enabled = false;
		}
		SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource("Assets/Game/Resources/FX/BodyExplosion.prefab", 1);
		if (cachedResource.Resource != null)
		{
			controller.SpawnEffectAt(cachedResource.Resource as GameObject, transform.position);
		}
	}

	private string GetStunAnimName()
	{
		if ((uniqueID == "SpearHorseman" || uniqueID == "evil_komusou" || uniqueID == "Corrupt_SamuraiHorseman") && controller != null && controller.HasAnim("cower"))
		{
			return "cower";
		}
		return "stun";
	}

	public virtual void RecievedAttackFX(EAttackType attackType, float damage, Character attacker)
	{
		float num = ((isPlayer || canMeleeProjectiles || impactPauseSuspended) ? 0f : 0.12f);
		bool flag = true;
		GameObject gameObject = null;
		bool flag2 = WeakGlobalMonoBehavior<InGameImpl>.Instance.ShouldShowHitFX();
		switch (attackType)
		{
		case EAttackType.Arrow:
		case EAttackType.FireArrow:
			controller.PlaySoundEvent("ArrowImpact");
			gameObject = controller.arrowImpactEffect;
			break;
		case EAttackType.Bullet:
			controller.PlaySoundEvent("BulletImpact");
			gameObject = controller.arrowImpactEffect;
			break;
		case EAttackType.Shuriken:
			num = 0f;
			goto case EAttackType.Arrow;
		case EAttackType.Blade:
			controller.PlaySoundEvent("SwordImpact");
			gameObject = controller.bladeImpactEffect;
			break;
		case EAttackType.Blunt:
			controller.PlaySoundEvent("BluntWepImpact");
			gameObject = controller.bladeImpactEffect;
			break;
		case EAttackType.BladeCritical:
			controller.PlaySoundEvent("SwordImpactBig");
			gameObject = controller.bladeCriticalImpactEffect;
			break;
		case EAttackType.Stealth:
			controller.PlaySoundEvent("SwordImpactBig");
			gameObject = controller.bladeImpactEffect;
			break;
		case EAttackType.BluntCritical:
			controller.PlaySoundEvent("BluntWepImpactBig");
			gameObject = controller.bladeCriticalImpactEffect;
			break;
		case EAttackType.Trample:
			if ((double)UnityEngine.Random.value < 0.5)
			{
				controller.PlaySoundEvent("SwordImpact");
				gameObject = controller.bladeImpactEffect;
			}
			else
			{
				controller.PlaySoundEvent("BluntWepImpact");
				gameObject = controller.bluntImpactEffect;
			}
			break;
		case EAttackType.Sonic:
			num = 0f;
			controller.StopWalking();
			controller.LoopStunAnim(GetStunAnimName());
			break;
		case EAttackType.Slice:
			if (!(health > damage))
			{
				break;
			}
			gameObject = controller.bladeImpactEffect;
			if (flag2)
			{
				SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource("Assets/Game/Resources/FX/KatanaBlood.prefab", 1);
				if (cachedResource != null)
				{
					controller.SpawnEffectAtJoint(cachedResource.Resource as GameObject, "impact_target", false);
				}
			}
			break;
		case EAttackType.Lightning:
			flag = false;
			controller.PlayHurtAnim("shock");
			break;
		case EAttackType.Flash:
			num = 0f;
			flag = false;
			controller.StopWalking();
			controller.LoopStunAnim(GetStunAnimName());
			break;
		case EAttackType.Holy:
		case EAttackType.Stomp:
			flag = false;
			break;
		case EAttackType.DOT:
			flag = false;
			num = 0f;
			gameObject = null;
			break;
		case EAttackType.Explosion:
			if (health <= damage)
			{
				num = 0f;
			}
			break;
		}
		if (damage > 0f)
		{
			if (num > 0f)
			{
				controller.impactPauseTime = num;
			}
			if (gameObject != null && flag2)
			{
				controller.SpawnEffectAtJoint(gameObject, "impact_target", false);
				WeakGlobalMonoBehavior<InGameImpl>.Instance.ResetHitEffectTimer();
			}
			if (flag && supportColorFlash)
			{
				ProceduralShaderManager.postShaderEvent(new DiffuseFadeInOutShaderEvent(controller.gameObject, Color.red, 0f, 0f, 0.25f, OriginalMaterialColors, controller.GetMaterialSwitchIgnoreObjects()));
			}
			timeSinceDamaged = 0f;
			if (Singleton<Profile>.Instance.showHealthText)
			{
				AddHealthText(damage);
			}
		}
	}

	public void RecievedAttack(EAttackType attackType, float damage, Character attacker)
	{
		RecievedAttack(attackType, damage, attacker, true);
	}

	public virtual void RecievedAttack(EAttackType attackType, float damage, Character attacker, bool canReflect)
	{
		if (health <= 0f || invuln || enemyIgnoresMe)
		{
			return;
		}
		if (customMount != null && damage > 0f)
		{
			mountedHealth -= damage;
			if (mountedHealth > 0f)
			{
				RecievedAttackFX(attackType, damage, attacker);
				return;
			}
			damage = -mountedHealth;
			RemoveCustomMount();
		}
		lastAttackTypeHitWith = attackType;
		lastAttacker = attacker;
		RecievedAttackFX(attackType, damage, attacker);
		if (attacker == WeakGlobalMonoBehavior<InGameImpl>.Instance.hero)
		{
			Singleton<PlayerWaveEventData>.Instance.AccumulateDamage(Mathf.Min(health, damage));
		}
		EnemyLeadership.TryAccumulateLegendaryStrikeDamage(attacker, Mathf.Min(health, damage));
		if (attacker != null && ShouldBypassZombieHeroNightOfTheDeadProtection && attacker.IsExcludedFromNightOfTheDeadProtection)
		{
			RunWithoutNightOfTheDeadProtection(() =>
			{
				health -= damage;
			});
		}
		else
		{
			health -= damage;
		}
	}

	public virtual void RecievedHealing(float healAmount)
	{
		RecievedHealing(healAmount, null);
	}

	public virtual void RecievedHealing(float healAmount, string impactFxPath)
	{
		if (!(health <= 0f) && (!isPlayer || !(health <= 0.1f) || WeakGlobalMonoBehavior<InGameImpl>.Instance.gate.health != 0f))
		{
			health += healAmount;
			string text = impactFxPath;
			if (string.IsNullOrEmpty(text))
			{
				text = GetHealAuraFxPath(healAmount);
			}
			SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource(text, 1);
			if (cachedResource != null)
			{
				controller.SpawnEffectAtJoint(cachedResource.Resource as GameObject, "impact_target", true, 0.5f);
			}
		}
	}

	private string GetHealAuraFxPath(float healAmount)
	{
		if (ModeAvailabilityRules.IsZombieSinglePlayerContext())
		{
			return (ownerId != 0 && !(healAmount < 0f)) ? "Assets/Game/Resources/FX/HealAura.prefab" : "Assets/Game/Resources/FX/EvilHealAura.prefab";
		}
		return (healAmount >= 0f == isEnemy) ? "Assets/Game/Resources/FX/EvilHealAura.prefab" : "Assets/Game/Resources/FX/HealAura.prefab";
	}

	public string GetMultiplayerHealerHealAuraFxPath()
	{
		if (!ShouldUseForcedMultiplayerHealerFx())
		{
			return null;
		}
		return charData.usesZombieHelperTable ? "Assets/Game/Resources/FX/EvilHealAura.prefab" : "Assets/Game/Resources/FX/HealAura.prefab";
	}

	private string GetHealerHealCastFxPath()
	{
		if (charData == null)
		{
			return null;
		}
		if (string.Equals(charData.id, "Priest", StringComparison.OrdinalIgnoreCase))
		{
			return "Assets/Game/Resources/FX/HealCast.prefab";
		}
		if (string.Equals(charData.id, "onibaba", StringComparison.OrdinalIgnoreCase))
		{
			return "Assets/Game/Resources/FX/EvilHealCast.prefab";
		}
		return null;
	}

	private bool ShouldUseForcedMultiplayerHealerFx()
	{
		if (!ModeAvailabilityRules.IsMultiplayerContext() || !(this is Helper) || charData == null)
		{
			return false;
		}
		if (charData.usesZombieHelperTable)
		{
			return string.Equals(charData.id, "onibaba", StringComparison.OrdinalIgnoreCase);
		}
		return string.Equals(charData.id, "Priest", StringComparison.OrdinalIgnoreCase);
	}

	protected void SpawnHealerHealCastFx()
	{
		string healerHealCastFxPath = GetHealerHealCastFxPath();
		if (!string.IsNullOrEmpty(healerHealCastFxPath) && !(controller == null))
		{
			SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource(healerHealCastFxPath, 1);
			if (cachedResource != null && cachedResource.Resource != null)
			{
				controller.SpawnEffectAtJoint(cachedResource.Resource as GameObject, "impact_target", false);
			}
		}
	}

	public bool TryKnockback(int attemptPower)
	{
		return TryKnockback(attemptPower, false, Vector3.zero);
	}

	public bool TryKnockback(int attemptPower, bool force, Vector3 positionAdjust)
	{
		if ((!force && knockbackResistance >= 100) || attemptPower <= 0 || health <= 0f || isBase || isInKnockback)
		{
			return false;
		}
		if (attemptPower < 100)
		{
			attemptPower -= knockbackResistance;
		}
		if (attemptPower <= 1)
		{
			attemptPower = 1;
		}
		if (UnityEngine.Random.Range(0, 100) < attemptPower)
		{
			ForceKnockback(positionAdjust);
			return true;
		}
		return false;
	}

	public void ForceKnockback(Vector3 positionAdjustment)
	{
		if (!(health <= 0f) && !isBase)
		{
			controller.Knockback(positionAdjustment);
		}
	}

	public void Die()
	{
		string dieAnim = "die";
		switch (lastAttackTypeHitWith)
		{
		case EAttackType.BladeCritical:
		case EAttackType.Slice:
			if (!controller.isInKnockback)
			{
				dieAnim = "diehead";
			}
			break;
		case EAttackType.Explosion:
		case EAttackType.Sonic:
			dieAnim = "dieexplode";
			break;
		case EAttackType.Stealth:
			dieAnim = "diestealth";
			break;
		case EAttackType.Trample:
			if ((double)UnityEngine.Random.value < 0.2 && !controller.isInKnockback)
			{
				dieAnim = "diehead";
			}
			break;
		case EAttackType.Stomp:
			dieAnim = "diesmashed";
			break;
		case EAttackType.Lightning:
			dieAnim = "dieashes";
			break;
		}
		if (isEnemy && controller != null && !controller.startedDieAnim && WeakGlobalInstance<WaveManager>.Instance != null && WeakGlobalInstance<WaveManager>.Instance.isDone && WeakGlobalInstance<CharactersManager>.Instance.enemiesCount == 1)
		{
			dieAnim = "dieexplode";
			controller.impactPauseTime = 0f;
		}
		Die(dieAnim);
	}

	public void Die(string dieAnim)
	{
		RemoveCustomMount();
		buffIcon.Clear();
		if (dieAnim.Length >= 3 && controller != null && controller.currentAnimation != null && controller.currentAnimation.Length >= 3 && dieAnim.Substring(0, 3) == "die" && controller.currentAnimation.Substring(0, 3) == "die")
		{
			return;
		}
		singleAttackTarget = null;
		if (onDeathEvent != null)
		{
			if (!suppressDeathSideEffects)
			{
				CharactersManager instance = WeakGlobalInstance<CharactersManager>.Instance;
				instance.postUpdateFunc = (Action)Delegate.Combine(instance.postUpdateFunc, onDeathEvent);
			}
			onDeathEvent = null;
		}
		if (meleeWeaponPrefab != null)
		{
			SetRangeAttackMode(false);
		}
		if (controller != null)
		{
			controller.Die(dieAnim, postDeathAction);
		}
		OnDied();
	}

	protected virtual void OnDied()
	{
	}

	public void StartMeleeAttackDelayTimer()
	{
		if (!isPlayer && !mInMeleeAttackCycle)
		{
			WeakGlobalInstance<CharactersManager>.Instance.RegisterAttackStarted(ownerId, false);
		}
		mMeleeAttackDelay = meleeAttackFrequency;
		mMoveDelay = postAttackMoveDelay;
		mMeleeAttackDelivered = false;
	}

	public void StartRangedAttackDelayTimer()
	{
		if (!isPlayer && !mInRangedAttackCycle && !isSpellCasterOnAllies)
		{
			WeakGlobalInstance<CharactersManager>.Instance.RegisterAttackStarted(ownerId, true);
		}
		mRangedAttackDelay = bowAttackFrequency;
		mMoveDelay = postAttackMoveDelay;
		mRangedAttackDelivered = false;
	}

	public void StopMoving(float stopTime)
	{
		mMoveDelay = Mathf.Max(stopTime, mMoveDelay);
	}

	public int DispersedAttackersCount(Character checkingAttacker)
	{
		targetedAttackers.RemoveAll((WeakPtr<Character> item) => item == null || item.ptr == null || item.ptr.health <= 0f || item.ptr.singleAttackTarget != this);
		int num = 0;
		foreach (WeakPtr<Character> targetedAttacker in targetedAttackers)
		{
			if (targetedAttacker.ptr != checkingAttacker && !targetedAttacker.ptr.usesFocusedFire)
			{
				num++;
			}
		}
		return num;
	}

	protected virtual GameObject GetMeleeUpgradeEffect()
	{
		return null;
	}

	public void DestroyMeleeWeaponPrefabs()
	{
		if (mPaperDollMeleeWeapon != null)
		{
			foreach (GameObject item in mPaperDollMeleeWeapon)
			{
				if (item != null)
				{
					GameObjectPool.DefaultObjectPool.Release(item);
				}
			}
			mPaperDollMeleeWeapon.Clear();
		}
		else
		{
			mPaperDollMeleeWeapon = new List<GameObject>();
		}
	}

	public void DestroyRangedWeaponPrefab()
	{
		if (mPaperDollRangedWeapon != null)
		{
			if (controller != null)
			{
				controller.SetRiflePose(null);
			}
			GameObjectPool.DefaultObjectPool.Release(mPaperDollRangedWeapon);
			mPaperDollRangedWeapon = null;
		}
	}

	public void SetMeleeWeaponTrailVisible(bool visible)
	{
		if (mMeleeWeaponTrail == null)
		{
			return;
		}
		foreach (MeleeWeaponTrail item in mMeleeWeaponTrail)
		{
			item.enabled = visible;
		}
	}

	protected virtual GameObject GetRangedUpgradeEffect()
	{
		return null;
	}

	public void ForceDeath()
	{
		mLeniencyTimer = -1f;
		health = 0f;
	}

	public void ForceMatchEndDeath(string dieAnim = "die")
	{
		if (!(mStats.health <= 0f))
		{
			suppressDeathSideEffects = true;
			mLeniencyTimer = -1f;
			mStats.health = 0f;
			Die(dieAnim);
		}
	}

	public void SetDamageOverTime(float damagePerTick, float tickFrequency, float durationOfEffect, Character attacker)
	{
		mDOTcurrentTime = 0f;
		mDOTdamage = damagePerTick;
		mDOTfrequency = tickFrequency;
		mDOTduration = durationOfEffect;
		mDOTAttacker = attacker;
		mDOTpauseTime = 0f;
		mDOTColorTint = null;
		mHasDOT = true;
	}

	public void SetDamageOverTimeSpecialType(float damagePerTick, float tickFrequency, float durationOfEffect, Character attacker, float impactPauseTime, EAttackType attackType)
	{
		mDOTcurrentTime = 0f;
		mDOTdamage = damagePerTick;
		mDOTfrequency = tickFrequency;
		mDOTduration = durationOfEffect;
		mDOTAttacker = attacker;
		mDOTpauseTime = impactPauseTime;
		if (attackType == EAttackType.SoulBurn)
		{
			mDOTColorTint = Color.green;
		}
		else
		{
			mDOTColorTint = null;
		}
		mHasDOT = true;
	}

	public void MaterialColorFadeInOut(Color color, float fadeInTime, float holdTime, float fadeOutTime)
	{
		holdTime = Mathf.Max(0.1f, holdTime);
		ProceduralShaderManager.postShaderEvent(new DiffuseFadeInOutShaderEvent(controlledObject, color, fadeInTime, holdTime, fadeOutTime, OriginalMaterialColors, controller.GetMaterialSwitchIgnoreObjects()));
	}

	public void MaterialColorSetPermanentColor(Color color)
	{
		ProceduralShaderManager.postShaderEvent(new DiffusePermShaderEvent(controlledObject, color, controller.GetMaterialSwitchIgnoreObjects(), OriginalMaterialColors));
	}

	public void MaterialColorFlicker(Color color, float fadeInTime, float holdTime, float fadeOutTime, float durationOfEffect)
	{
		ProceduralShaderManager.postShaderEvent(new DiffuseFlickerShaderEvent(controlledObject, color, fadeInTime, holdTime, fadeOutTime, durationOfEffect, controller.GetMaterialSwitchIgnoreObjects(), OriginalMaterialColors));
	}

	public bool CheckIfTargetValid(Character target)
	{
		if (target == null || target.health <= 0f)
		{
			return false;
		}
		return true;
	}

	public bool CheckIfTargetValidForRangedAttack(Character target)
	{
		if (!CheckIfTargetValid(target))
		{
			return false;
		}
		if (!bowAttackHitGameRange.Contains(target.position.z))
		{
			return false;
		}
		return true;
	}

	public void ApplyIceEffect(float duration, Character source)
	{
		ApplyIceEffect(duration, source, false);
	}

	public void ApplyIceEffect(float duration, Character source, bool useSharedSoundCooldown)
	{
		ApplyIceEffect(duration, source, useSharedSoundCooldown, false);
	}

	public void ApplyIceEffect(float duration, Character source, bool useSharedSoundCooldown, bool suppressSound)
	{
		if (IsProtectedFromSlowEffects)
		{
			return;
		}
		float speedModifier = 0.5f;
		string iceEffectAbilityID = GetIceEffectAbilityID(source);
		float fadeInTime = float.Parse(Singleton<AbilitiesDatabase>.Instance.GetAttribute(iceEffectAbilityID, "ColorEffectFadeIn"));
		float fadeOutTime = float.Parse(Singleton<AbilitiesDatabase>.Instance.GetAttribute(iceEffectAbilityID, "ColorEffectFadeOut"));
		SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource("Assets/Game/Resources/FX/Lethargy.prefab", 1);
		GameObject gameObject = null;
		if (cachedResource != null)
		{
			gameObject = cachedResource.Resource as GameObject;
		}
		if (suppressSound && gameObject != null)
		{
			SoundThemePlayer.SuppressAutoPlayOnNextAcquire(gameObject.name);
		}
		else if (useSharedSoundCooldown && gameObject != null && mBuffReceievedInfos.FindIndex((BuffInfo n) => n.source == source) < 0)
		{
			if (Time.time < mNextIceEffectSoundTime)
			{
				SoundThemePlayer.SuppressAutoPlayOnNextAcquire(gameObject.name);
			}
			else
			{
				mNextIceEffectSoundTime = Time.time + 5f;
			}
		}
		ApplyBuff(0f, speedModifier, duration, source, gameObject, "head_effect");
		Color color = new Color((float)int.Parse(Singleton<AbilitiesDatabase>.Instance.GetAttribute(iceEffectAbilityID, "Red")) / 255f, (float)int.Parse(Singleton<AbilitiesDatabase>.Instance.GetAttribute(iceEffectAbilityID, "Green")) / 255f, (float)int.Parse(Singleton<AbilitiesDatabase>.Instance.GetAttribute(iceEffectAbilityID, "Blue")) / 255f);
		MaterialColorFadeInOut(color, fadeInTime, duration, fadeOutTime);
	}

	private static string GetIceEffectAbilityID(Character source)
	{
		if (ModeAvailabilityRules.IsZombieSinglePlayerContext() && source is Hero && source.ownerId == 0 && Singleton<AbilitiesDatabase>.Exists && Singleton<AbilitiesDatabase>.Instance.Contains("LethargyZM"))
		{
			return "LethargyZM";
		}
		return "Lethargy";
	}

	private void SpawnOffspring(string friendID, int count)
	{
		SpawnOffspring(friendID, count, null);
	}

	private void SpawnOffspring(string friendID, int count, GameObject spawnEffectPrefab)
	{
		if (controller.isPitThrown)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			Vector3 vector = position;
			vector.z += UnityEngine.Random.Range(-0.5f, 1f);
			vector.x = WeakGlobalInstance<CharactersManager>.Instance.GetBestSpawnXPos(vector, WeakGlobalInstance<Leadership>.Instance.helperSpawnArea.size.x, CharactersManager.ELanePreference.any, isEnemy, false, false);
			if (spawnEffectPrefab != null && controller != null)
			{
				controller.SpawnEffectAt(spawnEffectPrefab, vector);
			}
			if (isEnemy)
			{
				Character character = null;
				bool flag = true;
				if (WeakGlobalInstance<WaveManager>.Instance != null)
				{
					character = WeakGlobalInstance<WaveManager>.Instance.ConstructEnemy(friendID, WeakGlobalInstance<WaveManager>.Instance.enemiesSpawnArea.size.x / 2f, vector, true);
				}
				else if (WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(ownerId) != null)
				{
					Leadership.HelperTypeData data = new Leadership.HelperTypeData(friendID, 1);
					character = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(ownerId).SpawnHelper(data, 1.5f, vector);
					flag = false;
				}
				if (character != null)
				{
					PerformKnockback(character, 100, false, Vector3.zero);
					if (flag)
					{
						WeakGlobalInstance<CharactersManager>.Instance.AddCharacter(character);
					}
				}
			}
			else if (WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(ownerId) != null)
			{
				Character character2 = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(ownerId).ForceSpawn(friendID);
				if (character2 != null)
				{
					character2.position = vector;
					PerformKnockback(character2, 100, false, Vector3.zero);
				}
			}
		}
	}

	public void SpawnOffspringMulti(List<string> friendIDs, int count)
	{
		SpawnOffspringMulti(friendIDs, count, null);
	}

	public void SpawnOffspringMulti(List<string> friendIDs, int count, GameObject spawnEffectPrefab)
	{
		if (!controller.isPitThrown)
		{
			int i = 0;
			if (count > 0)
			{
				SpawnOffspring(friendIDs[0], count, spawnEffectPrefab);
				i = 1;
			}
			for (; i < friendIDs.Count; i++)
			{
				SpawnOffspring(friendIDs[i], 1, spawnEffectPrefab);
			}
		}
	}

	public void SetMirroredSkeleton(bool mirrored)
	{
		SkinnedMeshRenderer componentInChildren = controlledObject.GetComponentInChildren<SkinnedMeshRenderer>();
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
		controller.BindHorseArcher();
		Hero hero = this as Hero;
		if (ModeAvailabilityRules.IsZombieSinglePlayerContext() && (hero == null || hero.IsZombieHero()))
		{
			mirrored = false;
		}
		Vector3 localScale = transform.localScale;
		localScale.x = (mirrored ? (0f - Mathf.Abs(localScale.x)) : Mathf.Abs(localScale.x));
		transform.localScale = localScale;
	}

	private void UpdateAutoRecovery()
	{
		isHealing = false;
		if (health != 0f && autoHealthRecovery != 0f)
		{
			if (mAutoRecoveryDelay > 0f)
			{
				mAutoRecoveryDelay -= Time.deltaTime;
			}
			if (mAutoRecoveryDelay <= 0f || !isPlayer)
			{
				health += Time.deltaTime * autoHealthRecovery;
				isHealing = true;
			}
		}
	}

	protected bool IsInMeleeRangeOfOpponent(bool thatCanAttack)
	{
		return meleeAttackRange > 0f && WeakGlobalInstance<CharactersManager>.Instance.IsCharacterInRange((thatCanAttack && !controller.isMoving) ? meleeAttackHitGameRange : meleeAttackGameRange, 1 - ownerId, isGateRusher, !thatCanAttack || canMeleeFliers, false, true, false);
	}

	protected bool IsInMeleeRangeOfProjectile()
	{
		return meleeAttackRange > 0f && WeakGlobalInstance<ProjectileManager>.Instance.IsProjectileInRange(meleeAttackHitGameRange, ownerId);
	}

	protected bool IsInBowRangeOfOpponent()
	{
		return bowAttackRange > 0f && WeakGlobalInstance<CharactersManager>.Instance.IsCharacterInRange(bowAttackGameRange, 1 - ownerId, isGateRusher, true, false, true, onlyCorruptibleTargets, this);
	}

	protected bool IsInRangeOfHurtAlly()
	{
		return IsInRangeOfHurtAlly(true);
	}

	protected bool IsInRangeOfHurtAlly(bool includeDecayingCharacters)
	{
		return bowAttackRange > 0f && WeakGlobalInstance<CharactersManager>.Instance.IsCharacterInRange(buffEffectGameRange, ownerId, false, true, true, includeDecayingCharacters, false);
	}

	public void ActivateHealthBar()
	{
		if (WeakGlobalMonoBehavior<InGameImpl>.Exists)
		{
			if (healthBarMini != null)
			{
				healthBarMini.Destroy();
			}
			healthBarMini = new HUDHealthBarMini(this);
			controller.AddMaterialSwitchIgnoreObj(healthBarMini.gameObject);
		}
	}

	protected void AttackByExploding()
	{
		mStats.health = 0f;
		Die("dieexplode");
		mStats.meleeAttackRange = explosionRange();
		OnAttackDelivery();
	}

	private void UpdateAttack()
	{
		if (mMeleeAttackDelay > 0f)
		{
			mInMeleeAttackCycle = true;
			mMeleeAttackDelay = Mathf.Max(0f, mMeleeAttackDelay - Time.deltaTime * controller.speedModifier);
		}
		else
		{
			mInMeleeAttackCycle = false;
		}
		if (mRangedAttackDelay > 0f)
		{
			mInRangedAttackCycle = true;
			mRangedAttackDelay = Mathf.Max(0f, mRangedAttackDelay - Time.deltaTime * controller.speedModifier);
			if (mRangedAttackDelay < .00001f && controller.CollectionFxCharacterId == BossRoomActor.RogueId)
				mRangedAttackDelay = 0f;
		}
		else
		{
			mInRangedAttackCycle = false;
		}
		if (!controller.isAttacking || !canMeleeProjectiles)
		{
			return;
		}
		List<Projectile> projectiles = WeakGlobalInstance<ProjectileManager>.Instance.projectiles;
		foreach (Projectile item in projectiles)
		{
			if (item == null || item.shooter == null || item.shooter.ownerId == ownerId || item.transform == null)
			{
				continue;
			}
			Vector3 location = item.transform.position;
			float z = location.z;
			if (meleeAttackHitGameRange.Contains(z))
			{
				SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource("Assets/Game/Resources/FX/ArmorSparks.prefab", 1);
				if (cachedResource != null)
				{
					controller.SpawnEffectAt(cachedResource.Resource as GameObject, location);
				}
				item.Destroy();
			}
		}
	}

	private void UpdateMoveDelay()
	{
		if (mMoveDelay > 0f && isEffectivelyIdle && mMeleeAttackDelay <= 0f && mRangedAttackDelay <= 0f)
		{
			mMoveDelay = Mathf.Max(0f, mMoveDelay - Time.deltaTime * controller.speedModifier);
		}
	}

	private void OnAttackDelivery()
	{
		// The borrowed rig can send both a contact tag and an animation-end fallback.
		bool guestAttack = this is Hero && BossRoomActor.IsGuest(controller.CollectionFxCharacterId);
		bool mageAttack = guestAttack && controller.CollectionFxCharacterId == BossRoomActor.HeroId;
		if ((BossRoomActor.IsImp(id) || guestAttack) && mMeleeAttackDelivered) return;
		mMeleeAttackDelivered = true;
		bool thunderSent = false;
		if (BossRoomActor.IsImp(id) || guestAttack)
		{
			controlledObject.GetComponent<BossRoomActor>()?.Strike();
		}
		List<Character> charactersInRange = WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRange(meleeAttackHitGameRange, 1 - ownerId);
		int num = knockbackPower;
		float num2 = meleeFreeze;
		int num3 = 0;
		foreach (Character item in charactersInRange)
		{
			if (CheckIfTargetValid(item) && (!item.isFlying || canMeleeFliers))
			{
				float num4 = randomCriticalDamage;
				EAttackType attackType = EAttackType.Blunt;
				if (meleeWeaponIsABlade)
				{
					attackType = ((!(num4 > 0f)) ? EAttackType.Blade : EAttackType.BladeCritical);
				}
				else if (num4 > 0f)
				{
					attackType = EAttackType.BluntCritical;
				}
				else if (exploseOnMelee)
				{
					attackType = EAttackType.Explosion;
				}
				if (mageAttack && !thunderSent)
				{
					PixelSpell.Strike(this, item, 0f);
					thunderSent = true;
				}
				PerformKnockback(item, num, false, Vector3.zero);
				item.RecievedAttack(attackType, meleeDamage + randomCriticalDamage, this);
				num -= 100;
				if (num2 > 0f)
				{
					bool suppressSound = num3 > 0;
					item.ApplyIceEffect(num2, this, true, suppressSound);
					num3++;
					num2 *= 0.6f;
				}
			}
		}
	}

	public virtual void PerformKnockback(Character target, int knockbackPower, bool force, Vector3 positionAdjust)
	{
		target.TryKnockback(knockbackPower, force, positionAdjust);
	}

	private void OnRangedAttackDelivery()
	{
		SpawnHealerHealCastFx();
		if (CheckIfTargetValidForRangedAttack(singleAttackTarget))
		{
			if (WaterWyvern.IsWyvern(id) || (this is Hero && controller.CollectionFxCharacterId == BossRoomActor.RogueId))
			{
				if (mRangedAttackDelivered) return;
				mRangedAttackDelivered = true;
				controller.SetArrowVisible(false);
				if (WaterWyvern.IsWyvern(id)) controlledObject.GetComponent<WaterWyvern>()?.Shoot();
				else controlledObject.GetComponent<BossRoomActor>()?.Fire();
				PixelSpell.Bolt(this, singleAttackTarget, bowDamage, WaterWyvern.IsWyvern(id));
				return;
			}
			if (this is Hero && controller.CollectionFxCharacterId == BossRoomActor.HeroId)
			{
				if (mRangedAttackDelivered) return;
				mRangedAttackDelivered = true;
				controller.SetArrowVisible(false);
				controlledObject.GetComponent<BossRoomActor>()?.Fire();
				PixelSpell.Strike(this, singleAttackTarget, bowDamage);
				return;
			}
			mRangedAttackDelivered = true;
			controller.SetArrowVisible(false);
			Vector3 shotPosition = HasRifleUpgrade && rangedWeaponPrefab != null
				? controller.FireRifle(rangedWeaponPrefab.transform.position)
				: controller.autoPaperdoll.GetJointPosition("projectile_spawn");
			WeakGlobalInstance<ProjectileManager>.Instance.SpawnProjectile(bowProjectile, bowDamage, this, singleAttackTarget, shotPosition, HasRifleUpgrade);
		}
		else
		{
			controller.Idle();
		}
	}

	private void OnMeleeAttack(bool attacking)
	{
		if (attacking && (BossRoomActor.IsImp(id) || controller.CollectionFxCharacterId == BossRoomActor.RogueId)) controlledObject.GetComponent<BossRoomActor>()?.BeginSwing();
		SetMeleeWeaponTrailVisible(attacking);
	}

	protected void OnCastHeal()
	{
		mRangedAttackDelivered = true;
		SpawnHealerHealCastFx();
		List<Character> list = new List<Character>();
		List<Character> charactersInRange = WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRange(bowAttackHitGameRange, ownerId);
		float num = ((mountedHealthMax > 0f) ? (mountedHealth / mountedHealthMax) : (health / maxHealth));
		foreach (Character item in charactersInRange)
		{
			if (item.health >= item.maxHealth)
			{
				list.Add(item);
				continue;
			}
			if (item.autoHealthRecovery < 0f)
			{
				list.Add(item);
				continue;
			}
			float num2 = item.health / item.maxHealth;
			if (num2 < num)
			{
				num = num2;
			}
		}
		foreach (Character item2 in list)
		{
			charactersInRange.Remove(item2);
		}
		list.Clear();
		foreach (Character item3 in charactersInRange)
		{
			float num3 = item3.health / item3.maxHealth;
			if (num3 > num + 0.4f && num3 > num + 0.2f)
			{
				list.Add(item3);
			}
		}
		foreach (Character item4 in list)
		{
			charactersInRange.Remove(item4);
		}
		list.Clear();
		float num4 = (isEnemy ? float.MaxValue : float.MinValue);
		num = 1f;
		foreach (Character item5 in charactersInRange)
		{
			float num5 = item5.health / item5.maxHealth;
			if (!item5.isPlayer && !item5.isGateRusher && ((isEnemy && item5.position.z < num4) || (!isEnemy && item5.position.z > num4)) && num5 <= num + 0.4f)
			{
				num4 = item5.position.z;
				if (num5 < num)
				{
					num = num5;
				}
			}
		}
		foreach (Character item6 in charactersInRange)
		{
			if (Mathf.Abs(item6.position.z - num4) > 35f)
			{
				list.Add(item6);
			}
			else if (item6.health / item6.maxHealth > num + 0.2f)
			{
				list.Add(item6);
			}
		}
		foreach (Character item7 in list)
		{
			charactersInRange.Remove(item7);
		}
		list.Clear();
		Character character = null;
		foreach (Character item8 in charactersInRange)
		{
			if (character == null || item8.health < character.health)
			{
				character = item8;
			}
		}
		if (character == null)
		{
			character = ((!isEnemy && Mathf.Abs(position.z - WeakGlobalMonoBehavior<InGameImpl>.Instance.hero.position.z) <= bowAttackRange) ? WeakGlobalMonoBehavior<InGameImpl>.Instance.hero : this);
		}
		controller.SetArrowVisible(false);
		WeakGlobalInstance<ProjectileManager>.Instance.SpawnProjectile(bowProjectile, bowDamage, this, character, controller.autoPaperdoll.GetJointPosition("projectile_spawn"));
	}

	protected void OnCastSpawnAllies()
	{
		if (spawnFriendID != null && !(spawnFriendID == string.Empty))
		{
			mRangedAttackDelivered = true;
			SpawnOffspring(spawnFriendID, 1);
		}
	}

	protected void SetRangeAttackMode(bool inRangeAttack)
	{
		if (rangedWeaponPrefab != null)
		{
			bool keepRifleVisible = HasRifleUpgrade || rangedWeaponPrefab.name.IndexOf("swordsmithrifle", StringComparison.OrdinalIgnoreCase) >= 0;
			rangedWeaponPrefab.SetActive(keepRifleVisible || inRangeAttack);
		}
		if (bowProjectile != null && WeakGlobalInstance<ProjectileManager>.Instance != null)
		{
			if (WeakGlobalInstance<ProjectileManager>.Instance.ProjectileNeedsBothHands(bowProjectile))
			{
				foreach (GameObject item in mPaperDollMeleeWeapon)
				{
					if (item != null)
					{
						item.SetActive(!inRangeAttack);
					}
				}
			}
			if (!HasRifleUpgrade && WeakGlobalInstance<ProjectileManager>.Instance.ProjectileShownWhileAiming(bowProjectile))
			{
				controller.SetArrowVisible(inRangeAttack, bowProjectile);
			}
		}
		controller.SetUseRangedAttackIdle(inRangeAttack);
	}

	private void UpdateAiming()
	{
		bool flag = controller.currentAnimation == "rangedattack" && !mRangedAttackDelivered;
		if (flag || controller.currentAnimation == "rangedattackidle")
		{
			if (!CheckIfTargetValidForRangedAttack(singleAttackTarget))
			{
				if (flag)
				{
					controller.Idle();
					return;
				}
				singleAttackTarget = WeakGlobalInstance<CharactersManager>.Instance.GetBestRangedAttackTarget(this, bowAttackExtGameRange);
				if (singleAttackTarget == null)
				{
					controller.ResetAimAngle();
					controller.ResetFacingAngle();
					return;
				}
			}
			Vector3 jointPosition = singleAttackTarget.controller.autoPaperdoll.GetJointPosition("impact_target");
			controller.FaceTowards(jointPosition);
			if (controller.autoPaperdoll.HasJoint("aim_angle"))
			{
				controller.AimTowards(HasRifleUpgrade ? ProjectileManager.RifleProjectileVisual : bowProjectile, jointPosition);
			}
		}
		else if (hasRangedAttack && controller.currentAnimation != "rangedattack")
		{
			controller.ResetAimAngle();
			if (controller.currentAnimation != "idle")
			{
				controller.ResetFacingAngle();
			}
		}
	}

	protected void SetDefaultFacing()
	{
		controller.facing = (mIsLeftToRightGameplay ? FacingType.Right : FacingType.Left);
	}

	public void AssignCharData(CharacterData newData)
	{
		charData = newData;
		AppliedRifleUpgrade = null;
	}
}
