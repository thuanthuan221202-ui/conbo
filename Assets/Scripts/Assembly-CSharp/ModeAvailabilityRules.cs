using System;

public static class ModeAvailabilityRules
{
	public const string ZombieHeroId = "ZombieHero";

	public const string ZombieHeroSchemaId = "HeroZombie";

	public const string ZombieHero2Id = "ZombieHero_2";

	public const string BonusHeroId = "HeroGhost_Bonus";

	public const string MultiplayerFallbackHeroId = "HeroBalanced";

	public const string ZombieModeId = "zombie";

	public const string ZombieHelpersTable = "Helpers_Zombie";

	public static bool IsZombieExclusiveHeroId(string heroId)
	{
		return IsBaseZombieHeroId(heroId) || string.Equals(heroId, "ZombieHero_2", StringComparison.OrdinalIgnoreCase);
	}

	public static bool IsBaseZombieHeroId(string heroId)
	{
		return string.Equals(heroId, "ZombieHero", StringComparison.OrdinalIgnoreCase) || string.Equals(heroId, "HeroZombie", StringComparison.OrdinalIgnoreCase);
	}

	public static string GetPrimaryZombieHeroId()
	{
		if (Singleton<HeroesDatabase>.Exists)
		{
			HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance["HeroZombie"];
			if (heroSchema != null && IsBaseZombieHeroId(heroSchema.id))
			{
				return heroSchema.id;
			}
			heroSchema = Singleton<HeroesDatabase>.Instance["ZombieHero"];
			if (heroSchema != null && IsBaseZombieHeroId(heroSchema.id))
			{
				return heroSchema.id;
			}
		}
		return "ZombieHero";
	}

	public static string GetSharedHeroResourceId(string heroId)
	{
		if (heroId == BossRoomActor.HeroId) return "HeroAbility";
		if (heroId == BossRoomActor.RogueId) return "HeroAttack";
		if (IsBonusWaveHeroId(heroId))
		{
			return "HeroBalanced";
		}
		if (string.Equals(heroId, "ZombieHero_2", StringComparison.OrdinalIgnoreCase) || string.Equals(heroId, "HeroZombie", StringComparison.OrdinalIgnoreCase))
		{
			return "ZombieHero";
		}
		return heroId;
	}

	public static bool IsBonusWaveHeroId(string heroId)
	{
		return string.Equals(heroId, "HeroGhost_Bonus", StringComparison.OrdinalIgnoreCase);
	}

	public static bool IsHeroAllowedInMultiplayer(string heroId)
	{
		return !IsBonusWaveHeroId(heroId) && (CustomWaveConfig.IsCustomWaveActive || !BossRoomActor.IsGuest(heroId));
	}

	public static string GetMultiplayerSafeHeroId(string heroId)
	{
		return (!IsHeroAllowedInMultiplayer(heroId)) ? "HeroBalanced" : heroId;
	}

	public static bool IsMultiplayerContext()
	{
		return CustomWaveConfig.IsCustomWaveActive || (Singleton<Profile>.Exists && (Singleton<Profile>.Instance.inMultiplayerWave || Singleton<Profile>.Instance.ChangingDefenseLoadout));
	}

	public static bool UsesZombieHelpersTable()
	{
		return Singleton<PlayModesManager>.Exists && string.Equals(Singleton<PlayModesManager>.Instance.helpersTableName, "Helpers_Zombie", StringComparison.OrdinalIgnoreCase);
	}

	public static bool IsZombieModeContext()
	{
		return UsesZombieHelpersTable() || (Singleton<PlayModesManager>.Exists && string.Equals(Singleton<PlayModesManager>.Instance.selectedMode, "zombie", StringComparison.OrdinalIgnoreCase));
	}

	public static bool IsClassicSinglePlayerContext()
	{
		return Singleton<PlayModesManager>.Exists && string.Equals(Singleton<PlayModesManager>.Instance.selectedMode, "classic", StringComparison.OrdinalIgnoreCase) && !IsMultiplayerContext();
	}

	public static bool IsZombieSinglePlayerContext()
	{
		return !IsMultiplayerContext() && IsZombieModeContext();
	}

	public static bool IsZombieHeroSelectedForMultiplayer()
	{
		if (!Singleton<Profile>.Exists || !IsMultiplayerContext())
		{
			return false;
		}
		Profile instance = Singleton<Profile>.Instance;
		if (instance.MultiplayerData != null && instance.MultiplayerData.LocalPlayerLoadout != null)
		{
			return IsZombieExclusiveHeroId(instance.MultiplayerData.LocalPlayerLoadout.heroId);
		}
		if (!string.IsNullOrEmpty(instance.SelectedDefendHero))
		{
			return IsZombieExclusiveHeroId(instance.SelectedDefendHero);
		}
		return false;
	}

	public static bool IsZombiePotionThemeContext()
	{
		return IsZombieSinglePlayerContext() || IsZombieHeroSelectedForMultiplayer();
	}

	public static bool IsPresentOnlyHelper(HelperSchema helperSchema)
	{
		return helperSchema != null && helperSchema.waveToUnlock >= 999 && helperSchema.availableAtWave > 0 && !helperSchema.hideInStore && !helperSchema.hideInEquip;
	}

	public static bool IsHeroSelectableForCurrentMode(string heroId)
	{
		if (string.IsNullOrEmpty(heroId))
		{
			return false;
		}
		if (BossRoomActor.IsGuest(heroId))
		{
			return CustomWaveConfig.IsCustomWaveActive || IsClassicSinglePlayerContext() || IsZombieSinglePlayerContext();
		}
		if (IsMultiplayerContext() && !IsHeroAllowedInMultiplayer(heroId))
		{
			return false;
		}
		if (IsBonusWaveHeroId(heroId))
		{
			return Singleton<Profile>.Exists && Singleton<Profile>.Instance.readyToStartBonusWave;
		}
		return true;
	}

	public static bool IsHeroAvailableForCurrentMode(string heroId)
	{
		return IsHeroSelectableForCurrentMode(heroId);
	}
}
