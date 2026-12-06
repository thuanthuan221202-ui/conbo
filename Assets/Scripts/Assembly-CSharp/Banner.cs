using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class Banner
{
	private enum State
	{
		Intro = 0,
		Running = 1,
		Outro = 2
	}

	protected static readonly Color kZombieBannerTextColor = new Color(0.9f, 0.14f, 0.14f, 1f);

	protected static readonly Color kMultiplayerNonZombieBannerTextColor = new Color(1f, 0f, 0f, 1f);

	protected static readonly Color kMultiplayerZombieBannerTextColor = new Color(20f / 255f, 120f / 255f, 230f / 255f, 1f);

	private float mTimeLeft;

	private List<GluiTransition> transitions;

	private int runningTransitions;

	private State state;

	private bool waitForInput;

	private bool continueInputArmed;

	private Action onContinue;

	protected abstract string uiPrefabPath { get; }

	protected GameObject bannerInstance { get; private set; }

	public Banner(float timeBeforeFade)
	{
		mTimeLeft = timeBeforeFade;
	}

	protected Banner(bool waitForInput, Action onContinue)
	{
		this.waitForInput = waitForInput;
		this.onContinue = onContinue;
	}

	public GameObject Init()
	{
		Destroy();
		SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource(string.Format("Assets/Game/Resources/{0}.prefab", uiPrefabPath), 1);
		GameObject original = cachedResource.Resource as GameObject;
		bannerInstance = UnityEngine.Object.Instantiate(original);
		bannerInstance.transform.localPosition = Vector3.zero;
		GluiWidget[] componentsInChildren = bannerInstance.GetComponentsInChildren<GluiWidget>();
		GluiWidget[] array = componentsInChildren;
		foreach (GluiWidget gluiWidget in array)
		{
			gluiWidget.SendMessage("Start");
		}
		InitText();
		runningTransitions = 0;
		transitions = new List<GluiTransition>();
		transitions.AddRange(bannerInstance.GetComponentsInChildren<GluiTransition>(true));
		transitions.ForEach((GluiTransition thisSequence) =>
		{
			thisSequence.onDoneCallback = (Action<GluiTransition.Position>)Delegate.Combine(thisSequence.onDoneCallback, new Action<GluiTransition.Position>(OnTransitionDoneCallback));
			if (thisSequence.Transition_Forward())
			{
				runningTransitions++;
			}
		});
		if (runningTransitions > 0)
		{
			state = State.Intro;
		}
		else
		{
			state = State.Running;
		}
		return bannerInstance;
	}

	public void Destroy()
	{
		if (bannerInstance != null)
		{
			UnityEngine.Object.Destroy(bannerInstance);
			bannerInstance = null;
		}
	}

	public bool Update()
	{
		State state = this.state;
		if (state == State.Running)
		{
			if (!waitForInput)
			{
				goto IL_0090;
			}
			if (IsGamePaused())
			{
				continueInputArmed = false;
			}
			else if (!continueInputArmed)
			{
				if (!ContinueInputHeld())
				{
					continueInputArmed = true;
				}
			}
			else if (ContinueInputPressed())
			{
				waitForInput = false;
				mTimeLeft = 0f;
				Action action = onContinue;
				onContinue = null;
				if (action != null)
				{
					action();
				}
				goto IL_0090;
			}
		}
		goto IL_00ef;
		IL_00ef:
		return true;
		IL_0090:
		if (mTimeLeft <= 0f)
		{
			runningTransitions = 0;
			transitions.ForEach((GluiTransition thisSequence) =>
			{
				if (thisSequence.Transition_Back())
				{
					runningTransitions++;
				}
			});
			if (runningTransitions <= 0)
			{
				return false;
			}
			this.state = State.Outro;
		}
		else
		{
			mTimeLeft -= Time.deltaTime;
		}
		goto IL_00ef;
	}

	private static bool ContinueInputPressed()
	{
		if (Input.GetMouseButtonDown(0))
		{
			return true;
		}
		for (int i = 0; i < Input.touchCount; i++)
		{
			if (Input.GetTouch(i).phase == TouchPhase.Began)
			{
				return true;
			}
		}
		return false;
	}

	private static bool ContinueInputHeld()
	{
		return Input.GetMouseButton(0) || Input.touchCount > 0;
	}

	private static bool IsGamePaused()
	{
		return WeakGlobalMonoBehavior<InGameImpl>.Exists && WeakGlobalMonoBehavior<InGameImpl>.Instance.gamePaused;
	}

	protected abstract void InitText();

	protected bool UseZombieBannerOverrides()
	{
		return ModeAvailabilityRules.IsZombieSinglePlayerContext();
	}

	protected bool UseRedBannerForMultiplayerEnemy()
	{
		if (!ModeAvailabilityRules.IsMultiplayerContext())
		{
			return false;
		}
		if (WeakGlobalMonoBehavior<InGameImpl>.Exists)
		{
			Hero hero = WeakGlobalMonoBehavior<InGameImpl>.Instance.GetHero(1);
			if (hero != null)
			{
				return !hero.IsZombieHero();
			}
		}
		if (!Singleton<Profile>.Exists || Singleton<Profile>.Instance.MultiplayerData == null)
		{
			return false;
		}
		MultiplayerData.MultiplayerUserDataQueryResponse currentOpponent = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent;
		if (currentOpponent == null || currentOpponent.loadout == null || string.IsNullOrEmpty(currentOpponent.loadout.heroId))
		{
			return false;
		}
		return !ModeAvailabilityRules.IsZombieExclusiveHeroId(currentOpponent.loadout.heroId);
	}

	protected bool UseRedBannerForMultiplayerEnemyGate()
	{
		if (!ModeAvailabilityRules.IsMultiplayerContext())
		{
			return false;
		}
		if (!Singleton<Profile>.Exists || Singleton<Profile>.Instance.MultiplayerData == null)
		{
			return false;
		}
		MultiplayerData.MultiplayerUserDataQueryResponse currentOpponent = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent;
		if (currentOpponent == null || currentOpponent.loadout == null)
		{
			return false;
		}
		return !currentOpponent.loadout.useZombieGate;
	}

	protected GluiText FindBannerTextComponent(string childName)
	{
		if (bannerInstance == null)
		{
			return null;
		}
		Transform transform = ObjectUtils.FindTransformInChildren(bannerInstance.transform, childName);
		if (transform == null)
		{
			return null;
		}
		return transform.gameObject.GetComponent<GluiText>();
	}

	protected void SetBannerTextValue(string childName, string text)
	{
		GluiText gluiText = FindBannerTextComponent(childName);
		if (gluiText != null)
		{
			gluiText.TaggedStringReference = string.Empty;
			gluiText.Text = text;
		}
	}

	protected void SetBannerTextStringReference(string childName, string stringReference)
	{
		GluiText gluiText = FindBannerTextComponent(childName);
		if (gluiText != null)
		{
			gluiText.TaggedStringReference = stringReference;
		}
	}

	protected void SetBannerTextColor(Color color, params string[] childNames)
	{
		if (childNames == null)
		{
			return;
		}
		foreach (string childName in childNames)
		{
			GluiText gluiText = FindBannerTextComponent(childName);
			if (gluiText != null)
			{
				gluiText.Color = color;
			}
		}
	}

	protected void SetAllBannerTextColor(Color color)
	{
		if (bannerInstance == null)
		{
			return;
		}
		GluiText[] componentsInChildren = bannerInstance.GetComponentsInChildren<GluiText>(true);
		GluiText[] array = componentsInChildren;
		GluiText[] array2 = array;
		foreach (GluiText gluiText in array2)
		{
			if (gluiText != null)
			{
				gluiText.Color = color;
			}
		}
	}

	private void OnTransitionDoneCallback(GluiTransition.Position position)
	{
		runningTransitions--;
		if (runningTransitions == 0)
		{
			if (state == State.Intro)
			{
				state = State.Running;
			}
			else if (state == State.Outro)
			{
				Destroy();
			}
		}
	}
}
