using UnityEngine;

public class BannerLegion : Banner
{
	private const string kBannerSoundClipPath = "sounds/ui/UI_LegionBanner_Appear_ST_OS_01";

	private const float kBannerSoundVolume = 1.5f;

	private const string kTopLineText = "LEGION ON THE";

	private const string kZombieTopLineText = "ALLIES ON THE";

	private const string kBottomLineText = "LOOSE!";

	protected override string uiPrefabPath
	{
		get
		{
			return "UI/Prefabs/HUD/Banner_BossAnnounce";
		}
	}

	public BannerLegion(float fTimeBeforeFade)
		: base(fTimeBeforeFade)
	{
	}

	protected override void InitText()
	{
		DisableDefaultBannerSound();
		SetBannerTextValue("SwapText_TopLine", UseZombieBannerOverrides() ? "ALLIES ON THE" : "LEGION ON THE");
		SetBannerTextValue("SwapText_BottomLine", "LOOSE!");
		if (UseZombieBannerOverrides())
		{
			SetAllBannerTextColor(Banner.kZombieBannerTextColor);
		}
		PlayLegionBannerSound();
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

	private void PlayLegionBannerSound()
	{
		AudioClip audioClip = Resources.Load("sounds/ui/UI_LegionBanner_Appear_ST_OS_01", typeof(AudioClip)) as AudioClip;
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
