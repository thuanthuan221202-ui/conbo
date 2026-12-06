using System;
using UnityEngine;

public static class CharmIconResolver
{
	private const string kFriendshipCharmID = "friendship";

	private const string kFriendshipAbilityID = "Friendship";

	private const string kZombieFriendshipIconPath = "UI/Textures/DynamicIcons/Charms/Charm_Friendship_ZM";

	public static Texture2D GetIcon(CharmSchema charm)
	{
		if (charm == null)
		{
			return null;
		}
		Texture2D zombieFriendshipIcon = GetZombieFriendshipIcon(charm.id);
		return (zombieFriendshipIcon == null) ? charm.icon : zombieFriendshipIcon;
	}

	public static Texture2D GetHudIcon(CharmSchema charm)
	{
		if (charm == null)
		{
			return null;
		}
		Texture2D zombieFriendshipIcon = GetZombieFriendshipIcon(charm.id);
		if (zombieFriendshipIcon != null)
		{
			return zombieFriendshipIcon;
		}
		return (charm.hudIcon == null) ? charm.icon : charm.hudIcon;
	}

	public static Texture2D GetAbilityIconOverride(AbilitySchema ability)
	{
		return (ability != null) ? GetZombieFriendshipIcon(ability.id) : null;
	}

	private static Texture2D GetZombieFriendshipIcon(string id)
	{
		if (!ShouldUseZombieFriendshipIcon(id))
		{
			return null;
		}
		SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource("UI/Textures/DynamicIcons/Charms/Charm_Friendship_ZM", 1);
		return (cachedResource != null) ? (cachedResource.Resource as Texture2D) : null;
	}

	private static bool ShouldUseZombieFriendshipIcon(string id)
	{
		return !string.IsNullOrEmpty(id) && ModeAvailabilityRules.IsZombieSinglePlayerContext() && (string.Equals(id, "friendship", StringComparison.OrdinalIgnoreCase) || string.Equals(id, "Friendship", StringComparison.OrdinalIgnoreCase));
	}
}
