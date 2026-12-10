using System.Collections.Generic;
using UnityEngine;

public sealed class KayKitKnightHero : MonoBehaviour
{
	public static bool Enabled;

	private struct BonePair
	{
		public Transform source;
		public Transform target;
		public Quaternion offset;
	}

	private Hero mHero;
	private Transform mHeroModel;
	private GameObject mKnightRoot;
	private Transform mKnightHips;
	private Transform mHeroHips;
	private Vector3 mHipsPosOffset;
	private float mHeightScale = 1f;
	private readonly List<BonePair> mBonePairs = new List<BonePair>();
	private readonly List<Renderer> mHiddenHeroRenderers = new List<Renderer>();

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
				if (r.enabled)
				{
					r.enabled = false;
					mHiddenHeroRenderers.Add(r);
				}
			}
		}

		mKnightRoot = Instantiate(knightPrefab);
		mKnightRoot.name = "KayKit_Knight_Visual";
		ObjectUtils.SetLayerRecursively(mKnightRoot, gameObject.layer);

		// Disable any auto-generated Animator/Animation on Knight FBX so bone sync drives it cleanly
		Animator[] knightAnimators = mKnightRoot.GetComponentsInChildren<Animator>(true);
		foreach (Animator a in knightAnimators)
		{
			if (a != null) { a.enabled = false; Destroy(a); }
		}
		Animation[] knightAnims = mKnightRoot.GetComponentsInChildren<Animation>(true);
		foreach (Animation a in knightAnims)
		{
			if (a != null) { a.Stop(); a.enabled = false; Destroy(a); }
		}

		// Compute scale factor to match HeroBalanced height (~1.8 units)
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

		// Attach 2-handed sword and shield to Knight's hand slots
		AttachProp("characters/kaykit_knight/sword_2handed_color", "handslot.r", new Vector3(0f, 0f, 0f), new Vector3(90f, 0f, 0f), knightMat);
		AttachProp("characters/kaykit_knight/shield_badge_color", "handslot.l", new Vector3(0f, 0f, 0f), new Vector3(0f, 90f, 0f), knightMat);

		// Map KayKit bones onto HeroBalanced skeleton bones with rest-pose rotation offset
		mHeroHips = FindBone(mHeroModel, "Hero_hip_jnt");
		mKnightHips = FindBone(mKnightRoot.transform, "hips");
		if (mHeroHips != null && mKnightHips != null)
		{
			mHipsPosOffset = mKnightHips.position - mHeroHips.position;
		}

		AddBonePair("Hero_hip_jnt", "hips");
		AddBonePair("Hero_spine_low_jnt", "spine");
		AddBonePair("Hero_spine_mid_jnt", "chest");
		AddBonePair("Hero_head_a_jnt", "head");
		AddBonePair("Hero_lf_upArm_jnt", "upperarm.l");
		AddBonePair("Hero_lf_elbow_jnt", "lowerarm.l");
		AddBonePair("Hero_lf_wrist_jnt", "hand.l");
		AddBonePair("Hero_rt_upArm_jnt", "upperarm.r");
		AddBonePair("Hero_rt_elbow_jnt", "lowerarm.r");
		AddBonePair("Hero_rt_wrist_jnt", "hand.r");
		AddBonePair("Hero_lf_upLeg_jnt", "upperleg.l");
		AddBonePair("Hero_lf_knee_jnt", "lowerleg.l");
		AddBonePair("Hero_lf_ankle_jnt", "foot.l");
		AddBonePair("Hero_rt_upLeg_jnt", "upperleg.r");
		AddBonePair("Hero_rt_knee_jnt", "lowerleg.r");
		AddBonePair("Hero_rt_ankle_jnt", "foot.r");
	}

	private void LateUpdate()
	{
		// Keep original samurai weapon renderers hidden if RestoreMeleeWeapon re-enabled them
		Renderer[] origRenderers = mHeroModel != null ? mHeroModel.GetComponentsInChildren<Renderer>(true) : null;
		if (origRenderers != null)
		{
			foreach (Renderer r in origRenderers)
			{
				if (r != null && r.enabled && (mKnightRoot == null || !r.transform.IsChildOf(mKnightRoot.transform)))
				{
					r.enabled = false;
				}
			}
		}

		if (mKnightHips != null && mHeroHips != null)
		{
			mKnightHips.position = mHeroHips.position + mHipsPosOffset;
		}
		for (int i = 0; i < mBonePairs.Count; i++)
		{
			BonePair bp = mBonePairs[i];
			if (bp.source != null && bp.target != null)
			{
				bp.target.rotation = bp.source.rotation * bp.offset;
			}
		}
	}

	private void AddBonePair(string heroBoneSuffix, string knightBoneName)
	{
		Transform src = FindBone(mHeroModel, heroBoneSuffix);
		Transform dst = FindBone(mKnightRoot.transform, knightBoneName);
		if (src != null && dst != null)
		{
			mBonePairs.Add(new BonePair
			{
				source = src,
				target = dst,
				offset = Quaternion.Inverse(src.rotation) * dst.rotation
			});
		}
	}

	private void AttachProp(string resourcePath, string slotName, Vector3 localPos, Vector3 localEuler, Material mat)
	{
		GameObject prefab = Resources.Load<GameObject>(resourcePath);
		Transform slot = FindBone(mKnightRoot.transform, slotName);
		if (prefab == null || slot == null)
		{
			return;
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
		Transform exact = ObjectUtils.FindTransformInChildren(root, (Transform t) => string.Equals(t.name, exactOrSuffix, System.StringComparison.OrdinalIgnoreCase));
		if (exact != null) return exact;
		return ObjectUtils.FindTransformInChildren(root, (Transform t) => t.name.EndsWith(exactOrSuffix, System.StringComparison.OrdinalIgnoreCase));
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
