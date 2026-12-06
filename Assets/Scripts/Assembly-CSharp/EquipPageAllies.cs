using System;
using System.Collections.Generic;
using UnityEngine;

public class EquipPageAllies : EquipPage, UIHandlerComponent
{
	private object[] mDataSet;

	private GluiBouncyScrollList mScrollListRef;

	private List<Transform> mSlotTransformsRef = new List<Transform>();

	private ListToSlotDragManager mListSlotManager;

	private bool mAlliesSelectionRequired;

	public EquipPageAllies(GameObject uiParent)
	{
		if (WeakGlobalInstance<EnemiesShowCase>.Instance != null)
		{
			WeakGlobalInstance<EnemiesShowCase>.Instance.highlight = false;
		}
		mScrollListRef = uiParent.FindChildComponent<GluiBouncyScrollList>("ScrollList_Allies_Available");
		HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance.ResolveSchemaForLoadout(Singleton<Profile>.Instance.heroID);
		AcquireSlotTransforms(uiParent, (heroSchema == null) ? 1 : heroSchema.allySlots);
		mDataSet = uiParent.FindChildComponent<EquipListController>("ScrollList_Allies_Available").data;
		mListSlotManager = new ListToSlotDragManager(mSlotTransformsRef, mScrollListRef, mDataSet);
		mListSlotManager.onCheckAvailability = CheckIfAvailable;
		mListSlotManager.onDuplicateSelection = TryToggleSelectedHelperForm;
		Load();
		Singleton<Profile>.Instance.ForceOnboardingStage("OnboardingStep13_AllySelect");
		mListSlotManager.AutoSave = Save;
	}

	public void Update(bool updateExpensiveVisuals)
	{
		mListSlotManager.Update(updateExpensiveVisuals);
	}

	public bool OnUIEvent(string eventID)
	{
		if (mListSlotManager.OnUIEvent(eventID))
		{
			TryShowHelperFormToggleHint(eventID);
			return true;
		}
		return false;
	}

	public void OnPause(bool pause)
	{
	}

	public void Save()
	{
		List<int> selection = mListSlotManager.selection;
		List<string> list = new List<string>(selection.Count);
		foreach (int item in selection)
		{
			list.Add(((HelperSchema)mDataSet[item]).id);
		}
		Singleton<Profile>.Instance.SetSelectedHelpers(list);
	}

	public void Load()
	{
		List<string> list;
		if (Singleton<Profile>.Instance.inDailyChallenge)
		{
			list = Singleton<Profile>.Instance.dailyChallengeHelpers;
			mAlliesSelectionRequired = true;
		}
		else if (Singleton<Profile>.Instance.readyToStartBonusWave)
		{
			if (Singleton<Profile>.Instance.bonusWaveChoiceUnlocked)
			{
				list = Singleton<Profile>.Instance.GetSelectedHelpers();
			}
			else
			{
				list = Singleton<Profile>.Instance.bonusWaveHelpers;
				mAlliesSelectionRequired = true;
			}
		}
		else if (Singleton<Profile>.Instance.wave_SinglePlayerGame == 2 && Singleton<Profile>.Instance.GetWaveLevel(2) == 1 && !Singleton<Profile>.Instance.inMultiplayerWave && !ModeAvailabilityRules.IsZombieSinglePlayerContext())
		{
			list = new List<string>(new string[1] { "Farmer" });
			mAlliesSelectionRequired = true;
		}
		else
		{
			list = Singleton<Profile>.Instance.GetSelectedHelpers();
		}
		List<int> list2 = new List<int>(list.Count);
		foreach (string item in list)
		{
			for (int i = 0; i < mDataSet.Length; i++)
			{
				if (string.Compare(((HelperSchema)mDataSet[i]).id, item, true) != 0 || (!mAlliesSelectionRequired && !CheckIfAvailable(i)))
				{
					continue;
				}
				bool flag = false;
				foreach (int item2 in list2)
				{
					if (item2 == i)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list2.Add(i);
				}
				break;
			}
		}
		for (int num = list2.Count - 1; num >= 0; num--)
		{
			int num2 = list2[num];
			if (num2 < 0 || num2 >= mDataSet.Length)
			{
				list2.RemoveAt(num);
			}
			else
			{
				string id = ((HelperSchema)mDataSet[num2]).id;
				for (int j = 0; j < num; j++)
				{
					int num3 = list2[j];
					if (num3 >= 0 && num3 < mDataSet.Length && string.Compare(((HelperSchema)mDataSet[num3]).id, id, true) == 0)
					{
						list2.RemoveAt(num);
						break;
					}
				}
			}
		}
		mListSlotManager.selection = list2;
		mListSlotManager.selectionRequired = mAlliesSelectionRequired;
	}

	private void AcquireSlotTransforms(GameObject uiParent, int numSlots)
	{
		GameObject parent = uiParent.FindChild(string.Format("Selected_Allies_{0}", numSlots));
		for (int i = 1; i <= numSlots; i++)
		{
			string id = string.Format("Locator_{0:D2}", i);
			mSlotTransformsRef.Add(parent.FindChild(id).transform);
		}
	}

	private bool CheckIfAvailable(int index)
	{
		HelperSchema helperSchema = (HelperSchema)mDataSet[index];
		string text = ((!(helperSchema.requiredHero == null)) ? helperSchema.requiredHero.Key.ToString() : string.Empty);
		if (Singleton<Profile>.Instance.readyToStartBonusWave)
		{
			return true;
		}
		return !helperSchema.Locked && (ModeAvailabilityRules.IsMultiplayerContext() || string.IsNullOrEmpty(text) || string.Equals(text, Singleton<Profile>.Instance.heroID, StringComparison.OrdinalIgnoreCase));
	}

	private bool TryToggleSelectedHelperForm(int index)
	{
		if (index < 0 || index >= mDataSet.Length)
		{
			return false;
		}
		HelperSchema helperSchema = mDataSet[index] as HelperSchema;
		if (helperSchema == null || !helperSchema.SelectNextVisualForm())
		{
			return false;
		}
		WeakGlobalMonoBehavior<EquipMenuImpl>.Instance.commonInfoDisplay = helperSchema;
		return true;
	}

	private void TryShowHelperFormToggleHint(string eventID)
	{
		if (Singleton<Profile>.Instance.inDailyChallenge || Singleton<Profile>.Instance.readyToStartBonusWave || ModeAvailabilityRules.IsMultiplayerContext() || string.IsNullOrEmpty(eventID) || eventID.Length <= "LISTITEM:".Length || eventID.Substring(0, "LISTITEM:".Length) != "LISTITEM:")
		{
			return;
		}
		int num = int.Parse(eventID.Substring("LISTITEM:".Length));
		if (num < 0 || num >= mDataSet.Length)
		{
			return;
		}
		HelperSchema helperSchema = mDataSet[num] as HelperSchema;
		if (helperSchema != null && helperSchema.HasUnlockedVisualForms() && !Singleton<Profile>.Instance.GetDisplayedHelperFormToggleHint(helperSchema.id))
		{
			Singleton<Profile>.Instance.SetDisplayedHelperFormToggleHint(helperSchema.id, true);
			string tag = "This ally has unlocked a new swappable form.\n\nTap this ally again in the list to switch between available forms.\n\nIts stats remain based on the real upgrade level.";
			GluiPersistentDataCache instance = SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance;
			instance.Save("TEXT_POPUP_GENERIC", tag);
			instance.Save("TEXT_POPUP_GENERIC_BTN", "MenuFixedStrings.ok");
			if (ModeAvailabilityRules.IsZombieSinglePlayerContext())
			{
				instance.Save("GENERIC_POPUP_ZOMBIE_SWAP_HINT_THEME", true);
			}
			else
			{
				instance.Remove("GENERIC_POPUP_ZOMBIE_SWAP_HINT_THEME");
			}
			GluiActionSender.SendGluiAction("ALERT_BLOCK_INPUT", WeakGlobalMonoBehavior<EquipMenuImpl>.Instance.gameObject, null);
		}
	}
}
