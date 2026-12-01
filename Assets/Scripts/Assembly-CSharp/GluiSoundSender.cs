using System;
using UnityEngine;

[AddComponentMenu("")]
public class GluiSoundSender
{
	public static void SendGluiSound(string sound, GameObject sender)
	{
		if (!string.IsNullOrEmpty(sound) && GluiGlobalSoundHandler.Instance != null)
		{
			try
			{
				GluiGlobalSoundHandler.Instance.HandleSound(sound, sender);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[GluiSoundSender] Sound '" + sound + "' failed: " + ex);
			}
		}
	}
}
