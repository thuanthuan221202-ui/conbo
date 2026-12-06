using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Game/DragonAttackHandler")]
public class DragonAttackHandler : AbilityHandlerComponent
{
	private const float kDamageFrequency = 0.2f;

	private const float kDamageRange = 2f;

	private const string kEnemyDieFxPath = "Assets/Game/Resources/FX/EnemyDie.prefab";

	private const float kEnemyDieFxReleaseDelay = 3f;

	private static readonly DataBundleRecordKey kSoundTheme = new DataBundleRecordKey("Themes", "AbilityDragonRage");

	private static readonly Color kBaseMaterialColor = Color.white;

	private static readonly Color kRimMaterialColor = new Color(0.8986014f, 0f, 0.69751567f, 0f);

	private const string kLoopSoundEvent = "Loop";

	private float mRemainingDamage;

	private float mTimeUntilDamage;

	private UdamanSoundThemePlayer mSoundPlayer;

	private USoundThemeEventClip mLoopingSound;

	private bool mFinishing;

	private bool mMeltDone;

	private void Start()
	{
		mFinishing = false;
		mMeltDone = false;
		mTimeUntilDamage = 0f;
		ResetTransformState();
		float num = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(base.ActivatingPlayerId).helperSpawnArea.transform.position.z + GetSpawnOffset();
		float y = WeakGlobalInstance<RailManager>.Instance.GetY(num);
		base.transform.Translate(0f, y - base.transform.position.y, num - base.transform.position.z, Space.World);
		ResetVisualState();
		ApplyDirectionScale();
		PlayAnimations();
		PlayLoopSound();
		mRemainingDamage = base.levelDamage;
	}

	private void Update()
	{
		if (mFinishing)
		{
			if (mMeltDone)
			{
				ReleaseDragon();
			}
			return;
		}
		float z = base.transform.position.z;
		if (mRemainingDamage <= 0f)
		{
			Finish(false);
			return;
		}
		if ((base.leftToRightGameplay && z >= WeakGlobalMonoBehavior<InGameImpl>.Instance.heroWalkRightEdge.position.z) || (!base.leftToRightGameplay && z <= WeakGlobalMonoBehavior<InGameImpl>.Instance.heroWalkLeftEdge.position.z))
		{
			Finish(true);
			return;
		}
		float num = Extrapolate((AbilityLevelSchema als) => als.speed) * (base.leftToRightGameplay ? Time.deltaTime : (0f - Time.deltaTime));
		float y = WeakGlobalInstance<RailManager>.Instance.GetY(base.transform.position.z + num);
		base.transform.Translate(0f, y - base.transform.position.y, num, Space.World);
		mTimeUntilDamage -= Time.deltaTime;
		if (mTimeUntilDamage <= 0f)
		{
			mTimeUntilDamage = 0.2f;
			ApplyDamage(num);
		}
	}

	private float GetSpawnOffset()
	{
		float num = Mathf.Abs(base.schema.spawnOffsetHorizontal);
		return base.leftToRightGameplay ? num : (0f - num);
	}

	private void ResetTransformState()
	{
		base.transform.localRotation = Quaternion.identity;
		base.transform.localScale = Vector3.one;
	}

	private void PlayAnimations()
	{
		Animation[] componentsInChildren = base.gameObject.GetComponentsInChildren<Animation>();
		Animation[] array = componentsInChildren;
		foreach (Animation animation in array)
		{
			if (!(animation != null))
			{
				continue;
			}
			animation.wrapMode = WrapMode.Loop;
			foreach (AnimationState item in animation)
			{
				item.wrapMode = WrapMode.Loop;
			}
			animation.Play();
		}
	}

	private void ApplyDirectionScale()
	{
		Vector3 localScale = base.transform.localScale;
		localScale.x = Mathf.Abs(localScale.x);
		localScale.z = Mathf.Abs(localScale.z) * (base.leftToRightGameplay ? 1f : (-1f));
		base.transform.localScale = localScale;
	}

	private void ResetVisualState()
	{
		ProceduralShaderManager.StopShaderEvents(IsDragonShaderEvent);
		Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>(true);
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (!(renderer == null))
			{
				Material[] materials = renderer.materials;
				Material[] array2 = materials;
				foreach (Material material in array2)
				{
					ResetMaterialColors(material);
				}
			}
		}
	}

	private bool IsDragonShaderEvent(ShaderEvent shaderEvent)
	{
		return shaderEvent != null && shaderEvent.gameObject == base.gameObject;
	}

	private void ResetMaterialColors(Material material)
	{
		if (!(material == null))
		{
			if (material.HasProperty("_Color"))
			{
				material.SetColor("_Color", kBaseMaterialColor);
			}
			if (material.HasProperty("_MainColor"))
			{
				material.SetColor("_MainColor", kBaseMaterialColor);
			}
			if (material.HasProperty("_RimColor"))
			{
				material.SetColor("_RimColor", kRimMaterialColor);
			}
		}
	}

	private void PlayLoopSound()
	{
		if (mSoundPlayer == null)
		{
			mSoundPlayer = base.gameObject.GetComponent<UdamanSoundThemePlayer>();
			if (mSoundPlayer == null)
			{
				mSoundPlayer = base.gameObject.AddComponent<UdamanSoundThemePlayer>();
			}
		}
		mSoundPlayer.soundThemeKey = kSoundTheme;
		mLoopingSound = mSoundPlayer.PlaySoundEvent("Loop", kSoundTheme);
	}

	private void StopLoopSound()
	{
		if (mLoopingSound != null)
		{
			mLoopingSound.Stop();
			mLoopingSound = null;
		}
		if (mSoundPlayer != null)
		{
			mSoundPlayer.soundThemeKey = string.Empty;
		}
	}

	private void ApplyDamage(float deltaZ)
	{
		float z = base.transform.position.z;
		float num = 2f + Mathf.Abs(deltaZ);
		float num2 = z;
		float num3 = z;
		if (base.leftToRightGameplay)
		{
			num3 += num;
		}
		else
		{
			num2 -= num;
		}
		List<Character> charactersInRange = WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRange(num2, num3, base.OpponentPlayerId);
		foreach (Character item in charactersInRange)
		{
			if (mRemainingDamage <= 0f)
			{
				break;
			}
			if (item == null || item.isBase || item.isPlayer || !(item.health > 0f))
			{
				continue;
			}
			float damage = Mathf.Min(item.health, mRemainingDamage);
			if (WeakGlobalMonoBehavior<InGameImpl>.Exists && WeakGlobalMonoBehavior<InGameImpl>.Instance.zombieHeroNightOfTheDeadBypassActive)
			{
				item.RunWithoutNightOfTheDeadProtection(() =>
				{
					item.RecievedAttack(EAttackType.Trample, damage, base.AbilityAttacker);
				});
			}
			else
			{
				item.RecievedAttack(EAttackType.Trample, damage, base.AbilityAttacker);
			}
			mRemainingDamage -= damage;
		}
	}

	private void Finish(bool melt)
	{
		mFinishing = true;
		StopLoopSound();
		if (base.schema.resultFX != null)
		{
			GameObject obj = GameObjectPool.DefaultObjectPool.Acquire(base.schema.resultFX, base.transform.position, Quaternion.identity);
			GameObjectPool.DefaultObjectPool.Release(obj, 3f);
		}
		if (melt)
		{
			ModelMelter.MeltGameObject(base.gameObject, OnMeltDone);
			ApplyDirectionScale();
			PlayEnemyDieFx();
		}
		else
		{
			ReleaseDragon();
		}
	}

	private void PlayEnemyDieFx()
	{
		GameObject gameObject = ResourceCache.GetCachedResource("Assets/Game/Resources/FX/EnemyDie.prefab", 1).Resource as GameObject;
		if (!(gameObject == null))
		{
			GameObject obj = GameObjectPool.DefaultObjectPool.Acquire(gameObject, GetMeltFxPosition(), Quaternion.identity);
			GameObjectPool.DefaultObjectPool.Release(obj, 3f);
		}
	}

	private Vector3 GetMeltFxPosition()
	{
		Renderer componentInChildren = base.gameObject.GetComponentInChildren<Renderer>();
		if (componentInChildren != null)
		{
			return componentInChildren.bounds.center;
		}
		return base.transform.position;
	}

	private void OnMeltDone()
	{
		mMeltDone = true;
	}

	private void ReleaseDragon()
	{
		mFinishing = false;
		mMeltDone = false;
		GameObjectPool.DefaultObjectPool.Release(base.gameObject);
	}
}
