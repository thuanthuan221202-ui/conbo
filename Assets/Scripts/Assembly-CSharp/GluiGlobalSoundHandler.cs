using UnityEngine;

[RequireComponent(typeof(UdamanSoundThemePlayer))]
[AddComponentMenu("Glui Sound/Global Sound Handler")]
public class GluiGlobalSoundHandler : MonoBehaviour, IGluiSoundHandler
{
	private UdamanSoundThemePlayer soundPlayer;

	private static GluiGlobalSoundHandler gGluiGlobalSoundHandler;

	public static GluiGlobalSoundHandler Instance
	{
		get
		{
			return gGluiGlobalSoundHandler;
		}
		set
		{
			gGluiGlobalSoundHandler = value;
		}
	}

	public void Awake()
	{
		Instance = this;
		soundPlayer = (UdamanSoundThemePlayer)base.gameObject.GetComponent(typeof(UdamanSoundThemePlayer));
	}

	public void OnDestroy()
	{
		if (gGluiGlobalSoundHandler == this)
		{
			gGluiGlobalSoundHandler = null;
		}
	}

	public bool HandleSound(string sound, GameObject sender)
	{
		if (soundPlayer == null)
		{
			return false;
		}
		USoundThemeEventClip uSoundThemeEventClip = soundPlayer.PlaySoundEvent(sound);
		return uSoundThemeEventClip;
	}

	public USoundThemeEventClip PlaySoundEvent(string sound)
	{
		if (soundPlayer == null)
		{
			return null;
		}
		return soundPlayer.PlaySoundEvent(sound);
	}
}
