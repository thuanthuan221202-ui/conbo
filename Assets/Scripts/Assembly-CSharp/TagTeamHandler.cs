using UnityEngine;

public class TagTeamHandler : AbilityHandler
{
	public override void Activate(Character executor)
	{
		base.Activate(executor);
		if (executor != null)
		{
			Vector3 position = executor.transform.position;
			position.z += schema.spawnOffsetHorizontal * ((!executor.LeftToRight) ? (-1f) : 1f);
			string tagId = (executor.ownerId == 0) ? WeakGlobalMonoBehavior<InGameImpl>.Instance.TagHeroID : CustomWaveConfig.ActiveEnemyTagHeroId;
			if (!string.IsNullOrEmpty(tagId))
			{
				Hero hero = new Hero(position, executor.ownerId, tagId, false);
				TagTeamAbilityComponent tagTeamAbilityComponent = hero.controlledObject.GetComponent<TagTeamAbilityComponent>();
				if (tagTeamAbilityComponent == null)
				{
					tagTeamAbilityComponent = hero.controlledObject.AddComponent<TagTeamAbilityComponent>();
				}
				tagTeamAbilityComponent.TagHero = hero;
				tagTeamAbilityComponent.schema = schema;
				GameObject obj = GameObjectPool.DefaultObjectPool.Acquire(schema.prop, position, Quaternion.identity);
				GameObjectPool.DefaultObjectPool.Release(obj, 1.5f);
			}
		}
	}
}
