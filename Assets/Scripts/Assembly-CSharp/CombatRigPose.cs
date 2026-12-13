using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed class CombatRigPose
{
	internal const float RifleFirePhase = 10f / 59f;
	private sealed class SourceRig
	{
		public readonly Transform root;
		public readonly Animation animation;
		public readonly Dictionary<string, Transform> joints;
		private string sampledClip;
		private float sampledPhase;

		public SourceRig(GameObject prefab)
		{
			animation = prefab.GetComponentInChildren<Animation>(true);
			root = CopySkeleton(animation.transform, null);
			joints = GetJoints(root);
		}

		public bool Sample(string clipName, float phase)
		{
			AnimationClip clip = animation.GetClip(clipName);
			if (clip == null)
			{
				return false;
			}
			phase = Mathf.Clamp01(phase);
			if (sampledClip != clipName || sampledPhase != phase)
			{
				clip.SampleAnimation(root.gameObject, clip.length * phase);
				sampledClip = clipName;
				sampledPhase = phase;
			}
			return true;
		}

		private static Transform CopySkeleton(Transform source, Transform parent)
		{
			GameObject copy = new GameObject(source.name);
			Transform joint = copy.transform;
			joint.SetParent(parent, false);
			if (parent == null)
			{
				copy.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSaveInEditor;
			}
			else
			{
				joint.localPosition = source.localPosition;
				joint.localRotation = source.localRotation;
				joint.localScale = source.localScale;
			}
			foreach (Transform child in source)
			{
				CopySkeleton(child, joint);
			}
			return joint;
		}
	}

	private static readonly string[] RifleJoints =
	{
		"lf_upArm", "lf_elbow", "lf_hand", "rt_upArm", "rt_elbow", "rt_hand"
	};

	private static readonly string[] SaddleJoints =
	{
		"lf_upLeg", "lf_knee", "lf_ankle", "rt_upLeg", "rt_knee", "rt_ankle"
	};

	private static SourceRig rifleman;
	private static SourceRig mountedSamurai;
	private readonly SourceRig source;
	private readonly Transform[] sourceJoints;
	private readonly Transform[] riderJoints;
	private readonly Transform rifle;
	private readonly Transform rifleGrip;
	private readonly Transform sourceChest;
	private readonly Transform riderChest;
	private readonly Transform horseRoot, riderHead, sourceHead;
	private readonly Vector3 muzzleOffset;

	private CombatRigPose(SourceRig source, Transform target, string[] joints, Transform weapon)
	{
		this.source = source;
		Dictionary<string, Transform> targetJoints = GetJoints(target);
		sourceJoints = new Transform[joints.Length];
		riderJoints = new Transform[joints.Length];
		for (int i = 0; i < joints.Length; i++)
		{
			source.joints.TryGetValue(joints[i], out sourceJoints[i]);
			targetJoints.TryGetValue(joints[i], out riderJoints[i]);
		}
		source.joints.TryGetValue("spine_low", out sourceChest);
		targetJoints.TryGetValue("spine_low", out riderChest);
		if (weapon != null && riderJoints[2] != null && sourceJoints[2] != null &&
			source.joints.TryGetValue("prop", out rifleGrip) && source.joints.TryGetValue("Skeleton_grp", out Transform muzzleAnchor))
		{
			horseRoot = target.Find("horsearcherhorse:skeleton_root_joint");
			if (horseRoot)
			{
				targetJoints.TryGetValue("head_a", out riderHead);
				source.joints.TryGetValue("head_a", out sourceHead);
			}
			rifle = weapon;
			rifle.SetParent(riderJoints[2], false);
			source.Sample("rangedattack", RifleFirePhase);
			// Match the muzzle anchor used by the stock Rifleman's animation event.
			muzzleOffset = rifleGrip.InverseTransformPoint(muzzleAnchor.TransformPoint(new Vector3(0f, 1f, 1f)));
		}
	}

	private static SourceRig LoadRig(SourceRig current, string path)
	{
		if (current != null && current.root != null)
		{
			return current;
		}
		GameObject prefab = Resources.Load<GameObject>(path);
		return prefab != null && prefab.GetComponentInChildren<Animation>(true) != null ? new SourceRig(prefab) : null;
	}

	public static CombatRigPose ForRifle(Transform model, Transform weapon)
	{
		rifleman = LoadRig(rifleman, "characters/samurairifleman/samurairifleman");
		return rifleman != null ? new CombatRigPose(rifleman, model, RifleJoints, weapon) : null;
	}

	public static CombatRigPose ForSaddle(Transform model)
	{
		mountedSamurai = LoadRig(mountedSamurai, "characters/herobalanced/herob");
		return mountedSamurai != null ? new CombatRigPose(mountedSamurai, model, SaddleJoints, null) : null;
	}

	public void Apply(string clip, float phase, bool alignMountedTorso = false)
	{
		if (source.root == null || !source.Sample(clip, phase))
		{
			return;
		}
		bool hasChest = sourceChest != null && riderChest != null;
		if (alignMountedTorso && hasChest)
		{
			// The on-foot retreat already turns the spine. The saddle supplies that turn when mounted.
			riderChest.localRotation = sourceChest.localRotation;
		}
		if (horseRoot && hasChest)
		{
			// The mounted bow clip twists the torso. Sampling the upper body
			// in saddle space leaves the horse, hips and legs on their own clip.
			SetMountedRotation(riderChest, sourceChest.rotation);
			if (riderHead && sourceHead)
				SetMountedRotation(riderHead, Quaternion.Euler(0f, 30f, 0f) * sourceHead.rotation);
		}
		bool retargetArms = rifle != null && hasChest;
		Quaternion chestAlignment = retargetArms ? riderChest.rotation * Quaternion.Inverse(sourceChest.rotation) : Quaternion.identity;
		for (int i = 0; i < sourceJoints.Length; i++)
		{
			if (sourceJoints[i] == null || riderJoints[i] == null)
			{
				continue;
			}
			if (horseRoot)
			{
				SetMountedRotation(riderJoints[i], sourceJoints[i].rotation);
			}
			else if (retargetArms)
			{
				// Bow rigs with clavicle joints need the same orientation relative to the chest.
				riderJoints[i].rotation = chestAlignment * sourceJoints[i].rotation;
			}
			else
			{
				riderJoints[i].localRotation = sourceJoints[i].localRotation;
			}
		}
		if (rifle != null)
		{
			Transform sourceHand = sourceJoints[2];
			rifle.localPosition = sourceHand.InverseTransformPoint(rifleGrip.position);
			rifle.localRotation = Quaternion.Inverse(sourceHand.rotation) * rifleGrip.rotation;
		}
	}

	// Use local rotations so the reflection on the horse is applied exactly once.
	private void SetMountedRotation(Transform joint, Quaternion rotation)
	{
		Quaternion parent = Quaternion.identity;
		for (Transform t = joint.parent; t != null && t != horseRoot; t = t.parent)
			parent = t.localRotation * parent;
		joint.localRotation = Quaternion.Inverse(parent) * rotation;
	}

	public Vector3 GetMuzzlePosition(Vector3 fallback)
	{
		return rifle != null ? rifle.TransformPoint(muzzleOffset) : fallback;
	}

	private static Dictionary<string, Transform> GetJoints(Transform root)
	{
		Dictionary<string, Transform> joints = new Dictionary<string, Transform>(StringComparer.Ordinal);
		foreach (Transform joint in root.GetComponentsInChildren<Transform>(true))
		{
			string name = joint.name.Substring(joint.name.LastIndexOf(':') + 1);
			if (name.StartsWith("Sam_", StringComparison.Ordinal) || name.StartsWith("Hero_", StringComparison.Ordinal) || name.StartsWith("Zomb_", StringComparison.Ordinal))
			{
				name = name.Substring(name.IndexOf('_') + 1);
			}
			if (name.EndsWith("_jnt", StringComparison.Ordinal))
			{
				name = name.Substring(0, name.Length - 4);
			}
			if (name.EndsWith("_wrist", StringComparison.Ordinal))
			{
				name = name.Substring(0, name.Length - 6) + "_hand";
			}
			if (!joints.ContainsKey(name))
			{
				joints.Add(name, joint);
			}
		}
		return joints;
	}
}
