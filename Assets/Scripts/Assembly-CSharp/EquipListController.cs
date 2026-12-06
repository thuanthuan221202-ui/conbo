using System;
using System.Collections.Generic;

public class EquipListController : GluiSimpleCollectionController
{
	public enum DataType
	{
		Helpers = 0,
		Abilities = 1,
		Charms = 2,
		Gates = 3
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
		case DataType.Gates:
			mData = GetGates();
			break;
		default:
			mData = new object[0];
			break;
		}
	}

	private object[] GetHelpers()
	{
		HelperSchema[] allHelpers = Singleton<HelpersDatabase>.Instance.AllHelpers;
		List<HelperSchema> list = new List<HelperSchema>(allHelpers);
		HelperSchema[] zombieOnlyHelpers = Singleton<HelpersDatabase>.Instance.GetZombieOnlyHelpers();
		HelperSchema[] array = zombieOnlyHelpers;
		foreach (HelperSchema helperSchema in array)
		{
			if (helperSchema != null && !list.Exists((HelperSchema h) => string.Compare(h.id, helperSchema.id, true) == 0))
			{
				list.Add(helperSchema);
			}
		}
		List<HelperSchema> list2 = new List<HelperSchema>();
		HelperSchema[] array2 = list.ToArray();
		HelperSchema[] array3 = array2;
		foreach (HelperSchema helperSchema2 in array3)
		{
			if (helperSchema2 == null || string.IsNullOrEmpty(helperSchema2.id))
			{
				continue;
			}
			if (string.Equals(helperSchema2.id, "CartOfDoom", StringComparison.OrdinalIgnoreCase) ||
				string.Equals(helperSchema2.id, "DragonDamageHelper", StringComparison.OrdinalIgnoreCase) ||
				helperSchema2.id.StartsWith("Charm", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string text = ((!(helperSchema2.requiredHero == null)) ? helperSchema2.requiredHero.Key.ToString() : string.Empty);
			string heroID = Singleton<Profile>.Instance.heroID;
			bool flag = ModeAvailabilityRules.IsMultiplayerContext();
			bool readyToStartBonusWave = Singleton<Profile>.Instance.readyToStartBonusWave;
			bool flag2 = readyToStartBonusWave && string.Equals(helperSchema2.id, "Mount_Balanced", StringComparison.OrdinalIgnoreCase);
			bool flag3 = Singleton<HelpersDatabase>.Instance.IsHelperAllowedForHero(helperSchema2.id, heroID);
			if (!flag2 && flag3 && !helperSchema2.hideInEquip && Singleton<HelpersDatabase>.Instance.IsHelperAvailableForCurrentMode(helperSchema2) && ((flag && Singleton<HelpersDatabase>.Instance.IsHelperAllowedForMultiplayerHero(helperSchema2.id, heroID)) || (!flag && (readyToStartBonusWave || string.IsNullOrEmpty(text) || string.Equals(text, heroID, StringComparison.OrdinalIgnoreCase)))))
			{
				list2.Add(helperSchema2);
			}
		}
		list2.Sort((HelperSchema a, HelperSchema b) =>
		{
			bool flag4 = !Singleton<Profile>.Instance.readyToStartBonusWave && a.Locked;
			bool flag5 = !Singleton<Profile>.Instance.readyToStartBonusWave && b.Locked;
			if (flag4 != flag5) return flag4 ? 1 : -1;
			bool aMon = !string.IsNullOrEmpty(a.monsterEnemyId);
			bool bMon = !string.IsNullOrEmpty(b.monsterEnemyId);
			if (aMon != bMon) return aMon ? 1 : -1;
			if (aMon && bMon)
			{
				int c = a.resourcesCost.CompareTo(b.resourcesCost);
				return (c != 0) ? c : string.Compare(a.id, b.id, StringComparison.Ordinal);
			}
			return (a.waveToUnlock == b.waveToUnlock) ? (a.availableAtWave - b.availableAtWave) : (a.waveToUnlock - b.waveToUnlock);
		});
		mFirstToShow = 0;
		foreach (HelperSchema item in list2)
		{
			if (!Singleton<Profile>.Instance.readyToStartBonusWave && item.Locked)
			{
				mFirstToShow--;
				break;
			}
			mFirstToShow++;
		}
		if (mFirstToShow >= list2.Count || mFirstToShow < 0)
		{
			mFirstToShow = 0;
		}
		return list2.ToArray();
	}

	private object[] GetAbilities()
	{
		AbilitySchema[] abRef = Singleton<AbilitiesDatabase>.Instance.AllAbilitiesForActiveHero;
		List<AbilitySchema> list = new List<AbilitySchema>(abRef);
		if (Singleton<Profile>.Instance.readyToStartBonusWave)
		{
			list.RemoveAll((AbilitySchema ability) => ability != null && string.Equals(ability.id, "KatanaSlash", StringComparison.OrdinalIgnoreCase));
		}
		AbilitySchema[] array = list.ToArray();
		Array.Sort(array, (AbilitySchema a, AbilitySchema b) =>
		{
			bool flag = !Singleton<Profile>.Instance.readyToStartBonusWave && a.EquipLocked;
			bool flag2 = !Singleton<Profile>.Instance.readyToStartBonusWave && b.EquipLocked;
			if (flag == flag2)
			{
				if (flag)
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
			return flag ? 1 : (-1);
		});
		mFirstToShow = 0;
		AbilitySchema[] array2 = array;
		AbilitySchema[] array3 = array2;
		foreach (AbilitySchema abilitySchema in array3)
		{
			if (!Singleton<Profile>.Instance.readyToStartBonusWave && abilitySchema.EquipLocked)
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
		list.RemoveAll((CharmSchema c) => c.hideInEquipMenu);
		if (Singleton<Profile>.Exists && (Singleton<Profile>.Instance.ChangingDefenseLoadout || (Singleton<Profile>.Instance.MultiplayerData != null && Singleton<Profile>.Instance.MultiplayerData.IsMultiplayerGameSessionActive())) && !ModeAvailabilityRules.IsZombieModeContext())
		{
			list.RemoveAll((CharmSchema c) => string.Equals(c.id, "friendship", StringComparison.OrdinalIgnoreCase));
		}
		List<CharmSchema> list2 = new List<CharmSchema>();
		foreach (CharmSchema item in list)
		{
			int num = 0;
			for (Cost cost = new Cost(item.cost, 0f); num < list2.Count && new Cost(list2[num].cost, 0f).price > cost.price; num++)
			{
			}
			list2.Insert(num, item);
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

	private object[] GetGates()
	{
		mFirstToShow = (Singleton<Profile>.Instance.SelectedDefendZombieGate ? 1 : 0);
		return new object[2]
		{
			new MultiplayerGateChoice(false),
			new MultiplayerGateChoice(true)
		};
	}
}
