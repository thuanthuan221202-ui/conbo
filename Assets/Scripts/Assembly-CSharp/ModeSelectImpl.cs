using System;
using System.Collections.Generic;
using UnityEngine;

public class ModeSelectImpl : MonoBehaviour
{
	private const string kStoryButtonName = "Button_Story";

	private const string kDailyChallengeButtonName = "Button_DailyChallenge";

	private const string kMultiplayerButtonName = "Button_Multiplayer";

	private const string kZombieButtonName = "Button_ZombiesRising";

	private const string kStoryCardName = "Story";

	private const string kZombieCardName = "ZombieRising";

	private const string kZombieTitleStringRef = "MenuFixedStrings.Menu_ZombiesRising";

	private const string kZombieSubtitleStringRef = "MenuFixedStrings.Menu_ZombiesRisingSubtitle";

	private const string kZombieDescriptionStringRef = "MenuFixedStrings.Menu_ZombiesRisingDescription";

	private const string kZombieCardArtPath = "UI/Textures/DynamicIcons/Allies/Ally_Farmer_ZM";

	private const string kUnlockFxPath = "Assets/Game/Resources/UI/Prefabs/SelectSuite/FX_UnlockDailyChallenge.prefab";

	private const string kLockBannerName = "nSlice_LockBanner";

	private const string kUnlockTextName = "Text_Unlock";

	private const string kUnlockTextStringRef = "MenuFixedStrings.Unlock_DailyChallenge";

	private const string kUnlockText = "Defeat Wave 10 to Unlock";

	private static readonly Color kZombieScrollColor = new Color(0.58f, 0.28f, 0.76f, 1f);

	private static readonly Color kZombieTitleColor = new Color(0f, 50f / 255f, 100f / 255f, 1f);

	private static readonly Color kZombieSubtitleColor = new Color(100f / 255f, 50f / 255f, 0f, 1f);

	private static readonly Color kUnlockTextColor = new Color(1f, 200f / 255f, 0f, 1f);

	public GluiStandardButtonContainer[] modeButtons;

	public GameObject DailyChallengeCollectedParent;

	public GameObject MPShieldParent;

	public GluiText MPShieldTimerText;

	private static ModeSelectImpl smInstance;

	private int mLastCheckedDailyDay = -1;

	private float mNextDailyCheckTime;

	public static ModeSelectImpl Instance
	{
		get
		{
			return smInstance;
		}
	}

	private void Awake()
	{
		EnsureZombieModeButton();
	}

	private void Start()
	{
		CustomWaveMenuOverlay.Close();
		CustomWaveConfig.IsCustomWaveActive = false;
		CustomWaveConfig.ClearCustomOpponent();
		bool flag = Singleton<Profile>.Instance.JustUnlockedDailyChallenge();
		bool flag2 = Singleton<Profile>.Instance.JustUnlockedZombieMode();
		smInstance = this;
		if (flag && !Singleton<Profile>.Instance.DisplayedDailyChallengeUnlock)
		{
			Singleton<Profile>.Instance.DisplayedDailyChallengeUnlock = true;
			SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("GAME_MODE", "Button_DailyChallenge");
			SpawnUnlockFX("Button_DailyChallenge");
		}
		if (flag2 && !Singleton<Profile>.Instance.zombieModeUnlockedMessageShown)
		{
			Singleton<Profile>.Instance.zombieModeUnlockedMessageShown = true;
			SpawnUnlockFX("Button_ZombiesRising");
		}
		RefreshDailyChallengeStatus();
		UpdateModeButtons();
		/*if (Singleton<Profile>.Instance.souls == Singleton<Profile>.Instance.GetMaxSouls() && !Singleton<Profile>.Instance.HasSeenSoulJarFullPopup && !flag)
		{
			GluiActionSender.SendGluiAction("POPUP_SOUL_JAR_FULL", base.gameObject, null);
			Singleton<Profile>.Instance.HasSeenSoulJarFullPopup = true;
		}*/
		UpdateShield();
	}

	private void OnEnable()
	{
		smInstance = this;
		if (Singleton<Profile>.Exists && Singleton<Profile>.Instance.Initialized)
		{
			RefreshDailyChallengeStatus();
			UpdateModeButtons();
			UpdateShield();
		}
	}

	private void OnApplicationPause(bool paused)
	{
		if (!paused && Singleton<Profile>.Exists && Singleton<Profile>.Instance.Initialized)
		{
			RefreshDailyChallengeStatus();
			UpdateModeButtons();
			UpdateShield();
		}
	}

	private void Update()
	{
		if (Time.unscaledTime < mNextDailyCheckTime)
		{
			return;
		}
		mNextDailyCheckTime = Time.unscaledTime + 1f;
		int currentDay = Profile.GetDailyChallengeDaysSinceStart();
		if (currentDay != mLastCheckedDailyDay && Singleton<Profile>.Exists && Singleton<Profile>.Instance.Initialized)
		{
			RefreshDailyChallengeStatus();
			UpdateModeButtons();
		}
	}

	public void RefreshDailyChallengeStatus()
	{
		mLastCheckedDailyDay = Profile.GetDailyChallengeDaysSinceStart();
		if (DailyChallengeCollectedParent != null && Singleton<Profile>.Exists && Singleton<Profile>.Instance.Initialized)
		{
			DailyChallengeCollectedParent.SetActive(Singleton<Profile>.Instance.CompletedTodaysDailyChallenge);
		}
	}

	public void UpdateModeButtons()
	{
		RefreshModeButtons();
		SyncPersistentModeSelectionFromProfile();
		string value = SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.GetData("GAME_MODE") as string;
		bool flag = Singleton<Profile>.Instance.UnlockedDailyChallenge();
		bool zombieModeUnlocked = Singleton<Profile>.Instance.zombieModeUnlocked;
		GluiStandardButtonContainer[] array = modeButtons;
		foreach (GluiStandardButtonContainer gluiStandardButtonContainer in array)
		{
			if (gluiStandardButtonContainer.name.Equals("Button_DailyChallenge"))
			{
				SetModeButtonLocked(gluiStandardButtonContainer, !flag);
			}
			else if (gluiStandardButtonContainer.name.Equals("Button_ZombiesRising"))
			{
				SetModeButtonLocked(gluiStandardButtonContainer, !zombieModeUnlocked);
			}
			GluiWidget[] componentsInChildren = gluiStandardButtonContainer.GetComponentsInChildren<GluiWidget>(false);
			foreach (GluiWidget gluiWidget in componentsInChildren)
			{
				gluiWidget.Start();
			}
			gluiStandardButtonContainer.Selected = gluiStandardButtonContainer.name.Equals(value);
		}
		SelectModeButtonInGroup(value);
	}

	private void SetModeButtonLocked(GluiStandardButtonContainer button, bool locked)
	{
		if (button == null)
		{
			return;
		}
		button.Enabled = !locked;
		button.Locked = locked;
		SetLockBannerVisible(button.gameObject, locked);
	}

	private void SpawnUnlockFX(string targetName)
	{
		GameObject gameObject = base.gameObject.FindChild(targetName);
		if (gameObject == null)
		{
			gameObject = base.gameObject.FindChild("Locator_UnlockFX");
		}
		if (gameObject == null)
		{
			return;
		}
		SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource(kUnlockFxPath, 1);
		if (cachedResource != null && cachedResource.Resource != null)
		{
			GameObject gameObject2 = GameObjectPool.DefaultObjectPool.Acquire(cachedResource.Resource as GameObject, gameObject.transform.position, Quaternion.identity);
			gameObject2.transform.parent = gameObject.transform;
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.identity;
			EffectKiller.AddKiller(gameObject2, GameObjectPool.DefaultObjectPool);
		}
	}

	private void SyncPersistentModeSelectionFromProfile()
	{
		if (!Singleton<Profile>.Exists)
		{
			return;
		}
		GluiPersistentDataCache instance = SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance;
		if (instance == null)
		{
			return;
		}
		string text = instance.GetData("GAME_MODE") as string;
		string modeButtonNameFromProfile = GetModeButtonNameFromProfile(text);
		if (!string.IsNullOrEmpty(modeButtonNameFromProfile) && !string.Equals(text, modeButtonNameFromProfile, StringComparison.Ordinal))
		{
			instance.Save("GAME_MODE", modeButtonNameFromProfile);
		}
	}

	private string GetModeButtonNameFromProfile(string cachedModeButton)
	{
		if (string.Equals(cachedModeButton, "Button_DailyChallenge", StringComparison.Ordinal) || string.Equals(cachedModeButton, "Button_Multiplayer", StringComparison.Ordinal))
		{
			return cachedModeButton;
		}
		if (Singleton<Profile>.Instance.inMultiplayerWave || Singleton<Profile>.Instance.ChangingDefenseLoadout)
		{
			return "Button_Multiplayer";
		}
		if (Singleton<Profile>.Instance.zombieModeUnlocked && string.Equals(Singleton<Profile>.Instance.singlePlayerMode, "zombie", StringComparison.OrdinalIgnoreCase))
		{
			return "Button_ZombiesRising";
		}
		return "Button_Story";
	}

	private void SelectModeButtonInGroup(string selectedButtonName)
	{
		if (string.IsNullOrEmpty(selectedButtonName))
		{
			return;
		}
		GluiButtonContainerGroup componentInChildren = GetComponentInChildren<GluiButtonContainerGroup>();
		if (componentInChildren == null)
		{
			return;
		}
		GameObject gameObject = base.gameObject.FindChild(selectedButtonName);
		if (gameObject != null)
		{
			GluiStandardButtonContainer component = gameObject.GetComponent<GluiStandardButtonContainer>();
			if (component != null)
			{
				componentInChildren.SelectButton(component);
			}
		}
	}

	private void EnsureZombieModeButton()
	{
		GameObject gameObject = base.gameObject.FindChild("Button_ZombiesRising");
		if (gameObject == null)
		{
			GameObject gameObject2 = base.gameObject.FindChild("Button_Story");
			if (gameObject2 == null)
			{
				return;
			}
			gameObject = UnityEngine.Object.Instantiate(gameObject2);
			if (gameObject == null)
			{
				return;
			}
			gameObject.name = "Button_ZombiesRising";
			gameObject.transform.parent = gameObject2.transform.parent;
			gameObject.transform.localRotation = gameObject2.transform.localRotation;
			gameObject.transform.localScale = gameObject2.transform.localScale;
			gameObject.transform.localPosition = gameObject2.transform.localPosition;
			GameObject gameObject3 = gameObject.FindChild("Story");
			if (gameObject3 != null)
			{
				gameObject3.name = "ZombieRising";
			}
		}
		if (gameObject != null)
		{
			ApplyZombieButtonPresentation(gameObject);
			EnsureZombieLockBanner(gameObject);
		}
		LayoutModeButtons();
		RefreshModeButtons();
	}

	private void ApplyZombieButtonPresentation(GameObject buttonObject)
	{
		GluiText gluiText = buttonObject.FindChildComponent<GluiText>("Text_Story");
		if (gluiText != null)
		{
			gluiText.TaggedStringReference = kZombieTitleStringRef;
			gluiText.Color = kZombieTitleColor;
		}
		GluiText gluiText2 = buttonObject.FindChildComponent<GluiText>("Text_SinglePlayer");
		if (gluiText2 != null)
		{
			gluiText2.TaggedStringReference = kZombieSubtitleStringRef;
			gluiText2.Color = kZombieSubtitleColor;
		}
		GluiText gluiText3 = buttonObject.FindChildComponent<GluiText>("Text_Description");
		if (gluiText3 != null)
		{
			gluiText3.TaggedStringReference = kZombieDescriptionStringRef;
		}
		GluiWidget gluiWidget = buttonObject.FindChildComponent<GluiWidget>("Art_Story");
		if (gluiWidget != null)
		{
			SharedResourceLoader.SharedResource res = ResourceCache.GetCachedResource(kZombieCardArtPath, 1);
			Texture2D texture2D = (res != null) ? (res.Resource as Texture2D) : null;
			if (texture2D != null)
			{
				gluiWidget.Texture = texture2D;
				gluiWidget.AtlasRect = new Rect(0f, 0f, 1f, 1f);
			}
		}
		GluiWidget gluiWidget2 = buttonObject.FindChildComponent<GluiWidget>("nSlice_ScrollA");
		if (gluiWidget2 != null)
		{
			gluiWidget2.Color = kZombieScrollColor;
		}
		GluiWidget gluiWidget3 = buttonObject.FindChildComponent<GluiWidget>("nSlice_ScrollB");
		if (gluiWidget3 != null)
		{
			gluiWidget3.Color = kZombieScrollColor;
		}
	}

	private void EnsureZombieLockBanner(GameObject buttonObject)
	{
		if (buttonObject == null || buttonObject.FindChild("nSlice_LockBanner") != null)
		{
			return;
		}
		GameObject gameObject = base.gameObject.FindChild("Button_DailyChallenge");
		GameObject gameObject2 = (gameObject != null) ? gameObject.FindChild("nSlice_LockBanner") : null;
		if (gameObject2 == null)
		{
			return;
		}
		GameObject gameObject3 = buttonObject.FindChild("ZombieRising");
		if (gameObject3 == null)
		{
			gameObject3 = buttonObject;
		}
		GameObject gameObject4 = UnityEngine.Object.Instantiate(gameObject2);
		if (gameObject4 != null)
		{
			gameObject4.name = "nSlice_LockBanner";
			gameObject4.transform.parent = gameObject3.transform;
			gameObject4.transform.localPosition = gameObject2.transform.localPosition;
			gameObject4.transform.localRotation = gameObject2.transform.localRotation;
			gameObject4.transform.localScale = gameObject2.transform.localScale;
			SetLockBannerVisible(buttonObject, false);
		}
	}

	private void SetLockBannerVisible(GameObject buttonObject, bool visible)
	{
		if (buttonObject == null)
		{
			return;
		}
		GameObject gameObject = buttonObject.FindChild("nSlice_LockBanner");
		if (gameObject != null)
		{
			GluiText gluiText = gameObject.FindChildComponent<GluiText>("Text_Unlock");
			if (gluiText != null)
			{
				gluiText.Text = kUnlockText;
				gluiText.TaggedStringReference = kUnlockTextStringRef;
				gluiText.Color = kUnlockTextColor;
			}
			gameObject.SetActive(visible);
		}
	}

	private void LayoutModeButtons()
	{
		SetButtonPosition("Button_DailyChallenge", -720f);
		SetButtonPosition("Button_Story", -240f);
		SetButtonPosition("Button_ZombiesRising", 240f);
		SetButtonPosition("Button_Multiplayer", 720f);
	}

	private void SetButtonPosition(string buttonName, float xPosition)
	{
		GameObject gameObject = base.gameObject.FindChild(buttonName);
		if (gameObject != null)
		{
			Vector3 localPosition = gameObject.transform.localPosition;
			localPosition.x = xPosition;
			gameObject.transform.localPosition = localPosition;
		}
	}

	private void RefreshModeButtons()
	{
		List<GluiStandardButtonContainer> list = new List<GluiStandardButtonContainer>();
		AddModeButton(list, "Button_DailyChallenge");
		AddModeButton(list, "Button_Story");
		AddModeButton(list, "Button_ZombiesRising");
		AddModeButton(list, "Button_Multiplayer");
		modeButtons = list.ToArray();
	}

	private void AddModeButton(List<GluiStandardButtonContainer> buttons, string buttonName)
	{
		GameObject gameObject = base.gameObject.FindChild(buttonName);
		if (gameObject != null)
		{
			GluiStandardButtonContainer component = gameObject.GetComponent<GluiStandardButtonContainer>();
			if (component != null && !buttons.Contains(component))
			{
				buttons.Add(component);
			}
		}
	}

	public void UpdateShield()
	{
		TimeSpan timeSpan = Singleton<Profile>.Instance.MultiplayerShieldExpireTime - SntpTime.UniversalTime;
		if (timeSpan.TotalMinutes > 0.0)
		{
			MPShieldParent.SetActive(true);
			int num = (int)timeSpan.TotalDays;
			int num2 = (int)timeSpan.TotalHours % 24;
			string text = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings.mpShieldTime"), num, num2);
			MPShieldTimerText.Text = text;
		}
		else
		{
			MPShieldParent.SetActive(false);
		}
	}
}
