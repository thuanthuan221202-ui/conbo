using System;
using UnityEngine;

public class BannerLoseGame : Banner
{
	private static readonly Color kDefaultLoseBannerTextColor = new Color(20f / 255f, 120f / 255f, 230f / 255f, 1f);

	private const float kPortraitSize = 170f;

	private const float kPortraitSideOffset = 420f;

	private const float kMultiplayerPortraitSideOffset = 458f;

	private const float kMultiplayerLeftPortraitSideOffset = 459f;

	private const float kAlliesWinLeftPortraitSideOffset = 358f;

	private const float kAlliesWinRightPortraitSideOffset = 350f;

	private const float kBannerVerticalOffset = 40f;

	private const float kAlliesWinBannerVerticalOffset = 60f;

	private const float kZombiesWinHorizontalOffset = 10f;

	protected override string uiPrefabPath
	{
		get
		{
			return "UI/Prefabs/HUD/Banner_Lose";
		}
	}

	public BannerLoseGame(float fTimeBeforeFade)
		: base(fTimeBeforeFade)
	{
	}

	public BannerLoseGame(Action onContinue)
		: base(true, onContinue)
	{
	}

	protected override void InitText()
	{
		PlayLoseSting();
		if (Singleton<Profile>.Exists && Singleton<Profile>.Instance.inMultiplayerWave)
		{
			InitMultiplayerLossBanner();
			return;
		}
		bool flag = ShouldUseZombieLoseTheme();
		SetBannerTextStringReference("SwapText_EnemyWin", (!flag) ? "MenuFixedStrings.Banner_ZombiesWin" : "MenuFixedStrings.Banner_AlliesWin");
		SetBannerTextColor((!flag) ? kDefaultLoseBannerTextColor : Banner.kZombieBannerTextColor, "SwapText_EnemyWin");
		SetBannerPortraits((!flag) ? "UI/Textures/DynamicIcons/Allies/Ally_Zombie" : "UI/Textures/DynamicIcons/Allies/Ally_Farmer", (!flag) ? 420f : 358f, (!flag) ? 420f : 350f, (!flag) ? 40f : 60f, (!flag) ? 10f : 0f);
	}

	private void InitMultiplayerLossBanner()
	{
		SetBannerTextValue("SwapText_EnemyWin", "OPPONENT WON!");
		SetBannerTextColor((!UseRedBannerForMultiplayerEnemy()) ? Banner.kMultiplayerZombieBannerTextColor : Banner.kMultiplayerNonZombieBannerTextColor, "SwapText_EnemyWin");
		MultiplayerProfileLoadout multiplayerProfileLoadout = null;
		if (Singleton<Profile>.Exists && Singleton<Profile>.Instance.MultiplayerData != null)
		{
			MultiplayerData.MultiplayerUserDataQueryResponse currentOpponent = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent;
			if (currentOpponent != null)
			{
				multiplayerProfileLoadout = currentOpponent.loadout;
			}
		}
		if (multiplayerProfileLoadout != null && !string.IsNullOrEmpty(multiplayerProfileLoadout.heroId) && Singleton<HeroesDatabase>.Exists)
		{
			HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance.ResolveSchemaForLoadout(multiplayerProfileLoadout.heroId);
			if (heroSchema != null)
			{
				Texture2D texture = ((multiplayerProfileLoadout.armorCollected <= 0) ? heroSchema.GetOriginalIcon() : heroSchema.GetGoldIcon());
				SetBannerPortraits(texture, 459f, 458f, 40f, 0f);
			}
		}
	}

	private bool ShouldUseZombieLoseTheme()
	{
		if (!Singleton<Profile>.Exists || Singleton<Profile>.Instance.inDailyChallenge)
		{
			return false;
		}
		return ModeAvailabilityRules.IsZombieSinglePlayerContext();
	}

	private void PlayLoseSting()
	{
		UdamanMusicPlayer componentInChildren = base.bannerInstance.GetComponentInChildren<UdamanMusicPlayer>(true);
		if (componentInChildren != null)
		{
			componentInChildren.enabled = false;
		}
		SingletonSpawningMonoBehaviour<UMusicManager>.Instance.PlayByKeyWithoutResumingMusic("MusicEvents.Sting_Game_Lose_01");
	}

	private void SetBannerPortraits(string resourcePath, float leftPortraitSideOffset, float rightPortraitSideOffset, float bannerVerticalOffset, float horizontalOffset)
	{
		SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource(resourcePath, 1);
		SetBannerPortraits((cachedResource == null) ? null : (cachedResource.Resource as Texture2D), leftPortraitSideOffset, rightPortraitSideOffset, bannerVerticalOffset, horizontalOffset);
	}

	private void SetBannerPortraits(Texture2D texture, float leftPortraitSideOffset, float rightPortraitSideOffset, float bannerVerticalOffset, float horizontalOffset)
	{
		Transform transform = ObjectUtils.FindTransformInChildren(base.bannerInstance.transform, "Swap_PortraitEnemy");
		if (transform == null)
		{
			return;
		}
		GluiWidget component = transform.gameObject.GetComponent<GluiWidget>();
		if (component == null)
		{
			return;
		}
		component.Size = new Vector2(170f, 170f);
		if (texture == null)
		{
			return;
		}
		component.Texture = texture;
		Vector3 localPosition = transform.localPosition;
		float y = localPosition.y + 200f;
		float z = localPosition.z;
		Transform parent = transform.parent;
		Transform transform2 = ObjectUtils.FindTransformInChildren(base.bannerInstance.transform, "SwapText_EnemyWin");
		if (transform2 != null && transform2.parent != null)
		{
			parent = transform2.parent;
			parent.localPosition += Vector3.down * bannerVerticalOffset;
			Vector3 localPosition2 = transform2.localPosition;
			localPosition2.x += horizontalOffset;
			transform2.localPosition = localPosition2;
			Vector3 vector = parent.InverseTransformPoint(transform2.position);
			y = vector.y;
			z = vector.z;
		}
		transform.parent = parent;
		transform.localPosition = new Vector3(0f - leftPortraitSideOffset + horizontalOffset, y, z);
		GameObject gameObject = UnityEngine.Object.Instantiate(transform.gameObject);
		if (!(gameObject == null))
		{
			gameObject.name = "Swap_PortraitPlayer";
			Transform transform3 = gameObject.transform;
			transform3.parent = parent;
			transform3.localPosition = new Vector3(rightPortraitSideOffset + horizontalOffset, y, z);
			transform3.localRotation = transform.localRotation;
			transform3.localScale = new Vector3(0f - transform.localScale.x, transform.localScale.y, transform.localScale.z);
			GluiWidget component2 = gameObject.GetComponent<GluiWidget>();
			if (component2 != null)
			{
				component2.SendMessage("Start");
				component2.Texture = texture;
			}
		}
	}
}
