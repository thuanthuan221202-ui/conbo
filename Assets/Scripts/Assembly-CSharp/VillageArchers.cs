using System;
using System.Collections.Generic;
using UnityEngine;

public class VillageArchers
{
	private const float kTimeFireRate = 2.5f;

	private const float kTimerTriggerDamages = 3.2f;

	private const int kNumArchers = 2;

	private string[] mArcherCharacterRecordName = new string[2];

	private string[] mArrowType = new string[2];

	private GameObject[] mRangedWeaponPrefab = new GameObject[2];

	private float[] mRange = new float[2];

	private float[] mDamage = new float[2];

	private float[] mAttackSpeed = new float[2];

	private List<TowerArcher> mArcherList = new List<TowerArcher>();

	private int mArcherLevel;

	private int mOwnerId;

	public VillageArchers()
	{
		if (ModeAvailabilityRules.IsZombieSinglePlayerContext())
		{
			mArcherLevel = ((WeakGlobalInstance<WaveManager>.Instance != null) ? WeakGlobalInstance<WaveManager>.Instance.villageArchersLevel : 0);
			mOwnerId = 1;
		}
		else
		{
			mArcherLevel = Singleton<Profile>.Instance.archerLevel;
			if ((Singleton<Profile>.Instance.inVSMultiplayerWave && Singleton<PlayModesManager>.Instance.Attacking) || CustomWaveConfig.IsCustomReverseActive)
			{
				if (Singleton<Profile>.Instance.MultiplayerData != null && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout != null)
				{
					mArcherLevel = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.archerLevel;
				}
			}
			mOwnerId = (((Singleton<Profile>.Instance.inVSMultiplayerWave && Singleton<PlayModesManager>.Instance.Attacking) || CustomWaveConfig.IsCustomReverseActive) ? 1 : 0);
		}
		if (mArcherLevel == 0)
		{
			return;
		}
		GetVillageArcherStats();
		for (int i = 0; i < 2; i++)
		{
			if (!string.IsNullOrEmpty(mArcherCharacterRecordName[i]))
			{
				mArcherList.Add(new TowerArcher(mArcherCharacterRecordName[i], WeakGlobalMonoBehavior<InGameImpl>.Instance.villageArcher[i].position, mRangedWeaponPrefab[i], mArrowType[i], mDamage[i], mRange[i], mAttackSpeed[i], mOwnerId));
			}
		}
	}

	public void Update()
	{
		if (mArcherLevel == 0)
		{
			return;
		}
		foreach (TowerArcher mArcher in mArcherList)
		{
			mArcher.Update();
		}
	}

	public void UnloadData()
	{
		if (mArcherList == null)
		{
			return;
		}
		foreach (TowerArcher mArcher in mArcherList)
		{
			mArcher.UnloadData();
		}
	}

	private void GetVillageArcherStats()
	{
		DataBundleRecordHandle<VillageArcherSchema> dataBundleRecordHandle = new DataBundleRecordHandle<VillageArcherSchema>("VillageArchers", mArcherLevel.ToString());
		dataBundleRecordHandle.Load(null);
		VillageArcherSchema data = dataBundleRecordHandle.Data;
		mRange[0] = data.bowRange_1;
		mRange[1] = data.bowRange_2;
		mDamage[0] = data.bowDamage_1;
		mDamage[1] = data.bowDamage_2;
		mAttackSpeed[0] = data.attackFrequency_1;
		mAttackSpeed[1] = data.attackFrequency_2;
		mArcherCharacterRecordName[0] = ResolveVillageArcherCharacterRecord(data.character_1);
		mArcherCharacterRecordName[1] = ResolveVillageArcherCharacterRecord(data.character_2);
		mRangedWeaponPrefab[0] = data.rangedWeaponPrefab_1;
		mRangedWeaponPrefab[1] = data.rangedWeaponPrefab_2;
		mArrowType[0] = DataBundleRuntime.RecordKey(data.projectile_1);
		mArrowType[1] = DataBundleRuntime.RecordKey(data.projectile_2);
	}

	private string ResolveVillageArcherCharacterRecord(DataBundleRecordKey characterRecord)
	{
		if (DataBundleRecordKey.IsNullOrEmpty(characterRecord) || !ShouldUsePlatinumVillageArchers())
		{
			return characterRecord;
		}
		string villageArcherHelperId = GetVillageArcherHelperId(characterRecord);
		if (string.IsNullOrEmpty(villageArcherHelperId) || GetVillageArcherHelperLevel(villageArcherHelperId) < Helper.kPlatinumLevel)
		{
			return characterRecord;
		}
		string text = characterRecord.ToString() + "_Platinum";
		DataBundleRecordHandle<CharacterSchema> dataBundleRecordHandle = new DataBundleRecordHandle<CharacterSchema>(text);
		if (dataBundleRecordHandle.Data != null)
		{
			return text;
		}
		return characterRecord;
	}

	private int GetVillageArcherHelperLevel(string helperId)
	{
		if (((Singleton<Profile>.Instance.inVSMultiplayerWave && Singleton<PlayModesManager>.Instance.Attacking) || CustomWaveConfig.IsCustomReverseActive) && Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null)
		{
			return Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout.GetHelperLevel(helperId);
		}
		return Singleton<Profile>.Instance.GetHelperLevel(helperId);
	}

	private static bool ShouldUsePlatinumVillageArchers()
	{
		if (!Singleton<Profile>.Exists)
		{
			return false;
		}
		if (Singleton<Profile>.Instance.inMultiplayerWave || Singleton<Profile>.Instance.inDailyChallenge)
		{
			return true;
		}
		if (!Singleton<PlayModesManager>.Exists)
		{
			return false;
		}
		return string.Equals(Singleton<PlayModesManager>.Instance.selectedMode, "classic", StringComparison.OrdinalIgnoreCase);
	}

	private static string GetVillageArcherHelperId(DataBundleRecordKey characterRecord)
	{
		if (DataBundleRecordKey.IsNullOrEmpty(characterRecord) || !Singleton<HelpersDatabase>.Exists)
		{
			return null;
		}
		string b = characterRecord.ToString();
		HelperSchema[] allHelpers = Singleton<HelpersDatabase>.Instance.AllHelpers;
		if (allHelpers == null)
		{
			return null;
		}
		HelperSchema[] array = allHelpers;
		HelperSchema[] array2 = array;
		foreach (HelperSchema helperSchema in array2)
		{
			if (helperSchema != null && !DataBundleRecordKey.IsNullOrEmpty(helperSchema.resources) && string.Equals(helperSchema.resources.ToString(), b, StringComparison.OrdinalIgnoreCase))
			{
				return helperSchema.id;
			}
		}
		return null;
	}
}
