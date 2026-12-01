using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;

public static class DataBundleBinaryIO
{
	private const uint MagicStringList = 0x31534244u; // "DBS1"
	private const uint MagicHashtable = 0x31484244u;  // "DBH1"
	private const uint MagicAssetInfo = 0x31484142u;  // "BAH1"

	private const byte KeyNull = 0;
	private const byte KeyInt64 = 1;
	private const byte KeyString = 2;

	private const byte ValNull = 0;
	private const byte ValInt32 = 1;
	private const byte ValInt64 = 2;
	private const byte ValSingle = 3;
	private const byte ValBoolean = 4;
	private const byte ValString = 5;
	private const byte ValLongList = 6;
	private const byte ValKnownEnum = 7;
	private const byte ValGenericEnum = 8;

	private const byte EnumDesignerOp = 0;
	private const byte EnumMusicSourceID = 1;
	private const byte EnumMusicFadeStyle = 2;
	private const byte EnumAchievementType = 3;
	private const byte EnumInheritTransform = 4;
	private const byte EnumInputLayerType = 5;
	private const byte EnumDailyRewardType = 6;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void ForceInvariantCulture()
	{
		try
		{
			CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
			CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;
			Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
		}
		catch (Exception)
		{
		}
	}

	public static string GetBinaryPath(string legacyPath)
	{
		return legacyPath + ".bin";
	}

	public static bool TryReadBytes(string path, out byte[] data)
	{
		data = null;
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		if (Application.platform != RuntimePlatform.Android && !path.Contains("://"))
		{
			if (!File.Exists(path))
			{
				return false;
			}
			data = File.ReadAllBytes(path);
			return data != null && data.Length > 0;
		}
		try
		{
			using (WWW www = new WWW(path))
			{
				while (!www.isDone)
				{
				}
				if (string.IsNullOrEmpty(www.error) && www.bytes != null && www.bytes.Length > 0)
				{
					data = www.bytes;
					return true;
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private static void WriteNullableString(BinaryWriter writer, string value)
	{
		if (value == null)
		{
			writer.Write((byte)0);
		}
		else
		{
			writer.Write((byte)1);
			writer.Write(value);
		}
	}

	private static string ReadNullableString(BinaryReader reader)
	{
		byte flag = reader.ReadByte();
		if (flag == 0)
		{
			return null;
		}
		return reader.ReadString();
	}

	public static void WriteStringList(string path, List<string> list)
	{
		using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
		using (BinaryWriter writer = new BinaryWriter(fs, Encoding.UTF8))
		{
			writer.Write(MagicStringList);
			int count = (list != null) ? list.Count : 0;
			writer.Write(count);
			for (int i = 0; i < count; i++)
			{
				WriteNullableString(writer, list[i]);
			}
		}
	}

	public static List<string> ReadStringList(byte[] bytes)
	{
		if (bytes == null || bytes.Length < 8)
		{
			return null;
		}
		using (MemoryStream ms = new MemoryStream(bytes))
		using (BinaryReader reader = new BinaryReader(ms, Encoding.UTF8))
		{
			uint magic = reader.ReadUInt32();
			if (magic != MagicStringList)
			{
				throw new InvalidDataException("Invalid StringList binary magic: 0x" + magic.ToString("X8"));
			}
			int count = reader.ReadInt32();
			List<string> list = new List<string>(count);
			for (int i = 0; i < count; i++)
			{
				list.Add(ReadNullableString(reader));
			}
			return list;
		}
	}

	public static void WriteBundleAssetInfo(string path, Dictionary<short, List<short>> assetToBundle, Dictionary<short, List<short>> bundleDeps)
	{
		using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
		using (BinaryWriter writer = new BinaryWriter(fs, Encoding.UTF8))
		{
			writer.Write(MagicAssetInfo);
			WriteShortListDict(writer, assetToBundle);
			WriteShortListDict(writer, bundleDeps);
		}
	}

	public static void ReadBundleAssetInfo(byte[] bytes, out Dictionary<short, List<short>> assetToBundle, out Dictionary<short, List<short>> bundleDeps)
	{
		using (MemoryStream ms = new MemoryStream(bytes))
		using (BinaryReader reader = new BinaryReader(ms, Encoding.UTF8))
		{
			uint magic = reader.ReadUInt32();
			if (magic != MagicAssetInfo)
			{
				throw new InvalidDataException("Invalid BundleAssetInfo binary magic: 0x" + magic.ToString("X8"));
			}
			assetToBundle = ReadShortListDict(reader);
			bundleDeps = ReadShortListDict(reader);
		}
	}

	private static void WriteShortListDict(BinaryWriter writer, Dictionary<short, List<short>> dict)
	{
		int count = (dict != null) ? dict.Count : 0;
		writer.Write(count);
		if (dict == null)
		{
			return;
		}
		foreach (KeyValuePair<short, List<short>> kv in dict)
		{
			writer.Write(kv.Key);
			List<short> vals = kv.Value;
			int vcount = (vals != null) ? vals.Count : 0;
			writer.Write(vcount);
			for (int i = 0; i < vcount; i++)
			{
				writer.Write(vals[i]);
			}
		}
	}

	private static Dictionary<short, List<short>> ReadShortListDict(BinaryReader reader)
	{
		int count = reader.ReadInt32();
		Dictionary<short, List<short>> dict = new Dictionary<short, List<short>>(count);
		for (int i = 0; i < count; i++)
		{
			short key = reader.ReadInt16();
			int vcount = reader.ReadInt32();
			List<short> vals = new List<short>(vcount);
			for (int j = 0; j < vcount; j++)
			{
				vals.Add(reader.ReadInt16());
			}
			dict[key] = vals;
		}
		return dict;
	}

	public static void WriteHashtable(string path, Hashtable ht)
	{
		using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
		using (BinaryWriter writer = new BinaryWriter(fs, Encoding.UTF8))
		{
			writer.Write(MagicHashtable);
			int count = (ht != null) ? ht.Count : 0;
			writer.Write(count);
			if (ht == null)
			{
				return;
			}
			foreach (DictionaryEntry entry in ht)
			{
				object key = entry.Key;
				if (key is long)
				{
					writer.Write(KeyInt64);
					writer.Write((long)key);
				}
				else if (key is string)
				{
					writer.Write(KeyString);
					writer.Write((string)key);
				}
				else if (key == null)
				{
					writer.Write(KeyNull);
				}
				else
				{
					throw new InvalidDataException("Unsupported DataBundle hashtable key type: " + key.GetType().FullName);
				}

				object val = entry.Value;
				if (val == null)
				{
					writer.Write(ValNull);
				}
				else if (val is int)
				{
					writer.Write(ValInt32);
					writer.Write((int)val);
				}
				else if (val is long)
				{
					writer.Write(ValInt64);
					writer.Write((long)val);
				}
				else if (val is float)
				{
					writer.Write(ValSingle);
					writer.Write((float)val);
				}
				else if (val is bool)
				{
					writer.Write(ValBoolean);
					writer.Write((bool)val);
				}
				else if (val is string)
				{
					writer.Write(ValString);
					writer.Write((string)val);
				}
				else if (val is List<long>)
				{
					List<long> list = (List<long>)val;
					writer.Write(ValLongList);
					writer.Write(list.Count);
					for (int i = 0; i < list.Count; i++)
					{
						writer.Write(list[i]);
					}
				}
				else if (val is DesignerVariables.Operation)
				{
					writer.Write(ValKnownEnum);
					writer.Write(EnumDesignerOp);
					writer.Write((int)(DesignerVariables.Operation)val);
				}
				else if (val is UMusicManager.MusicSourceID)
				{
					writer.Write(ValKnownEnum);
					writer.Write(EnumMusicSourceID);
					writer.Write((int)(UMusicManager.MusicSourceID)val);
				}
				else if (val is UMusicManager.FadeStyle)
				{
					writer.Write(ValKnownEnum);
					writer.Write(EnumMusicFadeStyle);
					writer.Write((int)(UMusicManager.FadeStyle)val);
				}
				else if (val is Achievements.AchievementType)
				{
					writer.Write(ValKnownEnum);
					writer.Write(EnumAchievementType);
					writer.Write((int)(Achievements.AchievementType)val);
				}
				else if (val is GluiState_MetadataSchema.InheritTransform)
				{
					writer.Write(ValKnownEnum);
					writer.Write(EnumInheritTransform);
					writer.Write((int)(GluiState_MetadataSchema.InheritTransform)val);
				}
				else if (val is InputLayerType)
				{
					writer.Write(ValKnownEnum);
					writer.Write(EnumInputLayerType);
					writer.Write((int)(InputLayerType)val);
				}
				else if (val is DailyRewardSchema.Type)
				{
					writer.Write(ValKnownEnum);
					writer.Write(EnumDailyRewardType);
					writer.Write((int)(DailyRewardSchema.Type)val);
				}
				else if (val.GetType().IsEnum)
				{
					writer.Write(ValGenericEnum);
					writer.Write(val.GetType().FullName);
					writer.Write(Convert.ToInt32(val));
				}
				else
				{
					throw new InvalidDataException("Unsupported DataBundle hashtable value type: " + val.GetType().FullName);
				}
			}
		}
	}

	public static Hashtable ReadHashtable(byte[] bytes)
	{
		if (bytes == null || bytes.Length < 8)
		{
			return null;
		}
		using (MemoryStream ms = new MemoryStream(bytes))
		using (BinaryReader reader = new BinaryReader(ms, Encoding.UTF8))
		{
			uint magic = reader.ReadUInt32();
			if (magic != MagicHashtable)
			{
				throw new InvalidDataException("Invalid DataBundle hashtable binary magic: 0x" + magic.ToString("X8"));
			}
			int count = reader.ReadInt32();
			Hashtable ht = new Hashtable(count);
			for (int i = 0; i < count; i++)
			{
				byte keyTag = reader.ReadByte();
				object key;
				switch (keyTag)
				{
				case KeyInt64:
					key = reader.ReadInt64();
					break;
				case KeyString:
					key = reader.ReadString();
					break;
				default:
					throw new InvalidDataException("Unknown DataBundle key tag: " + keyTag);
				}

				byte valTag = reader.ReadByte();
				object val;
				switch (valTag)
				{
				case ValNull:
					val = null;
					break;
				case ValInt32:
					val = reader.ReadInt32();
					break;
				case ValInt64:
					val = reader.ReadInt64();
					break;
				case ValSingle:
					val = reader.ReadSingle();
					break;
				case ValBoolean:
					val = reader.ReadBoolean();
					break;
				case ValString:
					val = reader.ReadString();
					break;
				case ValLongList:
				{
					int lcount = reader.ReadInt32();
					List<long> list = new List<long>(lcount);
					for (int j = 0; j < lcount; j++)
					{
						list.Add(reader.ReadInt64());
					}
					val = list;
					break;
				}
				case ValKnownEnum:
				{
					byte enumId = reader.ReadByte();
					int raw = reader.ReadInt32();
					switch (enumId)
					{
					case EnumDesignerOp:
						val = (DesignerVariables.Operation)raw;
						break;
					case EnumMusicSourceID:
						val = (UMusicManager.MusicSourceID)raw;
						break;
					case EnumMusicFadeStyle:
						val = (UMusicManager.FadeStyle)raw;
						break;
					case EnumAchievementType:
						val = (Achievements.AchievementType)raw;
						break;
					case EnumInheritTransform:
						val = (GluiState_MetadataSchema.InheritTransform)raw;
						break;
					case EnumInputLayerType:
						val = (InputLayerType)raw;
						break;
					case EnumDailyRewardType:
						val = (DailyRewardSchema.Type)raw;
						break;
					default:
						val = raw;
						break;
					}
					break;
				}
				case ValGenericEnum:
				{
					string typeName = reader.ReadString();
					int raw = reader.ReadInt32();
					Type t = Type.GetType(typeName);
					val = (t != null && t.IsEnum) ? Enum.ToObject(t, raw) : (object)raw;
					break;
				}
				default:
					throw new InvalidDataException("Unknown DataBundle value tag: " + valTag);
				}

				ht[key] = val;
			}
			return ht;
		}
	}
}
