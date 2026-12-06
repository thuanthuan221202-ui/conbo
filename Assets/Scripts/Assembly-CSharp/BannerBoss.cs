using System;
using UnityEngine;

public class BannerBoss : Banner
{
	private const string kBannerSoundClipPath = "sounds/ui/UI_BossBanner_Appear_ST_OS_01";

	private const float kBannerSoundVolume = 1.5f;

	private const string kZombieHeroBossFarmerBigId = "zombiehero_boss_farmerbig";

	private const string kZombieHeroBossTakedaId = "zombiehero_boss_takeda";

	private const string kZombieHeroBossSamuraiSilverId = "zombiehero_boss_samurai_silver";

	private readonly string mBossId;

	protected override string uiPrefabPath
	{
		get
		{
			return "UI/Prefabs/HUD/Banner_BossAnnounce";
		}
	}

	public BannerBoss(float fTimeBeforeFade)
		: this(fTimeBeforeFade, string.Empty)
	{
	}

	public BannerBoss(float fTimeBeforeFade, string bossId)
		: base(fTimeBeforeFade)
	{
		mBossId = bossId;
	}

	protected override void InitText()
	{
		DisableDefaultBannerSound();
		if (UseZombieBannerOverrides())
		{
			SetAllBannerTextColor(Banner.kZombieBannerTextColor);
		}
		else if (UseRedBannerForMultiplayerZombieHeroBoss())
		{
			SetAllBannerTextColor(Banner.kMultiplayerNonZombieBannerTextColor);
		}
		PlayBossBannerSound();
	}

	private bool UseRedBannerForMultiplayerZombieHeroBoss()
	{
		if (!ModeAvailabilityRules.IsMultiplayerContext())
		{
			return false;
		}
		return string.Equals(mBossId, "zombiehero_boss_farmerbig", StringComparison.OrdinalIgnoreCase) || string.Equals(mBossId, "zombiehero_boss_takeda", StringComparison.OrdinalIgnoreCase) || string.Equals(mBossId, "zombiehero_boss_samurai_silver", StringComparison.OrdinalIgnoreCase);
	}

	private void DisableDefaultBannerSound()
	{
		UdamanSoundThemePlayer componentInChildren = base.bannerInstance.GetComponentInChildren<UdamanSoundThemePlayer>();
		if (componentInChildren != null)
		{
			componentInChildren.soundThemeKey = new DataBundleRecordKey();
			componentInChildren.onLoadedSoundEvent = new DataBundleRecordKey();
		}
	}

	private void PlayBossBannerSound()
	{
		AudioClip audioClip = Resources.Load("sounds/ui/UI_BossBanner_Appear_ST_OS_01", typeof(AudioClip)) as AudioClip;
		if (!(audioClip != null))
		{
			return;
		}
		int num = Mathf.Max(1, Mathf.CeilToInt(1.5f));
		for (int i = 0; i < num; i++)
		{
			float num2 = Mathf.Clamp01(1.5f - (float)i);
			if (!(num2 > 0f))
			{
				break;
			}
			SoundThemePlayer.PlayClipAtPoint(audioClip, Vector3.zero, num2);
		}
	}
}
