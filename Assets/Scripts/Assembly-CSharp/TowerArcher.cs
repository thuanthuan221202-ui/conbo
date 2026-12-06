using UnityEngine;

public class TowerArcher : Character
{
	private DataBundleRecordHandle<CharacterSchema> resources;

	public override bool AllowsNightOfTheDeadProtection
	{
		get
		{
			return false;
		}
	}

	public TowerArcher(string characterRecordName, Vector3 pos, GameObject weaponProp, string projectileType, float damage, float range, float attackFrequency, int ownerId)
	{
		CharacterStats characterStats = new CharacterStats
		{
			maxHealth = 100f,
			health = 100f,
			bowAttackFrequency = attackFrequency,
			bowAttackDamage = damage,
			bowAttackRange = range,
			meleeAttackRange = 1.5f,
			projectile = projectileType,
			isEnemy = (ownerId != 0)
		};
		InitializeModel(characterRecordName);
		base.controller.position = pos;
		base.controller.facing = FacingType.Right;
		base.controller.snapToGround = false;
		base.stats = characterStats;
		base.ownerId = ownerId;
		if (CustomWaveConfig.IsCustomReverseActive)
		{
			base.ownerId = 1;
		}
		if (weaponProp != null)
		{
			base.rangedWeaponPrefab = weaponProp;
		}
		SetRangeAttackMode(true);
	}

	private void InitializeModel(string characterRecordName)
	{
		resources = new DataBundleRecordHandle<CharacterSchema>(characterRecordName);
		resources.Load(DataBundleResourceGroup.InGame, true, (CharacterSchema schema) =>
		{
			schema.Initialize("Character");
			base.controlledObject = CharacterSchema.Deserialize(schema);
			if (base.controller != null)
			{
				base.controller.SetUseDefaultIdleAnimationSpeed(true);
			}
		});
	}

	public override void Update()
	{
		if (base.controlledObject == null)
		{
			return;
		}
		base.Update();
		if (base.health == 0f || !base.isEffectivelyIdle)
		{
			return;
		}
		if (WeakGlobalMonoBehavior<InGameImpl>.Instance.gameOver)
		{
			if (ModeAvailabilityRules.IsZombieSinglePlayerContext() && base.ownerId != 0)
			{
				if (WeakGlobalMonoBehavior<InGameImpl>.Instance.playerWon)
				{
					base.controller.Die();
				}
				else
				{
					base.controller.PlayVictoryAnim();
				}
			}
			else
			{
				bool reverseMode = Singleton<PlayModesManager>.Instance.Attacking || CustomWaveConfig.IsCustomReverseActive;
				if (WeakGlobalMonoBehavior<InGameImpl>.Instance.playerWon != reverseMode)
				{
					base.controller.PlayVictoryAnim();
				}
				else if (Singleton<Profile>.Instance.inVSMultiplayerWave || CustomWaveConfig.IsCustomReverseActive)
				{
					base.controller.Die();
				}
			}
		}
		else if (base.canUseRangedAttack && IsInBowRangeOfOpponent())
		{
			base.singleAttackTarget = WeakGlobalInstance<CharactersManager>.Instance.GetBestRangedAttackTarget(this, base.bowAttackGameRange);
			if (base.singleAttackTarget != null && base.singleAttackTarget.ownerId != base.ownerId)
			{
				StartRangedAttackDelayTimer();
				base.controller.RangeAttack(base.bowAttackFrequency);
			}
		}
	}

	public void UnloadData()
	{
		resources.Unload();
	}

	public override void RecievedAttack(EAttackType attackType, float damage, Character attacker, bool canReflect)
	{
	}
}
