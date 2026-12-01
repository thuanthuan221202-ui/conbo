using System;
using UnityEngine;

[AddComponentMenu("Quality Settings/Language Object Filter")]
public class LanguageObjectFilter : MonoBehaviour
{
	[Serializable]
	public class FilterSetting
	{
		public string[] onlyForLanguages;

		public string[] notForLanguages;

		public GameObject[] objects;
	}

	public bool destroyOnDebug;

	public FilterSetting[] settings;

	private void Awake()
	{
		if (settings == null)
		{
			return;
		}
		string language = BundleUtils.GetSystemLanguage();
		FilterSetting[] array = settings;
		foreach (FilterSetting filterSetting in array)
		{
			bool flag = true;
			if (filterSetting.onlyForLanguages != null)
			{
				for (int li = 0; li < filterSetting.onlyForLanguages.Length; li++)
				{
					if (language.StartsWith(filterSetting.onlyForLanguages[li], StringComparison.OrdinalIgnoreCase))
					{
						flag = false;
						break;
					}
				}
			}
			if (!flag && filterSetting.notForLanguages != null)
			{
				for (int li = 0; li < filterSetting.notForLanguages.Length; li++)
				{
					if (language.StartsWith(filterSetting.notForLanguages[li], StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				continue;
			}
			GameObject[] objects = filterSetting.objects;
			foreach (GameObject gameObject in objects)
			{
				if (gameObject != null)
				{
					if (!destroyOnDebug || !Debug.isDebugBuild)
					{
						gameObject.SetActive(false);
					}
					else
					{
						UnityEngine.Object.DestroyImmediate(gameObject);
					}
				}
			}
		}
	}
}
