using System;
using UnityEngine;

public class LegionOnTheLooseManager : WeakGlobalInstance<LegionOnTheLooseManager>
{
	private struct BurstHelper
	{
		public readonly string id;

		public readonly int weight;

		public BurstHelper(string id, int weight)
		{
			this.id = id;
			this.weight = weight;
		}
	}

	private sealed class BurstState
	{
		public float currentTimer;

		public int queuedSpawns;

		public float currentDeltaTimer;

		public int burstHelperIndex;
	}

	private const int kUnlockWave = 13;

	private const int kMaxHelpers = 8;

	private const float kBurstDelay = 25f;

	private const float kBurstSpacing = 1f;

	private const int kHelpersPerBurst = 3;

	private static readonly BurstHelper[] kBurstHelpers = new BurstHelper[14]
	{
		new BurstHelper("Undead_Farmer", 100),
		new BurstHelper("Undead_Samurai", 100),
		new BurstHelper("Undead_Samurai_Spear", 100),
		new BurstHelper("Undead_Panzer", 75),
		new BurstHelper("Undead_FemaleWarrior", 100),
		new BurstHelper("Undead_Takeda", 50),
		new BurstHelper("Undead_Nobunaga", 50),
		new BurstHelper("Undead_SamuraiRifleman", 100),
		new BurstHelper("Undead_SamuraiArcherIce", 75),
		new BurstHelper("Undead_ZombieHero", 50),
		new BurstHelper("Undead_BlindSwordsmanClone", 50),
		new BurstHelper("Undead_RocketFarmer", 75),
		new BurstHelper("Undead_Swordsmith", 75),
		new BurstHelper("Undead_PriestClone", 75)
	};

	private readonly BurstState mState = new BurstState();

	private readonly int[] mBurstHelperOrder = new int[kBurstHelpers.Length];

	public LegionOnTheLooseManager()
	{
		SetUniqueInstance(this);
	}

	public static bool IsLegionOnTheLooseHelperId(string helperId)
	{
		if (string.IsNullOrEmpty(helperId))
		{
			return false;
		}
		for (int i = 0; i < kBurstHelpers.Length; i++)
		{
			if (string.Equals(helperId, kBurstHelpers[i].id, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public void Update()
	{
		if (!ShouldRun())
		{
			return;
		}
		if (mState.queuedSpawns > 0)
		{
			mState.currentDeltaTimer += Time.deltaTime;
			if (mState.currentDeltaTimer >= 1f)
			{
				mState.currentDeltaTimer--;
				SpawnQueuedHelper();
			}
		}
		else
		{
			mState.currentTimer += Time.deltaTime;
			if (mState.currentTimer >= 25f)
			{
				mState.currentTimer -= 25f;
				StartBurst();
			}
		}
	}

	private bool ShouldRun()
	{
		if (!ModeAvailabilityRules.IsZombieSinglePlayerContext() || !WeakGlobalInstance<WaveManager>.Exists)
		{
			return false;
		}
		return WeakGlobalInstance<WaveManager>.Instance.waveLevel >= 13 && Singleton<Profile>.Instance.legionOnTheLooseLevel > 0;
	}

	private void StartBurst()
	{
		mState.currentDeltaTimer = 0f;
		mState.burstHelperIndex = 0;
		mState.queuedSpawns = Mathf.Min(3, kBurstHelpers.Length);
		ShuffleBurstHelpers();
		SpawnQueuedHelper();
	}

	private void SpawnQueuedHelper()
	{
		if (mState.burstHelperIndex >= mBurstHelperOrder.Length)
		{
			mState.queuedSpawns = 0;
			return;
		}
		Spawn(kBurstHelpers[mBurstHelperOrder[mState.burstHelperIndex]].id);
		mState.burstHelperIndex++;
		mState.queuedSpawns--;
		if (mState.queuedSpawns <= 0)
		{
			mState.queuedSpawns = 0;
		}
	}

	private void ShuffleBurstHelpers()
	{
		int num = 0;
		for (int i = 0; i < mBurstHelperOrder.Length; i++)
		{
			mBurstHelperOrder[i] = i;
			num += kBurstHelpers[i].weight;
		}
		for (int j = 0; j < mState.queuedSpawns; j++)
		{
			int num2 = UnityEngine.Random.Range(0, num);
			int num3 = j;
			for (int k = j; k < mBurstHelperOrder.Length; k++)
			{
				num2 -= kBurstHelpers[mBurstHelperOrder[k]].weight;
				if (num2 < 0)
				{
					num3 = k;
					break;
				}
			}
			int num4 = mBurstHelperOrder[num3];
			mBurstHelperOrder[num3] = mBurstHelperOrder[j];
			mBurstHelperOrder[j] = num4;
			num -= kBurstHelpers[num4].weight;
		}
	}

	private bool CanSpawn()
	{
		return WeakGlobalInstance<CharactersManager>.Exists && WeakGlobalMonoBehavior<InGameImpl>.Instance != null && WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(0) != null && WeakGlobalInstance<CharactersManager>.Instance.helpersCount < 8;
	}

	private bool Spawn(string helperID)
	{
		if (!CanSpawn())
		{
			return false;
		}
		Leadership leadership = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetLeadership(0);
		if (leadership == null)
		{
			return false;
		}
		leadership.ForceSpawn(helperID);
		return true;
	}
}
