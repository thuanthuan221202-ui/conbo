using System;
using System.Collections.Generic;
using UnityEngine;

public class BuffIconClient
{
	private class Entry
	{
		public string iconFile;

		public int priority;

		public float killTimer;

		public int serialNumber;

		public bool asEffect = true;
	}

	private const float kHeroBuffIconScale = 1.2f;

	private const string kSpeedIconFile = "Assets/Game/Resources/FX/SpeedIcon.prefab";

	private const string kNightOfTheDeadIconFile = "Assets/Game/Resources/FX/BuffNightOfDeadIcon.prefab";

	private const float kNightOfTheDeadIconScale = 0.025f;

	private List<Entry> mEntries = new List<Entry>();

	private TypedWeakReference<CharacterModelController> mTarget;

	private TypedWeakReference<Character> mOwner;

	private string mActiveIcon = string.Empty;

	private GameObject mActiveGO;

	private int mNextSerialNumber;

	public BuffIconClient(Character owner, CharacterModelController mc)
	{
		mOwner = new TypedWeakReference<Character>(owner);
		mTarget = new TypedWeakReference<CharacterModelController>(mc);
	}

	public void Update()
	{
		bool flag = false;
		for (int num = mEntries.Count - 1; num >= 0; num--)
		{
			Entry entry = mEntries[num];
			if (entry.killTimer > 0f)
			{
				entry.killTimer -= Time.deltaTime;
				if (entry.killTimer <= 0f)
				{
					Hide(entry.iconFile, false);
					flag = true;
				}
			}
		}
		if (flag)
		{
			RefreshVisibleIcon();
		}
	}

	public void Clear()
	{
		mEntries.Clear();
		RefreshVisibleIcon();
	}

	public void Hide(string iconFile)
	{
		Hide(iconFile, true);
	}

	public void Show(string iconFile)
	{
		Show(iconFile, 0f, 0);
	}

	public void Show(string iconFile, float killTimer)
	{
		Show(iconFile, killTimer, 0);
	}

	public void Show(string iconFile, float killTimer, int priority)
	{
		foreach (Entry mEntry in mEntries)
		{
			if (mEntry.iconFile == iconFile)
			{
				mEntry.killTimer = killTimer;
				mEntry.priority = priority;
				RefreshVisibleIcon();
				return;
			}
		}
		Entry entry = new Entry();
		entry.iconFile = iconFile;
		entry.killTimer = killTimer;
		entry.priority = priority;
		entry.serialNumber = mNextSerialNumber++;
		mEntries.Add(entry);
		RefreshVisibleIcon();
	}

	private void RefreshVisibleIcon()
	{
		if (mEntries.Count == 0)
		{
			KillActiveIcon();
			return;
		}
		mEntries.Sort((Entry a, Entry b) =>
		{
			int num = b.priority.CompareTo(a.priority);
			return (num == 0) ? b.serialNumber.CompareTo(a.serialNumber) : num;
		});
		Entry entry = mEntries[0];
		if (entry.iconFile != mActiveIcon)
		{
			SetActiveIcon(entry);
		}
	}

	private void SetActiveIcon(Entry e)
	{
		KillActiveIcon();
		mActiveIcon = e.iconFile;
		if (!object.ReferenceEquals(mTarget.ptr, null))
		{
			if (string.Equals(mActiveIcon, "Assets/Game/Resources/FX/BuffNightOfDeadIcon.prefab", StringComparison.OrdinalIgnoreCase))
			{
				mActiveGO = mTarget.ptr.InstantiateObjectOnJoint(WeakGlobalInstance<BuffIconManager>.Instance.GetPrefab(mActiveIcon), "buff_icon");
			}
			else if (e.asEffect)
			{
				mActiveGO = mTarget.ptr.SpawnEffectAtJoint(WeakGlobalInstance<BuffIconManager>.Instance.GetPrefab(mActiveIcon), "buff_icon", true);
			}
			else
			{
				mActiveGO = mTarget.ptr.InstantiateObjectOnJoint(WeakGlobalInstance<BuffIconManager>.Instance.GetPrefab(mActiveIcon), "buff_icon");
			}
			ApplyHeroBuffIconScale();
			ApplyNightOfTheDeadIconScale();
			ApplySpeedIconDirectionScale();
		}
	}

	private void ApplyNightOfTheDeadIconScale()
	{
		if (!(mActiveGO == null) && string.Equals(mActiveIcon, "Assets/Game/Resources/FX/BuffNightOfDeadIcon.prefab", StringComparison.OrdinalIgnoreCase))
		{
			Vector3 localScale = mActiveGO.transform.localScale * 0.025f;
			if (ShouldFlipNightOfTheDeadIconForHelper())
			{
				localScale.x = 0f - Mathf.Abs(localScale.x);
			}
			mActiveGO.transform.localScale = localScale;
		}
	}

	private bool ShouldFlipNightOfTheDeadIconForHelper()
	{
		if (object.ReferenceEquals(mOwner.ptr, null) || !(mOwner.ptr is Helper) || !ModeAvailabilityRules.IsZombieSinglePlayerContext() || mOwner.ptr.charData == null)
		{
			return false;
		}
		return LegionOnTheLooseManager.IsLegionOnTheLooseHelperId(mOwner.ptr.charData.id);
	}

	private void ApplySpeedIconDirectionScale()
	{
		if (!(mActiveGO == null) && !object.ReferenceEquals(mOwner.ptr, null) && string.Equals(mActiveIcon, "Assets/Game/Resources/FX/SpeedIcon.prefab", StringComparison.OrdinalIgnoreCase))
		{
			Vector3 localScale = mActiveGO.transform.localScale;
			float num = Mathf.Abs(localScale.x);
			if (!mOwner.ptr.LeftToRight)
			{
				num = 0f - num;
			}
			mActiveGO.transform.localScale = new Vector3(num, localScale.y, localScale.z);
		}
	}

	private void ApplyHeroBuffIconScale()
	{
		if (!(mActiveGO == null) && !object.ReferenceEquals(mOwner.ptr, null) && !(mOwner.ptr.controlledObject == null) && string.Equals(mOwner.ptr.controlledObject.name, "HeroDefense", StringComparison.OrdinalIgnoreCase))
		{
			mActiveGO.transform.localScale *= 1.2f;
		}
	}

	private void KillActiveIcon()
	{
		if (mActiveIcon != string.Empty)
		{
			mActiveIcon = string.Empty;
			UnityEngine.Object.Destroy(mActiveGO);
			mActiveGO = null;
		}
	}

	private void Hide(string iconFile, bool cleanup)
	{
		for (int num = mEntries.Count - 1; num >= 0; num--)
		{
			Entry entry = mEntries[num];
			if (entry.iconFile == iconFile)
			{
				mEntries.RemoveAt(num);
			}
		}
		if (cleanup)
		{
			RefreshVisibleIcon();
		}
	}
}
