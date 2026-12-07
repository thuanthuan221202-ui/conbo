using System;
using System.Collections.Generic;
using UnityEngine;

public static class AutoPaperdollAdapter
{
	private static readonly Vector3 kDefaultHeroBuffIconOffset = new Vector3(0f, 2.4f, 0f);

	private static readonly Vector3 kHeroBalancedBuffIconOffset = new Vector3(0f, 2.23f, 0.06f);

	private static readonly Vector3 kHeroDefenseBuffIconOffset = new Vector3(0f, 2.57f, 0.08f);

	private static readonly Vector3 kHeroLeadershipBuffIconOffset = new Vector3(0f, 2.2f, 0f);

	private const string kTakedaBigId = "TakedaBig";

	private const string kHSamuraiSilverId = "HSamuraiSilver";

	private const string kHSamuraiSilverBossId = "HSamuraiSilverBoss";

	private const string kSamuraiSilverAuraPath = "fx/SvZ1Samurai/SamuraiSilverSvZ2";

	private const string kSamuraiSpearBigId = "SamuraiSpearBig";

	private const string kSamuraiPurpleAuraPath = "fx/SvZ1Samurai/SamuraiPurpleSvZ2";

	private const string kHSamuraiBigId = "HSamuraiBig";

	private const string kHSamuraiBigZombieBossId = "HSamuraiBig_Zombie_Boss";

	private const string kSamuraiGoldAuraPath = "fx/SvZ1Samurai/SamuraiGoldSvZ2";

	private const string kFemaleWarriorBigId = "FemaleWarriorBig";

	private const string kWarriorRedAuraPath = "fx/SvZ1Samurai/WarriorRedSvZ2";

	private const string kFarmerBigId = "FarmerBig";

	private const string kFarmerBigBossId = "FarmerBig_Boss";

	private const string kFarmerBigZombieBossId = "FarmerBig_ZombieBoss";

	private const string kNobunagaBigId = "NobunagaBig";

	private const string kNobunagaBigBossId = "NobunagaBig_Boss";

	private const string kTakedaZombieBossId = "TakedaZombie_Boss";

	private const string kSamuraiArcherVillageId = "SamuraiArcherVillage";

	private const string kBlindSwordsmanBigId = "BlindSwordsmanBig";

	private const string kBlindSwordsmanZMBigId = "BlindSwordsman_ZMBig";

	private const string kSamuraiBlueAuraPath = "fx/SvZ1Samurai/SamuraiBlueSvZ2";

	private const string kCrawlingTorsoCharmId = "CrawlingTorso_Charm";

	private const string kOniCharmCharacterId = "Oni_Blue";

	private const string kSamuraiBlueOniAuraPath = "fx/SvZ1Samurai/SamuraiBlueOniSvZ2";

	private const string kUndeadShogunCharmId = "UndeadShogun_Charm";

	private const string kSamuraiGoldUndeadShogunAuraPath = "fx/SvZ1Samurai/SamuraiGoldUndeadShogunSvZ2";

	public static void Deserialize(AutoPaperdoll paperdoll, GameObject model, JointSchema[] jointData)
	{
		Deserialize(paperdoll, model, jointData, null);
	}

	public static void Deserialize(AutoPaperdoll paperdoll, GameObject model, JointSchema[] jointData, string characterRecordId)
	{
		if (paperdoll == null || model == null)
		{
			return;
		}
		Transform transform = model.transform;
		paperdoll.joints = new AutoPaperdoll.LabeledJoint[(jointData != null) ? jointData.Length : 0];
		int num = 0;
		while (jointData != null && num < jointData.Length)
		{
			AutoPaperdoll.LabeledJoint labeledJoint = new AutoPaperdoll.LabeledJoint();
			JointSchema joint = jointData[num];
			if (joint != null)
			{
				paperdoll.joints[num] = labeledJoint;
				if (!DataBundleRecordKey.IsNullOrEmpty(joint.label))
				{
					labeledJoint.label = joint.label.Key;
				}
				if (!string.IsNullOrEmpty(joint.jointName))
				{
					labeledJoint.joint = ObjectUtils.FindTransformInChildren(transform, (Transform t) => t.name.IndexOf(joint.jointName, StringComparison.Ordinal) != -1);
				}
				labeledJoint.autoAttachPrefab = joint.prefab;
				labeledJoint.transformOffset.position = new Vector3(joint.offsetPositionX, joint.offsetPositionY, joint.offsetPositionZ);
				labeledJoint.transformOffset.rotation = new Vector3(joint.offsetRotationX, joint.offsetRotationY, joint.offsetRotationZ);
				labeledJoint.transformOffset.scale = new Vector3(joint.offsetScaleX, joint.offsetScaleY, joint.offsetScaleZ);
			}
			num++;
		}
		ApplyCharacterSpecificJointOverrides(paperdoll, transform, characterRecordId);
		if (characterRecordId == "NobunagaZombie" || characterRecordId == "Corrupt_Nobunaga")
		{
			UpsertJoint(paperdoll, "melee_weapon", FindFirstJoint(transform, "nobunaga:prop1"), Vector3.zero);
		}
	}

	private static void ApplyCharacterSpecificJointOverrides(AutoPaperdoll paperdoll, Transform modelRoot, string characterRecordId)
	{
		if (paperdoll == null || paperdoll.gameObject == null)
		{
			return;
		}
		string text = (string.IsNullOrEmpty(characterRecordId) ? paperdoll.gameObject.name : characterRecordId);
		if (string.Equals(text, "HSamuraiSilver", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "HSamuraiSilverBoss", StringComparison.OrdinalIgnoreCase))
		{
			GameObject gameObject = Resources.Load<GameObject>("fx/SvZ1Samurai/SamuraiSilverSvZ2");
			if (gameObject != null)
			{
				AutoPaperdoll.LabeledJoint labeledJoint = UpsertJoint(paperdoll, "svz1_silver_aura", modelRoot, new Vector3(0f, 0.5f, 0f));
				labeledJoint.autoAttachPrefab = gameObject;
			}
		}
		else if (string.Equals(text, "HSamuraiBig", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "HSamuraiBig_Zombie_Boss", StringComparison.OrdinalIgnoreCase))
		{
			GameObject gameObject2 = Resources.Load<GameObject>("fx/SvZ1Samurai/SamuraiGoldSvZ2");
			if (gameObject2 != null)
			{
				AutoPaperdoll.LabeledJoint labeledJoint2 = UpsertJoint(paperdoll, "svz1_gold_aura", modelRoot, new Vector3(0f, 0.5f, 0f));
				labeledJoint2.autoAttachPrefab = gameObject2;
			}
		}
		else if (string.Equals(text, "FemaleWarriorBig", StringComparison.OrdinalIgnoreCase))
		{
			GameObject gameObject3 = Resources.Load<GameObject>("fx/SvZ1Samurai/WarriorRedSvZ2");
			if (gameObject3 != null)
			{
				Transform transform = FindExistingJoint(paperdoll, "body_effect");
				if (transform == null)
				{
					transform = modelRoot;
				}
				AutoPaperdoll.LabeledJoint labeledJoint3 = UpsertJoint(paperdoll, "svz1_red_aura", transform, new Vector3(0f, 0.5f, 0f));
				labeledJoint3.autoAttachPrefab = gameObject3;
			}
		}
		else if (string.Equals(text, "FarmerBig", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "FarmerBig_Boss", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "FarmerBig_ZombieBoss", StringComparison.OrdinalIgnoreCase))
		{
			GameObject gameObject4 = Resources.Load<GameObject>("fx/SvZ1Samurai/SamuraiPurpleSvZ2");
			if (gameObject4 != null)
			{
				Transform transform2 = FindExistingJoint(paperdoll, "body_effect");
				if (transform2 == null)
				{
					transform2 = modelRoot;
				}
				AutoPaperdoll.LabeledJoint labeledJoint4 = UpsertJoint(paperdoll, "svz1_purple_aura", transform2, new Vector3(0f, 0.5f, 0f));
				labeledJoint4.autoAttachPrefab = gameObject4;
			}
		}
		else if (string.Equals(characterRecordId, "NobunagaBig", StringComparison.OrdinalIgnoreCase))
		{
			GameObject gameObject5 = Resources.Load<GameObject>("fx/SvZ1Samurai/WarriorRedSvZ2");
			if (gameObject5 != null)
			{
				Transform transform3 = FindExistingJoint(paperdoll, "body_effect");
				if (transform3 == null)
				{
					transform3 = modelRoot;
				}
				AutoPaperdoll.LabeledJoint labeledJoint5 = UpsertJoint(paperdoll, "svz1_red_aura", transform3, new Vector3(0f, 0.5f, 0f));
				labeledJoint5.autoAttachPrefab = gameObject5;
			}
		}
		else if (string.Equals(characterRecordId, "SamuraiArcherVillage", StringComparison.OrdinalIgnoreCase) || string.Equals(characterRecordId, "NobunagaBig_Boss", StringComparison.OrdinalIgnoreCase) || string.Equals(characterRecordId, "TakedaZombie_Boss", StringComparison.OrdinalIgnoreCase) || string.Equals(characterRecordId, "BlindSwordsman_ZMBig", StringComparison.OrdinalIgnoreCase))
		{
			GameObject gameObject6 = Resources.Load<GameObject>("fx/SvZ1Samurai/SamuraiPurpleSvZ2");
			if (gameObject6 != null)
			{
				Transform transform4 = FindExistingJoint(paperdoll, "body_effect");
				if (transform4 == null)
				{
					transform4 = modelRoot;
				}
				AutoPaperdoll.LabeledJoint labeledJoint6 = UpsertJoint(paperdoll, "svz1_purple_aura", transform4, new Vector3(0f, 0.5f, 0f));
				labeledJoint6.autoAttachPrefab = gameObject6;
			}
		}
		else if (string.Equals(text, "BlindSwordsmanBig", StringComparison.OrdinalIgnoreCase))
		{
			GameObject gameObject7 = Resources.Load<GameObject>("fx/SvZ1Samurai/SamuraiBlueSvZ2");
			if (gameObject7 != null)
			{
				Transform transform5 = FindExistingJoint(paperdoll, "body_effect");
				if (transform5 == null)
				{
					transform5 = modelRoot;
				}
				AutoPaperdoll.LabeledJoint labeledJoint7 = UpsertJoint(paperdoll, "svz1_blue_aura", transform5, new Vector3(0f, 0.5f, 0f));
				labeledJoint7.autoAttachPrefab = gameObject7;
			}
		}
		else if (string.Equals(characterRecordId, "CrawlingTorso_Charm", StringComparison.OrdinalIgnoreCase))
		{
			GameObject gameObject8 = Resources.Load<GameObject>("fx/SvZ1Samurai/SamuraiPurpleSvZ2");
			if (gameObject8 != null)
			{
				Transform transform6 = FindExistingJoint(paperdoll, "body_effect");
				if (transform6 == null)
				{
					transform6 = modelRoot;
				}
				AutoPaperdoll.LabeledJoint labeledJoint8 = UpsertJoint(paperdoll, "svz1_purple_aura", transform6, new Vector3(0f, 0.5f, 0f));
				labeledJoint8.autoAttachPrefab = gameObject8;
			}
		}
		else if (string.Equals(characterRecordId, "Oni_Blue", StringComparison.OrdinalIgnoreCase))
		{
			GameObject gameObject9 = Resources.Load<GameObject>("fx/SvZ1Samurai/SamuraiBlueOniSvZ2");
			if (gameObject9 != null)
			{
				Transform transform7 = FindExistingJoint(paperdoll, "body_effect");
				if (transform7 == null)
				{
					transform7 = modelRoot;
				}
				AutoPaperdoll.LabeledJoint labeledJoint9 = UpsertJoint(paperdoll, "svz1_blue_aura", transform7, new Vector3(0f, 0.5f, 0f));
				labeledJoint9.autoAttachPrefab = gameObject9;
			}
		}
		else if (string.Equals(characterRecordId, "UndeadShogun_Charm", StringComparison.OrdinalIgnoreCase))
		{
			GameObject gameObject10 = Resources.Load<GameObject>("fx/SvZ1Samurai/SamuraiGoldUndeadShogunSvZ2");
			if (gameObject10 != null)
			{
				Transform transform8 = FindExistingJoint(paperdoll, "body_effect");
				if (transform8 == null)
				{
					transform8 = modelRoot;
				}
				AutoPaperdoll.LabeledJoint labeledJoint10 = UpsertJoint(paperdoll, "svz1_gold_aura", transform8, new Vector3(0f, 0.5f, 0f));
				labeledJoint10.autoAttachPrefab = gameObject10;
			}
		}
		else if (string.Equals(text, "SamuraiSpearBig", StringComparison.OrdinalIgnoreCase))
		{
			GameObject gameObject11 = Resources.Load<GameObject>("fx/SvZ1Samurai/SamuraiPurpleSvZ2");
			if (gameObject11 != null)
			{
				Transform transform9 = FindExistingJoint(paperdoll, "body_effect");
				if (transform9 == null)
				{
					transform9 = modelRoot;
				}
				AutoPaperdoll.LabeledJoint labeledJoint11 = UpsertJoint(paperdoll, "svz1_purple_aura", transform9, new Vector3(-0.15f, 0.5f, 0f));
				labeledJoint11.autoAttachPrefab = gameObject11;
			}
		}
		else if (string.Equals(text, "TakedaBig", StringComparison.OrdinalIgnoreCase))
		{
			Transform joint = FindFirstJoint(modelRoot, "Takeda_spine_mid_jnt", "Takeda_spine_hi_jnt", "Takeda_spine_end_jnt");
			Transform joint2 = FindFirstJoint(modelRoot, "Takeda_head_a_jnt", "Takeda_head_b_jnt", "Takeda_neck_jnt");
			Transform joint3 = FindFirstJoint(modelRoot, "Takeda_spine_end_jnt", "Takeda_head_a_jnt", "Takeda_head_b_jnt");
			UpsertJoint(paperdoll, "body_effect", joint, new Vector3(0f, 0.1f, 0f));
			UpsertJoint(paperdoll, "head_effect", joint2, new Vector3(0f, 0.15f, 0f));
			UpsertJoint(paperdoll, "buff_icon", joint3, new Vector3(0f, 0.9f, 0f));
		}
		else if (ShouldAddDefaultHeroBuffIcon(text))
		{
			Transform transform10 = FindExistingJoint(paperdoll, "body_effect");
			if (transform10 != null)
			{
				UpsertJoint(paperdoll, "buff_icon", transform10, GetHeroBuffIconOffset(text));
			}
		}
	}

	private static bool ShouldAddDefaultHeroBuffIcon(string characterId)
	{
		return string.Equals(characterId, "HeroAbilities", StringComparison.OrdinalIgnoreCase) || string.Equals(characterId, "HeroAbility", StringComparison.OrdinalIgnoreCase) || string.Equals(characterId, "HeroAttack", StringComparison.OrdinalIgnoreCase) || string.Equals(characterId, "HeroBalanced", StringComparison.OrdinalIgnoreCase) || string.Equals(characterId, "HeroDefense", StringComparison.OrdinalIgnoreCase) || string.Equals(characterId, "HeroLeadership", StringComparison.OrdinalIgnoreCase);
	}

	private static Vector3 GetHeroBuffIconOffset(string characterId)
	{
		if (string.Equals(characterId, "HeroBalanced", StringComparison.OrdinalIgnoreCase))
		{
			return kHeroBalancedBuffIconOffset;
		}
		if (string.Equals(characterId, "HeroDefense", StringComparison.OrdinalIgnoreCase))
		{
			return kHeroDefenseBuffIconOffset;
		}
		if (string.Equals(characterId, "HeroLeadership", StringComparison.OrdinalIgnoreCase))
		{
			return kHeroLeadershipBuffIconOffset;
		}
		return kDefaultHeroBuffIconOffset;
	}

	private static Transform FindFirstJoint(Transform modelRoot, params string[] jointNames)
	{
		foreach (string text in jointNames)
		{
			Transform transform = ObjectUtils.FindTransformInChildren(modelRoot, (Transform t) => t.name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	private static Transform FindExistingJoint(AutoPaperdoll paperdoll, string label)
	{
		if (paperdoll == null || paperdoll.joints == null || string.IsNullOrEmpty(label))
		{
			return null;
		}
		AutoPaperdoll.LabeledJoint[] joints = paperdoll.joints;
		AutoPaperdoll.LabeledJoint[] array = joints;
		foreach (AutoPaperdoll.LabeledJoint labeledJoint in array)
		{
			if (labeledJoint != null && labeledJoint.joint != null && string.Equals(labeledJoint.label, label, StringComparison.OrdinalIgnoreCase))
			{
				return labeledJoint.joint;
			}
		}
		return null;
	}

	private static AutoPaperdoll.LabeledJoint UpsertJoint(AutoPaperdoll paperdoll, string label, Transform joint, Vector3 positionOffset)
	{
		if (paperdoll == null || joint == null || string.IsNullOrEmpty(label))
		{
			return null;
		}
		List<AutoPaperdoll.LabeledJoint> list = new List<AutoPaperdoll.LabeledJoint>();
		if (paperdoll.joints != null)
		{
			list.AddRange(paperdoll.joints);
		}
		AutoPaperdoll.LabeledJoint labeledJoint = list.Find((AutoPaperdoll.LabeledJoint item) => item != null && string.Equals(item.label, label, StringComparison.OrdinalIgnoreCase));
		if (labeledJoint == null)
		{
			labeledJoint = new AutoPaperdoll.LabeledJoint();
			labeledJoint.label = label;
			list.Add(labeledJoint);
		}
		labeledJoint.joint = joint;
		labeledJoint.transformOffset.position = positionOffset;
		labeledJoint.transformOffset.rotation = Vector3.zero;
		labeledJoint.transformOffset.scale = Vector3.zero;
		paperdoll.joints = list.ToArray();
		return labeledJoint;
	}
}
