using System;
using System.Collections.Generic;
using UnityEngine;

public class MysteryBoxImpl : MonoBehaviour, IGluiActionHandler
{
	private class OddsEntry
	{
		public string id;

		public string packId;

		public int num;

		public bool isGoldenHelper;

		public int weight;
	}

	public GluiStandardButtonContainer button;

	public GluiStandardButtonContainer closeButton;

	public GluiStandardButtonContainer buyMoreButton;

	public GluiStandardButtonContainer FacebookButton;

	public GluiText tutorialText;

	public GluiSprite presentIcon;

	public float delayBeforeSlowDown = 2f;

	public float firstSpinDelay = 0.1f;

	public float lastSpinDelay = 0.6f;

	public float spinDelaySlowingIncrement = 0.05f;

	private string soundOnPop = "UI_PrizeStart";

	public string soundOnSpin = "UI_PrizeClick";

	public string soundOnOver = "UI_Prize_Win";

	public static string BoxID;

	private const string kDefaultBoxID = "MysteryBox";

	private const string kDefaultPresentTexturePath = "UI/Textures/DynamicIcons/Consumables/Consume_MysteryBox";

	public Cost cost;

	public static Cost MysteryBoxCost;

	private static Texture2D smPresentOverrideTexture;

	private static Texture2D smDefaultPresentTexture;

	private GluiElement_ResultsLoot mContentDisplay;

	private PlayStatistics.Data.LootEntry mPrize;

	private int mPrizeIndex = -1;

	private bool mPackageOpened;

	private List<OddsEntry> mOddsTable;

	private int mGoldenHelperIndex = -1;

	private string mGoldenHelperID;

	private int mTotalUnlockedGoldenHelpers;

	private float mSpinDelay;

	private float mSpinTimer;

	private float mBeforeSlowDownTimer;

	private int mLastSpinIndex = -1;

	public static string NormalBoxIDForCurrentMode
	{
		get
		{
			return "MysteryBox";
		}
	}

	public static string ResolveBoxIDForCurrentMode(string boxID)
	{
		if (string.IsNullOrEmpty(boxID))
		{
			return NormalBoxIDForCurrentMode;
		}
		return boxID;
	}

	private static bool IsNormalBoxID(string boxID)
	{
		return string.Compare(ResolveBoxIDForCurrentMode(boxID), NormalBoxIDForCurrentMode, true) == 0;
	}

	private void Awake()
	{
		cost = MysteryBoxCost;
		MysteryBoxCost = new Cost(0, Cost.Currency.Soft, 0f);
	}

	private void OnEnable()
	{
		ApplyPresentTexture();
	}

	private void Start()
	{
		BoxID = ResolveBoxIDForCurrentMode(BoxID);
		mTotalUnlockedGoldenHelpers = Singleton<HelpersDatabase>.Instance.GetTotalGoldenHelperUnlocksAnyMode();
		mGoldenHelperID = Singleton<HelpersDatabase>.Instance.GetRandomAvailableGoldenHelperAnyMode();
		mOddsTable = GetRandomTable();
		mPrize = RandomizeContent();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["Reward"] = mPrize.id;
		dictionary["PlayerLevel"] = Singleton<Profile>.Instance.playerLevel;
		dictionary["WaveNumber"] = Singleton<Profile>.Instance.wave_SinglePlayerGame;
		dictionary["MPWavesWon"] = Singleton<Profile>.Instance.mpWavesWon;
		Singleton<Analytics>.Instance.LogEvent("MysteryBox", dictionary);
		Singleton<Analytics>.Instance.KontagentEvent(mPrize.id, "MysteryBox", BoxID, Singleton<Profile>.Instance.wave_SinglePlayerGame, mPrize.num, Analytics.KParam("PlayerLevel", Singleton<Profile>.Instance.playerLevel.ToString()), Analytics.KParam("MPWavesWon", Singleton<Profile>.Instance.mpWavesWon.ToString()));
		if (closeButton != null)
		{
			closeButton.Locked = true;
			closeButton.Enabled = false;
		}
		mContentDisplay = base.gameObject.GetComponent<GluiElement_ResultsLoot>();
		if (FacebookButton != null)
		{
			FacebookButton.gameObject.SetActive(false);
		}
		if (buyMoreButton != null)
		{
			buyMoreButton.gameObject.SetActive(false);
		}
		if (tutorialText != null && !WeakGlobalMonoBehavior<ResultsMenuImpl>.Exists)
		{
			tutorialText.gameObject.SetActive(false);
		}
		ApplyPresentTexture();
	}

	private void ApplyPresentTexture()
	{
		if (presentIcon != null)
		{
			Texture2D presentTexture = GetPresentTexture();
			if (presentTexture != null)
			{
				presentIcon.Texture = presentTexture;
			}
		}
	}

	private void Update()
	{
		if (mSpinDelay != 0f)
		{
			UpdateSpinning();
		}
	}

	public bool HandleAction(string action, GameObject sender, object data)
	{
		switch (action)
		{
		case "BUTTON_GIFT_TOUCHED":
			if (data is bool)
			{
				OnGiftTouched((bool)data);
			}
			else
			{
				OnGiftTouched();
			}
			return true;
		case "BUY_MORE_MYSTERY_BOX":
			if (WeakGlobalMonoBehavior<ResultsMenuImpl>.Exists)
			{
				List<StoreData.Item> list = new List<StoreData.Item>();
				StoreAvailability.GetMysteryBox(list);
				GluiActionSender.SendGluiAction("POPUP_CONFIRMPURCHASE", base.gameObject, list[0]);
			}
			else
			{
				GluiActionSender.SendGluiAction("POPUP_POP", base.gameObject, null);
			}
			return true;
		case "FACEBOOK_SHARE_PRIZE":
		{
			HelperSchema anyMode = Singleton<HelpersDatabase>.Instance.GetAnyMode(mPrize.id);
			string empty = string.Empty;
			string description = string.Empty;
			if (anyMode != null)
			{
				empty = StringUtils.GetStringFromStringRef("LocalizedText", anyMode.displayName);
				description = string.Format(StringUtils.GetStringFromStringRef("LocalizedStrings", "FacebookMysteryBoxGoldenMessage"), empty);
			}
			SingletonSpawningMonoBehaviour<ApplicationUtilities>.Instance.AndroidFacebookFeed(StringUtils.GetStringFromStringRef("LocalizedStrings", "FacebookMysteryBoxTitle"), description, FacebookButton.gameObject, string.Empty, string.Empty);
			return true;
		}
		default:
			return false;
		}
	}

	private void onFeedPost(string postId)
	{
		if (!string.IsNullOrEmpty(postId))
		{
			FacebookButton.gameObject.SetActive(false);
		}
	}

	public static void SetOverrideTexture(Texture2D texture)
	{
		smPresentOverrideTexture = texture;
	}

	public static Texture2D GetOverrideTexture()
	{
		return smPresentOverrideTexture;
	}

	public static Texture2D GetPresentTexture()
	{
		if (IsNormalBoxID(BoxID))
		{
			smPresentOverrideTexture = null;
		}
		if (smPresentOverrideTexture != null)
		{
			return smPresentOverrideTexture;
		}
		if (smDefaultPresentTexture == null)
		{
			SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource("UI/Textures/DynamicIcons/Consumables/Consume_MysteryBox", 1);
			if (cachedResource != null)
			{
				smDefaultPresentTexture = cachedResource.Resource as Texture2D;
			}
		}
		return smDefaultPresentTexture;
	}

	private void OnGiftTouched(bool playPopSound = true)
	{
		if (!mPackageOpened)
		{
			mPackageOpened = true;
			if (playPopSound)
			{
				PlayPopSound();
			}
			if (button != null)
			{
				button.Selected = true;
				button.Enabled = false;
			}
			if (tutorialText != null)
			{
				tutorialText.gameObject.SetActive(false);
			}
			mSpinDelay = firstSpinDelay;
			mSpinTimer = 0f;
			ShowSpinningRandomContent();
		}
	}

	private void OnSpinDone()
	{
		mSpinDelay = 0f;
		mContentDisplay.adaptor.SetData(mPrize);
		PlayOverSound();
		CashInContent();
		Singleton<Profile>.Instance.SetMysteryBoxPurchased(true);
		Singleton<Profile>.Instance.Save();
		if (closeButton != null)
		{
			closeButton.Locked = false;
			closeButton.Enabled = true;
		}
		if (buyMoreButton != null)
		{
			buyMoreButton.gameObject.SetActive(true);
		}
	}

	private void CashInContent()
	{
		if (mPrize == null)
		{
			return;
		}
		if (mPrize.id == "dealpack")
		{
			StoreAvailability.CashInDealPackFromString(mPrize.packId, GetDealPackCashInQuantity(mPrize));
		}
		else
		{
			CashIn.From(mPrize.id, mPrize.num, "Mystery Box");
		}
		cost.Spend();
		cost.gwalletSpend(cost, "DEBIT_IN_APP_PURCHASE", "Mystery Box");
		if (FacebookButton != null)
		{
			CashIn.ItemType type = CashIn.GetType(mPrize.id);
			if (type == CashIn.ItemType.GoldenHelper)
			{
				FacebookButton.gameObject.SetActive(true);
			}
		}
	}

	private int GetDealPackCashInQuantity(PlayStatistics.Data.LootEntry prize)
	{
		if (prize == null || prize.num <= 1 || DealPackHasEmbeddedQuantity(prize.packId))
		{
			return 1;
		}
		return prize.num;
	}

	private bool DealPackHasEmbeddedQuantity(string packId)
	{
		if (string.IsNullOrEmpty(packId))
		{
			return false;
		}
		DataBundleRecordKey dataBundleRecordKey = new DataBundleRecordKey("DealPacks", packId);
		DealPackSchema dealPackSchema = DataBundleRuntime.Instance.InitializeRecord<DealPackSchema>(dataBundleRecordKey);
		if (dealPackSchema == null || string.IsNullOrEmpty(dealPackSchema.items))
		{
			return false;
		}
		string[] array = dealPackSchema.items.Split(',');
		string[] array2 = array;
		string[] array3 = array2;
		foreach (string text in array3)
		{
			string text2 = text.Trim();
			int num = text2.LastIndexOf('.');
			int result;
			if (num >= 0 && int.TryParse(text2.Substring(num + 1), out result) && result > 1)
			{
				return true;
			}
		}
		return false;
	}

	private void PlayPopSound()
	{
		GluiSoundSender.SendGluiSound(soundOnPop, base.gameObject);
	}

	private void PlaySpinSound()
	{
		GluiSoundSender.SendGluiSound(soundOnSpin, base.gameObject);
	}

	private void PlayOverSound()
	{
		GluiSoundSender.SendGluiSound(soundOnOver, base.gameObject);
	}

	private void ShowSpinningRandomContent()
	{
		mContentDisplay.adaptor.SetData(GetSpinningRandomContent());
		PlaySpinSound();
	}

	private void UpdateSpinning()
	{
		if (mBeforeSlowDownTimer < delayBeforeSlowDown)
		{
			mBeforeSlowDownTimer += Time.deltaTime;
		}
		mSpinTimer += Time.deltaTime;
		if (mSpinTimer < mSpinDelay)
		{
			return;
		}
		if (mSpinDelay >= lastSpinDelay)
		{
			OnSpinDone();
			return;
		}
		mSpinTimer -= mSpinDelay;
		if (mBeforeSlowDownTimer >= delayBeforeSlowDown)
		{
			mSpinDelay += spinDelaySlowingIncrement;
		}
		ShowSpinningRandomContent();
	}

	private bool IsSameOddsPrize(OddsEntry a, OddsEntry b)
	{
		if (a == null || b == null)
		{
			return false;
		}
		if (string.Compare(a.id, b.id, StringComparison.OrdinalIgnoreCase) != 0)
		{
			return false;
		}
		if (string.Compare(a.packId, b.packId, StringComparison.OrdinalIgnoreCase) != 0)
		{
			return false;
		}
		if (a.num != b.num)
		{
			return false;
		}
		return true;
	}

	private PlayStatistics.Data.LootEntry GetSpinningRandomContent()
	{
		int num = -1;
		string text = null;
		if (IsNormalBoxID(BoxID) && smPresentOverrideTexture != null)
		{
			smPresentOverrideTexture = null;
		}
		if (smPresentOverrideTexture == null && mLastSpinIndex != mGoldenHelperIndex && UnityEngine.Random.Range(0, 100) < 25)
		{
			num = mGoldenHelperIndex;
			text = Singleton<HelpersDatabase>.Instance.GetRandomAvailableGoldenHelperAnyMode();
		}
		if (string.IsNullOrEmpty(text))
		{
			bool flag;
			do
			{
				num = UnityEngine.Random.Range(0, mOddsTable.Count);
				flag = true;
				if (IsSameOddsPrize(mOddsTable[num], mOddsTable[mPrizeIndex]))
				{
					flag = false;
				}
				else if (mLastSpinIndex >= 0 && IsSameOddsPrize(mOddsTable[num], mOddsTable[mLastSpinIndex]))
				{
					flag = false;
				}
			}
			while (!flag);
		}
		mLastSpinIndex = num;
		OddsEntry oddsEntry;
		if (num == mGoldenHelperIndex)
		{
			oddsEntry = new OddsEntry();
			oddsEntry.id = text;
			oddsEntry.num = 1;
		}
		else
		{
			oddsEntry = mOddsTable[num];
		}
		PlayStatistics.Data.LootEntry lootEntry = new PlayStatistics.Data.LootEntry();
		lootEntry.id = oddsEntry.id;
		lootEntry.num = oddsEntry.num;
		lootEntry.packId = oddsEntry.packId;
		if (string.IsNullOrEmpty(lootEntry.id))
		{
			return GetSpinningRandomContent();
		}
		return lootEntry;
	}

	private PlayStatistics.Data.LootEntry RandomizeContent()
	{
		if (!Singleton<Profile>.Instance.GetMysteryBoxPurchased() && (!WeakGlobalInstance<MultipleMysteryBoxContents>.Exists || !WeakGlobalInstance<MultipleMysteryBoxContents>.Instance.initialReviveGiven))
		{
			BoxID = ResolveBoxIDForCurrentMode(BoxID);
			TextDBSchema[] data = DataBundleUtils.InitializeRecords<TextDBSchema>(BoxID);
			string text = data.GetString("firstTime");
			if (!string.IsNullOrEmpty(text))
			{
				if (WeakGlobalInstance<MultipleMysteryBoxContents>.Exists)
				{
					WeakGlobalInstance<MultipleMysteryBoxContents>.Instance.initialReviveGiven = true;
				}
				OddsEntry oddsEntry = ParseOddsEntry(text, string.Empty);
				mPrizeIndex = mOddsTable.Count;
				mOddsTable.Add(oddsEntry);
				PlayStatistics.Data.LootEntry lootEntry = new PlayStatistics.Data.LootEntry();
				lootEntry.id = oddsEntry.id;
				lootEntry.num = oddsEntry.num;
				lootEntry.packId = oddsEntry.packId;
				return lootEntry;
			}
		}
		int totalWeight = GetTotalWeight(mOddsTable);
		for (int i = 0; i < 20; i++)
		{
			int num = UnityEngine.Random.Range(0, totalWeight - 1);
			mPrizeIndex = 0;
			foreach (OddsEntry item in mOddsTable)
			{
				num -= item.weight;
				if (num < 0)
				{
					PlayStatistics.Data.LootEntry lootEntry2 = new PlayStatistics.Data.LootEntry();
					lootEntry2.id = item.id;
					lootEntry2.num = item.num;
					lootEntry2.packId = item.packId;
					if (lootEntry2.id.Contains("Golden") && WeakGlobalInstance<MultipleMysteryBoxContents>.Exists)
					{
						if (WeakGlobalInstance<MultipleMysteryBoxContents>.Instance.ContainsHelper(lootEntry2.id))
						{
							continue;
						}
						WeakGlobalInstance<MultipleMysteryBoxContents>.Instance.RegisterGoldenHelper(lootEntry2.id);
					}
					return lootEntry2;
				}
				mPrizeIndex++;
			}
		}
		throw new Exception("Could not find a valid MysteryBox prize.");
	}

	private OddsEntry ParseOddsEntry(string key, string weight)
	{
		if (key.Length > 0 && key[0] == '+')
		{
			string[] array = key.Substring(1).Trim().Split(' ');
			if (array.Length >= 2)
			{
				OddsEntry oddsEntry = new OddsEntry();
				oddsEntry.id = array[1];
				if (oddsEntry.id == "dealpack" && array.Length >= 3)
				{
					oddsEntry.packId = array[2];
				}
				else if (oddsEntry.id != "goldenhelper")
				{
					for (int i = 2; i < array.Length; i++)
					{
						oddsEntry.id += ".";
						oddsEntry.id += array[i];
					}
				}
				if (int.TryParse(array[0], out oddsEntry.num) && oddsEntry.num > 0)
				{
					if (int.TryParse(weight, out oddsEntry.weight) && oddsEntry.weight > 0 && oddsEntry.id.Equals("goldenhelper", StringComparison.OrdinalIgnoreCase))
					{
						int result;
						if (!string.IsNullOrEmpty(mGoldenHelperID) && mGoldenHelperIndex == -1 && int.TryParse(array[2], out result) && mTotalUnlockedGoldenHelpers <= result)
						{
							oddsEntry.id = mGoldenHelperID;
							oddsEntry.isGoldenHelper = true;
							return oddsEntry;
						}
						return null;
					}
					return oddsEntry;
				}
			}
		}
		return null;
	}

	private List<OddsEntry> GetRandomTable()
	{
		List<OddsEntry> list = new List<OddsEntry>();
		TextDBSchema[] array = DataBundleUtils.InitializeRecords<TextDBSchema>(BoxID = ResolveBoxIDForCurrentMode(BoxID));
		TextDBSchema[] array2 = array;
		TextDBSchema[] array3 = array2;
		foreach (TextDBSchema textDBSchema in array3)
		{
			OddsEntry oddsEntry = ParseOddsEntry(textDBSchema.key, textDBSchema.value);
			if (oddsEntry != null)
			{
				list.Add(oddsEntry);
				if (oddsEntry.isGoldenHelper)
				{
					mGoldenHelperIndex = list.Count - 1;
				}
			}
		}
		return list;
	}

	private int GetTotalWeight(List<OddsEntry> lst)
	{
		int num = 0;
		foreach (OddsEntry item in lst)
		{
			num += item.weight;
		}
		return num;
	}
}
