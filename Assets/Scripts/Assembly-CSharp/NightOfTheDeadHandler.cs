using UnityEngine;

[AddComponentMenu("Game/NightOfTheDeadHandler")]
public class NightOfTheDeadHandler : AbilityHandler
{
	private static readonly DataBundleRecordKey kSoundTheme = new DataBundleRecordKey("Themes", "AbilityNightOfTheDead");

	private const float kMaxDuration = 10f;

	public override void Activate(Character executor)
	{
		base.Activate(executor);
		if (executor != null && !(executor.controller == null) && !(executor.controller.SoundPlayer == null))
		{
			executor.controller.SoundPlayer.PlaySoundEvent("Start", kSoundTheme);
		}
	}

	public override void Execute(Character executor)
	{
		float duration = Mathf.Min(10f, Extrapolate((AbilityLevelSchema als) => als.duration));
		if (WeakGlobalMonoBehavior<InGameImpl>.Exists)
		{
			WeakGlobalMonoBehavior<InGameImpl>.Instance.StartNightOfTheDeadInvincibility(duration, executor);
		}
		if (executor != null && executor.controller != null && base.schema.activateFX != null)
		{
			GameObject gameObject = executor.controller.SpawnEffectAtJoint(base.schema.activateFX, "body_effect", true);
			EffectKiller effectKiller = ((!(gameObject == null)) ? gameObject.GetComponent<EffectKiller>() : null);
			if (effectKiller != null)
			{
				effectKiller.effectPool = null;
			}
			RestartNightOfTheDeadFx(gameObject);
		}
	}

	private void RestartNightOfTheDeadFx(GameObject effectObject)
	{
		if (effectObject == null)
		{
			return;
		}
		ParticleEmitter[] componentsInChildren = effectObject.GetComponentsInChildren<ParticleEmitter>(true);
		ParticleEmitter[] array = componentsInChildren;
		foreach (ParticleEmitter particleEmitter in array)
		{
			if (particleEmitter != null)
			{
				particleEmitter.ClearParticles();
				particleEmitter.emit = false;
				particleEmitter.Emit();
			}
		}
		ParticleSystem[] componentsInChildren2 = effectObject.GetComponentsInChildren<ParticleSystem>(true);
		ParticleSystem[] array2 = componentsInChildren2;
		foreach (ParticleSystem particleSystem in array2)
		{
			if (particleSystem != null)
			{
				particleSystem.Stop();
				particleSystem.Clear();
				particleSystem.Play();
			}
		}
	}
}
