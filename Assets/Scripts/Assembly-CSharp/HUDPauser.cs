using UnityEngine;

public class HUDPauser : MonoBehaviour, IGluiActionHandler
{
	private const string kOpenKeyBindMenuAction = "BUTTON_OPEN_PC_KEYBINDS";

	private const string kButtonPressSound = "SOUND_GLUI_BUTTON_PRESS";

	private const string kBackButtonPressSound = "UI_Button_Back";

	private const string kControlsPressClipPath = "sounds/ui/UI_Button_General";

	private const string kControlsBackClipPath = "sounds/ui/SFX_UI_Button_Back";

	public GameObject RestartButton;

	private bool mClosed;

	private bool mQuitAllowed = true;

	private float mBackupMusicVolume;

	private AudioSource mControlsAudioSource;

	private AudioClip mControlsPressClip;

	private AudioClip mControlsBackClip;

	private void Start()
	{
		base.gameObject.transform.position = new Vector3(0f, 0f, 0f);
		if (WeakGlobalMonoBehavior<InGameImpl>.Exists)
		{
			WeakGlobalMonoBehavior<InGameImpl>.Instance.gamePaused = true;
		}
		mBackupMusicVolume = AudioUtils.MusicVolumePlayer;
		AudioUtils.MusicVolumePlayer = 0f;
		if (Singleton<Profile>.Instance.wave_SinglePlayerGame == 1 && Singleton<Profile>.Instance.GetWaveLevel(1) == 1 && !Singleton<Profile>.Instance.inMultiplayerWave)
		{
			mQuitAllowed = false;
			base.gameObject.FindChildComponent<GluiStandardButtonContainer>("Button_Quit").Locked = true;
			base.gameObject.FindChild("Button_Quit").SetActive(false);
		}
		if (Singleton<Profile>.Instance.inMultiplayerWave && RestartButton != null)
		{
			RestartButton.SetActive(false);
		}
		SetupControlsButton();
		ConfigurePauseButtonSounds();
	}

	private void Update()
	{
	}

	public bool HandleAction(string action, GameObject sender, object data)
	{
		if (!mClosed)
		{
			switch (action)
			{
			case "BUTTON_PAUSEMENU_RESUME":
				PlayPauseSound("UI_Button_Back", sender);
				Close();
				return true;
			case "BUTTON_OPEN_PC_KEYBINDS":
				PlayControlsButtonSound(false);
				ShowKeyBindMenu();
				return true;
			case "BUTTON_PAUSEMENU_QUIT":
				PlayPauseSound("SOUND_GLUI_BUTTON_PRESS", sender);
				Quit();
				return true;
			case "BUTTON_PAUSEMENU_RESTART":
				PlayPauseSound("SOUND_GLUI_BUTTON_PRESS", sender);
				Restart();
				return true;
			}
		}
		return false;
	}

	private void Quit()
	{
		if (mQuitAllowed)
		{
			Close();
			Singleton<Profile>.Instance.ClearBonusWaveData();
			Singleton<Profile>.Instance.Save();
			SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("MainMenuScreen", "Menu_Store");
			LoadingScreen.LoadLevel("AllMenus");
		}
	}

	private void Restart()
	{
		Close();
		if (WeakGlobalInstance<WaveManager>.Instance != null)
		{
			WeakGlobalMonoBehavior<InGameImpl>.Instance.OnHudRestart();
			WaveSchema waveData = WeakGlobalInstance<WaveManager>.Instance.GetWaveData();
			string scene = waveData.scene;
			LoadingScreen.LoadLevel(scene);
		}
	}

	private void ShowKeyBindMenu()
	{
	}

	private void SetupControlsButton()
	{
		if (Application.isMobilePlatform)
		{
			return;
		}
		GameObject gameObject = base.gameObject.FindChild("Button_Quit");
		if (gameObject == null)
		{
			gameObject = base.gameObject.FindChild("Button_Resume");
		}
		if (!(gameObject == null))
		{
			GameObject gameObject2 = Object.Instantiate(gameObject);
			gameObject2.name = "Button_Controls";
			gameObject2.SetActive(true);
			gameObject2.transform.parent = gameObject.transform.parent;
			gameObject2.transform.localRotation = Quaternion.identity;
			gameObject2.transform.localScale = gameObject.transform.localScale;
			gameObject2.transform.localPosition = gameObject.transform.localPosition + new Vector3(0f, -160f, 0f);
			GluiStandardButtonContainer component = gameObject2.GetComponent<GluiStandardButtonContainer>();
			if (component != null)
			{
				component.Locked = false;
				component.AllowInput = true;
				component.soundOnPress = string.Empty;
				component.action = null;
				component.onPressActions = null;
				component.onReleaseActions = new string[1] { "BUTTON_OPEN_PC_KEYBINDS" };
			}
			GluiText gluiText = gameObject2.FindChildComponent<GluiText>("Text_Button");
			if (gluiText != null)
			{
				gluiText.Localize = false;
				gluiText.Text = "Controls";
			}
		}
	}

	private void ConfigurePauseButtonSounds()
	{
		DisableButtonAutoSound("Button_Resume");
		DisableButtonAutoSound("Button_Pause");
		DisableButtonAutoSound("Button_Restart");
		DisableButtonAutoSound("Button_Quit");
	}

	private void DisableButtonAutoSound(string buttonName)
	{
		GluiStandardButtonContainer gluiStandardButtonContainer = base.gameObject.FindChildComponent<GluiStandardButtonContainer>(buttonName);
		if (gluiStandardButtonContainer != null)
		{
			gluiStandardButtonContainer.soundOnPress = string.Empty;
		}
	}

	private void PlayPauseSound(string sound, GameObject sender)
	{
		GluiSoundSender.SendGluiSound(sound, (!(sender != null)) ? base.gameObject : sender);
	}

	public void PlayControlsButtonSound(bool backButton)
	{
		EnsureControlsAudioSource();
		AudioClip audioClip = ((!backButton) ? mControlsPressClip : mControlsBackClip);
		if (mControlsAudioSource != null && audioClip != null)
		{
			mControlsAudioSource.PlayOneShot(audioClip, AudioUtils.MasterSoundThemeVolume);
		}
	}

	private void EnsureControlsAudioSource()
	{
		if (mControlsAudioSource == null)
		{
			mControlsAudioSource = base.gameObject.AddComponent<AudioSource>();
			mControlsAudioSource.playOnAwake = false;
			mControlsAudioSource.loop = false;
			mControlsAudioSource.spatialBlend = 0f;
			mControlsAudioSource.dopplerLevel = 0f;
			mControlsAudioSource.ignoreListenerPause = true;
		}
		if (mControlsPressClip == null)
		{
			mControlsPressClip = Resources.Load<AudioClip>("sounds/ui/UI_Button_General");
		}
		if (mControlsBackClip == null)
		{
			mControlsBackClip = Resources.Load<AudioClip>("sounds/ui/SFX_UI_Button_Back");
		}
	}

	private void Close()
	{
		AudioUtils.MusicVolumePlayer = mBackupMusicVolume;
		mClosed = true;
		GluiActionSender.SendGluiAction("POPUP_EMPTY", base.gameObject, null);
		WeakGlobalMonoBehavior<InGameImpl>.Instance.gamePaused = false;
	}
}
