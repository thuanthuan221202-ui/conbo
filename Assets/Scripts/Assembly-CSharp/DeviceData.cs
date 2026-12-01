using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class DeviceData : Dictionary<string, DeviceDataEntry>
{
	public DeviceDataEntry Current
	{
		get
		{
			if (!ContainsKey(ApplicationUtilities.UserID))
			{
				DeviceDataEntry deviceDataEntry = new DeviceDataEntry();
				deviceDataEntry.DeviceName = SystemInfo.deviceName;
				deviceDataEntry.ID = ApplicationUtilities.UserID;
				deviceDataEntry.SaveTime = DateTime.MinValue;
				this[ApplicationUtilities.UserID] = deviceDataEntry;
			}
			return this[ApplicationUtilities.UserID];
		}
	}

	public DeviceDataEntry Latest
	{
		get
		{
			DeviceDataEntry deviceDataEntry = null;
			DateTime dateTime = DateTime.MinValue;
			foreach (DeviceDataEntry value in base.Values)
			{
				DateTime saveTime = value.SaveTime;
				if (deviceDataEntry == null || saveTime > dateTime)
				{
					deviceDataEntry = value;
					dateTime = saveTime;
				}
			}
			return deviceDataEntry;
		}
	}

	public DeviceData()
		: base(1)
	{
		Reset();
	}

	public DeviceData(IDictionary<string, DeviceDataEntry> other)
		: base(other)
	{
	}

	public void Update()
	{
		DeviceDataEntry current = Current;
		current.DeviceName = SystemInfo.deviceName;
		current.SaveTime = ApplicationUtilities.Now;
	}

	public void SetIfNewer(DeviceDataEntry entry)
	{
		if (!ContainsKey(entry.ID) || entry.SaveTime > this[entry.ID].SaveTime)
		{
			this[entry.ID] = entry;
		}
	}

	public void Reset()
	{
		Clear();
		DeviceDataEntry deviceDataEntry = new DeviceDataEntry();
		deviceDataEntry.DeviceName = SystemInfo.deviceName;
		deviceDataEntry.ID = ApplicationUtilities.UserID;
		deviceDataEntry.SaveTime = DateTime.MinValue;
		this[ApplicationUtilities.UserID] = deviceDataEntry;
	}

	public void CopyFrom(DeviceData source)
	{
		if (object.ReferenceEquals(this, source))
		{
			return;
		}
		Clear();
		foreach (KeyValuePair<string, DeviceDataEntry> item in source)
		{
			this[item.Key] = item.Value;
		}
	}

	private const int kBinaryMagic = 0x32564444; // "DDV2"

	public void SerializeToStream(Stream stream)
	{
		BinaryWriter binaryWriter = new BinaryWriter(stream);
		try
		{
			binaryWriter.Write(kBinaryMagic);
			binaryWriter.Write(Count);
			foreach (DeviceDataEntry value in base.Values)
			{
				binaryWriter.Write(value.ID ?? string.Empty);
				binaryWriter.Write(value.DeviceName ?? string.Empty);
				binaryWriter.Write(value.SaveTime.ToBinary());
			}
		}
		catch (Exception)
		{
		}
		binaryWriter.Flush();
	}

	public void DeserializeFromStream(Stream stream)
	{
		BinaryReader binaryReader = new BinaryReader(stream);
		try
		{
			int firstInt = binaryReader.ReadInt32();
			if (firstInt == kBinaryMagic)
			{
				int count = binaryReader.ReadInt32();
				for (int i = 0; i < count; i++)
				{
					DeviceDataEntry entry = new DeviceDataEntry();
					entry.ID = binaryReader.ReadString();
					entry.DeviceName = binaryReader.ReadString();
					entry.SaveTime = DateTime.FromBinary(binaryReader.ReadInt64());
					SetIfNewer(entry);
				}
			}
			else
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				for (int i = 0; i < firstInt; i++)
				{
					Hashtable hashtable = (Hashtable)binaryFormatter.Deserialize(binaryReader.BaseStream);
					if (hashtable != null)
					{
						DeviceDataEntry ifNewer = new DeviceDataEntry(hashtable);
						SetIfNewer(ifNewer);
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
