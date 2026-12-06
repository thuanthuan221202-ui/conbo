using System;
using System.Reflection;
using UnityEngine;

public class LegacyWave50RewardPopupImpl : MonoBehaviour, IGluiActionHandler
{
	private const string kPopupResource = "UI/Prefabs/Global/PopUp_Generic";

	private const string kPopupRootName = "Machine_Popups";

	private const string kCloseAction = "LEGACY_WAVE50_REWARD_CLOSE";

	private const string kMessage = "You beat wave 50 in a previous version!<N><N>You received 100 gems.";

	private const float kCloseFadeTime = 0.3f;

	private Action mOnClose;

	private bool mIsClosing;

	private GluiProcess_MenuTransition mPopupTransition;

	private GluiTweener mCloseFadeTweener;

	public static bool Show(Action onClose = null)
	{
		if (UnityEngine.Object.FindObjectOfType(typeof(LegacyWave50RewardPopupImpl)) != null)
		{
			return false;
		}
		GameObject gameObject = Resources.Load("UI/Prefabs/Global/PopUp_Generic") as GameObject;
		GameObject gameObject2 = GameObject.Find("Machine_Popups");
		if (gameObject == null || gameObject2 == null)
		{
			return false;
		}
		GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject);
		gameObject3.transform.parent = gameObject2.transform;
		gameObject3.transform.localPosition = Vector3.zero;
		gameObject3.transform.localRotation = Quaternion.identity;
		gameObject3.transform.localScale = Vector3.one;
		LegacyWave50RewardPopupImpl legacyWave50RewardPopupImpl = gameObject3.AddComponent<LegacyWave50RewardPopupImpl>();
		legacyWave50RewardPopupImpl.Initialize(onClose);
		return true;
	}

	public void Initialize(Action onClose)
	{
		mOnClose = onClose;
		ConfigurePopup();
		PlayPopupOpenTransition();
	}

	public bool HandleAction(string action, GameObject sender, object data)
	{
		if (mIsClosing)
		{
			return true;
		}
		if (action == "LEGACY_WAVE50_REWARD_CLOSE")
		{
			Close();
			return true;
		}
		return false;
	}

	private void ConfigurePopup()
	{
		DisablePopupBindings();
		GameObject gameObject = base.gameObject.FindChild("Button_Close");
		if (gameObject != null)
		{
			gameObject.SetActive(false);
		}
		GameObject gameObject2 = base.gameObject.FindChild("Art_Close");
		if (gameObject2 != null)
		{
			gameObject2.SetActive(false);
		}
		GameObject gameObject3 = base.gameObject.FindChild("Button_Thanks");
		if (gameObject3 != null)
		{
			gameObject3.SetActive(true);
			GluiStandardButtonContainer component = gameObject3.GetComponent<GluiStandardButtonContainer>();
			if (component != null)
			{
				component.onReleaseActions = new string[1] { "LEGACY_WAVE50_REWARD_CLOSE" };
			}
		}
		GameObject gameObject4 = base.gameObject.FindChild("Text_Button");
		if (gameObject4 != null)
		{
			gameObject4.SetActive(true);
			GluiText component2 = gameObject4.GetComponent<GluiText>();
			if (component2 != null)
			{
				component2.TaggedStringReference = string.Empty;
				component2.Text = "OK";
				component2.Refresh_Full();
			}
		}
		GluiText gluiText = base.gameObject.FindChildComponent<GluiText>("Text_Generic");
		if (gluiText != null)
		{
			gluiText.TaggedStringReference = string.Empty;
			gluiText.Localize = false;
			gluiText.WordWrap = true;
			gluiText.Justification = GluiText.Alignment.Center;
			gluiText.Text = "You beat wave 50 in a previous version!<N><N>You received 100 gems.";
			gluiText.Refresh_Full();
		}
	}

	private void DisablePopupBindings()
	{
		GluiElement_Base[] componentsInChildren = base.gameObject.GetComponentsInChildren<GluiElement_Base>(true);
		GluiElement_Base[] array = componentsInChildren;
		foreach (GluiElement_Base gluiElement_Base in array)
		{
			FieldInfo field = gluiElement_Base.GetType().GetField("watcher");
			if (field != null)
			{
				GluiPersistentDataWatcher gluiPersistentDataWatcher = field.GetValue(gluiElement_Base) as GluiPersistentDataWatcher;
				if (gluiPersistentDataWatcher != null)
				{
					gluiPersistentDataWatcher.StopWatching();
				}
			}
			gluiElement_Base.enabled = false;
		}
	}

	private void PlayPopupOpenTransition()
	{
		mPopupTransition = base.gameObject.GetComponent<GluiProcess_MenuTransition>();
		if (mPopupTransition != null)
		{
			mPopupTransition.ProcessStart(GluiStatePhase.Init);
		}
	}

	private void Close()
	{
		if (mIsClosing)
		{
			return;
		}
		mIsClosing = true;
		Action onClose = mOnClose;
		mOnClose = null;
		PlayFadeCloseTransition(() =>
		{
			ObjectUtils.DestroyImmediate(base.gameObject);
			if (onClose != null)
			{
				onClose();
			}
		});
	}

	private void PlayFadeCloseTransition(Action onDone)
	{
		mCloseFadeTweener = base.gameObject.GetComponent<GluiTweener>();
		if (mCloseFadeTweener == null)
		{
			mCloseFadeTweener = base.gameObject.AddComponent<GluiTweener>();
		}
		mCloseFadeTweener.transitionSet = GluiTransition.TransitionSet.Forward_Only;
		mCloseFadeTweener.usePosition = false;
		mCloseFadeTweener.useRotation = false;
		mCloseFadeTweener.useScale = false;
		mCloseFadeTweener.colorChannels = GluiTweener.ColorChannelGroup.Alpha;
		mCloseFadeTweener.recursiveColor = true;
		mCloseFadeTweener.replaceColor = false;
		mCloseFadeTweener.objectInheritance = GluiTweener.ObjectInheritance.Global_IgnoreParent;
		mCloseFadeTweener.transitionForward = CreateFadeOutTransition();
		mCloseFadeTweener.transitionBack = null;
		mCloseFadeTweener.onDoneCallback = (GluiTransition.Position position) =>
		{
			if (position == GluiTransition.Position.End && onDone != null)
			{
				onDone();
			}
		};
		mCloseFadeTweener.Transition_Forward();
	}

	private GluiTweener.TransitionPath CreateFadeOutTransition()
	{
		GluiTweener.TransitionPath transitionPath = new GluiTweener.TransitionPath();
		transitionPath.frames = new GluiTweener.Frame[2]
		{
			new GluiTweener.Frame
			{
				position = Vector3.zero,
				rotation = Quaternion.identity,
				scale = Vector3.one,
				color = new Color(1f, 1f, 1f, 1f)
			},
			new GluiTweener.Frame
			{
				position = Vector3.zero,
				rotation = Quaternion.identity,
				scale = Vector3.one,
				color = new Color(1f, 1f, 1f, 0f)
			}
		};
		transitionPath.curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
		transitionPath.time = 0.3f;
		transitionPath.delayBeforeStart = 0f;
		return transitionPath;
	}
}
