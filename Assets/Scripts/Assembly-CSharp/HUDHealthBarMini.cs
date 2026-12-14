using System;
using System.Collections.Generic;
using UnityEngine;

public class HUDHealthBarMini
{
	private const float kBaseHealthBarMaxFollowDistanceZ = 3.3f;

	private const string kGateHealthIconPath = "UI/Textures/DynamicIcons/Upgrades/Global_GateHealth";

	private const string kZombieGateHealthIconPath = "UI/Textures/DynamicIcons/Upgrades/Global_Zombie_GateHealth";

	private static GameObjectPool sObjectPool = new GameObjectPool();

	private Camera mOwnerCamera;

	private Camera mHealthBarCamera;

	private Transform mHealthBarObjXForm;

	private Transform mObservedCharXForm;

	private Vector3 mJointOffset;

	private List<Renderer> mHealthBarRenderers = new List<Renderer>();

	private GluiMeter mMeter;

	private Character mObservedChar;

	private GameObject mObject;

	private GameObject mGateIconObject;

	private int mPendingOffsetRefreshUpdates;

	private static Vector3 kScreenOffset = new Vector3(0f, 0f, 0f);

	private static Vector3 kWorldOffset = new Vector3(0f, -0.5f, 0f);

	private static Vector3 kWorldOffsetBase = new Vector3(0f, 2f, 0f);

	private static Vector3 kDefaultCharacterOffset = new Vector3(0f, 2.1f, 0f);

	private static Vector3 kLockedHealthBarOffsetTall = new Vector3(0f, 2f, 0f);

	private static Vector3 kLockedHealthBarOffsetFloating = new Vector3(0f, 1.7f, 0f);

	private static Vector3 kLockedHealthBarOffsetSwordsmith = new Vector3(-0.241f, 2.072f, 0f);

	private static Vector3 kLockedHealthBarOffsetCorruptSwordsmith = new Vector3(0f, 0.5f, 0f);

	private const string kHealthBarJointLabel = "health_bar";

	private bool mIsBase;

	private static Vector3 screenPush = new Vector3(0f, 0f, 250f);

	public GameObject gameObject
	{
		get
		{
			return mObject;
		}
		private set
		{
		}
	}

	public HUDHealthBarMini(Character charToObserve)
	{
		mObservedChar = charToObserve;
		mObservedCharXForm = charToObserve.controller.transform;
		mIsBase = charToObserve.isBase;
		GameObject objPrefab = (mIsBase ? ResourceCache.GetCachedResource("Assets/Game/Resources/UI/Prefabs/HUD/LifeMeter_Special.prefab", 1) : ResourceCache.GetCachedResource("Assets/Game/Resources/UI/Prefabs/HUD/LifeMeter_Standard.prefab", 1)).Resource as GameObject;
		mObject = sObjectPool.Acquire(objPrefab);
		mHealthBarObjXForm = mObject.transform;
		mHealthBarObjXForm.position = mObservedChar.position;
		mHealthBarObjXForm.localScale = Vector3.one * (mIsBase ? 1f : 0.5f);
		mJointOffset = GetHealthBarOffset(charToObserve);
		mPendingOffsetRefreshUpdates = 2;
		mMeter = mObject.FindChildComponent<GluiMeter>("Meter_Life");
		mHealthBarRenderers = new List<Renderer>(mObject.GetComponentsInChildren<Renderer>());
		ApplyGateIcon(charToObserve);
		if (charToObserve.ownerId != 0)
		{
			mMeter.Color = Color.red;
		}
		else
		{
			mMeter.Color = Color.green;
		}
		mOwnerCamera = ObjectUtils.FindFirstCamera(charToObserve.controller.gameObject.layer);
		mHealthBarCamera = ObjectUtils.FindFirstCamera(mObject.layer);
		Update();
	}

	private void ApplyGateIcon(Character charToObserve)
	{
		if (!mIsBase || mObject == null)
		{
			return;
		}
		GluiWidget gluiWidget = mObject.FindChildComponent<GluiWidget>("SwapIcon_Life");
		if (!(gluiWidget == null))
		{
			string path = (IsZombieGate(charToObserve) ? "UI/Textures/DynamicIcons/Upgrades/Global_Zombie_GateHealth" : "UI/Textures/DynamicIcons/Upgrades/Global_GateHealth");
			SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource(path, 1);
			if (cachedResource != null && !(cachedResource.Resource == null))
			{
				gluiWidget.AtlasRect = new Rect(0f, 0f, 1f, 1f);
				gluiWidget.Texture = cachedResource.Resource as Texture2D;
			}
		}
	}

	private bool IsZombieGate(Character charToObserve)
	{
		if (charToObserve == null || !charToObserve.isBase)
		{
			return false;
		}
		if (charToObserve.ownerId == 0 && ModeAvailabilityRules.IsZombieSinglePlayerContext())
		{
			return true;
		}
		if (!Singleton<Profile>.Exists || !Singleton<Profile>.Instance.inVSMultiplayerWave || Singleton<Profile>.Instance.MultiplayerData == null)
		{
			return false;
		}
		MultiplayerProfileLoadout multiplayerProfileLoadout = null;
		if (charToObserve.ownerId == 0)
		{
			multiplayerProfileLoadout = Singleton<Profile>.Instance.MultiplayerData.LocalPlayerLoadout;
		}
		else if (Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent != null)
		{
			multiplayerProfileLoadout = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent.loadout;
		}
		return multiplayerProfileLoadout != null && multiplayerProfileLoadout.useZombieGate;
	}

	private Vector3 GetHealthBarOffset(Character charToObserve)
	{
		if (charToObserve == null || charToObserve.isBase)
		{
			return Vector3.zero;
		}
		if (charToObserve.ownerId != 0 && charToObserve is Hero)
		{
			return kDefaultCharacterOffset;
		}
		Vector3 offset;
		if (TryGetDedicatedHealthBarOffset(charToObserve, out offset))
		{
			return offset;
		}
		Vector3 relativeJointPosition = charToObserve.controller.GetRelativeJointPosition("buff_icon");
		if (relativeJointPosition == Vector3.zero)
		{
			return kDefaultCharacterOffset;
		}
		return relativeJointPosition;
	}

	private bool TryGetDedicatedHealthBarOffset(Character charToObserve, out Vector3 offset)
	{
		if (charToObserve == null || !UsesDedicatedHealthBarJoint(charToObserve))
		{
			offset = Vector3.zero;
			return false;
		}
		Vector3 relativeJointPosition = charToObserve.controller.GetRelativeJointPosition("health_bar");
		if (relativeJointPosition != Vector3.zero)
		{
			offset = relativeJointPosition;
			return true;
		}
		return TryGetLockedHealthBarOffset(charToObserve, out offset);
	}

	private bool UsesDedicatedHealthBarJoint(Character charToObserve)
	{
		return MatchesCharacterId(charToObserve, "OniSmall") || MatchesCharacterId(charToObserve, "TengushingenAir") || MatchesCharacterId(charToObserve, "WayundoMetal") || MatchesCharacterId(charToObserve, "WayundoFire") || MatchesCharacterId(charToObserve, "Wayundo") || MatchesCharacterId(charToObserve, "NobusumaAlt") || MatchesCharacterId(charToObserve, "Nobusuma") || IsMountedFamilyHealthBarCharacter(charToObserve) || HasCustomLockedHealthBarOffset(charToObserve);
	}

	private bool TryGetLockedHealthBarOffset(Character charToObserve, out Vector3 offset)
	{
		if (TryGetCustomLockedHealthBarOffset(charToObserve, out offset))
		{
			return true;
		}
		if (MatchesCharacterId(charToObserve, "OniSmall") || MatchesCharacterId(charToObserve, "Nobusuma") || MatchesCharacterId(charToObserve, "NobusumaAlt") || IsMountedFamilyHealthBarCharacter(charToObserve))
		{
			offset = kLockedHealthBarOffsetTall;
			return true;
		}
		if (MatchesCharacterId(charToObserve, "TengushingenAir") || MatchesCharacterId(charToObserve, "Wayundo") || MatchesCharacterId(charToObserve, "WayundoFire") || MatchesCharacterId(charToObserve, "WayundoMetal"))
		{
			offset = kLockedHealthBarOffsetFloating;
			return true;
		}
		offset = Vector3.zero;
		return false;
	}

	private bool IsMountedFamilyHealthBarCharacter(Character charToObserve)
	{
		return MatchesCharacterId(charToObserve, "Takeda") || MatchesCharacterId(charToObserve, "TakedaBig") || MatchesCharacterId(charToObserve, "TakedaZombie") || MatchesCharacterId(charToObserve, "TakedaZombie_Boss") || MatchesCharacterId(charToObserve, "Corrupt_Takeda") || MatchesCharacterId(charToObserve, "Takeda_Nightmare") || MatchesCharacterId(charToObserve, "Takeda_Platinum") || MatchesCharacterId(charToObserve, "Takeda_Platinum_Nightmare") || MatchesCharacterId(charToObserve, "HorseMaster") || MatchesCharacterId(charToObserve, "Horse_Master") || MatchesCharacterId(charToObserve, "Corrupt_HorseMaster") || MatchesCharacterId(charToObserve, "HorseMaster_Nightmare") || MatchesCharacterId(charToObserve, "YariHorse") || MatchesCharacterId(charToObserve, "ZombieHero") || MatchesCharacterId(charToObserve, "HeroZombie") || MatchesCharacterId(charToObserve, "ZombieHero_2") || MatchesCharacterId(charToObserve, "SpearHorseman") || MatchesCharacterId(charToObserve, "Corrupt_SamuraiHorseman") || MatchesCharacterId(charToObserve, "YariHorse_Nightmare") || MatchesCharacterId(charToObserve, "YariHorse_Platinum") || MatchesCharacterId(charToObserve, "YariHorse_Platinum_Nightmare");
	}

	private bool HasCustomLockedHealthBarOffset(Character charToObserve)
	{
		return MatchesCharacterId(charToObserve, "Corrupt_HorseArcher") || MatchesCharacterId(charToObserve, "Swordsmith") || MatchesCharacterId(charToObserve, "Swordsmith_Zombie") || MatchesCharacterId(charToObserve, "Corrupt_Swordsmith") || MatchesCharacterId(charToObserve, "Rifleman") || MatchesCharacterId(charToObserve, "Riflesmith") || MatchesCharacterId(charToObserve, "Corrupt_Riflesmith") || MatchesCharacterId(charToObserve, "Riflesmith_Zombie");
	}

	private bool TryGetCustomLockedHealthBarOffset(Character charToObserve, out Vector3 offset)
	{
		if (MatchesCharacterId(charToObserve, "Swordsmith") || MatchesCharacterId(charToObserve, "Swordsmith_Zombie"))
		{
			offset = kLockedHealthBarOffsetSwordsmith;
			return true;
		}
		if (MatchesCharacterId(charToObserve, "Corrupt_Swordsmith"))
		{
			offset = kLockedHealthBarOffsetCorruptSwordsmith;
			return true;
		}
		if (MatchesCharacterId(charToObserve, "Corrupt_HorseArcher") || MatchesCharacterId(charToObserve, "Rifleman") || MatchesCharacterId(charToObserve, "Riflesmith") || MatchesCharacterId(charToObserve, "Corrupt_Riflesmith") || MatchesCharacterId(charToObserve, "Riflesmith_Zombie"))
		{
			offset = kLockedHealthBarOffsetTall;
			return true;
		}
		offset = Vector3.zero;
		return false;
	}

	private bool MatchesCharacterId(Character charToObserve, string characterId)
	{
		if (charToObserve == null || string.IsNullOrEmpty(characterId))
		{
			return false;
		}
		if (StringEquals(charToObserve.id, characterId) || StringEquals(charToObserve.uniqueID, characterId))
		{
			return true;
		}
		if (charToObserve.charData == null || DataBundleRecordKey.IsNullOrEmpty(charToObserve.charData.record))
		{
			return false;
		}
		return StringEquals(charToObserve.charData.record.Key, characterId);
	}

	private bool StringEquals(string left, string right)
	{
		return !string.IsNullOrEmpty(left) && string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
	}

	public virtual void Destroy()
	{
		sObjectPool.Release(mObject);
		gameObject = null;
	}

	public void Update()
	{
		if (mPendingOffsetRefreshUpdates > 0)
		{
			mJointOffset = GetHealthBarOffset(mObservedChar);
			mPendingOffsetRefreshUpdates--;
		}
		float mountedHealth = mObservedChar.mountedHealth;
		float value = ((mountedHealth > 0f) ? (mountedHealth / mObservedChar.mountedHealthMax) : (mObservedChar.health / mObservedChar.maxHealth));
		mMeter.Value = value;
		if (mMeter.Value >= 1f || mMeter.Value <= 0f || (mIsBase && mObservedChar.timeSinceDamaged > 5f))
		{
			foreach (Renderer mHealthBarRenderer in mHealthBarRenderers)
			{
				mHealthBarRenderer.enabled = false;
			}
			return;
		}
		foreach (Renderer mHealthBarRenderer2 in mHealthBarRenderers)
		{
			mHealthBarRenderer2.enabled = true;
		}
		Vector3 position = mObservedCharXForm.position;
		if (mIsBase)
		{
			Hero hero = WeakGlobalMonoBehavior<InGameImpl>.Instance.hero;
			if (hero != null)
			{
				Vector3 position2 = WeakGlobalMonoBehavior<InGameImpl>.Instance.hero.transform.position;
				position += kWorldOffsetBase;
				float num = position2.z - 3.3f;
				bool flag = Singleton<PlayModesManager>.Exists && Singleton<PlayModesManager>.Instance.gameDirection == PlayModesManager.GameDirection.RightToLeft;
				if (ShouldClampMultiplayerEnemyGateAheadOfHero(hero))
				{
					flag = !flag;
				}
				if (flag)
				{
					float num2 = position2.z + 3.3f;
					if (position.z > num2)
					{
						position.z = num2;
					}
				}
				else if (position.z < num)
				{
					position.z = num;
				}
			}
		}
		else
		{
			position = WaterWyvern.IsWyvern(mObservedChar.id)
				? WaterWyvern.FlightPosition(mObservedChar) + Vector3.up * .55f
				: position + mJointOffset + kWorldOffset;
		}
		mHealthBarObjXForm.position = mOwnerCamera.WorldToScreenPoint(position) + kScreenOffset;
		mHealthBarObjXForm.position = mHealthBarCamera.ScreenToWorldPoint(mHealthBarObjXForm.position);
		mHealthBarObjXForm.position += screenPush;
		if (mountedHealth > 0f)
		{
			mMeter.Color = Color.cyan;
		}
		else if (mObservedChar.ownerId != 0)
		{
			mMeter.Color = Color.red;
		}
		else
		{
			mMeter.Color = Color.green;
		}
	}

	private bool ShouldClampMultiplayerEnemyGateAheadOfHero(Hero hero)
	{
		return mIsBase && hero != null && ModeAvailabilityRules.IsMultiplayerContext() && mObservedChar != null && mObservedChar.ownerId != hero.ownerId;
	}

	public bool OnUIEvent(string eventID)
	{
		return false;
	}
}
