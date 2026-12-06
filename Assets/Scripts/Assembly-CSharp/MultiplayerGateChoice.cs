using UnityEngine;

public class MultiplayerGateChoice
{
	public readonly bool useZombieGate;

	public readonly int level;

	public readonly string displayName;

	public readonly string description;

	public readonly Texture2D icon;

	public string dataTable
	{
		get
		{
			return useZombieGate ? "ZombieGate" : "Gate";
		}
	}

	public MultiplayerGateChoice(bool useZombieGate)
	{
		this.useZombieGate = useZombieGate;
		level = (useZombieGate ? Singleton<Profile>.Instance.zombieBaseLevel : Singleton<Profile>.Instance.classicBaseLevel);
		displayName = StringUtils.GetStringFromStringRef("MenuFixedStrings", useZombieGate ? "Menu_ZombieGate" : "Menu_Gate");
		description = displayName + "\nLEVEL " + level + "\nThis gate will be used for your multiplayer defense.";
		icon = LoadIcon();
	}

	private Texture2D LoadIcon()
	{
		TextDBSchema[] data = DataBundleUtils.InitializeRecords<TextDBSchema>(dataTable);
		string path = data.GetString(TextDBSchema.LevelKey("icon", level));
		SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource(path, 1);
		if (cachedResource != null)
		{
			return cachedResource.Resource as Texture2D;
		}
		return null;
	}
}
