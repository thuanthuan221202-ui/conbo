using System.Collections.Generic;
using UnityEngine;

public class EquipPageHeroes : EquipPage, UIHandlerComponent
{
	private class Card
	{
		private GameObject mSlot;

		private GluiStandardButtonContainer mButton;

		private string mID = string.Empty;

		private HeroSchema mData;

		public string id
		{
			get
			{
				return mID;
			}
		}

		public HeroSchema data
		{
			get
			{
				return mData;
			}
		}

		public GameObject gameObject
		{
			get
			{
				return mSlot;
			}
		}

		public Card(Transform uiSlot, int index, string heroCmd, string infoCmd)
		{
			mSlot = Object.Instantiate(ResourceCache.GetCachedResource("UI/Prefabs/SelectSuite/Card_Item_Available", 1).Resource) as GameObject;
			mSlot.transform.parent = uiSlot;
			mSlot.transform.localPosition = Vector3.zero;
			mSlot.transform.localScale = new Vector3(1f, 1f, 1f);
			mSlot.transform.localRotation = Quaternion.identity;
			mButton = mSlot.FindChildComponent<GluiStandardButtonContainer>("Button_Item");
			mSlot.FindChild("SwapText_Leadership").SetActive(false);
			mSlot.FindChild("Text_Qty").SetActive(false);
			WeakGlobalMonoBehavior<EquipMenuImpl>.Instance.RegisterOnReleaseEvent(mButton, heroCmd + index);
		}

		public void DrawData(HeroSchema data)
		{
			mData = data;
			mID = data.id;
			mSlot.GetComponent<GluiElement_Equip_Ally>().adaptor.SetData(data);
		}
	}

	private const string kHeroCmd = "HERO:";

	private const string kHeroInfoCmd = "HEROINFO:";

	private static readonly string[] kMultiplayerHeroOrder = new string[6] { "HeroBalanced", "HeroZombie", "HeroAttack", "HeroDefense", "HeroLeadership", "HeroAbility" };

	private List<Transform> mLocatorsList = new List<Transform>();

	private List<Card> mCards = new List<Card>();

	private Transform mHeroModelLocator;

	private Hero mHeroModel;

	private int mSelectedHero = -1;

	private int mRequiredSelection = -1;

	public EquipPageHeroes(GameObject uiParent)
	{
		if (WeakGlobalInstance<EnemiesShowCase>.Instance != null)
		{
			WeakGlobalInstance<EnemiesShowCase>.Instance.highlight = false;
		}
		int num = 1;
		while (true)
		{
			string id = string.Format("Locator_Slot{0:D2}", num);
			GameObject gameObject = uiParent.FindChild(id);
			if (gameObject == null)
			{
				break;
			}
			mLocatorsList.Add(gameObject.transform);
			num++;
		}
		mHeroModelLocator = uiParent.FindChild("Locator_ModelHero").transform;
		if (ShouldUseRightToLeftHeroPreview())
		{
			GameObject gameObject2 = uiParent.FindChild("Locator_ModelHero_Right");
			if ((bool)gameObject2)
			{
				mHeroModelLocator = gameObject2.transform;
			}
		}
		int num2 = FindNumberOfHeroes();
		EnsureHeroLocatorCount(num2);
		while (num2 < mLocatorsList.Count)
		{
			mLocatorsList.RemoveAt(mLocatorsList.Count - 1);
			if (num2 < mLocatorsList.Count)
			{
				mLocatorsList.RemoveAt(0);
			}
		}
		PositionHeroLocators();
		int num3 = 0;
		foreach (Transform mLocators in mLocatorsList)
		{
			mCards.Add(new Card(mLocators, num3, "HERO:", "HEROINFO:"));
			num3++;
		}
		SetupHeroesList();
		WaveSchema waveData = WaveManager.GetWaveData(Singleton<Profile>.Instance.waveToPlay, Singleton<Profile>.Instance.waveTypeToPlay);
		if (Singleton<Profile>.Instance.inDailyChallenge)
		{
			mRequiredSelection = FindIndexFromID(Singleton<Profile>.Instance.dailyChallengeHeroSchema.id);
			if (mRequiredSelection < 0 && mCards.Count > 0)
			{
				mRequiredSelection = 0;
			}
			SelectHero(mRequiredSelection, false);
		}
		else if (Singleton<Profile>.Instance.readyToStartBonusWave)
		{
			int num4 = FindIndexFromID(Singleton<Profile>.Instance.bonusWaveHeroID);
			if (num4 < 0 && mCards.Count > 0)
			{
				num4 = 0;
			}
			SelectHero(num4, false);
		}
		else if (waveData.recommendedHeroIsRequired && !Singleton<Profile>.Instance.inMultiplayerWave && !Singleton<Profile>.Instance.ChangingDefenseLoadout && !ModeAvailabilityRules.IsZombieSinglePlayerContext())
		{
			mRequiredSelection = FindIndexFromID(waveData.recommendedHero.Key);
			if (mRequiredSelection < 0 && mCards.Count > 0)
			{
				mRequiredSelection = 0;
			}
			SelectHero(mRequiredSelection, false);
			if (mRequiredSelection >= 0 && mRequiredSelection < mCards.Count)
			{
				Singleton<Profile>.Instance.heroID = mCards[mRequiredSelection].id;
			}
		}
		else
		{
			int num5 = FindIndexFromID(Singleton<Profile>.Instance.heroID);
			if (num5 < 0 && mCards.Count > 0)
			{
				num5 = 0;
			}
			SelectHero(num5, false);
		}
		Singleton<Profile>.Instance.ForceOnboardingStage("OnboardingStep12_HeroSelect");
	}

	public void Update(bool updateExpensiveVisuals)
	{
	}

	public bool OnUIEvent(string eventID)
	{
		if (eventID.Length > "HERO:".Length && eventID.Substring(0, "HERO:".Length) == "HERO:")
		{
			HandleHeroPressed(int.Parse(eventID.Substring("HERO:".Length)));
			return true;
		}
		return false;
	}

	private void EnsureHeroLocatorCount(int heroCount)
	{
		if (heroCount > mLocatorsList.Count && mLocatorsList.Count != 0)
		{
			Transform parent = mLocatorsList[0].parent;
			while (mLocatorsList.Count < heroCount)
			{
				GameObject gameObject = new GameObject(string.Format("Locator_Slot{0:D2}", mLocatorsList.Count + 1));
				gameObject.layer = mLocatorsList[0].gameObject.layer;
				gameObject.transform.parent = parent;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localScale = Vector3.one;
				gameObject.transform.localRotation = Quaternion.identity;
				mLocatorsList.Add(gameObject.transform);
			}
		}
	}

	private void PositionHeroLocators()
	{
		if (mLocatorsList.Count > 1)
		{
			float num = 1120f;
			float num2 = Mathf.Min(280f, num / (float)(mLocatorsList.Count - 1));
			float num3 = (0f - num2) * (float)(mLocatorsList.Count - 1) * 0.5f;
			for (int i = 0; i < mLocatorsList.Count; i++)
			{
				Vector3 localPosition = mLocatorsList[i].localPosition;
				localPosition.x = num3 + num2 * (float)i;
				mLocatorsList[i].localPosition = localPosition;
			}
		}
	}

	public void OnPause(bool pause)
	{
	}

	public void Save()
	{
		if (mHeroModel != null)
		{
			mHeroModel.Destroy();
		}
	}

	private int FindNumberOfHeroes()
	{
		int count = GetDisplayedHeroes().Count;
		if (count == 0 && ModeAvailabilityRules.IsZombieSinglePlayerContext())
		{
			HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance.ResolveSchemaForLoadout(ModeAvailabilityRules.GetPrimaryZombieHeroId());
			if (heroSchema != null)
			{
				return 1;
			}
		}
		return count;
	}

	private void SetupHeroesList()
	{
		int num = 0;
		foreach (HeroSchema displayedHero in GetDisplayedHeroes())
		{
			if (num < mCards.Count)
			{
				Card card = mCards[num++];
				card.DrawData(displayedHero);
			}
		}
		if (num == 0 && mCards.Count > 0 && ModeAvailabilityRules.IsZombieSinglePlayerContext())
		{
			HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance.ResolveSchemaForLoadout(ModeAvailabilityRules.GetPrimaryZombieHeroId());
			if (heroSchema != null)
			{
				mCards[0].DrawData(heroSchema);
			}
		}
	}

	private List<HeroSchema> GetDisplayedHeroes()
	{
		List<HeroSchema> list = new List<HeroSchema>();
		if (Singleton<Profile>.Instance.readyToStartBonusWave)
		{
			AddDisplayedHero(list, Singleton<Profile>.Instance.bonusWaveHeroID);
			return list;
		}
		if (ModeAvailabilityRules.IsMultiplayerContext())
		{
			string[] array = kMultiplayerHeroOrder;
			foreach (string heroId in array)
			{
				AddDisplayedHero(list, heroId);
			}
			if (CustomWaveConfig.IsCustomWaveActive)
			{
				AddDisplayedHero(list, BossRoomActor.HeroId);
				AddDisplayedHero(list, BossRoomActor.RogueId);
			}
			return list;
		}
		foreach (HeroSchema allHeroSchema in Singleton<HeroesDatabase>.Instance.AllHeroSchemas)
		{
			if (ShouldDisplayHero(allHeroSchema))
			{
				list.Add(allHeroSchema);
			}
		}
		return list;
	}

	private void AddDisplayedHero(List<HeroSchema> heroes, string heroId)
	{
		HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance[heroId];
		if (ShouldDisplayHero(heroSchema))
		{
			heroes.Add(heroSchema);
		}
	}

	private bool ShouldDisplayHero(HeroSchema heroSchema)
	{
		return heroSchema != null && Singleton<HeroesDatabase>.Instance.IsHeroSelectableForCurrentMode(heroSchema);
	}

	private void HandleHeroPressed(int index)
	{
		if (index != mSelectedHero || !TryToggleSelectedHeroArmorMaterial(index))
		{
			SelectHero(index, true);
		}
	}

	private void SelectHero(int index, bool updateLoadout)
	{
		if (index >= 0 && index < mCards.Count && (mRequiredSelection == -1 || index == mRequiredSelection || (mCards[index].data.overrideRequirements && !Singleton<Profile>.Instance.inDailyChallenge && !Singleton<Profile>.Instance.readyToStartBonusWave)) && (!mCards[index].data.Locked || Singleton<Profile>.Instance.inDailyChallenge || Singleton<Profile>.Instance.readyToStartBonusWave) && index != mSelectedHero)
		{
			mSelectedHero = index;
			Card card = mCards[index];
			WeakGlobalMonoBehavior<EquipMenuImpl>.Instance.commonInfoDisplay = card.data;
			Singleton<Profile>.Instance.heroID = card.id;
			RebuildHeroModel();
			TryShowArmorMaterialHint(card.data);
			if (Singleton<Profile>.Instance.ChangingDefenseLoadout && updateLoadout)
			{
				List<string> selectedDefendHelpers = Singleton<Profile>.Instance.GetSelectedDefendHelpers();
				List<string> selectedDefendAbilities = Singleton<Profile>.Instance.GetSelectedDefendAbilities();
				Singleton<Profile>.Instance.SetSelectedDefendHelpers(selectedDefendHelpers);
				Singleton<Profile>.Instance.SetSelectedDefendAbilities(selectedDefendAbilities);
				Singleton<Profile>.Instance.MultiplayerData.LocalPlayerLoadout.UpdateLocalProfile();
			}
		}
	}

	private bool TryToggleSelectedHeroArmorMaterial(int index)
	{
		if (index < 0 || index >= mCards.Count || !CanToggleHeroArmorMaterial(mCards[index].data))
		{
			return false;
		}
		HeroSchema data = mCards[index].data;
		Singleton<Profile>.Instance.SetHeroUseOriginalArmorMaterial(data.id, !Singleton<Profile>.Instance.GetHeroUseOriginalArmorMaterial(data.id));
		mCards[index].DrawData(data);
		WeakGlobalMonoBehavior<EquipMenuImpl>.Instance.commonInfoDisplay = mCards[index].data;
		RebuildHeroModel();
		return true;
	}

	private bool CanToggleHeroArmorMaterial(HeroSchema heroSchema)
	{
		return heroSchema != null && Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Armor") > 0;
	}

	private void TryShowArmorMaterialHint(HeroSchema heroSchema)
	{
		if (!Singleton<Profile>.Instance.inDailyChallenge && !ModeAvailabilityRules.IsMultiplayerContext() && CanToggleHeroArmorMaterial(heroSchema) && !Singleton<Profile>.Instance.DisplayedArmorLookToggleHint)
		{
			Singleton<Profile>.Instance.DisplayedArmorLookToggleHint = true;
			GluiPersistentDataCache instance = SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance;
			instance.Save("TEXT_POPUP_GENERIC", "Armor look unlocked.\n\nTap the selected hero again anytime to switch between GOLD and ORIGINAL armor looks.");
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

	private void RebuildHeroModel()
	{
		if (mHeroModel != null)
		{
			Object.Destroy(mHeroModel.controlledObject);
		}
		mHeroModel = new Hero(mHeroModelLocator, 0);
		mHeroModel.rootObject.transform.parent = mHeroModelLocator;
		mHeroModel.rootObject.transform.localPosition = Vector3.zero;
		ObjectUtils.SetLayerRecursively(mHeroModel.rootObject, LayerMask.NameToLayer("GLUI"));
		mHeroModel.rootObject.transform.localScale = new Vector3(1f, 1f, 1f);
		mHeroModel.rootObject.transform.localRotation = Quaternion.identity;
		if (ShouldUseRightToLeftHeroPreview())
		{
			mHeroModel.rootObject.transform.localRotation = Quaternion.AngleAxis(180f, Vector3.up);
		}
		ApplyZombieHeroShowcaseScale();
		if (mHeroModel != null && mHeroModel.rootObject != null && Singleton<Profile>.Instance.ChangingDefenseLoadout && ModeAvailabilityRules.IsZombieModeContext() && !ModeAvailabilityRules.IsZombieExclusiveHeroId(Singleton<Profile>.Instance.heroID))
		{
			Vector3 localScale = mHeroModel.rootObject.transform.localScale;
			localScale.x = 0f - Mathf.Abs(localScale.x);
			mHeroModel.rootObject.transform.localScale = localScale;
		}
	}

	private void ApplyZombieHeroShowcaseScale()
	{
		if (mHeroModel != null && !(mHeroModel.rootObject == null) && ModeAvailabilityRules.IsZombieExclusiveHeroId(Singleton<Profile>.Instance.heroID))
		{
			mHeroModel.SetMirroredSkeleton(false);
			if (Singleton<Profile>.Instance.ChangingDefenseLoadout)
			{
				Vector3 localScale = mHeroModel.rootObject.transform.localScale;
				localScale.x = 0f - Mathf.Abs(localScale.x);
				mHeroModel.rootObject.transform.localScale = localScale;
			}
			else if (!ShouldUseRightToLeftHeroPreview())
			{
				Vector3 localScale2 = mHeroModel.rootObject.transform.localScale;
				localScale2.x = 0f - Mathf.Abs(localScale2.x);
				mHeroModel.rootObject.transform.localScale = localScale2;
			}
		}
	}

	private bool ShouldUseRightToLeftHeroPreview()
	{
		if (Singleton<Profile>.Instance.ChangingDefenseLoadout)
		{
			return false;
		}
		if (Singleton<Profile>.Instance.inVSMultiplayerWave && Singleton<PlayModesManager>.Instance.Attacking)
		{
			return true;
		}
		return ModeAvailabilityRules.IsZombieSinglePlayerContext();
	}

	private int FindIndexFromID(string id)
	{
		int num = 0;
		foreach (Card mCard in mCards)
		{
			if (mCard.id == id)
			{
				return num;
			}
			num++;
		}
		return -1;
	}
}
