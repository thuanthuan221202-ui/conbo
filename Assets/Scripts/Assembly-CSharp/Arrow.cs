using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : Projectile
{
	private BossRoomEffects mageBolt;

	private const float kVelocity = 10f;

	private const float kArrowStickTime = 2.5f;

	private const float kArrowHalfLength = 0.2f;

	private const float kBigExplosionRadius = 1.6f;

	private const float kExplosionRadius = 0.8f;

	private const string kExplosionFx = "Assets/Game/Resources/FX/Explosion.prefab";

	private const string kExplosionBigFx = "Assets/Game/Resources/FX/ExplosionBig.prefab";

	private const string kZombieExplosionFx = "Assets/Resources/fx/Explosion_ZM.prefab";

	private const string kZombieExplosionBigFx = "Assets/Resources/fx/ExplosionBig_ZM.prefab";

	private const string kSorceressRangedBallHitFX = "Assets/Game/Resources/FX/SorceressRangedBallHit.prefab";

	private const string kHealAuraFx = "Assets/Game/Resources/FX/HealAura.prefab";

	private const string kEvilHealAuraFx = "Assets/Game/Resources/FX/EvilHealAura.prefab";

	private const string kSorceressRangedBallHitGoldFX = "Assets/Game/Resources/FX/SorceressRangedBallHitGold.prefab";

	private static GameObjectPool sObjectPool = new GameObjectPool();

	private static Vector3 defaultTargetOffset = new Vector3(0f, 0.5f, 0f);

	private WeakPtr<Character> mTargetRef;

	private float mDamage;

	private readonly bool mFiredFromRifle;

	private bool mUsingArcShot;

	private float mOriginalDistance;

	private float mOriginalHeight;

	private float mArcHeightLastFrame;

	private float mVelocityModifier = 1f;

	private UdamanSoundThemePlayer uSoundPlayer;

	private Quaternion? rotationOffset { get; set; }

	public override bool isDone
	{
		get
		{
			return base.gameObject == null;
		}
	}

	public Vector3 targetPosition
	{
		get
		{
			if (mTargetRef.ptr != null)
			{
				base.cachedTargetPos = mTargetRef.ptr.controller.autoPaperdoll.GetJointPosition("impact_target", defaultTargetOffset);
			}
			return base.cachedTargetPos;
		}
	}

	public Arrow(string type, Character shooter, Character target, float damage, Vector3 spawnPos, bool firedFromRifle = false)
	{
		base.type = type;
		base.shooter = shooter;
		mTargetRef = new WeakPtr<Character>(target);
		mDamage = damage;
		ProjectileManager projectiles = WeakGlobalInstance<ProjectileManager>.Instance;
		ProjectileSchema bullet = firedFromRifle ? projectiles[ProjectileManager.RifleProjectileVisual] : null;
		mFiredFromRifle = bullet != null && bullet.prefab != null;
		ProjectileSchema projectileSchema = mFiredFromRifle ? bullet : projectiles[type];
		base.gameObject = sObjectPool.Acquire(projectileSchema.prefab);
		Restore();
		if (projectileSchema.material != null)
		{
			Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>(true);
			Renderer[] array = componentsInChildren;
			foreach (Renderer renderer in array)
			{
				renderer.sharedMaterial = projectileSchema.material;
			}
		}
		base.transform = base.gameObject.transform;
		base.transform.localRotation = Quaternion.identity;
		base.transform.localScale = Vector3.one;
		base.transform.position = spawnPos;
		HeroProjectileCollectionGlow.Attach(base.gameObject, (shooter != null && !(shooter.controller == null)) ? shooter.controller.CollectionFxCharacterId : string.Empty, (shooter != null) ? shooter.ownerId : 0);
		SoundThemePlayer component = base.gameObject.GetComponent<SoundThemePlayer>();
		if (component != null && component.autoPlayEvent != "Spawn")
		{
			component.PlaySoundEvent("Spawn");
		}
		if (!DataBundleRecordKey.IsNullOrEmpty(projectileSchema.soundTheme))
		{
			uSoundPlayer = base.gameObject.GetComponent<UdamanSoundThemePlayer>();
			if (uSoundPlayer == null)
			{
				uSoundPlayer = base.gameObject.AddComponent<UdamanSoundThemePlayer>();
			}
			uSoundPlayer.soundThemeKey = projectileSchema.soundTheme;
			uSoundPlayer.onLoadedSoundEvent = projectileSchema.onLoadedSoundEvent;
			uSoundPlayer.PlayOnLoadedSoundEvent();
		}
		mOriginalDistance = Vector3.Distance(spawnPos, targetPosition) - 0.2f;
		mOriginalHeight = Mathf.Abs(spawnPos.y - targetPosition.y);
		mUsingArcShot = !mFiredFromRifle && projectiles.ProjectileArcs(type) && (Mathf.Abs(spawnPos.z - targetPosition.z) > 3f || Mathf.Abs(spawnPos.y - targetPosition.y) > 0.5f);
		mVelocityModifier = projectileSchema.velocityModifier;
		MoveArrow();
		base.transform.position = spawnPos;
		if (shooter is Hero && shooter.controller.CollectionFxCharacterId == BossRoomActor.HeroId)
			mageBolt = BossRoomEffects.Bolt(spawnPos);
		mArcHeightLastFrame = 0f;
		if (type == "Rocket")
		{
			rotationOffset = Quaternion.Euler(90f, 0f, 0f);
		}
	}

	private void Restore()
	{
		MeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<MeshRenderer>();
		MeshRenderer[] array = componentsInChildren;
		foreach (MeshRenderer meshRenderer in array)
		{
			meshRenderer.enabled = true;
		}
		ParticleSystem[] componentsInChildren4 = base.gameObject.GetComponentsInChildren<ParticleSystem>();
		ParticleSystem[] array4 = componentsInChildren4;
		foreach (ParticleSystem particleSystem in array4)
		{
			particleSystem.Play();
		}
	}

	private void DestroyArrow()
	{
		if (mageBolt) mageBolt.Finish();
		mageBolt = null;
		if (base.gameObject != null)
		{
			HeroProjectileCollectionGlow.Release(base.gameObject);
			base.transform.parent = null;
			if (uSoundPlayer != null)
			{
				uSoundPlayer.soundThemeKey = string.Empty;
			}
			sObjectPool.Release(base.gameObject);
			base.gameObject = null;
			base.transform = null;
		}
	}

	private void DestroyBullet()
	{
		if (base.gameObject != null)
		{
			HeroProjectileCollectionGlow.Release(base.gameObject);
			base.transform.parent = null;
			if (uSoundPlayer != null)
			{
				uSoundPlayer.soundThemeKey = string.Empty;
			}
			MeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<MeshRenderer>();
			MeshRenderer[] array = componentsInChildren;
			foreach (MeshRenderer meshRenderer in array)
			{
				meshRenderer.enabled = false;
			}
			ParticleSystem[] componentsInChildren3 = base.gameObject.GetComponentsInChildren<ParticleSystem>();
			ParticleSystem[] array3 = componentsInChildren3;
			foreach (ParticleSystem particleSystem in array3)
			{
				particleSystem.Stop();
			}
			sObjectPool.Release(base.gameObject);
			base.gameObject = null;
			base.transform = null;
		}
	}

	private void DestroyArrow(GameObject arrow)
	{
		if (arrow != null)
		{
			HeroProjectileCollectionGlow.Release(arrow);
			arrow.transform.parent = null;
			sObjectPool.Release(arrow);
		}
	}

	private void DestroyArrowTimed(float time)
	{
		GameObject arrow = base.gameObject;
		base.gameObject = null;
		base.transform = null;
		if (uSoundPlayer != null)
		{
			uSoundPlayer.soundThemeKey = string.Empty;
		}
		WeakGlobalMonoBehavior<InGameImpl>.Instance.StartCoroutine(DestroyArrowTimedCoroutine(arrow, time));
	}

	private bool KeepImpactParticlesVisible()
	{
		return type == "ZombieHeroBoneArrow" ||
			type == "ZombieHeroFireArrow" ||
			type == "ZombieHeroBoneArrowUpgraded" ||
			type == "ZombieHeroExplodingArrow" ||
			type == "ZombieHeroBigExplodingArrow";
	}

	private IEnumerator DestroyArrowTimedCoroutine(GameObject arrow, float time)
	{
		yield return new WaitForSeconds(time);
		DestroyArrow(arrow);
	}

	public override void Update()
	{
		if (base.gameObject == null)
		{
			return;
		}
		base.Update();
		if (type == "Bullet")
		{
			mTargetRef.ptr.RecievedAttack(EAttackType.Bullet, mDamage, shooter);
			DestroyArrow();
		}
		else
		{
			bool arrived = MoveArrow();
			if (mageBolt) mageBolt.Fly(base.transform.position, arrived);
			if (!arrived)
			{
				return;
			}
			if (mTargetRef.ptr != null)
			{
				if (mTargetRef.ptr.health <= 0f && type != "HealBolt" && type != "EvilHealBolt")
				{
					DestroyArrow();
					return;
				}
				EAttackType attackType = mFiredFromRifle ? EAttackType.Bullet : EAttackType.Arrow;
				if (type == "HealBolt")
				{
					if (shooter != null)
					{
						if (mTargetRef.ptr.ownerId == shooter.ownerId)
						{
							string sourceHealBoltImpactFx3 = GetSourceHealBoltImpactFx(shooter);
							if (!string.IsNullOrEmpty(sourceHealBoltImpactFx3))
							{
								mTargetRef.ptr.RecievedHealing(mDamage, sourceHealBoltImpactFx3);
							}
							else
							{
								mTargetRef.ptr.RecievedHealing(mDamage);
							}
						}
						else
						{
							float healAmount2 = (0f - mDamage) * 0.25f;
							string sourceHealBoltImpactFx4 = GetSourceHealBoltImpactFx(shooter);
							if (!string.IsNullOrEmpty(sourceHealBoltImpactFx4))
							{
								mTargetRef.ptr.RecievedHealing(healAmount2, sourceHealBoltImpactFx4);
							}
							else if (Singleton<Profile>.Exists && Singleton<Profile>.Instance.inMultiplayerWave)
							{
								mTargetRef.ptr.RecievedHealing(healAmount2, "Assets/Game/Resources/FX/HealAura.prefab");
							}
							else
							{
								mTargetRef.ptr.RecievedHealing(healAmount2);
							}
						}
					}
					DestroyArrow();
					return;
				}
				else if (type == "EvilHealBolt")
				{
					if (shooter != null)
					{
						if (mTargetRef.ptr.ownerId == shooter.ownerId)
						{
							string sourceHealBoltImpactFx = GetSourceHealBoltImpactFx(shooter);
							if (!string.IsNullOrEmpty(sourceHealBoltImpactFx))
							{
								mTargetRef.ptr.RecievedHealing(mDamage, sourceHealBoltImpactFx);
							}
							else
							{
								mTargetRef.ptr.RecievedHealing(mDamage);
							}
						}
						else
						{
							float healAmount = (0f - mDamage) * 0.25f;
							string sourceHealBoltImpactFx2 = GetSourceHealBoltImpactFx(shooter);
							if (!string.IsNullOrEmpty(sourceHealBoltImpactFx2))
							{
								mTargetRef.ptr.RecievedHealing(healAmount, sourceHealBoltImpactFx2);
							}
							else
							{
								mTargetRef.ptr.RecievedHealing(healAmount);
							}
						}
					}
					DestroyArrow();
					return;
				}
				else if (type == "HeroExplodingArrow")
				{
					PlayHeroExplodingArrowImpactSound();
					ApplyExplosion(mTargetRef.ptr, false);
					DestroyArrow();
					return;
				}
				else if (type == "ZombieHeroExplodingArrow")
				{
					string text = ((!ShouldUseZombieHeroExplosionFx(shooter)) ? "Assets/Game/Resources/FX/Explosion.prefab" : "Assets/Resources/fx/Explosion_ZM.prefab");
					if (text != "Assets/Resources/fx/Explosion_ZM.prefab")
					{
						PlayHeroExplodingArrowImpactSound();
					}
					ApplyExplosion(mTargetRef.ptr, false, text);
					DestroyArrow();
					return;
				}
				else if (type == "ExplodingArrow")
				{
					ApplyExplosion(mTargetRef.ptr, false);
					DestroyArrow();
					return;
				}
				else if (type == "HeroBigExplodingArrow")
				{
					ApplyExplosion(mTargetRef.ptr, true);
					DestroyArrow();
					return;
				}
				else if (type == "ZombieHeroBigExplodingArrow")
				{
					ApplyExplosion(mTargetRef.ptr, true, GetZombieHeroBigExplodingArrowFx(shooter));
					DestroyArrow();
					return;
				}
				else if (type == "BigExplodingArrow" || type == "Rocket")
				{
					ApplyExplosion(mTargetRef.ptr, true);
					DestroyArrow();
					return;
				}
				else if (type == "IceArrow")
				{
					ApplyIceEffect(shooter, mTargetRef.ptr);
				}
				else if (type == "Shuriken")
				{
					attackType = EAttackType.Shuriken;
					mTargetRef.ptr.RecievedAttack(attackType, mDamage, shooter);
					DestroyArrow();
					return;
				}
				else if (type == "FireArrow" || type == "BlueFireArrow" || type == "HeroFireArrow" || type == "HeroBlueFireArrow" || type == "ZombieHeroFireArrow")
				{
					attackType = EAttackType.FireArrow;
				}
				else if (type == "Kunoichi_Dagger_Poison" || type == "Kunoichi_Dagger_RedPoison")
				{
					ApplyPoisonDOT(mTargetRef.ptr, mDamage, shooter, 0f, false);
					return;
				}
				else if (type == "Kunoichi_Dagger_ExplodePoison")
				{
					ApplyPoisonDOT(mTargetRef.ptr, mDamage, shooter, 0.8f, true);
					mTargetRef.ptr.controller.SpawnEffectAtJoint(ResourceCache.GetCachedResource("Assets/Game/Resources/FX/KunaiPoisonCloud.prefab", 1).Resource as GameObject, "impact_target", false);
					return;
				}
				else if (type == "Kunoichi_Dagger_BigExplodePoison")
				{
					ApplyPoisonDOT(mTargetRef.ptr, mDamage, shooter, 1.6f, true);
					mTargetRef.ptr.controller.SpawnEffectAtJoint(ResourceCache.GetCachedResource("Assets/Game/Resources/FX/KunaiPoisonCloudBig.prefab", 1).Resource as GameObject, "impact_target", false);
					return;
				}
				else if (type == "Corruption")
				{
					ApplyCorruptionSwap(mTargetRef.ptr, shooter);
					return;
				}
				else if (type == "SorceressBolt" || type == "SorceressBolt_Upgrade")
				{
					SharedResourceLoader.SharedResource cachedResource2 = ResourceCache.GetCachedResource("Assets/Game/Resources/FX/SorceressRangedBallHit.prefab", 1);
					if (cachedResource2 != null)
					{
						mTargetRef.ptr.controller.SpawnEffectAtJoint(cachedResource2.Resource as GameObject, "impact_target", false);
					}
					mTargetRef.ptr.RecievedAttack(attackType, mDamage, shooter);
					DestroyArrow();
					return;
				}
				else if (type == "SorceressBolt_Gold")
				{
					SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource("Assets/Game/Resources/FX/SorceressRangedBallHitGold.prefab", 1);
					if (cachedResource != null)
					{
						mTargetRef.ptr.controller.SpawnEffectAtJoint(cachedResource.Resource as GameObject, "impact_target", false);
					}
					mTargetRef.ptr.RecievedAttack(attackType, mDamage, shooter);
					DestroyArrow();
					return;
				}
				else if (type == "SorceressBolt_Explode")
				{
					ApplyMagicExplosion(mTargetRef.ptr, false);
					DestroyArrow();
					return;
				}
				else if (type == "SorceressBolt_BigExplode")
				{
					ApplyMagicExplosion(mTargetRef.ptr, true);
					DestroyArrow();
					return;
				}
				else if (type == "Daimyo_Bullet")
				{
					attackType = EAttackType.Bullet;
					shooter.PerformKnockback(mTargetRef.ptr, shooter.knockbackPowerRanged, false, Vector3.zero);
					mTargetRef.ptr.RecievedAttack(attackType, mDamage, shooter);
					DestroyBullet();
					return;
				}
				else if (type == "Daimyo_Bullet_Explode")
				{
					shooter.PerformKnockback(mTargetRef.ptr, shooter.knockbackPowerRanged, false, Vector3.zero);
					ApplyExplosion(mTargetRef.ptr, false);
					DestroyBullet();
					return;
				}
				else if (type == "Daimyo_Bullet_Explode_Big")
				{
					shooter.PerformKnockback(mTargetRef.ptr, shooter.knockbackPowerRanged, false, Vector3.zero);
					ApplyExplosion(mTargetRef.ptr, true);
					DestroyBullet();
					return;
				}
				mTargetRef.ptr.RecievedAttack(attackType, mDamage, shooter);
				if (mFiredFromRifle)
				{
					DestroyBullet();
					return;
				}
				mTargetRef.ptr.controller.autoPaperdoll.AttachObjectToJoint(base.gameObject, "impact_target", false);
				ProjectileAttachmentMarker.Mark(base.gameObject);
				DestroyArrowTimed(2.5f);
			}
			else
			{
				DestroyArrow();
			}
		}
	}

	public override void Destroy()
	{
		DestroyArrow();
		base.Destroy();
	}

	private bool MoveArrow()
	{
		bool flag = false;
		Vector3 vector = targetPosition;
		Vector3 position = base.transform.position;
		if (mUsingArcShot)
		{
			position.y -= mArcHeightLastFrame;
		}
		float num = 10f * Time.deltaTime * mVelocityModifier;
		float num2 = Vector3.Distance(position, vector) - 0.2f;
		if (num > num2)
		{
			flag = true;
			num = num2;
		}
		position = Vector3.MoveTowards(position, vector, num);
		mArcHeightLastFrame = 0f;
		if (mUsingArcShot && !flag)
		{
			num2 -= num;
			if (num2 < mOriginalDistance)
			{
				float num3 = num2 / mOriginalDistance - 0.5f;
				float num4 = Mathf.Max(mOriginalDistance * 0.2f, mOriginalHeight + 0.1f * mOriginalHeight);
				mArcHeightLastFrame = num4 - 4f * num4 * (num3 * num3);
				position.y += mArcHeightLastFrame;
			}
		}
		if (!flag)
		{
			FaceTowardTarget(base.transform, position);
		}
		base.transform.position = position;
		return flag;
	}

	private void FaceTowardTarget(Transform arrowTransform, Vector3 targetPos)
	{
		Quaternion quaternion = Quaternion.LookRotation(targetPos - arrowTransform.position);
		arrowTransform.rotation = (rotationOffset.HasValue ? (quaternion * rotationOffset.Value) : quaternion);
	}

	private void ApplyExplosion(Character target, bool bigVersion)
	{
		ApplyExplosion(target, bigVersion, (!bigVersion) ? "Assets/Game/Resources/FX/Explosion.prefab" : "Assets/Game/Resources/FX/ExplosionBig.prefab");
	}

	private void ApplyExplosion(Character target, bool bigVersion, string explosionFxPath)
	{
		GameObject effectPrefab = ResourceCache.GetCachedResource(explosionFxPath, 1).Resource as GameObject;
		if (bigVersion)
		{
			target.controller.SpawnEffectAtJoint(effectPrefab, "impact_target", false);
		}
		else
		{
			target.controller.SpawnEffectAtJoint(effectPrefab, "impact_target", false);
		}
		List<Character> charactersInRange = WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRange(target.position.z - (bigVersion ? 1.6f : 0.8f), target.position.z + (bigVersion ? 1.6f : 0.8f), target.ownerId);
		foreach (Character item in charactersInRange)
		{
			item.RecievedAttack(EAttackType.Explosion, mDamage, shooter);
		}
	}

	private void PlayHeroExplodingArrowImpactSound()
	{
		if (uSoundPlayer != null)
		{
			uSoundPlayer.PlaySoundEvent("Explode");
		}
	}

	private bool ShouldUseZombieHeroExplosionFx(Character source)
	{
		if (!(source is Hero))
		{
			return false;
		}
		if (ModeAvailabilityRules.IsZombieSinglePlayerContext())
		{
			return source.ownerId == 0;
		}
		return ShouldUseMultiplayerZombieHeroExplosionFx(source);
	}

	private string GetZombieHeroBigExplodingArrowFx(Character source)
	{
		if (ShouldUseMultiplayerZombieHeroExplosionFx(source))
		{
			return "Assets/Resources/fx/ExplosionBig_ZM.prefab";
		}
		return (!ShouldUseZombieHeroExplosionFx(source)) ? "Assets/Game/Resources/FX/ExplosionBig.prefab" : "Assets/Resources/fx/ExplosionBig_ZM.prefab";
	}

	private bool ShouldUseMultiplayerZombieHeroExplosionFx(Character source)
	{
		if (!(source is Hero) || source.controller == null || !ModeAvailabilityRules.IsMultiplayerContext())
		{
			return false;
		}
		return ModeAvailabilityRules.IsZombieExclusiveHeroId(source.controller.CollectionFxCharacterId);
	}

	private string GetZombieModeHealBoltImpactFx(Character source)
	{
		if (source == null || !ModeAvailabilityRules.IsZombieSinglePlayerContext())
		{
			return null;
		}
		return (source.ownerId != 0) ? "Assets/Game/Resources/FX/HealAura.prefab" : "Assets/Game/Resources/FX/EvilHealAura.prefab";
	}

	private string GetSourceHealBoltImpactFx(Character source)
	{
		if (source == null)
		{
			return null;
		}
		string multiplayerHealerHealAuraFxPath = source.GetMultiplayerHealerHealAuraFxPath();
		if (!string.IsNullOrEmpty(multiplayerHealerHealAuraFxPath))
		{
			return multiplayerHealerHealAuraFxPath;
		}
		return GetZombieModeHealBoltImpactFx(source);
	}

	private void ApplyIceEffect(Character shooter, Character target)
	{
		target.ApplyIceEffect(shooter.IceArrowDuration, shooter, true);
	}

	private void ApplyPoisonDOT(Character target, float damage, Character shooter, float dotRadius, bool destroyArrow)
	{
		target.RecievedAttack(EAttackType.Arrow, damage, shooter);
		DOTInfo dotInfo = shooter.dotInfo;
		float num = 0.15f;
		float damagePerTick = damage * dotInfo.ratio * dotInfo.interval / dotInfo.duration;
		if (dotRadius > 0f)
		{
			float z = base.transform.position.z;
			List<Character> charactersInRange = WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRange(z - dotRadius, z + dotRadius, target.ownerId);
			foreach (Character item in charactersInRange)
			{
				item.SetDamageOverTime(damagePerTick, dotInfo.interval, dotInfo.duration, shooter);
				item.MaterialColorFadeInOut(Color.green, num, dotInfo.duration - num * 2f, num);
			}
		}
		else
		{
			target.SetDamageOverTime(damagePerTick, dotInfo.interval, dotInfo.duration, shooter);
			target.MaterialColorFadeInOut(Color.green, num, dotInfo.duration - num * 2f, num);
		}
		if (destroyArrow)
		{
			DestroyArrow();
			return;
		}
		mTargetRef.ptr.controller.autoPaperdoll.AttachObjectToJoint(base.gameObject, "impact_target", false);
		ProjectileAttachmentMarker.Mark(base.gameObject);
		DestroyArrowTimed(2.5f);
	}

	private void ApplyMagicExplosion(Character target, bool bigVersion)
	{
		Vector3 jointPosition = target.controller.autoPaperdoll.GetJointPosition("impact_target");
		string effectPath = bigVersion ? "Assets/Game/Resources/FX/SorceressExplosiveCloudBig.prefab" : "Assets/Game/Resources/FX/SorceressExplosiveCloud.prefab";
		SharedResourceLoader.SharedResource effect = ResourceCache.GetCachedResource(effectPath, 1);
		GameObject gameObject = effect != null
			? target.controller.SpawnEffectAtJoint(effect.Resource as GameObject, "impact_target", false)
			: null;
		if (gameObject != null)
		{
			Vector3 position = gameObject.transform.position;
			position.x = jointPosition.x;
			position.y = jointPosition.y + 1f;
			position.z = jointPosition.z;
			gameObject.transform.position = position;
		}
		List<Character> charactersInRange = WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRange(target.position.z - (bigVersion ? 1.6f : 0.8f), target.position.z + (bigVersion ? 1.6f : 0.8f), target.ownerId);
		foreach (Character item in charactersInRange)
		{
			item.RecievedAttack(EAttackType.Explosion, mDamage, shooter);
		}
	}

	private void ApplyCorruptionSwap(Character target, Character shooter)
	{
		Helper helper = target as Helper;
		if (helper != null)
		{
			WeakGlobalInstance<WaveManager>.Instance.ReplaceHelperWithEnemy(helper);
			return;
		}
		Enemy enemy = target as Enemy;
		if (enemy != null && shooter is Helper)
		{
			WeakGlobalInstance<WaveManager>.Instance.ReplaceEnemyWithHelper(enemy, shooter.ownerId);
		}
	}
}
