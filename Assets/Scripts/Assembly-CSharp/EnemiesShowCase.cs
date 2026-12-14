using System.Collections.Generic;
using UnityEngine;

public class EnemiesShowCase : WeakGlobalInstance<EnemiesShowCase>
{
	private class Card
	{
		public string id;

		public Enemy actor;

		public Card(string id)
		{
			this.id = id;
		}
	}

	public delegate void OnCharacterTouched(Character c);

	private const float kDistanceMinX = 1.1f;

	private const float kDistanceMaxX = 2.2f;

	private const float kAreaToSplit = 6f;

	private const float kEnemyCountTreshold = 8f;

	private const float kScaleAdjustPerExtraEnemy = 0.08f;

	private const float kNewTagZOffset = 5f;

	private const float kDefaultTouchDistance = 200f;

	private const int kMaxBonusWavePreviewEnemies = 12;

	private const float kWarlordPreviewScale = 0.7f;

	private const float kWarlordPreviewSpacingScale = 0.88f;

	private const float kRiseOfTheFallenAlliesPreviewScale = 0.95f;

	private const float kRiseOfTheFallenAlliesPreviewSpacingScale = 0.75f;

	private float kMaxHeightTouchDistance = (float)Screen.height / 3f;

	public OnCharacterTouched onCharacterTouched;

	private Transform mOrigin;

	private Quaternion mRotationOffset;

	private GameObject mDimmer;

	private GameObject mTagPrefab;

	private WaveManager mWaveManager;

	private bool mIsHighlight = true;

	private List<Character> mEnemies = new List<Character>();

	private float mTouchDistance;

	private List<string> mPreviouslySeenEnemies;

	private List<GameObject> mNewTags = new List<GameObject>();

	private WaveManager.WaveType mCurrentWaveType;

	private int mCurrentWaveNum = -1;

	private int mCustomWaveVersion = -1;

	private string mCurrentMultiplayerShowcaseKey = string.Empty;

	public bool highlight
	{
		get
		{
			return mIsHighlight;
		}
		set
		{
			mIsHighlight = value;
			if (mDimmer != null)
			{
				mDimmer.SetActive(!mIsHighlight);
			}
			foreach (GameObject mNewTag in mNewTags)
			{
				mNewTag.SetActive(mIsHighlight);
			}
		}
	}

	public EnemiesShowCase(Transform centerPos, GameObject dimmer, WaveManager.WaveType waveType, int waveNum)
	{
		SetUniqueInstance(this);
		mDimmer = dimmer;
		mOrigin = centerPos;
		mRotationOffset = new Quaternion(mOrigin.localRotation.x, mOrigin.localRotation.y - 1f, mOrigin.localRotation.z, mOrigin.localRotation.w);
		mOrigin.localRotation = new Quaternion(0f, 1f, 0f, 0f);
		if (!Singleton<Profile>.Instance.inVSMultiplayerWave || Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null)
		{
			Reload(waveType, waveNum);
		}
		else
		{
			Clear();
		}
	}

	public void Update()
	{
		UpdateInput();
	}

	public void Reload(WaveManager.WaveType waveType, int waveNum)
	{
		if (mOrigin == null)
		{
			return;
		}
		Profile instance = Singleton<Profile>.Instance;
		MultiplayerData multiplayerData = instance.MultiplayerData;
		MultiplayerData.MultiplayerUserDataQueryResponse multiplayerUserDataQueryResponse = null;
		string text = string.Empty;
		string text2 = string.Empty;
		string[] array = new string[0];
		if (instance.inVSMultiplayerWave)
		{
			multiplayerUserDataQueryResponse = multiplayerData.CurrentOpponent;
			MultiplayerWaveData multiplayerGameSessionData = multiplayerData.MultiplayerGameSessionData;
			if (multiplayerUserDataQueryResponse == null || multiplayerUserDataQueryResponse.loadout == null || string.IsNullOrEmpty(multiplayerUserDataQueryResponse.loadout.heroId) || multiplayerGameSessionData == null || multiplayerGameSessionData.defensiveBuffs == null || multiplayerGameSessionData.defensiveBuffs.Length == 0)
			{
				Clear();
				mCurrentWaveType = waveType;
				mCurrentWaveNum = waveNum;
				mCurrentMultiplayerShowcaseKey = string.Empty;
				return;
			}
			array = multiplayerUserDataQueryResponse.loadout.GetSelectedHelperIDs();
			if (array == null)
			{
				array = new string[0];
			}
			string text3 = string.Empty;
			if (Singleton<PlayModesManager>.Instance.Attacking)
			{
				text3 = multiplayerUserDataQueryResponse.loadout.heroId;
			}
			else if (multiplayerData.LocalPlayerLoadout != null)
			{
				text3 = multiplayerData.LocalPlayerLoadout.heroId;
			}
			if (string.IsNullOrEmpty(text3))
			{
				text3 = Singleton<Profile>.Instance.SelectedDefendHero;
			}
			text2 = WaveManager.SpecialBossName(multiplayerGameSessionData.defensiveBuffs[0], text3);
			text = multiplayerUserDataQueryResponse.loadout.heroId + "|" + text2 + "|" + string.Join("|", array);
		}
		if (mCurrentWaveType == waveType && mCurrentWaveNum == waveNum && mEnemies.Count > 0 && (!instance.inVSMultiplayerWave || mCurrentMultiplayerShowcaseKey == text) && (!CustomWaveConfig.IsCustomWaveActive || mCustomWaveVersion == CustomWaveConfig.Version))
		{
			return;
		}
		mCurrentWaveType = waveType;
		mCurrentWaveNum = waveNum;
		mCustomWaveVersion = CustomWaveConfig.Version;
		Clear();
		if (CustomWaveConfig.IsCustomWaveActive && Singleton<EnemiesDatabase>.Exists)
		{
			Singleton<EnemiesDatabase>.Instance.RefreshCustomEnemyStats();
		}
		mWaveManager = new WaveManager(waveType, waveNum, null, 0f);
		string bossEnemyId = string.Empty;
		List<string> list;
		if (instance.inVSMultiplayerWave)
		{
			list = new List<string>();
			list.Add(multiplayerUserDataQueryResponse.loadout.heroId);
			if (text2 != string.Empty)
			{
				Singleton<EnemiesDatabase>.Instance.LoadInGameData(text2);
				list.Add(text2);
				bossEnemyId = text2;
			}
			string[] array2 = array;
			string[] array3 = array2;
			foreach (string text4 in array3)
			{
				Singleton<HelpersDatabase>.Instance.LoadInGameData(text4);
				list.Add(text4);
			}
		}
		else
		{
			list = Prioritize(mWaveManager.allDifferentEnemies);
			if (CustomWaveConfig.HasEnemyMount && Singleton<EnemiesDatabase>.Instance.Contains(CustomWaveConfig.EnemyMountId))
			{
				list.Add(CustomWaveConfig.EnemyMountId);
			}
			if (CustomWaveConfig.HasEnemyCombatHero)
			{
				string customHeroKey = "EnemyHero_" + CustomWaveConfig.EnemyCombatHeroId;
				if (!list.Contains(customHeroKey) && Singleton<EnemiesDatabase>.Instance.Contains(customHeroKey))
				{
					list.Insert(0, customHeroKey);
				}
			}
			if (waveType == WaveManager.WaveType.Wave_Bonus && list.Count > 12)
			{
				list.RemoveRange(12, list.Count - 12);
			}
			Singleton<EnemiesDatabase>.Instance.LoadInGameData(list);
			mPreviouslySeenEnemies = Singleton<Profile>.Instance.alreadySeenEnemies;
		}
		CreateAllEnemies(list, bossEnemyId);
		mCurrentMultiplayerShowcaseKey = text;
	}

	public void Clear()
	{
		foreach (Character mEnemy in mEnemies)
		{
			if (mEnemy.rootObject != null)
			{
				mEnemy.rootObject.transform.parent = null;
				mEnemy.Destroy();
			}
		}
		mEnemies.Clear();
		foreach (GameObject mNewTag in mNewTags)
		{
			mNewTag.transform.parent = null;
			mNewTag.SetActive(false);
			Object.DestroyImmediate(mNewTag);
		}
		mNewTags.Clear();
	}

	private void CreateAllEnemies(List<string> enemies, string bossEnemyId)
	{
		int num = Mathf.Max(1, enemies.Count - 1);
		float scaling = GetScaling(enemies);
		bool flag = IsWarlordPreview();
		bool flag2 = IsRiseOfTheFallenAlliesPreview();
		float num2 = scaling;
		float num3 = 1f;
		if (flag)
		{
			num2 = Mathf.Max(scaling, 0.7f);
			num3 = 0.88f;
		}
		else if (flag2)
		{
			num2 = Mathf.Max(scaling, 0.95f);
			num3 = 0.75f;
		}
		float num4 = Mathf.Clamp(6f / (float)num, 1.1f, 2.2f) * num2 * num3;
		Vector3 vector = new Vector3(0f - num4 * (float)num / 2f, 0f, 0f);
		bool flag3 = false;
		Quaternion localRotation = mRotationOffset;
		if (ShouldUseRightToLeftPreview())
		{
			vector.x *= -1f;
			num4 *= -1f;
			flag3 = true;
			localRotation *= Quaternion.AngleAxis(180f, Vector3.up);
		}
		if (enemies.Count == 1)
		{
			vector.x = 0f;
		}
		string text = string.Empty;
		foreach (string enemy in enemies)
		{
			text = text + enemy + ", ";
			Character character = null;
			HeroSchema heroSchema = Singleton<HeroesDatabase>.Instance[enemy];
			bool flag4 = IsZombieHeroShowcaseEntry(enemy, heroSchema);
			bool flag5 = false;
			if (heroSchema != null)
			{
				character = new Hero(mOrigin.transform, 1);
				if (flag4)
				{
					character.SetMirroredSkeleton(false);
				}
				else if (!flag3)
				{
					character.SetMirroredSkeleton(true);
				}
			}
			else
			{
				CharacterData characterData = new CharacterData(enemy, 1, ShouldUseEnemyPreviewData(enemy, bossEnemyId));
				flag5 = IsMultiplayerZombieHelperShowcaseEntry(enemy, characterData);
				character = new Enemy(characterData, 0f, vector, 1);
				characterData.Setup(character);
				if (characterData.rangedWeaponPrefab != null)
				{
					character.rangedWeaponPrefab = characterData.rangedWeaponPrefab;
				}
				if (characterData.meleeWeaponPrefab != null)
				{
					character.meleeWeaponPrefab = characterData.meleeWeaponPrefab;
				}
				ApplyMultiplayerZombieHelperShowcaseMirror(character, flag5);
			}
			if (BossRoomActor.IsImp(enemy)) BossRoomActor.Attach(character, true);
			if (WaterWyvern.IsWyvern(enemy)) WaterWyvern.Attach(character, true);
			character.controller.ShowRoomWalk();
			ObjectUtils.SetLayerRecursively(character.rootObject, LayerMask.NameToLayer("GLUI"));
			character.rootObject.transform.parent = mOrigin.transform;
			character.rootObject.transform.localPosition = vector;
			character.rootObject.transform.localScale = GetShowcaseScale(num2, flag4, flag3, character);
			character.rootObject.transform.localRotation = localRotation;
			mEnemies.Add(character);
			if (mPreviouslySeenEnemies != null && !mPreviouslySeenEnemies.Contains(enemy))
			{
				AddNewEnemyTag(vector);
			}
			vector.x += num4;
		}
		if (mEnemies.Count > 2)
		{
			mTouchDistance = Mathf.Abs(ObjectUtils.GetObjectScreenPosition(mEnemies[0].rootObject).x - ObjectUtils.GetObjectScreenPosition(mEnemies[1].rootObject).x) / 2f;
		}
		else
		{
			mTouchDistance = 200f;
		}
	}

	private bool IsWarlordPreview()
	{
		if (mCurrentWaveType != WaveManager.WaveType.Wave_DailyChallenge || !Singleton<Profile>.Exists)
		{
			return false;
		}
		ProceduralWaveSchema dailyChallengeProceduralWaveSchema = Singleton<Profile>.Instance.dailyChallengeProceduralWaveSchema;
		return dailyChallengeProceduralWaveSchema != null && dailyChallengeProceduralWaveSchema.waveName == "ReturnOfTheWarlord";
	}

	private bool IsRiseOfTheFallenAlliesPreview()
	{
		if (mCurrentWaveType != WaveManager.WaveType.Wave_DailyChallenge || !Singleton<Profile>.Exists)
		{
			return false;
		}
		ProceduralWaveSchema dailyChallengeProceduralWaveSchema = Singleton<Profile>.Instance.dailyChallengeProceduralWaveSchema;
		return dailyChallengeProceduralWaveSchema != null && dailyChallengeProceduralWaveSchema.waveName == "RiseOfTheFallenAllies";
	}

	private bool IsZombieHeroShowcaseEntry(string id, HeroSchema heroSchema)
	{
		return ModeAvailabilityRules.IsZombieExclusiveHeroId(id) || (heroSchema != null && ModeAvailabilityRules.IsZombieExclusiveHeroId(heroSchema.id));
	}

	private bool IsMultiplayerZombieHelperShowcaseEntry(string id, CharacterData characterData)
	{
		if (!ModeAvailabilityRules.IsMultiplayerContext() && !Singleton<Profile>.Instance.inMultiplayerWave)
		{
			return false;
		}
		if (characterData != null && characterData.usesZombieHelperTable)
		{
			return true;
		}
		return Singleton<HelpersDatabase>.Exists && Singleton<HelpersDatabase>.Instance.IsZombieHelper(id);
	}

	private void ApplyMultiplayerZombieHelperShowcaseMirror(Character character, bool isZombieHelper)
	{
		if (character != null && isZombieHelper)
		{
			character.SetMirroredSkeleton(character.LeftToRight);
		}
	}

	private Vector3 GetShowcaseScale(float scaling, bool isZombieHero, bool rightToLeftPreview, Character character)
	{
		Vector3 result = new Vector3(scaling, scaling, scaling);
		if (IsZombieHeroMultiplayerBossShowcaseEntry(character))
		{
			result.x = ((!character.LeftToRight) ? (0f - Mathf.Abs(result.x)) : Mathf.Abs(result.x));
			return result;
		}
		if (ShouldFlipZombieHeroShowcaseScaleX(isZombieHero, rightToLeftPreview, character))
		{
			result.x = 0f - Mathf.Abs(result.x);
		}
		return result;
	}

	private bool IsZombieHeroMultiplayerBossShowcaseEntry(Character character)
	{
		if (character == null || !Singleton<Profile>.Instance.inVSMultiplayerWave)
		{
			return false;
		}
		return string.Compare(character.id, "zombiehero_boss_farmerbig", true) == 0 || string.Compare(character.id, "zombiehero_boss_takeda", true) == 0 || string.Compare(character.id, "zombiehero_boss_samurai_silver", true) == 0;
	}

	private bool ShouldFlipZombieHeroShowcaseScaleX(bool isZombieHero, bool rightToLeftPreview, Character character)
	{
		if (!isZombieHero)
		{
			return false;
		}
		if (Singleton<Profile>.Instance.inVSMultiplayerWave && character != null)
		{
			return character.LeftToRight;
		}
		return !rightToLeftPreview;
	}

	private bool ShouldUseEnemyPreviewData(string id, string bossEnemyId)
	{
		if (!Singleton<EnemiesDatabase>.Instance.Contains(id))
		{
			return false;
		}
		if (!Singleton<HelpersDatabase>.Instance.Contains(id))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(bossEnemyId) && string.Compare(id, bossEnemyId, true) == 0)
		{
			return true;
		}
		return !Singleton<Profile>.Instance.inVSMultiplayerWave;
	}

	private bool ShouldUseRightToLeftPreview()
	{
		if (ModeAvailabilityRules.IsZombieSinglePlayerContext())
		{
			return true;
		}
		return Singleton<PlayModesManager>.Exists && Singleton<PlayModesManager>.Instance.gameDirection == PlayModesManager.GameDirection.RightToLeft;
	}

	private void AddNewEnemyTag(Vector3 pos)
	{
		pos.z += 5f;
		if (mTagPrefab == null)
		{
			mTagPrefab = Resources.Load("UI/Prefabs/SelectSuite/Widget_NewEnemyBadge") as GameObject;
		}
		GameObject gameObject = Object.Instantiate(mTagPrefab);
		gameObject.transform.parent = mOrigin.transform;
		gameObject.transform.localPosition = pos;
		if ((mNewTags.Count & 1) == 1)
		{
			Animation animation = gameObject.FindChildComponent<Animation>("NewBadge");
			if (animation != null)
			{
			}
		}
		mNewTags.Add(gameObject);
	}

	private List<string> Prioritize(List<string> source)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (string item in source)
		{
			CharacterData characterData = new CharacterData(item, 1, true);
			if (characterData.isBoss)
			{
				list.Add(item);
			}
			else
			{
				list2.Add(item);
			}
		}
		foreach (string item2 in list)
		{
			list2.Insert(list2.Count / 2, item2);
		}
		return list2;
	}

	private float GetScaling(List<string> enemies)
	{
		int count = enemies.Count;
		float num = 1f;
		foreach (string enemy in enemies)
		{
			EnemySchema enemySchema = Singleton<EnemiesDatabase>.Instance[enemy];
			if (enemySchema != null)
			{
				float previewScale = enemySchema.previewScale;
				if (previewScale != 0f && previewScale < num)
				{
					num = previewScale;
				}
			}
		}
		float num2 = 4f * (float)Screen.height / (3f * (float)Screen.width);
		float num3 = 1f;
		if (count > (int)(8f / num2))
		{
			num3 -= 0.08f * num2 * (float)(count - (int)(8f / num2));
		}
		return Mathf.Min(num3, num);
	}

	public bool TryGetTutorialEnemyScreenPosition(out Vector2 screenPosition)
	{
		screenPosition = Vector2.zero;
		if (mEnemies == null || mEnemies.Count == 0)
		{
			return false;
		}
		float num = (float)Screen.width * 0.5f;
		float num2 = float.MaxValue;
		foreach (Character mEnemy in mEnemies)
		{
			if (mEnemy != null && !(mEnemy.rootObject == null))
			{
				Vector2 objectScreenPosition = ObjectUtils.GetObjectScreenPosition(mEnemy.rootObject);
				float num3 = Mathf.Abs(objectScreenPosition.x - num);
				if (num3 < num2)
				{
					num2 = num3;
					screenPosition = objectScreenPosition;
				}
			}
		}
		return num2 < float.MaxValue;
	}

	private void UpdateInput()
	{
		if (onCharacterTouched == null || SingletonMonoBehaviour<InputManager>.Instance.Hand.fingers.Length == 0)
		{
			return;
		}
		FingerInfo fingerInfo = SingletonMonoBehaviour<InputManager>.Instance.Hand.fingers[0];
		if (!fingerInfo.IsFingerDown)
		{
			return;
		}
		Vector2 cursorPosition = fingerInfo.CursorPosition;
		int num = 0;
		foreach (Character mEnemy in mEnemies)
		{
			Vector2 objectScreenPosition = ObjectUtils.GetObjectScreenPosition(mEnemy.rootObject);
			float num2 = Mathf.Abs(cursorPosition.x - objectScreenPosition.x);
			if (num2 < mTouchDistance)
			{
				if (cursorPosition.y > objectScreenPosition.y && cursorPosition.y < objectScreenPosition.y + kMaxHeightTouchDistance)
				{
					onCharacterTouched(mEnemies[num]);
				}
				break;
			}
			num++;
		}
	}
}
