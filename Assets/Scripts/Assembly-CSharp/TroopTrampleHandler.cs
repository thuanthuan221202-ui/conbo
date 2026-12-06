using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Game/TroopTrampleHandler")]
public class TroopTrampleHandler : AbilityHandlerComponent
{
	private float mRemainingDamage;

	private void Start()
	{
		float z = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(base.ActivatingPlayerId).helperSpawnArea.transform.position.z;
		float y = WeakGlobalInstance<RailManager>.Instance.GetY(z);
		base.transform.Translate(0f, y - base.transform.position.y, z - base.transform.position.z);
		mRemainingDamage = base.levelDamage;
	}

	private void Update()
	{
		float z = base.gameObject.transform.position.z;
		if (mRemainingDamage <= 0f || (base.leftToRightGameplay && z >= WeakGlobalMonoBehavior<InGameImpl>.Instance.heroWalkRightEdge.position.z) || (!base.leftToRightGameplay && z <= WeakGlobalMonoBehavior<InGameImpl>.Instance.heroWalkLeftEdge.position.z))
		{
			GameObject obj = GameObjectPool.DefaultObjectPool.Acquire(base.schema.resultFX, base.transform.position, Quaternion.identity);
			GameObjectPool.DefaultObjectPool.Release(obj, 3f);
			GameObjectPool.DefaultObjectPool.Release(base.gameObject);
			return;
		}
		float num = 2f;
		float num2 = Extrapolate((AbilityLevelSchema als) => als.speed) * (base.leftToRightGameplay ? Time.deltaTime : (0f - Time.deltaTime));
		float num3 = base.transform.position.z;
		float num4 = base.transform.position.z;
		float num5 = num2 + num;
		if (base.leftToRightGameplay)
		{
			num4 += num5;
		}
		else
		{
			num3 -= num5;
		}
		List<Character> charactersInRange = WeakGlobalInstance<CharactersManager>.Instance.GetCharactersInRange(num3, num4, base.OpponentPlayerId);
		foreach (Character item in charactersInRange)
		{
			if (mRemainingDamage <= 0f)
			{
				break;
			}
			if (item == null || item.isBase || item.isPlayer)
			{
				continue;
			}
			float num6 = Mathf.Min(item.health, mRemainingDamage);
			if (WeakGlobalMonoBehavior<InGameImpl>.Exists && WeakGlobalMonoBehavior<InGameImpl>.Instance.zombieHeroNightOfTheDeadBypassActive)
			{
				item.RunWithoutNightOfTheDeadProtection(() =>
				{
					item.RecievedAttack(EAttackType.Trample, num6, base.AbilityAttacker);
				});
			}
			else
			{
				item.RecievedAttack(EAttackType.Trample, num6, base.AbilityAttacker);
			}
			mRemainingDamage -= num6;
		}
		float y = WeakGlobalInstance<RailManager>.Instance.GetY(base.transform.position.z + num2);
		base.transform.Translate(0f, y - base.transform.position.y, num2, Space.World);
	}
}
