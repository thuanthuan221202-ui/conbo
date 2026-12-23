using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Game/DivineInterventionHandler")]
public class DivineInterventionHandler : AbilityHandler
{
	private const string kDivineInterventionZombieAbilityId = "DivineInterventionZM";

	private const string kFallbackHelperId = "Farmer";

	private const string kZombieFallbackHelperId = "crawlingtorso";

	private const string kZombieDivineInterventionFxPath = "Assets/Game/Resources/FX/DivineEnemy.prefab";

	private void SpawnHelper(Character executor, Hero hero, int randomHelper, BoxCollider helperSpawnAreaRef, float zAdjust)
	{
		Vector3 position = executor.transform.position;
		position.z += zAdjust + UnityEngine.Random.Range(-1f, 1f);
		WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(hero.ownerId).SpawnForFree(randomHelper, helperSpawnAreaRef.bounds.size.x, position);
	}

	private void SpawnHelper(Character executor, Hero hero, string randomHelper, BoxCollider helperSpawnAreaRef, float zAdjust)
	{
		Vector3 position = executor.transform.position;
		position.z += zAdjust + UnityEngine.Random.Range(-1f, 1f);
		WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(hero.ownerId).SpawnForFree(randomHelper, helperSpawnAreaRef.bounds.size.x, position);
	}

	private string GetFallbackHelperId()
	{
		if (base.schema != null && string.Equals(base.schema.id, "DivineInterventionZM", StringComparison.OrdinalIgnoreCase))
		{
			return "crawlingtorso";
		}
		return "Farmer";
	}

	public override void Execute(Character executor)
	{
		Hero hero = executor as Hero;
		if (hero == null)
		{
			return;
		}
		Leadership leadership = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(hero.ownerId);
		float num = Mathf.Max(Extrapolate((AbilityLevelSchema als) => als.effectModifier), 1f);
		List<Leadership.HelperTypeData> availableHelperTypes = leadership.availableHelperTypes;
		BoxCollider helperSpawnArea = leadership.helperSpawnArea;
		float num2 = base.schema.spawnOffsetHorizontal;
		if (executor != null && !executor.LeftToRight)
		{
			num2 *= -1f;
		}
		List<int> list = new List<int>(availableHelperTypes.Count);
		int num3 = 0;
		float num4 = float.MaxValue;
		int num5 = -1;
		foreach (Leadership.HelperTypeData item in availableHelperTypes)
		{
			if (item != null && item.data != null && !item.data.isMount)
			{
				float leadership2 = item.data.leadershipCost.leadership;
				if (leadership2 < num4)
				{
					num4 = leadership2;
					num5 = num3;
				}
				list.Add(num3);
			}
			num3++;
		}
		GameObject objPrefab = base.schema.activateFX;
		if (ModeAvailabilityRules.IsZombieSinglePlayerContext())
		{
			SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource("Assets/Game/Resources/FX/DivineEnemy.prefab", 1);
			if (cachedResource != null)
			{
				objPrefab = cachedResource.Resource as GameObject;
			}
		}
		GameObjectPool.DefaultObjectPool.Release(GameObjectPool.DefaultObjectPool.Acquire(objPrefab, executor.transform.position + new Vector3(0f, 0f, num2), Quaternion.identity), 3f);
		while (num > 0f)
		{
			if (list.Count <= 0)
			{
				string fallbackHelperId = GetFallbackHelperId();
				SpawnHelper(executor, hero, fallbackHelperId, helperSpawnArea, num2);
				HelperSchema fallbackSchema = Singleton<HelpersDatabase>.Instance[fallbackHelperId];
				float fallbackCost = ((fallbackSchema != null) ? Mathf.Max(1f, fallbackSchema.resourcesCost) : 1f);
				num -= fallbackCost;
				continue;
			}
			int num6 = list[UnityEngine.Random.Range(0, list.Count)];
			float num7 = Mathf.Max(1, leadership.GetCost(num6));
			if (num7 > num && num5 >= 0)
			{
				num7 = Mathf.Max(1, leadership.GetCost(num5));
				SpawnHelper(executor, hero, num5, helperSpawnArea, num2);
			}
			else
			{
				if (num6 < 0)
				{
					break;
				}
				SpawnHelper(executor, hero, num6, helperSpawnArea, num2);
			}
			num -= num7;
		}
	}
}
