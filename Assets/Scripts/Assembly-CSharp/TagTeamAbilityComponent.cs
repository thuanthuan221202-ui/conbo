using UnityEngine;

public class TagTeamAbilityComponent : MonoBehaviour
{
	public float DelayTime = 1f;

	private float mDelayTimer;

	public Hero TagHero;

	public string TagHeroID;

	private bool mAbilityTriggered;

	public AbilitySchema schema;

	public bool forceRightToLeftFlip;

	public bool forceMirroredSkeleton;

	private void Start()
	{
		mDelayTimer = DelayTime;
		ApplyTagHeroDirectionScale();
	}

	private void Update()
	{
		ApplyTagHeroDirectionScale();
		if (!(mDelayTimer >= 0f))
		{
			return;
		}
		if (!mAbilityTriggered)
		{
			mDelayTimer -= Time.deltaTime;
			if (mDelayTimer <= 0f)
			{
				mAbilityTriggered = true;
				TagHero.DoAbility(WeakGlobalMonoBehavior<InGameImpl>.Instance.TagAbilityID, true);
				mDelayTimer = DelayTime;
			}
		}
		else if (TagHero.isEffectivelyIdle)
		{
			mDelayTimer -= Time.deltaTime;
			if (mDelayTimer <= 0f)
			{
				GameObject obj = GameObjectPool.DefaultObjectPool.Acquire(schema.prop, TagHero.transform.position, Quaternion.identity);
				GameObjectPool.DefaultObjectPool.Release(obj, 1.5f);
				Object.Destroy(this);
				Object.Destroy(TagHero.controlledObject);
				TagHero.Destroy();
			}
		}
	}

	private void LateUpdate()
	{
		ApplyTagHeroDirectionScale();
	}

	private void ApplyTagHeroDirectionScale()
	{
		if (TagHero != null && !(TagHero.controlledObject == null))
		{
			if (!ModeAvailabilityRules.IsZombieExclusiveHeroId(TagHeroID))
			{
				TagHero.SetMirroredSkeleton(forceMirroredSkeleton);
			}
			Vector3 localScale = TagHero.controlledObject.transform.localScale;
			localScale.x = (forceRightToLeftFlip ? (0f - Mathf.Abs(localScale.x)) : Mathf.Abs(localScale.x));
			TagHero.controlledObject.transform.localScale = localScale;
		}
	}
}
