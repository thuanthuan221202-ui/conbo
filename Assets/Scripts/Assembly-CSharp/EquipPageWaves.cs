using System.Collections.Generic;
using UnityEngine;

public class EquipPageWaves : EquipPage, UIHandlerComponent
{
	private static readonly Color kZombieWaveSelectRoyalBlue = new Color(65f / 255f, 105f / 255f, 225f / 255f, 1f);

	private const float kTimeBeforeCharacterReload = 0.75f;

	private const float kTimePushedBeforeChange = 1f;

	private const float kStartingWaveTicksPerSecond = 10f;

	private float mWaveTicksPerSecond;

	private float mTimePushed;

	private float mTimePressed;

	private int mSelectedWave = -1;

	private bool mBonusWave;

	private bool mBonusWaveSelectionEnabled;

	private float mTimeSinceChange;

	private GluiStandardButtonContainer mButtonDec;

	private GluiStandardButtonContainer mButtonInc;

	private GluiStandardButtonContainer mButtonDec_10;

	private GluiStandardButtonContainer mButtonInc_10;

	private GluiText mTimesCompleted;

	private GluiText mLabel;

	private Color mDefaultTimesCompletedColor;

	private GluiWidget[] mWaveButtonBases = new GluiWidget[0];

	private Color[] mDefaultWaveButtonBaseColors = new Color[0];

	private GluiButtonTintAction[] mWaveButtonBaseTintActions = new GluiButtonTintAction[0];

	private Color[] mDefaultWaveButtonBaseTintColors = new Color[0];

	public EquipPageWaves(GameObject uiParent)
	{
		if (WeakGlobalInstance<EnemiesShowCase>.Instance != null)
		{
			WeakGlobalInstance<EnemiesShowCase>.Instance.highlight = true;
		}
		mButtonDec = uiParent.FindChildComponent<GluiStandardButtonContainer>("Button_WaveDown");
		mButtonInc = uiParent.FindChildComponent<GluiStandardButtonContainer>("Button_WaveUp");
		mButtonDec_10 = uiParent.FindChildComponent<GluiStandardButtonContainer>("Button_WaveDown_10");
		mButtonInc_10 = uiParent.FindChildComponent<GluiStandardButtonContainer>("Button_WaveUp_10");
		mBonusWave = !Singleton<Profile>.Instance.inDailyChallenge && Singleton<Profile>.Instance.readyToStartBonusWave;
		mBonusWaveSelectionEnabled = mBonusWave && Singleton<Profile>.Instance.bonusWaveChoiceUnlocked;
		mLabel = ((Singleton<Profile>.Instance.inDailyChallenge || mBonusWave) ? uiParent.FindChildComponent<GluiText>("SwapText_Title") : uiParent.FindChildComponent<GluiText>("SwapText_Digit"));
		if (mLabel == null)
		{
			mLabel = uiParent.FindChildComponent<GluiText>("SwapText_Digit");
		}
		if (mBonusWave)
		{
			GluiText gluiText = uiParent.FindChildComponent<GluiText>("Text_Title");
			if (gluiText != null)
			{
				gluiText.Text = "SELECT A BONUS WAVE";
			}
		}
		mTimesCompleted = uiParent.FindChildComponent<GluiText>("Text_TimesCompleted");
		CacheDefaultTextColors();
		CacheDefaultWaveButtonBaseColors();
		ApplyZombieWaveSelectColors();
		if (CustomWaveConfig.IsCustomWaveActive)
		{
			mSelectedWave = Singleton<Profile>.Instance.waveToPlay;
			if (mButtonDec != null) mButtonDec.gameObject.SetActive(false);
			if (mButtonInc != null) mButtonInc.gameObject.SetActive(false);
			if (mButtonDec_10 != null) mButtonDec_10.gameObject.SetActive(false);
			if (mButtonInc_10 != null) mButtonInc_10.gameObject.SetActive(false);
			if (mTimesCompleted != null)
			{
				mTimesCompleted.Enabled = false;
				mTimesCompleted.Visible = false;
			}
			if (mLabel != null)
			{
				mLabel.Enabled = false;
				mLabel.Visible = false;
			}
			CustomWaveMenuOverlay.Open();
			return;
		}
		SelectWave(mBonusWave ? Singleton<Profile>.Instance.bonusWaveToBeat : Singleton<Profile>.Instance.waveToPlay);
		SetDefaultHero(true);
		RefreshButtonStates();
		ReloadEnemyShowcase();
		Singleton<Profile>.Instance.ForceOnboardingStage("OnboardingStep11_Wave2Select");
	}

	private void CacheDefaultTextColors()
	{
		if (mTimesCompleted != null)
		{
			mDefaultTimesCompletedColor = mTimesCompleted.Color;
		}
	}

	private void CacheDefaultWaveButtonBaseColors()
	{
		List<GluiWidget> list = new List<GluiWidget>();
		List<Color> list2 = new List<Color>();
		List<GluiButtonTintAction> list3 = new List<GluiButtonTintAction>();
		List<Color> list4 = new List<Color>();
		GluiStandardButtonContainer[] array = new GluiStandardButtonContainer[4] { mButtonDec, mButtonInc, mButtonDec_10, mButtonInc_10 };
		GluiStandardButtonContainer[] array2 = array;
		foreach (GluiStandardButtonContainer gluiStandardButtonContainer in array2)
		{
			if (gluiStandardButtonContainer == null)
			{
				continue;
			}
			GluiWidget gluiWidget = gluiStandardButtonContainer.gameObject.FindChildComponent<GluiWidget>("Art_Base");
			if (gluiWidget != null)
			{
				list.Add(gluiWidget);
				list2.Add(gluiWidget.Color);
			}
			GluiButtonTintAction[] components = gluiStandardButtonContainer.gameObject.GetComponents<GluiButtonTintAction>();
			GluiButtonTintAction[] array3 = components;
			foreach (GluiButtonTintAction gluiButtonTintAction in array3)
			{
				if (gluiButtonTintAction != null && gluiButtonTintAction.Target != null && gluiButtonTintAction.Target.name == "Art_Base")
				{
					list3.Add(gluiButtonTintAction);
					list4.Add(gluiButtonTintAction.TintColor);
				}
			}
		}
		mWaveButtonBases = list.ToArray();
		mDefaultWaveButtonBaseColors = list2.ToArray();
		mWaveButtonBaseTintActions = list3.ToArray();
		mDefaultWaveButtonBaseTintColors = list4.ToArray();
	}

	private void ApplyZombieWaveSelectColors()
	{
		bool flag = ModeAvailabilityRules.IsZombieSinglePlayerContext();
		if (mTimesCompleted != null)
		{
			mTimesCompleted.Color = (flag ? kZombieWaveSelectRoyalBlue : mDefaultTimesCompletedColor);
		}
		ApplyZombieWaveButtonBaseColors(flag);
	}

	private void ApplyZombieWaveButtonBaseColors(bool useZombieColor)
	{
		for (int i = 0; i < mWaveButtonBases.Length; i++)
		{
			if (mWaveButtonBases[i] != null && i < mDefaultWaveButtonBaseColors.Length)
			{
				mWaveButtonBases[i].Color = (useZombieColor ? kZombieWaveSelectRoyalBlue : mDefaultWaveButtonBaseColors[i]);
			}
		}
		for (int j = 0; j < mWaveButtonBaseTintActions.Length; j++)
		{
			if (mWaveButtonBaseTintActions[j] != null && j < mDefaultWaveButtonBaseTintColors.Length)
			{
				mWaveButtonBaseTintActions[j].TintColor = (useZombieColor ? kZombieWaveSelectRoyalBlue : mDefaultWaveButtonBaseTintColors[j]);
			}
		}
	}

	private void CheckForWaveChange(int minChange)
	{
		float num = mTimeSinceChange * mWaveTicksPerSecond;
		if (num >= 1f)
		{
			int num2 = mSelectedWave - Singleton<Profile>.Instance.wave_SinglePlayerGame;
			if (num2 > 0 && num2 < minChange)
			{
				num = minChange;
			}
			int amount = (int)num;
			IncWave(amount);
			mTimeSinceChange = 0.001f;
		}
		else if (num <= -1f)
		{
			int num3 = mSelectedWave - Singleton<Profile>.Instance.wave_SinglePlayerGame;
			if (num3 < 0 && num3 > -minChange)
			{
				num = minChange;
			}
			int num4 = (int)num;
			DecWave(-num4);
			mTimeSinceChange = 0.001f;
		}
		else if ((float)minChange != 0f)
		{
			if (mWaveTicksPerSecond > 0f)
			{
				IncWave(minChange);
				mTimeSinceChange = 0.001f;
			}
			else if (mWaveTicksPerSecond < 0f)
			{
				DecWave(minChange);
				mTimeSinceChange = 0f;
			}
		}
	}

	public void Update(bool updateExpensiveVisuals)
	{
		if (CustomWaveConfig.IsCustomWaveActive)
		{
			return;
		}
		if (mBonusWave)
		{
			return;
		}
		if (mTimePushed > 0f)
		{
			mTimePushed += Time.deltaTime;
			if (mTimePushed >= 1f && mTimeSinceChange >= 0f)
			{
				mTimeSinceChange += Time.deltaTime;
				CheckForWaveChange(0);
			}
		}
		else
		{
			mTimePushed = Mathf.Max(mTimePushed - Time.deltaTime, -10f);
			if (mTimePushed < -0.75f && Singleton<Profile>.Instance.waveTypeToPlay == WaveManager.WaveType.Wave_SinglePlayer && Singleton<Profile>.Instance.wave_SinglePlayerGame != mSelectedWave)
			{
				Singleton<Profile>.Instance.wave_SinglePlayerGame = mSelectedWave;
				WeakGlobalInstance<EnemiesShowCase>.Instance.Reload(WaveManager.WaveType.Wave_SinglePlayer, Singleton<Profile>.Instance.wave_SinglePlayerGame);
			}
		}
	}

	private void StartPush(float waveIncModifier)
	{
		if (!mBonusWave)
		{
			mWaveTicksPerSecond = waveIncModifier;
			mTimePushed = 0.001f;
			WeakGlobalInstance<EnemiesShowCase>.Instance.Clear();
			SetDefaultHero(false);
		}
	}

	private void StartRelease(int minChange)
	{
		if (!mBonusWave)
		{
			CheckForWaveChange(minChange);
			mWaveTicksPerSecond = 0f;
			mTimePushed = -0.001f;
		}
	}

	public bool OnUIEvent(string eventID)
	{
		if (mBonusWave && mBonusWaveSelectionEnabled)
		{
			switch (eventID)
			{
			case "BUTTON_WAVE_INC":
				IncWave(1);
				break;
			case "BUTTON_WAVE_DEC":
				DecWave(1);
				break;
			case "BUTTON_WAVE_INC_10":
				IncWave(10);
				break;
			case "BUTTON_WAVE_DEC_10":
				DecWave(10);
				break;
			}
			return false;
		}
		switch (eventID)
		{
		case "BUTTON_WAVE_INC_PRESSED":
			StartPush(10f);
			break;
		case "BUTTON_WAVE_DEC_PRESSED":
			StartPush(-10f);
			break;
		case "BUTTON_WAVE_INC_10_PRESSED":
			StartPush(100f);
			break;
		case "BUTTON_WAVE_DEC_10_PRESSED":
			StartPush(-100f);
			break;
		case "BUTTON_WAVE_INC":
			StartRelease(1);
			break;
		case "BUTTON_WAVE_DEC":
			StartRelease(1);
			break;
		case "BUTTON_WAVE_INC_10":
			StartRelease(10);
			break;
		case "BUTTON_WAVE_DEC_10":
			StartRelease(10);
			break;
		}
		return false;
	}

	public void OnPause(bool pause)
	{
	}

	public void Save()
	{
	}

	private void SelectWave(int newWave)
	{
		if (newWave != mSelectedWave)
		{
			int num = (mBonusWave ? Mathf.Max(1, Singleton<Profile>.Instance.bonusWaveCount) : Singleton<Profile>.Instance.highestUnlockedWave);
			if (newWave < 1)
			{
				newWave = num;
			}
			else if (newWave > num)
			{
				newWave = 1;
			}
			mSelectedWave = newWave;
			if (mBonusWave)
			{
				Singleton<Profile>.Instance.bonusWaveToBeat = mSelectedWave;
				mLabel.Text = (mBonusWaveSelectionEnabled ? mSelectedWave.ToString() : "BONUS WAVE");
				SetDefaultHero(true);
				ReloadEnemyShowcase();
			}
			else if (Singleton<Profile>.Instance.inDailyChallenge)
			{
				mLabel.Text = StringUtils.GetStringFromStringRef(Singleton<Profile>.Instance.dailyChallengeProceduralWaveSchema.waveDisplayName);
			}
			else
			{
				mLabel.Text = mSelectedWave.ToString();
			}
			if (mTimesCompleted != null)
			{
				mTimesCompleted.Text = string.Format(StringUtils.GetStringFromStringRef("MenuFixedStrings.Menu_MPCollectionTally"), Mathf.Max(0, Singleton<Profile>.Instance.GetWaveLevel(mSelectedWave) - 1));
			}
			ApplyZombieWaveSelectColors();
		}
	}

	private void SetDefaultHero(bool onlyIfForced)
	{
		WaveSchema waveSchema = (mBonusWave ? WaveManager.GetWaveData(Singleton<Profile>.Instance.bonusWaveToBeat, WaveManager.WaveType.Wave_Bonus) : WaveManager.GetWaveData(Singleton<Profile>.Instance.waveToPlay, Singleton<Profile>.Instance.waveTypeToPlay));
		if (!onlyIfForced || (onlyIfForced && waveSchema.recommendedHeroIsRequired))
		{
			Singleton<Profile>.Instance.heroID = waveSchema.recommendedHero.InitializeRecord<HeroSchema>().id;
		}
	}

	private void IncWave(int amount)
	{
		if (!mButtonInc.Locked)
		{
			SelectWave(mSelectedWave + amount);
		}
	}

	private void DecWave(int amount)
	{
		if (!mButtonDec.Locked)
		{
			SelectWave(mSelectedWave - amount);
		}
	}

	private void RefreshButtonStates()
	{
		if (mBonusWave)
		{
			SetButtonActive(mButtonDec, mBonusWaveSelectionEnabled);
			SetButtonActive(mButtonInc, mBonusWaveSelectionEnabled);
			SetButtonActive(mButtonDec_10, false);
			SetButtonActive(mButtonInc_10, false);
			if (mBonusWaveSelectionEnabled)
			{
				mButtonDec.Locked = false;
				mButtonInc.Locked = false;
			}
			if (mTimesCompleted != null)
			{
				mTimesCompleted.Enabled = false;
				mTimesCompleted.Visible = false;
			}
		}
		else if (!Singleton<Profile>.Instance.inDailyChallenge)
		{
			if (Singleton<Profile>.Instance.allNormalWavesBeaten)
			{
				mButtonDec.Locked = false;
				mButtonInc.Locked = false;
				mButtonDec_10.Locked = false;
				mButtonInc_10.Locked = false;
				mTimesCompleted.Enabled = true;
				mTimesCompleted.Visible = true;
			}
			else
			{
				mButtonDec.gameObject.SetActive(false);
				mButtonInc.gameObject.SetActive(false);
				mButtonDec_10.gameObject.SetActive(false);
				mButtonInc_10.gameObject.SetActive(false);
				mTimesCompleted.Enabled = false;
				mTimesCompleted.Visible = false;
			}
		}
	}

	private void SetButtonActive(GluiStandardButtonContainer button, bool active)
	{
		if (button != null)
		{
			button.gameObject.SetActive(active);
		}
	}

	private void ReloadEnemyShowcase()
	{
		if (WeakGlobalInstance<EnemiesShowCase>.Instance != null && mBonusWave)
		{
			WeakGlobalInstance<EnemiesShowCase>.Instance.Reload(WaveManager.WaveType.Wave_Bonus, Singleton<Profile>.Instance.bonusWaveToBeat);
		}
	}
}
