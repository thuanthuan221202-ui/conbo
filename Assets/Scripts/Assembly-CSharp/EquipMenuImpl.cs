using System.Collections.Generic;
using UnityEngine;

public class EquipMenuImpl : UIHandler<EquipMenuImpl>, IGluiActionHandler
{
	private class PageInfo
	{
		public GameObject uiPrefab;

		public ComponentCreator componentCreator;

		public bool allowEnemyInfo;

		public PageInfo(GameObject prefab, ComponentCreator creator, bool allowEnemyInfo)
		{
			uiPrefab = prefab;
			componentCreator = creator;
			this.allowEnemyInfo = allowEnemyInfo;
		}
	}

	private delegate EquipPage ComponentCreator(GameObject uiParent);

	private static readonly Color kZombieEquipSelectRoyalBlue = new Color(65f / 255f, 105f / 255f, 225f / 255f, 1f);

	private const string kShowEnemyTapTutorialAction = "EQUIPMENU_SHOW_ENEMY_TAP_TUTORIAL";

	private const float kShowEnemyTapTutorialDelay = 0.35f;

	public GameObject WavePanel;

	public GameObject HeroPanel;

	public GameObject HelperPanel;

	public GameObject AbilityPanel;

	public GameObject CharmPanel;

	public GameObject DailyChallengeWavePanel;

	public GameObject DefenseModeActivateObject;

	public GameObject[] DefenseModeDeactivateObject;

	public GluiText nextButtonText;

	private bool mPlayHavenRequestsDone;

	private List<PageInfo> mPagesInfo = new List<PageInfo>();

	private GluiText mCommonInfoText;

	private object mCommonInfoObject;

	private GameObject mActivePageUI;

	private int mActivePageIndex = -1;

	private EquipPage mActivePageComponent;

	private GameObject mQueuedForDeletion;

	private bool mRequestDeleteQueue;

	private EnemiesShowCase mEnemiesShowCase;

	private GameObject mEnemyInfoPanel;

	public bool IsShowingEnemyInfo
	{
		get
		{
			return mEnemyInfoPanel != null && mEnemyInfoPanel.activeInHierarchy;
		}
	}

	public object commonInfoDisplay
	{
		get
		{
			return mCommonInfoObject;
		}
		set
		{
			mCommonInfoObject = value;
			if (value == null)
			{
				mCommonInfoText.Text = string.Empty;
			}
			else if (value is string)
			{
				mCommonInfoText.Text = (string)value;
			}
			else if (value is HelperSchema)
			{
				HelperSchema helperSchema = (HelperSchema)value;
				if (!string.IsNullOrEmpty(helperSchema.monsterEnemyId) && Singleton<EnemiesDatabase>.Exists && Singleton<EnemiesDatabase>.Instance[helperSchema.monsterEnemyId] != null)
				{
					EnemySchema es = Singleton<EnemiesDatabase>.Instance[helperSchema.monsterEnemyId];
					string mName = helperSchema.GetDisplayNameText();
					if (string.IsNullOrEmpty(mName)) mName = es.id;
					int dmg = Mathf.Max(es.meleeDamage, es.bowDamage);
					mCommonInfoText.Text = mName + "  |  HP: " + es.health + "  |  DMG: " + dmg + "  |  COST: " + (int)helperSchema.resourcesCost;
				}
				else
				{
					string text = StringUtils.GetStringFromStringRef(helperSchema.desc);
					if (helperSchema.HasUnlockedVisualForms())
					{
						text = text + "\n\nFORM " + (helperSchema.GetResolvedVisualFormIndex() + 1) + "/" + helperSchema.GetUnlockedVisualFormCount() + "\nTap this ally in the list again to switch unlocked form.";
					}
					mCommonInfoText.Text = text;
				}
			}
			else if (value is AbilitySchema)
			{
				AbilitySchema ability = (AbilitySchema)value;
				mCommonInfoText.Text = PixelSpell.IsShared(ability.id)
					? PixelSpell.Title(ability.id) + ": " + PixelSpell.Description(ability.id, Singleton<Profile>.Instance.GetAbilityLevel(ability.id)) + " Cooldown 18s."
					: StringUtils.GetStringFromStringRef(ability.description);
			}
			else if (value is CharmSchema)
			{
				mCommonInfoText.Text = StringUtils.GetStringFromStringRef(((CharmSchema)value).storeDesc);
			}
			else if (value is MultiplayerGateChoice)
			{
				mCommonInfoText.Text = string.Empty;
			}
			else if (value is HeroSchema)
			{
				HeroSchema heroSchema = (HeroSchema)value;
				mCommonInfoText.Text = BuildHeroInfoText(heroSchema);
			}
			else
			{
				mCommonInfoText.Text = "** ERROR **";
			}
		}
	}

	private string BuildHeroInfoText(HeroSchema heroSchema)
	{
		if (heroSchema == null)
		{
			return string.Empty;
		}
		if (BossRoomActor.IsGuest(heroSchema.id)) return BossRoomActor.HeroDescription(heroSchema.id);
		string text = StringUtils.GetStringFromStringRef(heroSchema.displayName) + ": " + StringUtils.GetStringFromStringRef(heroSchema.desc);
		if (Singleton<Profile>.Exists && Singleton<Profile>.Instance.MultiplayerData != null && Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Armor") > 0)
		{
			text = text + "\n\nARMOR LOOK: " + (Singleton<Profile>.Instance.GetHeroUseOriginalArmorMaterial(heroSchema.id) ? "ORIGINAL" : "GOLD") + "\nTap this selected hero again to switch armor looks.";
		}
		return text;
	}

	public override void Awake()
	{
		base.Awake();
		if (!Singleton<Profile>.Exists)
		{
			StartCoroutine(Singleton<Profile>.Instance.Init());
		}
	}

	public override void Start()
	{
		base.Start();
		SingletonMonoBehaviour<FrontEnd>.Instance.OnEquipScreen = true;
		mCommonInfoText = base.gameObject.FindChildComponent<GluiText>("Text_Info");
		if (!Singleton<Profile>.Instance.MultiplayerData.IsMultiplayerGameSessionActive() && !Singleton<Profile>.Instance.ChangingDefenseLoadout)
		{
			if (Singleton<Profile>.Instance.inDailyChallenge || (Singleton<Profile>.Instance.readyToStartBonusWave && !Singleton<Profile>.Instance.bonusWaveChoiceUnlocked))
			{
				mPagesInfo.Add(new PageInfo(DailyChallengeWavePanel, (GameObject ui) => new EquipPageWaves(ui), false));
			}
			else
			{
				mPagesInfo.Add(new PageInfo(WavePanel, (GameObject ui) => new EquipPageWaves(ui), true));
			}
		}
		mPagesInfo.Add(new PageInfo(HeroPanel, (GameObject ui) => new EquipPageHeroes(ui), false));
		mPagesInfo.Add(new PageInfo(HelperPanel, (GameObject ui) => new EquipPageAllies(ui), false));
		mPagesInfo.Add(new PageInfo(AbilityPanel, (GameObject ui) => new EquipPageAbilities(ui), false));
		if (Singleton<Profile>.Instance.ChangingDefenseLoadout)
		{
			mPagesInfo.Add(new PageInfo(CharmPanel, (GameObject ui) => new EquipPageGates(ui), false));
		}
		else
		{
			mPagesInfo.Add(new PageInfo(CharmPanel, (GameObject ui) => new EquipPageCharms(ui), false));
			SetupEnemiesShowCase();
		}
		TransitionToPage(0);
		if (!Singleton<Profile>.Instance.ChangingDefenseLoadout)
		{
			return;
		}
		if (DefenseModeDeactivateObject != null)
		{
			GameObject[] defenseModeDeactivateObject = DefenseModeDeactivateObject;
			GameObject[] array = defenseModeDeactivateObject;
			foreach (GameObject gameObject in array)
			{
				if ((bool)gameObject)
				{
					gameObject.SetActive(false);
				}
			}
		}
		if (DefenseModeActivateObject != null)
		{
			DefenseModeActivateObject.SetActive(true);
		}
	}

	public override void Update()
	{
		base.Update();
		if (mEnemiesShowCase != null)
		{
			mEnemiesShowCase.Update();
		}
		if (mRequestDeleteQueue)
		{
			mRequestDeleteQueue = false;
			DeleteObjectInQueue();
		}
	}

	public bool IsOnWavePage
	{
		get { return mActivePageIndex == 0; }
	}

	private void OnDestroy()
	{
		CustomWaveMenuOverlay.Close();
		if (!ApplicationUtilities.HasShutdown)
		{
			Singleton<Profile>.Instance.ChangingDefenseLoadout = false;
			if (mEnemiesShowCase != null)
			{
				mEnemiesShowCase.Clear();
				mEnemiesShowCase = null;
			}
			mPagesInfo.Clear();
			mPagesInfo = null;
			Singleton<Profile>.Instance.ForceOnboardingStage("OnboardingStep16_LeaveCarousel");
			if (SingletonMonoBehaviour<FrontEnd>.Exists)
			{
				SingletonMonoBehaviour<FrontEnd>.Instance.OnEquipScreen = false;
			}
		}
	}

	public bool HandleAction(string action, GameObject sender, object data)
	{
		switch (action)
		{
		case "BUTTON_BACK":
			GoBack();
			return true;
		case "BUTTON_NEXT":
			GoNext();
			return true;
		case "BUTTON_STORE":
			GoStore();
			return true;
		case "END_PANEL_TRANSITION":
			mRequestDeleteQueue = true;
			return true;
		case "HIDE_ENEMY_INFO":
			ShowEnemyInfo(false);
			return true;
		case "EQUIPMENU_SHOW_ENEMY_TAP_TUTORIAL":
			TryShowEnemyTapTutorial();
			return true;
		default:
			return OnUIEvent(action);
		}
	}

	private void GoBack()
	{
		Save();
		if (mActivePageIndex > 0)
		{
			TransitionToPage(mActivePageIndex - 1);
		}
		else if (Singleton<Profile>.Instance.inMultiplayerWave || Singleton<Profile>.Instance.ChangingDefenseLoadout)
		{
			SaveDefenseLoadoutOnExit();
			ClearPage();
			GluiActionSender.SendGluiAction("ALERT_MULTIPLAYER_LOGIN", base.gameObject, null);
		}
		else
		{
			CustomWaveMenuOverlay.Close();
			CustomWaveConfig.IsCustomWaveActive = false;
			CustomWaveConfig.ClearCustomOpponent();
			ClearPage();
			GluiActionSender.SendGluiAction("MENU_MAIN_MODESELECT_BACK", base.gameObject, null);
		}
	}

	private void GoNext()
	{
		Save();
		if (mActivePageIndex < mPagesInfo.Count - 1)
		{
			TransitionToPage(mActivePageIndex + 1);
			return;
		}
		if (Singleton<Profile>.Instance.MultiplayerData.IsLoggedIn)
		{
			Singleton<Profile>.Instance.MultiplayerData.UpdateLoadout();
		}
		if (Singleton<Profile>.Instance.ChangingDefenseLoadout)
		{
			ClearPage();
			Singleton<Profile>.Instance.HasSetupDefenses = true;
			GluiActionSender.SendGluiAction("ALERT_MULTIPLAYER_LOGIN", base.gameObject, null);
		}
		else
		{
			if (Singleton<Profile>.Instance.MultiplayerData.IsMultiplayerGameSessionActive())
			{
				Singleton<Profile>.Instance.MultiplayerData.StartMultiplayerGameSession();
			}
			if (Singleton<Profile>.Instance.readyToStartBonusWave)
			{
				WaveManager.LoadSceneForWave();
				Singleton<Profile>.Instance.Save();
				return;
			}
			WaveSchema waveData = WeakGlobalInstance<WaveManager>.Instance.GetWaveData();
			string scene = waveData.scene;
			LoadingScreen.LoadLevel(scene);
		}
		Singleton<Profile>.Instance.Save();
	}

	private void SaveDefenseLoadoutOnExit()
	{
		if (Singleton<Profile>.Instance.ChangingDefenseLoadout)
		{
			if (Singleton<Profile>.Instance.MultiplayerData.IsLoggedIn)
			{
				Singleton<Profile>.Instance.MultiplayerData.UpdateLoadout();
			}
			Singleton<Profile>.Instance.HasSetupDefenses = true;
			Singleton<Profile>.Instance.Save();
		}
	}

	private void GoStore()
	{
		CustomWaveMenuOverlay.Close();
		ClearPage();
		GluiActionSender.SendGluiAction("MENU_MAIN_STORE_BACK", base.gameObject, null);
	}

	private void ClearPage(bool? forward = null)
	{
		ShowEnemyInfo(false);
		if (mActivePageUI != null)
		{
			if (forward.HasValue)
			{
				AnimateTransition(mActivePageUI, false, forward.Value);
			}
			if (mQueuedForDeletion != null)
			{
				Object.DestroyImmediate(mQueuedForDeletion);
			}
			mQueuedForDeletion = mActivePageUI;
			mActivePageUI = null;
		}
		if (mComponents.Count > 0)
		{
			mComponents.RemoveAt(mComponents.Count - 1);
		}
	}

	private void TransitionToPage(int pageIndex)
	{
		if (pageIndex == mActivePageIndex)
		{
			return;
		}
		bool flag = pageIndex > mActivePageIndex;
		if (mActivePageUI != null)
		{
			ClearPage(flag);
		}
		commonInfoDisplay = null;
		mActivePageIndex = pageIndex;
		mActivePageUI = Object.Instantiate(mPagesInfo[mActivePageIndex].uiPrefab);
		mActivePageUI.transform.position = new Vector3(0f, 0f, 0f);
		mActivePageUI.transform.localPosition = new Vector3(0f, 0f, 0f);
		mActivePageUI.transform.parent = base.transform;
		mActivePageComponent = mPagesInfo[mActivePageIndex].componentCreator(mActivePageUI);
		ApplyZombieEquipPageTheme();
		mComponents.Add(mActivePageComponent);
		AnimateTransition(mActivePageUI, true, flag);
		UpdateNextButton();
		if (!mPlayHavenRequestsDone && mPagesInfo[mActivePageIndex].uiPrefab == HelperPanel)
		{
			mPlayHavenRequestsDone = true;
			if (Singleton<Profile>.Instance.GetNumPotions("healthPotion") == 0)
			{
				ApplicationUtilities.MakePlayHavenContentRequest("consumable_sushi_0");
			}
			if (Singleton<Profile>.Instance.GetNumPotions("leadershipPotion") == 0)
			{
				ApplicationUtilities.MakePlayHavenContentRequest("consumable_tea_0");
			}
		}
		ScheduleEnemyTapTutorial();
	}

	private void UpdateNextButton()
	{
		if (!(nextButtonText != null))
		{
			return;
		}
		if (mActivePageIndex == mPagesInfo.Count - 1)
		{
			if (Singleton<Profile>.Instance.ChangingDefenseLoadout)
			{
				nextButtonText.Text = StringUtils.GetStringFromStringRef("MenuFixedStrings", "iCloud_Save");
			}
			else
			{
				nextButtonText.Text = StringUtils.GetStringFromStringRef("MenuFixedStrings", "Menu_Play");
			}
		}
		else
		{
			nextButtonText.Text = StringUtils.GetStringFromStringRef("MenuFixedStrings", "Menu_Next");
		}
	}

	private void ApplyZombieEquipPageTheme()
	{
		if (ModeAvailabilityRules.IsZombieSinglePlayerContext() && !(mActivePageUI == null) && ShouldUseZombieEquipTitleTheme())
		{
			GluiText gluiText = mActivePageUI.FindChildComponent<GluiText>("Text_Title");
			if (gluiText != null)
			{
				gluiText.Color = kZombieEquipSelectRoyalBlue;
			}
		}
	}

	private bool ShouldUseZombieEquipTitleTheme()
	{
		GameObject uiPrefab = mPagesInfo[mActivePageIndex].uiPrefab;
		return uiPrefab == WavePanel || uiPrefab == HeroPanel || uiPrefab == HelperPanel || uiPrefab == AbilityPanel || uiPrefab == CharmPanel;
	}

	private void Save()
	{
		if (mActivePageComponent != null)
		{
			mActivePageComponent.Save();
		}
	}

	private void SetupEnemiesShowCase()
	{
		Transform centerPos = base.gameObject.FindChild("Locator_Enemies_Middle").transform;
		mEnemiesShowCase = new EnemiesShowCase(centerPos, base.gameObject.FindChild("BG_Dimmer_Enemies"), Singleton<Profile>.Instance.waveTypeToPlay, Singleton<Profile>.Instance.waveToPlay);
		mEnemiesShowCase.onCharacterTouched = OnCharacterTouched;
	}

	private bool ShouldShowEnemyTapTutorial()
	{
		if (!SingletonMonoBehaviour<TutorialMain>.Exists)
		{
			return false;
		}
		if (Singleton<Profile>.Instance.inDailyChallenge || Singleton<Profile>.Instance.waveTypeToPlay != WaveManager.WaveType.Wave_SinglePlayer)
		{
			return false;
		}
		if (Singleton<Profile>.Instance.waveToPlay != 2)
		{
			return false;
		}
		return SingletonMonoBehaviour<TutorialMain>.Instance.IsTutorialNeeded("Tutorial_TapEnemy");
	}

	private void ScheduleEnemyTapTutorial()
	{
		if (mActivePageIndex >= 0 && mActivePageIndex < mPagesInfo.Count && !(mPagesInfo[mActivePageIndex].uiPrefab != WavePanel) && ShouldShowEnemyTapTutorial())
		{
			GluiDelayedAction.Create("EQUIPMENU_SHOW_ENEMY_TAP_TUTORIAL", 0.35f, base.gameObject, false);
		}
	}

	private void TryShowEnemyTapTutorial()
	{
		if (mPagesInfo != null && mActivePageIndex >= 0 && mActivePageIndex < mPagesInfo.Count && !(mPagesInfo[mActivePageIndex].uiPrefab != WavePanel) && mPagesInfo[mActivePageIndex].allowEnemyInfo && (!(mEnemyInfoPanel != null) || !mEnemyInfoPanel.activeSelf))
		{
			string currentTutorial_Key = SingletonMonoBehaviour<TutorialMain>.Instance.GetCurrentTutorial_Key();
			if (string.IsNullOrEmpty(currentTutorial_Key) && ShouldShowEnemyTapTutorial())
			{
				SingletonMonoBehaviour<TutorialMain>.Instance.TutorialStartIfNeeded("Tutorial_TapEnemy");
			}
		}
	}

	private void AnimateTransition(GameObject target, bool entering, bool forward)
	{
		GluiProcess_MenuTransition component = mActivePageUI.GetComponent<GluiProcess_MenuTransition>();
		if (!(component != null))
		{
			return;
		}
		if (forward)
		{
			if (entering)
			{
				component.ProcessStart(GluiStatePhase.Init);
			}
			else
			{
				component.ProcessStart(GluiStatePhase.Exit);
			}
		}
		else if (entering)
		{
			component.ProcessStartReversed(GluiStatePhase.Init);
		}
		else
		{
			component.ProcessStartReversed(GluiStatePhase.Exit);
		}
	}

	private void DeleteObjectInQueue()
	{
		if (mQueuedForDeletion != null)
		{
			Object.DestroyImmediate(mQueuedForDeletion);
			mQueuedForDeletion = null;
		}
	}

	private void OnCharacterTouched(Character c)
	{
		if (mPagesInfo[mActivePageIndex].allowEnemyInfo)
		{
			SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance.Save("ENEMYSHOWROOM_SELECTION", c);
			ShowEnemyInfo(true);
		}
	}

	public void ShowEnemyInfo(bool show)
	{
		if (show)
		{
			if (mEnemyInfoPanel == null)
			{
				mEnemyInfoPanel = Object.Instantiate(Resources.Load("UI/Prefabs/SelectSuite/PopUp_EnemyInfo") as GameObject);
				mEnemyInfoPanel.transform.parent = base.gameObject.transform;
				mEnemyInfoPanel.transform.localPosition = Vector3.zero;
			}
			else
			{
				mEnemyInfoPanel.SetActive(true);
			}
		}
		else if (mEnemyInfoPanel != null)
		{
			mEnemyInfoPanel.SetActive(false);
		}
	}
}
