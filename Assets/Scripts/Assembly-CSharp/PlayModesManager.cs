using System;
using System.Collections.Generic;

public class PlayModesManager : Singleton<PlayModesManager>
{
	public enum GameDirection
	{
		LeftToRight = 0,
		RightToLeft = 1
	}

	private string mModeID;

	private PlayModeSchema[] mData;

	private PlayModeSchema mSelectedModeData;

	private List<KeyValuePair<string, string>> mPathSubstitutions = new List<KeyValuePair<string, string>>();

	private GameDirection mGameDirection;

	private bool mSynchronizingMode;

	public static string UdamanTableName
	{
		get
		{
			return "PlayModes";
		}
	}

	public string selectedMode
	{
		get
		{
			EnsureModeMatchesProfile();
			return mModeID;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				value = "classic";
			}
			if (!(mModeID == value))
			{
				mModeID = value;
				ReloadData();
				RefreshModeSensitiveData();
				Singleton<Profile>.Instance.PostLoadSyncing();
			}
		}
	}

	public PlayModeSchema selectedModeData
	{
		get
		{
			EnsureModeMatchesProfile();
			return mSelectedModeData;
		}
	}

	public PlayModeSchema[] allModes
	{
		get
		{
			return mData;
		}
	}

	public string revivePotionID
	{
		get
		{
			return mSelectedModeData.revivePotion.Key;
		}
	}

	public GameDirection gameDirection
	{
		get
		{
			return mGameDirection;
		}
	}

	public bool Attacking { get; set; }

	public string helpersTableName
	{
		get
		{
			if (mSelectedModeData == null || string.IsNullOrEmpty(mSelectedModeData.helpersTable))
			{
				return "Helpers";
			}
			return mSelectedModeData.helpersTable;
		}
	}

	public string enemiesTableName
	{
		get
		{
			if (mSelectedModeData == null || string.IsNullOrEmpty(mSelectedModeData.enemiesTable))
			{
				return "Enemies";
			}
			return mSelectedModeData.enemiesTable;
		}
	}

	public PlayModesManager()
	{
		mModeID = "classic";
		ReloadData();
	}

	public PlayModeSchema GetModeData(string id)
	{
		if (mData == null) return null;
		for (int i = 0; i < mData.Length; i++)
		{
			if (mData[i] != null && mData[i].id.Key == id) return mData[i];
		}
		return null;
	}

	public string ApplyPathSubstitutions(string path)
	{
		foreach (KeyValuePair<string, string> mPathSubstitution in mPathSubstitutions)
		{
			if (path.Contains(mPathSubstitution.Key))
			{
				return path.Replace(mPathSubstitution.Key, mPathSubstitution.Value);
			}
		}
		return path;
	}

	private void ReloadData()
	{
		if (DataBundleRuntime.Instance != null && DataBundleRuntime.Instance.Initialized)
		{
			mData = DataBundleUtils.InitializeRecords<PlayModeSchema>(UdamanTableName);
			PlayModeSchema[] array = mData;
			foreach (PlayModeSchema playModeSchema in array)
			{
				playModeSchema.Initialize(UdamanTableName);
			}
			mSelectedModeData = GetModeData(mModeID);
			if (mSelectedModeData == null)
			{
				mSelectedModeData = mData[0];
			}
			InitPathSubstitutions();
			DetermineGameDirection();
		}
	}

	private void InitPathSubstitutions()
	{
		mPathSubstitutions.Clear();
	}

	public void DetermineGameDirection()
	{
		if (CustomWaveConfig.IsCustomReverseActive || (Singleton<Profile>.Instance.inVSMultiplayerWave && Attacking))
		{
			mGameDirection = GameDirection.RightToLeft;
		}
		else if (string.Equals(mModeID, "zombie", StringComparison.OrdinalIgnoreCase))
		{
			mGameDirection = GameDirection.RightToLeft;
		}
		else
		{
			mGameDirection = (mSelectedModeData.rightToLeft ? GameDirection.RightToLeft : GameDirection.LeftToRight);
		}
	}

	private void EnsureModeMatchesProfile()
	{
		if (mSynchronizingMode || !Singleton<Profile>.Exists)
		{
			return;
		}
		string text = ResolveModeForCurrentProfile();
		if (mModeID == text)
		{
			return;
		}
		mSynchronizingMode = true;
		try
		{
			mModeID = text;
			ReloadData();
			RefreshModeSensitiveData();
			Singleton<Profile>.Instance.PostLoadSyncing();
		}
		finally
		{
			mSynchronizingMode = false;
		}
	}

	private string ResolveModeForCurrentProfile()
	{
		switch (Singleton<Profile>.Instance.waveTypeToPlay)
		{
		case WaveManager.WaveType.Wave_Multiplayer:
		{
			MultiplayerWaveData multiplayerGameSessionData = Singleton<Profile>.Instance.MultiplayerData.MultiplayerGameSessionData;
			if (multiplayerGameSessionData != null && !string.IsNullOrEmpty(multiplayerGameSessionData.playMode))
			{
				return multiplayerGameSessionData.playMode;
			}
			return "multiplayer";
		}
		case WaveManager.WaveType.Wave_DailyChallenge:
			return "challenge";
		default:
			return ResolveSinglePlayerMode();
		}
	}

	private string ResolveSinglePlayerMode()
	{
		string singlePlayerMode = Singleton<Profile>.Instance.singlePlayerMode;
		if (!string.IsNullOrEmpty(singlePlayerMode) && GetModeData(singlePlayerMode) != null)
		{
			return singlePlayerMode;
		}
		return "classic";
	}

	private void RefreshModeSensitiveData()
	{
		WaveManager.ResetPreparedWaveCache();
		if (Singleton<HelpersDatabase>.Exists)
		{
			Singleton<HelpersDatabase>.Instance.ResetCachedData();
		}
		if (Singleton<EnemiesDatabase>.Exists)
		{
			Singleton<EnemiesDatabase>.Instance.ResetCachedData();
		}
	}
}
