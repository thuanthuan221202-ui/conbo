using System.Collections.Generic;
using UnityEngine;

public class EquipPageGates : EquipPage, UIHandlerComponent
{
	private object[] mDataSet;

	private GluiBouncyScrollList mScrollListRef;

	private List<Transform> mSlotTransformsRef = new List<Transform>();

	private ListToSlotDragManager mListSlotManager;

	public EquipPageGates(GameObject uiParent)
	{
		if (WeakGlobalInstance<EnemiesShowCase>.Instance != null)
		{
			WeakGlobalInstance<EnemiesShowCase>.Instance.highlight = false;
		}
		SetTitle(uiParent);
		mScrollListRef = uiParent.FindChildComponent<GluiBouncyScrollList>("ScrollList_Charms_Available");
		EquipListController equipListController = uiParent.FindChildComponent<EquipListController>("ScrollList_Charms_Available");
		equipListController.dataType = EquipListController.DataType.Gates;
		AcquireSlotTransforms(uiParent, 1);
		mDataSet = equipListController.data;
		mListSlotManager = new ListToSlotDragManager(mSlotTransformsRef, mScrollListRef, mDataSet);
		mListSlotManager.onCheckAvailability = CheckIfAvailable;
		mListSlotManager.AutoSave = Save;
		Load();
	}

	public void Update(bool updateExpensiveVisuals)
	{
		mListSlotManager.Update(updateExpensiveVisuals);
	}

	public bool OnUIEvent(string eventID)
	{
		if (mListSlotManager.OnUIEvent(eventID))
		{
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
		if (selection.Count == 1)
		{
			MultiplayerGateChoice multiplayerGateChoice = mDataSet[selection[0]] as MultiplayerGateChoice;
			if (multiplayerGateChoice != null)
			{
				Singleton<Profile>.Instance.SelectedDefendZombieGate = multiplayerGateChoice.useZombieGate && Singleton<Profile>.Instance.zombieModeUnlocked;
			}
		}
	}

	public void Load()
	{
		int num = (Singleton<Profile>.Instance.SelectedDefendZombieGate ? 1 : 0);
		List<int> list = new List<int>(1);
		list.Add(num);
		mListSlotManager.selection = list;
		if (WeakGlobalMonoBehavior<EquipMenuImpl>.Instance != null && num >= 0 && num < mDataSet.Length)
		{
			WeakGlobalMonoBehavior<EquipMenuImpl>.Instance.commonInfoDisplay = mDataSet[num];
		}
	}

	private void SetTitle(GameObject uiParent)
	{
		GluiText gluiText = uiParent.FindChildComponent<GluiText>("Text_Title");
		if (gluiText != null)
		{
			gluiText.Localize = false;
			gluiText.TaggedStringReference = string.Empty;
			gluiText.Text = "SELECT YOUR GATE";
		}
	}

	private void AcquireSlotTransforms(GameObject uiParent, int numSlots)
	{
		GameObject parent = uiParent.FindChild(string.Format("Selected_Charms_{0}", numSlots));
		for (int i = 1; i <= numSlots; i++)
		{
			string id = string.Format("Locator_{0:D2}", i);
			mSlotTransformsRef.Add(parent.FindChild(id).transform);
		}
	}

	private bool CheckIfAvailable(int index)
	{
		return index >= 0 && index < mDataSet.Length && mDataSet[index] is MultiplayerGateChoice;
	}
}
