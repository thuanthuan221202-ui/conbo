using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InputExcluder
{
	private IndexSortedObjectList exclusiveInputContainers = new IndexSortedObjectList();

	private IndexSortedObjectList inclusiveInputContainers = new IndexSortedObjectList();

	public bool IsEmpty
	{
		get
		{
			exclusiveInputContainers.PruneDestroyed();
			return exclusiveInputContainers.IsEmpty;
		}
	}

	public void AddExclusiveInputContainer(GameObject container, int exclusiveLayer, InputLayerType layerType)
	{
		if (container == null)
		{
			return;
		}
		switch (layerType)
		{
		case InputLayerType.Exclusive:
			exclusiveInputContainers.Add(container, exclusiveLayer);
			break;
		case InputLayerType.Inclusive:
			inclusiveInputContainers.Add(container, exclusiveLayer);
			break;
		case InputLayerType.Normal:
			inclusiveInputContainers.Remove(container, exclusiveLayer);
			exclusiveInputContainers.Remove(container, exclusiveLayer);
			break;
		}
	}

	public void RemoveExclusiveInputContainer(GameObject container, int exclusiveLayer)
	{
		if (exclusiveLayer < 0)
		{
			exclusiveInputContainers.Remove(container);
			inclusiveInputContainers.Remove(container);
		}
		else
		{
			exclusiveInputContainers.Remove(container, exclusiveLayer);
			inclusiveInputContainers.Remove(container, exclusiveLayer);
		}
	}

	private bool TestAllowInput(InputTrace.HitInfo hit, List<GameObject> allowedList)
	{
		if (hit == null || hit.target == null || allowedList == null)
		{
			return false;
		}
		Transform targetTransform = hit.target.transform;
		for (int i = 0; i < allowedList.Count; i++)
		{
			GameObject allowed = allowedList[i];
			if (allowed != null && targetTransform.IsChildOf(allowed.transform))
			{
				return true;
			}
		}
		return false;
	}

	public List<GameObject> BuildAllowedInputGroups()
	{
		List<GameObject> allowedInputList = new List<GameObject>();
		exclusiveInputContainers.PruneDestroyed();
		inclusiveInputContainers.PruneDestroyed();
		IndexedObjectList highest = exclusiveInputContainers.Highest;
		if (highest == null)
		{
			return allowedInputList;
		}
		allowedInputList.AddRange(highest.objects);
		List<IndexedObjectList> list2 = inclusiveInputContainers.HigherOrEqual(highest.index);
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2[i] != null && list2[i].objects != null)
			{
				allowedInputList.AddRange(list2[i].objects);
			}
		}
		return allowedInputList;
	}

	public void FilterInput(ref List<InputTrace.HitInfo> hits)
	{
		if (IsEmpty || hits == null)
		{
			return;
		}
		List<GameObject> allowedList = BuildAllowedInputGroups();
		if (allowedList.Count == 0)
		{
			return;
		}
		List<InputTrace.HitInfo> filtered = new List<InputTrace.HitInfo>(hits.Count);
		for (int i = 0; i < hits.Count; i++)
		{
			if (TestAllowInput(hits[i], allowedList))
			{
				filtered.Add(hits[i]);
			}
		}
		hits = filtered;
	}
}
