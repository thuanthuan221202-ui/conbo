using System;
using UnityEngine;

public class GenericPopupZombieTheme : MonoBehaviour
{
	public const string ThemeFlagKey = "GENERIC_POPUP_ZOMBIE_SWAP_HINT_THEME";

	private const string kZombieExitButtonPath = "Assets/Resources/ui/textures/dynamicicons/misc/T_Button_Exit_ZM.png";

	private const float kPressedGreenThreshold = 0.7f;

	private static readonly Color kRoyalBlue = new Color(65f / 255f, 105f / 255f, 225f / 255f, 1f);

	private static Texture2D sZombieExitButtonTexture;

	private void Start()
	{
		if (ShouldApplyZombieTheme())
		{
			ApplyWidgetColor("nSlice_ScrollA", kRoyalBlue);
			ApplyWidgetColor("nSlice_ScrollB", kRoyalBlue);
			ApplyButtonBaseColors();
			ApplyCloseButtonTheme();
			OverridePressedButtonTints();
		}
	}

	private bool ShouldApplyZombieTheme()
	{
		if (!SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Exists)
		{
			return false;
		}
		GluiPersistentDataCache instance = SingletonSpawningMonoBehaviour<GluiPersistentDataCache>.Instance;
		object data = instance.GetData("GENERIC_POPUP_ZOMBIE_SWAP_HINT_THEME");
		instance.Remove("GENERIC_POPUP_ZOMBIE_SWAP_HINT_THEME");
		return data is bool && (bool)data;
	}

	private void ApplyWidgetColor(string childName, Color color)
	{
		GluiWidget gluiWidget = base.gameObject.FindChildComponent<GluiWidget>(childName);
		if (gluiWidget != null)
		{
			gluiWidget.Color = color;
		}
	}

	private void ApplyButtonBaseColors()
	{
		GluiWidget[] componentsInChildren = base.gameObject.GetComponentsInChildren<GluiWidget>(true);
		GluiWidget[] array = componentsInChildren;
		foreach (GluiWidget gluiWidget in array)
		{
			if (gluiWidget != null && string.Equals(gluiWidget.gameObject.name, "Art_ButtonBase", StringComparison.Ordinal))
			{
				gluiWidget.Color = kRoyalBlue;
			}
		}
	}

	private void ApplyCloseButtonTheme()
	{
		GluiWidget gluiWidget = base.gameObject.FindChildComponent<GluiWidget>("Art_Close");
		if (!(gluiWidget == null))
		{
			Texture2D zombieExitButtonTexture = GetZombieExitButtonTexture();
			if (zombieExitButtonTexture != null)
			{
				gluiWidget.AtlasRect = new Rect(0f, 0f, 1f, 1f);
				gluiWidget.Texture = zombieExitButtonTexture;
			}
		}
	}

	private Texture2D GetZombieExitButtonTexture()
	{
		if (sZombieExitButtonTexture == null)
		{
			SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource("Assets/Resources/ui/textures/dynamicicons/misc/T_Button_Exit_ZM.png", 1);
			if (cachedResource != null)
			{
				sZombieExitButtonTexture = cachedResource.Resource as Texture2D;
			}
		}
		return sZombieExitButtonTexture;
	}

	private void OverridePressedButtonTints()
	{
		GluiButtonTintAction[] componentsInChildren = base.gameObject.GetComponentsInChildren<GluiButtonTintAction>(true);
		GluiButtonTintAction[] array = componentsInChildren;
		foreach (GluiButtonTintAction gluiButtonTintAction in array)
		{
			if (gluiButtonTintAction != null && string.Equals(gluiButtonTintAction.State, "Pressed", StringComparison.OrdinalIgnoreCase) && gluiButtonTintAction.Target != null && string.Equals(gluiButtonTintAction.Target.name, "Art_ButtonBase", StringComparison.Ordinal) && IsPressedGreenTint(gluiButtonTintAction.TintColor))
			{
				gluiButtonTintAction.TintColor = kRoyalBlue;
			}
		}
	}

	private bool IsPressedGreenTint(Color color)
	{
		return color.g >= 0.7f && color.r <= 0.1f && color.b <= 0.1f;
	}
}
