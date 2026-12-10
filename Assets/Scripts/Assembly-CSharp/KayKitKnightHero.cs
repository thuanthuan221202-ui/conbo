using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class KayKitKnightHero : MonoBehaviour
{
	public static bool Enabled;

	private Hero mHero;
	private Transform mHeroModel;
	private GameObject mKnightRoot;
	private Animation mKnightAnim;
	private float mHeightScale = 1f;
	private string mLastHeroAnim = string.Empty;
	private float mLastAnimTime = -1f;
	private bool mLastAnimLooping;
	private int mAttackComboIndex;
	private Transform mSwordTip;
	private TrailRenderer mSwordTrail;
	private readonly List<string> mAvailableClips = new List<string>();

	public static void Install(Hero hero, GameObject heroModel)
	{
		if (hero == null || hero.controlledObject == null || heroModel == null)
		{
			return;
		}
		if (hero.controlledObject.GetComponent<KayKitKnightHero>() != null)
		{
			return;
		}
		KayKitKnightHero comp = hero.controlledObject.AddComponent<KayKitKnightHero>();
		comp.Init(hero, heroModel.transform);
	}

	private void Init(Hero hero, Transform heroModel)
	{
		mHero = hero;
		mHeroModel = heroModel;

		GameObject knightPrefab = Resources.Load<GameObject>("characters/kaykit_knight/Knight");
		if (knightPrefab == null)
		{
			Debug.LogError("[KayKitKnightHero] Missing Knight prefab at Resources/characters/kaykit_knight/Knight");
			return;
		}

		// Hide original Samurai mesh & weapons so only KayKit Knight is visible
		Material basisMat = null;
		Renderer[] origRenderers = mHeroModel.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer r in origRenderers)
		{
			if (r != null)
			{
				if (basisMat == null && r is SkinnedMeshRenderer && r.sharedMaterial != null)
				{
					basisMat = r.sharedMaterial;
				}
				r.enabled = false;
			}
		}

		mKnightRoot = Instantiate(knightPrefab);
		mKnightRoot.name = "KayKit_Knight_Visual";
		ObjectUtils.SetLayerRecursively(mKnightRoot, gameObject.layer);

		float targetHeight = 1.85f;
		Bounds knightBounds = ComputeBounds(mKnightRoot);
		if (knightBounds.size.y > 0.05f)
		{
			mHeightScale = targetHeight / knightBounds.size.y;
		}

		mKnightRoot.transform.SetParent(mHeroModel, false);
		mKnightRoot.transform.localPosition = Vector3.zero;
		mKnightRoot.transform.localRotation = Quaternion.identity;
		mKnightRoot.transform.localScale = Vector3.one * mHeightScale;

		// Apply knight_texture.png to all renderers using safe basis material
		Texture2D tex = Resources.Load<Texture2D>("characters/kaykit_knight/knight_texture");
		Material knightMat = CreateKnightMaterial(tex, basisMat);
		if (knightMat != null)
		{
			ApplyMaterialRecursive(mKnightRoot, knightMat);
		}

		// Clear any pre-existing children in hand slots so weapons never duplicate/overlap
		ClearSlotChildren("handslot.r");
		ClearSlotChildren("handslot.l");

		// Attach 1-handed sword in right hand and shield in left hand at KayKit's exact authored slot orientation
		GameObject sword = AttachProp("characters/kaykit_knight/sword_1handed", "handslot.r", Vector3.zero, Vector3.zero, knightMat);
		AttachProp("characters/kaykit_knight/shield_badge_color", "handslot.l", Vector3.zero, Vector3.zero, knightMat);
		SetupSwordTrail(sword);

		// Setup Legacy Animation component imported from Knight.fbx
		mKnightAnim = mKnightRoot.GetComponentInChildren<Animation>();
		if (mKnightAnim != null)
		{
			mKnightAnim.enabled = true;
			mKnightAnim.playAutomatically = false;
			foreach (AnimationState st in mKnightAnim)
			{
				if (st != null && !string.IsNullOrEmpty(st.name))
				{
					mAvailableClips.Add(st.name);
				}
			}
			PlayMappedClip("idle", true);
		}
	}

	private void LateUpdate()
	{
		// Keep original samurai weapon renderers hidden if RestoreMeleeWeapon re-enabled them
		if (mHeroModel != null)
		{
			Renderer[] origRenderers = mHeroModel.GetComponentsInChildren<Renderer>(true);
			foreach (Renderer r in origRenderers)
			{
				if (r != null && r.enabled && (mKnightRoot == null || !r.transform.IsChildOf(mKnightRoot.transform)))
				{
					r.enabled = false;
				}
			}
		}

		if (mHero == null || mHero.controller == null || mKnightAnim == null)
		{
			return;
		}

		string curAnim = mHero.controller.currentAnimation ?? mHero.controller.currentAnimName ?? string.Empty;
		if (string.IsNullOrEmpty(curAnim) && mHero.controller.isMoving)
		{
			curAnim = "walk";
		}
		float curTime = mHero.controller.currentAnimTime;
		bool isLoopingState = IsLoopingAnim(curAnim);
		bool animChanged = !string.Equals(curAnim, mLastHeroAnim, StringComparison.OrdinalIgnoreCase);
		bool nonLoopRestarted = !isLoopingState && (curTime + 0.05f < mLastAnimTime);
		bool stoppedPlaying = !mKnightAnim.isPlaying;
		if (animChanged || nonLoopRestarted || stoppedPlaying)
		{
			mLastHeroAnim = curAnim;
			mLastAnimLooping = isLoopingState;
			PlayMappedClip(curAnim, false);
		}
		mLastAnimTime = curTime;
	}

	private static bool IsLoopingAnim(string heroAnim)
	{
		string low = (heroAnim ?? string.Empty).ToLowerInvariant();
		return low.Contains("walk") || low.Contains("idle") || low.Contains("backpedal") || low.Contains("runback") || low.Contains("victory") || string.IsNullOrEmpty(low);
	}

	private void PlayMappedClip(string heroAnim, bool immediate)
	{
		if (mKnightAnim == null || mAvailableClips.Count == 0)
		{
			return;
		}
		string low = (heroAnim ?? string.Empty).ToLowerInvariant();
		bool loop = false;
		bool clampForever = false;
		string[] candidates;

		if (low.Contains("die"))
		{
			clampForever = true;
			candidates = new string[] { "Death_A", "Death_B" };
		}
		else if (low.Contains("katanaslash") || low.Contains("cast") || low.Contains("summon"))
		{
			candidates = new string[] { "2H_Melee_Attack_Spin", "1H_Melee_Attack_Slice_Horizontal", "1H_Melee_Attack_Chop" };
		}
		else if (low.Contains("rangedattack"))
		{
			candidates = new string[] { "Throw", "1H_Ranged_Shoot", "1H_Melee_Attack_Stab" };
		}
		else if (low.Contains("attack02"))
		{
			candidates = new string[] { "1H_Melee_Attack_Slice_Diagonal", "1H_Melee_Attack_Slice_Horizontal", "1H_Melee_Attack_Chop" };
		}
		else if (low.Contains("attack03"))
		{
			candidates = new string[] { "1H_Melee_Attack_Slice_Horizontal", "1H_Melee_Attack_Stab", "1H_Melee_Attack_Chop" };
		}
		else if (low.Contains("attack"))
		{
			int combo = mAttackComboIndex++ % 3;
			if (combo == 0)
			{
				candidates = new string[] { "1H_Melee_Attack_Chop", "1H_Melee_Attack_Slice_Diagonal" };
			}
			else if (combo == 1)
			{
				candidates = new string[] { "1H_Melee_Attack_Slice_Diagonal", "1H_Melee_Attack_Slice_Horizontal" };
			}
			else
			{
				candidates = new string[] { "1H_Melee_Attack_Slice_Horizontal", "1H_Melee_Attack_Stab" };
			}
		}
		else if (low.Contains("backpedal") || low.Contains("runback"))
		{
			loop = true;
			candidates = new string[] { "Walking_Backwards", "Walking_A", "Running_A" };
		}
		else if (low.Contains("walk"))
		{
			loop = true;
			candidates = new string[] { "Running_A", "Running_B", "Walking_A" };
		}
		else if (low.Contains("knockback") || low.Contains("stun"))
		{
			candidates = new string[] { "Hit_A", "Hit_B" };
		}
		else if (low.Contains("victory"))
		{
			loop = true;
			candidates = new string[] { "Cheer", "1H_Melee_Idle", "Idle" };
		}
		else
		{
			loop = true;
			candidates = new string[] { "1H_Melee_Idle", "Idle", "2H_Melee_Idle" };
		}

		string chosen = FindClip(candidates);
		if (string.IsNullOrEmpty(chosen))
		{
			return;
		}
		AnimationState state = mKnightAnim[chosen];
		if (state == null)
		{
			return;
		}
		bool isAttack = low.Contains("attack") || low.Contains("katanaslash") || low.Contains("cast");
		if (mSwordTrail != null)
		{
			mSwordTrail.enabled = isAttack;
		}
		state.wrapMode = clampForever ? WrapMode.ClampForever : (loop ? WrapMode.Loop : WrapMode.Once);
		if (low.Contains("katanaslash"))
		{
			state.speed = 1.45f;
		}
		else if (isAttack)
		{
			state.speed = 1.35f;
		}
		else if (low.Contains("walk"))
		{
			state.speed = 1.25f;
		}
		else
		{
			state.speed = 1.0f;
		}
		if (immediate)
		{
			mKnightAnim.Play(chosen);
		}
		else
		{
			mKnightAnim.CrossFade(chosen, 0.08f, PlayMode.StopAll);
		}
	}

	private string FindClip(string[] candidates)
	{
		for (int i = 0; i < candidates.Length; i++)
		{
			string c = candidates[i];
			for (int j = 0; j < mAvailableClips.Count; j++)
			{
				if (string.Equals(mAvailableClips[j], c, StringComparison.OrdinalIgnoreCase))
				{
					return mAvailableClips[j];
				}
			}
			for (int j = 0; j < mAvailableClips.Count; j++)
			{
				if (mAvailableClips[j].IndexOf(c, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return mAvailableClips[j];
				}
			}
		}
		return mAvailableClips.Count > 0 ? mAvailableClips[0] : null;
	}

	private void ClearSlotChildren(string slotName)
	{
		if (mKnightRoot == null) return;
		Transform slot = FindBone(mKnightRoot.transform, slotName);
		if (slot == null) return;
		for (int i = slot.childCount - 1; i >= 0; i--)
		{
			Transform child = slot.GetChild(i);
			if (child != null)
			{
				Destroy(child.gameObject);
			}
		}
	}

	private void SetupSwordTrail(GameObject sword)
	{
		if (sword == null) return;
		GameObject tipGo = new GameObject("SwordTip");
		ObjectUtils.SetLayerRecursively(tipGo, gameObject.layer);
		tipGo.transform.SetParent(sword.transform, false);
		tipGo.transform.localPosition = new Vector3(0f, 0.75f, 0f);
		mSwordTip = tipGo.transform;

		TrailRenderer tr = tipGo.AddComponent<TrailRenderer>();
		tr.time = 0.22f;
		tr.startWidth = 0.26f;
		tr.endWidth = 0.02f;
		tr.minVertexDistance = 0.05f;
		tr.enabled = false;
		Shader sh = Shader.Find("Particles/Additive");
		if (sh == null) sh = Shader.Find("Mobile/Particles/Additive");
		if (sh == null) sh = Shader.Find("Sprites/Default");
		if (sh != null)
		{
			Material trailMat = new Material(sh);
			trailMat.color = new Color(0.55f, 0.85f, 1f, 0.9f);
			tr.sharedMaterial = trailMat;
		}
		tr.startColor = new Color(0.65f, 0.92f, 1f, 0.95f);
		tr.endColor = new Color(0.2f, 0.5f, 1f, 0f);
		mSwordTrail = tr;
	}

	private GameObject AttachProp(string resourcePath, string slotName, Vector3 localPos, Vector3 localEuler, Material mat)
	{
		GameObject prefab = Resources.Load<GameObject>(resourcePath);
		Transform slot = FindBone(mKnightRoot.transform, slotName);
		if (prefab == null || slot == null)
		{
			return null;
		}
		GameObject prop = Instantiate(prefab);
		ObjectUtils.SetLayerRecursively(prop, gameObject.layer);
		prop.transform.SetParent(slot, false);
		prop.transform.localPosition = localPos;
		prop.transform.localRotation = Quaternion.Euler(localEuler);
		prop.transform.localScale = Vector3.one;
		if (mat != null)
		{
			ApplyMaterialRecursive(prop, mat);
		}
		return prop;
	}

	private static Material CreateKnightMaterial(Texture2D tex, Material basis)
	{
		Material m = null;
		if (basis != null)
		{
			m = new Material(basis);
		}
		else
		{
			Shader sh = Shader.Find("Mobile/Diffuse");
			if (sh == null) sh = Shader.Find("Diffuse");
			if (sh == null) sh = Shader.Find("Standard");
			if (sh != null) m = new Material(sh);
		}
		if (m == null) return null;
		if (tex != null)
		{
			m.mainTexture = tex;
		}
		m.color = Color.white;
		return m;
	}

	private static void ApplyMaterialRecursive(GameObject go, Material mat)
	{
		Renderer[] rs = go.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer r in rs)
		{
			if (r != null)
			{
				r.sharedMaterial = mat;
			}
		}
	}

	private static Transform FindBone(Transform root, string exactOrSuffix)
	{
		if (root == null) return null;
		Transform exact = ObjectUtils.FindTransformInChildren(root, (Transform t) => string.Equals(t.name, exactOrSuffix, StringComparison.OrdinalIgnoreCase));
		if (exact != null) return exact;
		return ObjectUtils.FindTransformInChildren(root, (Transform t) => t.name.EndsWith(exactOrSuffix, StringComparison.OrdinalIgnoreCase));
	}

	private static Bounds ComputeBounds(GameObject go)
	{
		Renderer[] rs = go.GetComponentsInChildren<Renderer>(true);
		Bounds b = new Bounds(go.transform.position, Vector3.zero);
		bool has = false;
		foreach (Renderer r in rs)
		{
			if (r != null)
			{
				if (!has) { b = r.bounds; has = true; }
				else b.Encapsulate(r.bounds);
			}
		}
		return b;
	}
}
