using System;
using System.IO;
using UnityEngine;

[DataBundleClass(Category = "Character", Comment = "Spawns Character GameObject")]
public class CharacterSchema
{
	[DataBundleKey]
	public string id;

	[DataBundleField(StaticResource = true, Group = (DataBundleResourceGroup.InGame | DataBundleResourceGroup.Preview))]
	public GameObject prefab;

	[DataBundleField(StaticResource = true, Group = (DataBundleResourceGroup.InGame | DataBundleResourceGroup.Preview))]
	public GameObject model;

	[DataBundleField(StaticResource = true, Group = (DataBundleResourceGroup.InGame | DataBundleResourceGroup.Preview))]
	public Material material;

	[DataBundleDefaultValue(1f)]
	public float scaleX = 1f;

	[DataBundleDefaultValue(1f)]
	public float scaleY = 1f;

	[DataBundleDefaultValue(1f)]
	public float scaleZ = 1f;

	public string animTagRoot;

	[DataBundleSchemaFilter(typeof(TaggedAnimPlayerSchema), false)]
	public DataBundleRecordKey taggedAnimPlayerData;

	[DataBundleSchemaFilter(typeof(JointSchema), false)]
	public DataBundleRecordTable paperdollData;

	[DataBundleSchemaFilter(typeof(CharacterModelControllerSchema), false)]
	public DataBundleRecordKey characterModelControllerData;

	[DataBundleSchemaFilter(typeof(USoundThemeSetSchema), false, DontFollowRecordLink = true)]
	public DataBundleRecordKey soundTheme;

	public DataBundleRecordTable Table { get; set; }

	public TaggedAnimPlayerSchema TaggedAnimPlayerData { get; set; }

	public JointSchema[] PaperdollData { get; set; }

	public CharacterModelControllerSchema CharacterModelControllerData { get; set; }

	public static CharacterSchema Initialize(DataBundleRecordKey record)
	{
		CharacterSchema characterSchema = null;
		if (!DataBundleRecordKey.IsNullOrEmpty(record))
		{
			characterSchema = DataBundleUtils.InitializeRecord<CharacterSchema>(record);
			if (characterSchema != null)
			{
				characterSchema.Initialize(record.Table);
			}
		}
		return characterSchema;
	}

	public void Initialize(string tableName)
	{
		Table = tableName;
		TaggedAnimPlayerData = TaggedAnimPlayerSchema.Initialize(taggedAnimPlayerData);
		if (!DataBundleRecordTable.IsNullOrEmpty(paperdollData))
		{
			PaperdollData = paperdollData.InitializeRecords<JointSchema>();
		}
		CharacterModelControllerData = CharacterModelControllerSchema.Initialize(characterModelControllerData);
	}

	private static bool IsMaterialUsable(Material material)
	{
		if (material == null || material.shader == null)
		{
			return false;
		}
		if (!material.shader.isSupported)
		{
			return false;
		}
		return !string.Equals(material.shader.name, "Hidden/InternalErrorShader", StringComparison.OrdinalIgnoreCase);
	}

	private static string GetFallbackMaterialPath(CharacterSchema schema, DataBundleRecordKey record)
	{
		string text = (DataBundleRecordKey.IsNullOrEmpty(record) ? schema.id : record.Key);
		if (string.IsNullOrEmpty(text) || text.IndexOf("SamuraiRifleman", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return null;
		}
		if (text.IndexOf("Platinum", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "characters/samuraiarcher/materials/sam_base_platinum_D";
		}
		if (text.IndexOf("Zombie", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "characters/samurairifleman/materials/sam_base_purple_rifle_zombie_D";
		}
		return "characters/samurairifleman/materials/sam_base_Rifle_purpleD";
	}

	private static Material ResolveMaterialOverride(CharacterSchema schema, DataBundleRecordKey record, Material currentMaterial)
	{
		Material result = BundleUtils.ValidateMaterial(schema.material);
		if (IsMaterialUsable(result))
		{
			return result;
		}
		string fallbackMaterialPath = GetFallbackMaterialPath(schema, record);
		if (!string.IsNullOrEmpty(fallbackMaterialPath))
		{
			Material result2 = BundleUtils.ValidateMaterial(Resources.Load(fallbackMaterialPath) as Material);
			if (IsMaterialUsable(result2))
			{
				return result2;
			}
		}
		result = BundleUtils.ValidateMaterial(currentMaterial);
		if (IsMaterialUsable(result))
		{
			return result;
		}
		return null;
	}

	private static bool IsSchemaId(CharacterSchema schema, DataBundleRecordKey record, string characterId)
	{
		if (string.IsNullOrEmpty(characterId))
		{
			return false;
		}
		if (!DataBundleRecordKey.IsNullOrEmpty(record) && string.Equals(record.Key, characterId, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return schema != null && string.Equals(schema.id, characterId, StringComparison.OrdinalIgnoreCase);
	}

	private static CharacterSchema ResolveVisualSchemaOverride(CharacterSchema schema, DataBundleRecordKey record)
	{
		if (!IsSchemaId(schema, record, "SuperFarmer_Platinum"))
		{
			return schema;
		}
		CharacterSchema characterSchema = Initialize(new DataBundleRecordKey("Character", "SuperFarmer"));
		if (characterSchema != null)
		{
			if (characterSchema.model == null)
			{
				characterSchema.model = Resources.Load("Characters/farmerupgrade/farmerupgrade") as GameObject;
			}
			return characterSchema;
		}
		return schema;
	}

	public static GameObject Deserialize(DataBundleRecordKey record)
	{
		CharacterSchema schema = Initialize(record);
		return Deserialize(schema, true, record);
	}

	public static GameObject Deserialize(DataBundleRecordKey record, bool includeSounds)
	{
		CharacterSchema schema = Initialize(record);
		return Deserialize(schema, includeSounds, record);
	}

	public static GameObject Deserialize(CharacterSchema schema)
	{
		return Deserialize(schema, true, null);
	}

	public static GameObject Deserialize(CharacterSchema schema, bool includeSounds)
	{
		return Deserialize(schema, includeSounds, null);
	}

	public static GameObject Deserialize(CharacterSchema schema, DataBundleRecordKey record)
	{
		return Deserialize(schema, true, record);
	}

	private static GameObject Deserialize(CharacterSchema schema, bool includeSounds, DataBundleRecordKey record)
	{
		if (schema == null)
		{
			return null;
		}
		CharacterSchema characterSchema = ResolveVisualSchemaOverride(schema, record);
		GameObject gameObject = SchemaFieldAdapter.Deserialize(schema.prefab);
		if (gameObject != null)
		{
			Transform transform = gameObject.transform;
			gameObject.name = schema.id;
			GameObject gameObject2 = SchemaFieldAdapter.Deserialize(characterSchema.model);
			if (gameObject2 != null)
			{
				gameObject2.name = characterSchema.model.name;
				Transform transform2 = gameObject2.transform;
				transform2.parent = transform;
				transform2.localScale = new Vector3(schema.scaleX, schema.scaleY, schema.scaleZ);
				Renderer componentInChildren = gameObject2.GetComponentInChildren<Renderer>();
				if (componentInChildren != null)
				{
					Material material = ResolveMaterialOverride(schema, record, componentInChildren.sharedMaterial);
					if (material != null)
					{
						componentInChildren.sharedMaterial = material;
					}
				}
			}
			TaggedAnimPlayer component = gameObject.GetComponent<TaggedAnimPlayer>();
			string resourcePath;
			if (string.IsNullOrEmpty(characterSchema.animTagRoot))
			{
				string assetPath = SchemaFieldAdapter.GetAssetPath(typeof(CharacterSchema), characterSchema.Table, characterSchema.id, "model");
				if (!string.IsNullOrEmpty(assetPath) && assetPath.IndexOf("Takeda/TakedaPF", System.StringComparison.OrdinalIgnoreCase) != -1)
				{
					resourcePath = "Characters/TakedaHorse/takedahorse";
				}
				else
				{
					resourcePath = FileUtil.GetResourcePath(assetPath);
				}
			}
			else
			{
				resourcePath = characterSchema.animTagRoot;
			}
			component.overrideAnimFolder = null;
			TaggedAnimPlayerAdapter.Deserialize(component, gameObject2, resourcePath, characterSchema.TaggedAnimPlayerData);
			component.alsoPlayOnAllChildren = true;
			if (gameObject2 != null)
			{
				Animation[] componentsInChildren = gameObject2.GetComponentsInChildren<Animation>(true);
				Animation[] array = componentsInChildren;
				foreach (Animation animation in array)
				{
					if (animation != null)
					{
						animation.Stop();
						component.RegisterNewChildAnimationPlayer(animation);
					}
				}
			}
			AutoPaperdoll component2 = gameObject.GetComponent<AutoPaperdoll>();
			string characterRecordId = (DataBundleRecordKey.IsNullOrEmpty(record) ? schema.id : record.Key);
			AutoPaperdollAdapter.Deserialize(component2, gameObject2, characterSchema.PaperdollData, characterRecordId);
			CharacterModelController component3 = gameObject.GetComponent<CharacterModelController>();
			CharacterModelControllerSchemaAdapter.Deserialize(component3, characterSchema.CharacterModelControllerData);
			if (includeSounds && WeakGlobalMonoBehavior<InGameImpl>.Instance != null)
			{
				UdamanSoundThemePlayer component4 = gameObject.GetComponent<UdamanSoundThemePlayer>();
				if ((bool)component4)
				{
					component4.soundThemeKey = schema.soundTheme;
				}
				if (SingletonSpawningMonoBehaviour<USoundThemeManager>.Exists)
				{
					SingletonSpawningMonoBehaviour<USoundThemeManager>.Instance.GetSoundTheme(schema.soundTheme);
				}
			}
		}
		return gameObject;
	}
}
