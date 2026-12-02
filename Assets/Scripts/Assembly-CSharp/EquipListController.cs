using System;
using System.Collections.Generic;

public class EquipListController : GluiSimpleCollectionController
{
	public enum DataType
	{
		Helpers = 0,
		Abilities = 1,
		Charms = 2
	}

	private int mFirstToShow;

	public DataType dataType;

	public override int initialIndexToShow
	{
		get
		{
			return mFirstToShow;
		}
	}

	public override void ReloadData(object arg)
	{
		switch (dataType)
		{
		case DataType.Helpers:
			mData = GetHelpers();
			break;
		case DataType.Abilities:
			mData = GetAbilities();
			break;
		case DataType.Charms:
			mData = GetCharms();
			break;
		default:
			mData = new object[0];
			break;
		}
	}

	private static int CompareHelper(HelperSchema a, HelperSchema b)
	{
		if (object.ReferenceEquals(a, b))
		{
			return 0;
		}
		bool aLocked = a.Locked;
		bool bLocked = b.Locked;
		if (aLocked != bLocked)
		{
			return aLocked ? 1 : -1;
		}
		bool aMon = !string.IsNullOrEmpty(a.monsterEnemyId);
		bool bMon = !string.IsNullOrEmpty(b.monsterEnemyId);
		if (aMon != bMon)
		{
			return aMon ? 1 : -1;
		}
		if (aMon && bMon)
		{
			int c = a.resourcesCost.CompareTo(b.resourcesCost);
			if (c != 0)
			{
				return c;
			}
			return string.Compare(a.id, b.id, StringComparison.Ordinal);
		}
		if (a.waveToUnlock != b.waveToUnlock)
		{
			return a.waveToUnlock.CompareTo(b.waveToUnlock);
		}
		if (a.availableAtWave != b.availableAtWave)
		{
			return a.availableAtWave.CompareTo(b.availableAtWave);
		}
		return string.Compare(a.id, b.id, StringComparison.Ordinal);
	}

	private object[] GetHelpers()
	{
		HelperSchema[] allHelpers = Singleton<HelpersDatabase>.Instance.AllHelpers;
		List<HelperSchema> list = new List<HelperSchema>();
		HelperSchema[] array = allHelpers;
		foreach (HelperSchema helperSchema in array)
		{
			string text = (helperSchema.requiredHero != null) ? helperSchema.requiredHero.Key.ToString() : string.Empty;
			if (!helperSchema.hideInEquip && (string.IsNullOrEmpty(text) || text == Singleton<Profile>.Instance.heroID))
			{
				list.Add(helperSchema);
			}
		}
		for (int i = 1; i < list.Count; i++)
		{
			HelperSchema key = list[i];
			int j = i - 1;
			while (j >= 0 && CompareHelper(list[j], key) > 0)
			{
				list[j + 1] = list[j];
				j--;
			}
			list[j + 1] = key;
		}
		mFirstToShow = 0;
		foreach (HelperSchema item in list)
		{
			if (item.Locked)
			{
				mFirstToShow--;
				break;
			}
			mFirstToShow++;
		}
		if (mFirstToShow >= list.Count || mFirstToShow < 0)
		{
			mFirstToShow = 0;
		}
		return list.ToArray();
	}

	private static int CompareAbility(AbilitySchema[] abRef, AbilitySchema a, AbilitySchema b)
	{
		if (a.EquipLocked == b.EquipLocked)
		{
			if (a.EquipLocked)
			{
				return (int)(a.levelToUnlock - b.levelToUnlock);
			}
			if (!string.IsNullOrEmpty(a.exclusiveHero) && string.IsNullOrEmpty(b.exclusiveHero))
			{
				return -1;
			}
			if (!string.IsNullOrEmpty(b.exclusiveHero) && string.IsNullOrEmpty(a.exclusiveHero))
			{
				return 1;
			}
			return Array.IndexOf(abRef, a) - Array.IndexOf(abRef, b);
		}
		return a.EquipLocked ? 1 : (-1);
	}

	private object[] GetAbilities()
	{
		AbilitySchema[] abRef = Singleton<AbilitiesDatabase>.Instance.AllAbilitiesForActiveHero;
		AbilitySchema[] array = new AbilitySchema[abRef.Length];
		Array.Copy(abRef, array, abRef.Length);
		for (int s = 1; s < array.Length; s++)
		{
			AbilitySchema key = array[s];
			int j = s - 1;
			while (j >= 0 && CompareAbility(abRef, array[j], key) > 0)
			{
				array[j + 1] = array[j];
				j--;
			}
			array[j + 1] = key;
		}
		mFirstToShow = 0;
		AbilitySchema[] array2 = array;
		foreach (AbilitySchema abilitySchema in array2)
		{
			if (abilitySchema.EquipLocked)
			{
				mFirstToShow--;
				break;
			}
			mFirstToShow++;
		}
		if (mFirstToShow >= array.Length || mFirstToShow < 0)
		{
			mFirstToShow = 0;
		}
		return array;
	}

	private object[] GetCharms()
	{
		List<CharmSchema> list = new List<CharmSchema>(Singleton<CharmsDatabase>.Instance.AllPlayerAvailableCharms);
		for (int ci = list.Count - 1; ci >= 0; ci--)
		{
			if (list[ci] == null || list[ci].hideInEquipMenu)
			{
				list.RemoveAt(ci);
			}
		}
		List<CharmSchema> list2 = new List<CharmSchema>();
		foreach (CharmSchema item in list)
		{
			int i = 0;
			for (Cost cost = new Cost(item.cost, 0f); i < list2.Count && new Cost(list2[i].cost, 0f).price > cost.price; i++)
			{
			}
			list2.Insert(i, item);
		}
		mFirstToShow = 0;
		foreach (CharmSchema item2 in list2)
		{
			if (Singleton<Profile>.Instance.GetNumCharms(item2.id) > 0)
			{
				break;
			}
			mFirstToShow++;
		}
		if (mFirstToShow >= list2.Count)
		{
			mFirstToShow = 0;
		}
		return list2.ToArray();
	}
}
