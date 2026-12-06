using UnityEngine;

public class BannerStartWave : Banner
{
	private const string kBonusWaveText = "Bonus Wave";

	private string mWaveText;

	private bool mIsBonusWave;

	protected override string uiPrefabPath
	{
		get
		{
			return "UI/Prefabs/HUD/Banner_StartWave";
		}
	}

	public BannerStartWave(float fTimeBeforeFade, int waveNumber)
		: base(fTimeBeforeFade)
	{
		mIsBonusWave = Singleton<Profile>.Instance.inBonusWave;
		if (mIsBonusWave)
		{
			mWaveText = string.Format(StringUtils.GetStringFromStringRef("MenuFixedStrings", "add_wave"), waveNumber);
		}
		else if (Singleton<Profile>.Instance.inDailyChallenge)
		{
			mWaveText = StringUtils.GetStringFromStringRef(Singleton<Profile>.Instance.dailyChallengeProceduralWaveSchema.waveDisplayName);
		}
		else
		{
			mWaveText = string.Format(StringUtils.GetStringFromStringRef("MenuFixedStrings", "add_wave"), waveNumber);
		}
	}

	protected override void InitText()
	{
		GluiText component = ObjectUtils.FindTransformInChildren(base.bannerInstance.transform, "SwapText_Wave").gameObject.GetComponent<GluiText>();
		GluiText component2 = ObjectUtils.FindTransformInChildren(base.bannerInstance.transform, "SwapText_TopLine").gameObject.GetComponent<GluiText>();
		GluiText component3 = ObjectUtils.FindTransformInChildren(base.bannerInstance.transform, "SwapText_BottomLine").gameObject.GetComponent<GluiText>();
		if (Singleton<Profile>.Instance.inMultiplayerWave)
		{
			component.gameObject.SetActive(false);
			if (Singleton<PlayModesManager>.Instance.Attacking)
			{
				component2.TaggedStringReference = "MenuFixedStrings.Banner_Attack1";
				component3.TaggedStringReference = "MenuFixedStrings.Banner_Attack2";
				if (UseRedBannerForMultiplayerEnemyGate())
				{
					SetBannerTextColor(Banner.kMultiplayerNonZombieBannerTextColor, "SwapText_TopLine", "SwapText_BottomLine");
				}
			}
			else
			{
				component3.TaggedStringReference = "MenuFixedStrings.Banner_Defend2";
				if (UseRedBannerForMultiplayerEnemy())
				{
					SetBannerTextColor(Banner.kMultiplayerNonZombieBannerTextColor, "SwapText_TopLine", "SwapText_BottomLine");
				}
			}
			return;
		}
		Transform transform = ObjectUtils.FindTransformInChildren(base.bannerInstance.transform, "SwapText_Wave_Shadow");
		if (transform != null)
		{
			GluiText component4 = transform.gameObject.GetComponent<GluiText>();
			if (component4 != null)
			{
				component4.Text = mWaveText;
			}
		}
		component.Text = mWaveText;
		if (mIsBonusWave)
		{
			string text = StringUtils.GetStringFromStringRef("MenuFixedStrings", "add_bonus_wave");
			if (string.IsNullOrEmpty(text))
			{
				text = "Bonus Wave";
			}
			SetBannerTextValue("SwapText_TopLine", string.Empty);
			SetBannerTextValue("SwapText_BottomLine", text);
		}
		else if (UseZombieBannerOverrides())
		{
			SetBannerTextValue("SwapText_TopLine", "LOOK OUT,");
			SetBannerTextValue("SwapText_BottomLine", "ALLIES!");
			SetBannerTextColor(Banner.kZombieBannerTextColor, "SwapText_TopLine", "SwapText_BottomLine");
		}
	}
}
