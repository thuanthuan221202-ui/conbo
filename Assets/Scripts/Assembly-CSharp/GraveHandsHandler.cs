using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Game/GraveHandsHandler")]
public class GraveHandsHandler : AbilityHandler
{
	private class GraveHandsEffect : MonoBehaviour
	{
		private GameObject mPrefab;

		private Hero mHero;

		private int mNumHandsInQueue;

		private float mNextZToSpawn;

		private float mTimerForNextSpawn;

		private float mDurationForEach;

		private float mLifeTimer;

		private float mDirection;

		public void Init(GameObject prefab, Hero hero, float range, float duration, bool leftToRight)
		{
			mPrefab = prefab;
			mHero = hero;
			mDirection = (leftToRight ? 1f : (-1f));
			mNumHandsInQueue = Mathf.Max(1, (int)(range / 2f));
			mNextZToSpawn = hero.position.z + 2.25f * mDirection;
			mTimerForNextSpawn = 0f;
			float num = Mathf.Min(duration, 3f);
			mDurationForEach = Mathf.Max(0.1f, num - 0.2f * (float)mNumHandsInQueue);
			mLifeTimer = num + 0.2f * (float)mNumHandsInQueue + 0.5f;
			ProcessQueue();
		}

		private void Update()
		{
			ProcessQueue();
			mLifeTimer -= Time.deltaTime;
			if (mLifeTimer <= 0f)
			{
				Object.Destroy(base.gameObject);
			}
		}

		private void ProcessQueue()
		{
			if (!(mPrefab == null) && mHero != null && mNumHandsInQueue > 0)
			{
				mTimerForNextSpawn -= Time.deltaTime;
				if (!(mTimerForNextSpawn > 0f))
				{
					GameObject gameObject = Object.Instantiate(mPrefab);
					Object.Destroy(gameObject, mDurationForEach);
					Vector3 position = mHero.position;
					position.z = mNextZToSpawn;
					position.y = WeakGlobalInstance<RailManager>.Instance.GetY(position.z);
					gameObject.transform.position = position;
					gameObject.transform.localScale *= 0.01f;
					mNumHandsInQueue--;
					mNextZToSpawn += 2f * mDirection;
					mTimerForNextSpawn = 0.2f;
				}
			}
		}
	}

	private const float kSvZ2FxScale = 0.01f;

	private const float kZDeltaBetweenHands = 2f;

	private const float kInitialZOffsetFromHero = 2.25f;

	private const float kTimerBetweenHands = 0.2f;

	private const float kMaxVisualDuration = 3f;

	private const int kRangeUpgradeLevel = 5;

	private const float kUpgradedRange = 10f;

	public override void Activate(Character executor)
	{
		base.Activate(executor);
		Hero hero = executor as Hero;
		if (hero != null)
		{
			float range = GetRange();
			float duration = Extrapolate((AbilityLevelSchema als) => als.DOTDuration);
			PostSkyShader(duration);
			GraveHandsEffect graveHandsEffect = new GameObject("GraveHandsEffect").AddComponent<GraveHandsEffect>();
			graveHandsEffect.Init(base.schema.prefab, hero, range, duration, base.leftToRightGameplay);
			ApplyGraveHandsAttack(hero, range, duration);
		}
	}

	public override void Execute(Character executor)
	{
	}

	private float GetRange()
	{
		if (base.abilityLevel >= 5)
		{
			return 10f;
		}
		return Extrapolate((AbilityLevelSchema als) => als.radius);
	}

	private void PostSkyShader(float duration)
	{
		GameObject gameObject = FindSkyboxObject();
		if (!(gameObject == null))
		{
			Color targetColor = ParseColor(Singleton<AbilitiesDatabase>.Instance.GetAttribute(base.schema.id, "skyShaderColor"));
			float fadeInTime = float.Parse(Singleton<AbilitiesDatabase>.Instance.GetAttribute(base.schema.id, "skyShaderFadeInTimer"));
			float fadeOutTime = float.Parse(Singleton<AbilitiesDatabase>.Instance.GetAttribute(base.schema.id, "skyShaderFadeOutTimer"));
			ProceduralShaderManager.postShaderEvent(new DiffuseFadeInOutShaderEvent(gameObject, targetColor, fadeInTime, duration, fadeOutTime));
		}
	}

	private static GameObject FindSkyboxObject()
	{
		GameObject gameObject = GameObject.Find("Skybox");
		if (gameObject != null)
		{
			return gameObject;
		}
		try
		{
			return GameObject.FindGameObjectWithTag("Skybox");
		}
		catch (UnityException)
		{
			return null;
		}
	}

	private void ApplyGraveHandsAttack(Hero hero, float range, float duration)
	{
		List<Character> enemiesAhead = hero.GetEnemiesAhead(range);
		float damage = base.levelDamage;
		float damagePerTick = Extrapolate((AbilityLevelSchema als) => als.DOTDamage);
		float tickFrequency = Extrapolate((AbilityLevelSchema als) => als.DOTFrequency);
		float fadeInTime = float.Parse(Singleton<AbilitiesDatabase>.Instance.GetAttribute(base.schema.id, "ColorEffectFadeIn"));
		float fadeOutTime = float.Parse(Singleton<AbilitiesDatabase>.Instance.GetAttribute(base.schema.id, "ColorEffectFadeOut"));
		float holdTime = float.Parse(Singleton<AbilitiesDatabase>.Instance.GetAttribute(base.schema.id, "ColorEffectHoldColor"));
		foreach (Character item in enemiesAhead)
		{
			item.RecievedAttack(EAttackType.Blunt, damage, hero);
			if (!IsDeadOrDying(item))
			{
				item.SetDamageOverTime(damagePerTick, tickFrequency, duration, hero);
				if (!(item is Gate) && !(item is Hero) && !item.isBoss)
				{
					item.controller.StopWalking();
					item.controller.stunnedTimer = duration;
					item.controller.LoopStunAnim(GetGraveHandsStunAnim(item));
				}
				item.MaterialColorFlicker(Color.yellow, fadeInTime, holdTime, fadeOutTime, duration);
			}
		}
	}

	private static bool IsDeadOrDying(Character enemy)
	{
		return enemy == null || enemy.health <= 0f || (enemy.controller != null && enemy.controller.startedDieAnim);
	}

	private static string GetGraveHandsStunAnim(Character enemy)
	{
		if (enemy != null && enemy.controller != null)
		{
			if (enemy.controller.HasAnim("stun"))
			{
				return "stun";
			}
			if (enemy.controller.HasAnim("cower"))
			{
				return "cower";
			}
		}
		return "idle";
	}

	private static Color ParseColor(string color)
	{
		string[] array = color.Split(',');
		if (array.Length < 3)
		{
			return Color.white;
		}
		return new Color(float.Parse(array[0].Trim()), float.Parse(array[1].Trim()), float.Parse(array[2].Trim()));
	}
}
