using System.Collections.Generic;
using UnityEngine;

public class IndexSortedObjectList
{
	private List<IndexedObjectList> indexedObjectList = new List<IndexedObjectList>();

	public bool IsEmpty
	{
		get
		{
			return indexedObjectList.Count == 0;
		}
	}

	public IndexedObjectList Highest
	{
		get
		{
			if (indexedObjectList.Count > 0)
			{
				return indexedObjectList[indexedObjectList.Count - 1];
			}
			return null;
		}
	}

	public void PruneDestroyed()
	{
		for (int i = indexedObjectList.Count - 1; i >= 0; i--)
		{
			IndexedObjectList entry = indexedObjectList[i];
			if (entry == null || entry.objects == null)
			{
				indexedObjectList.RemoveAt(i);
				continue;
			}
			for (int j = entry.objects.Count - 1; j >= 0; j--)
			{
				if (entry.objects[j] == null)
				{
					entry.objects.RemoveAt(j);
				}
			}
			if (entry.objects.Count == 0)
			{
				indexedObjectList.RemoveAt(i);
			}
		}
	}

	public void Add(GameObject newObject, int index)
	{
		IndexedObjectList entry = Find(index);
		if (entry == null)
		{
			entry = Add(index);
		}
		if (!entry.objects.Contains(newObject))
		{
			entry.objects.Add(newObject);
		}
	}

	private IndexedObjectList Add(int index)
	{
		IndexedObjectList entry = new IndexedObjectList();
		entry.index = index;
		int num = -1;
		for (int i = 0; i < indexedObjectList.Count; i++)
		{
			if (indexedObjectList[i].index > index)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			indexedObjectList.Add(entry);
		}
		else
		{
			indexedObjectList.Insert(num, entry);
		}
		return entry;
	}

	public void Remove(GameObject newObject)
	{
		for (int i = indexedObjectList.Count - 1; i >= 0; i--)
		{
			IndexedObjectList entry = indexedObjectList[i];
			entry.objects.Remove(newObject);
			if (entry.objects.Count == 0)
			{
				indexedObjectList.RemoveAt(i);
			}
		}
	}

	public void Remove(GameObject newObject, int index)
	{
		IndexedObjectList entry = Find(index);
		if (entry != null)
		{
			entry.objects.Remove(newObject);
			if (entry.objects.Count == 0)
			{
				indexedObjectList.Remove(entry);
			}
		}
	}

	public IndexedObjectList Find(int index)
	{
		for (int i = 0; i < indexedObjectList.Count; i++)
		{
			if (indexedObjectList[i].index == index)
			{
				return indexedObjectList[i];
			}
		}
		return null;
	}

	public List<IndexedObjectList> HigherOrEqual(int index)
	{
		List<IndexedObjectList> result = new List<IndexedObjectList>();
		for (int i = 0; i < indexedObjectList.Count; i++)
		{
			if (indexedObjectList[i].index >= index)
			{
				result.Add(indexedObjectList[i]);
			}
		}
		return result;
	}
}
