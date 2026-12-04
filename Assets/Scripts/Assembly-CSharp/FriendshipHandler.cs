using UnityEngine;

[AddComponentMenu("Game/FriendshipHandler")]
public class FriendshipHandler : AbilityHandler
{
	public override void Activate(Character executor)
	{
		base.Activate(executor);
		int owner = (executor != null) ? executor.ownerId : 0;
		WeakGlobalMonoBehavior<InGameImpl>.Instance.SpawnFriendshipHelper(owner);
	}

	public override void Execute(Character executor)
	{
	}
}
