using System.Collections.Generic;
using UnityEngine;

public class InputActive
{
	private List<GameObject> activeObjects = new List<GameObject>();

	public bool HasActiveObject
	{
		get
		{
			return activeObjects.Count > 0;
		}
	}

	private void Add(GameObject activeObject)
	{
		if (activeObject != null && !activeObjects.Contains(activeObject))
		{
			activeObjects.Add(activeObject);
		}
	}

	private void Remove(InputCrawler crawler, InputCrawl crawl, bool sendExitEvent, List<GameObject> objectsToRemove)
	{
		for (int i = 0; i < objectsToRemove.Count; i++)
		{
			GameObject item = objectsToRemove[i];
			activeObjects.Remove(item);
			if (sendExitEvent && item != null)
			{
				SendExitEvent(crawler, crawl, item);
			}
		}
	}

	private void Change(InputCrawler crawler, InputCrawl crawl, List<GameObject> newObjects)
	{
		List<GameObject> objectsToRemove = new List<GameObject>();
		for (int i = 0; i < activeObjects.Count; i++)
		{
			GameObject obj = activeObjects[i];
			if (newObjects == null || !newObjects.Contains(obj))
			{
				objectsToRemove.Add(obj);
			}
		}
		Remove(crawler, crawl, true, objectsToRemove);
		activeObjects = newObjects ?? new List<GameObject>();
	}

	private void SendExitEvent(InputCrawler crawler, InputCrawl crawl, GameObject thisObject)
	{
		InputEvent inputEvent = new InputEvent(InputEvent.EEventType.OnCursorExit, crawl.inputEvent.Position, crawl.inputEvent.CursorIndex);
		inputEvent.Target = thisObject;
		crawler.SendImmediate(inputEvent, thisObject);
	}

	public void Update_Pre_Crawl(InputCrawler crawler, InputCrawl crawl)
	{
		switch (crawl.inputEvent.EventType)
		{
		case InputEvent.EEventType.OnCursorMove:
		{
			List<GameObject> objectsToRemove = new List<GameObject>();
			for (int i = 0; i < activeObjects.Count; i++)
			{
				GameObject obj = activeObjects[i];
				if (obj == null || crawl.Find_OriginalHits(obj) == null)
				{
					objectsToRemove.Add(obj);
				}
			}
			Remove(crawler, crawl, true, objectsToRemove);
			break;
		}
		case InputEvent.EEventType.OnCursorDown:
		case InputEvent.EEventType.OnCursorUp:
			activeObjects.Clear();
			break;
		}
	}

	public void Update_After_Crawl(InputCrawler crawler, InputCrawl crawl)
	{
		InputEvent.EEventType eventType = crawl.inputEvent.EventType;
		if (eventType == InputEvent.EEventType.OnCursorDown || eventType == InputEvent.EEventType.OnCursorMove)
		{
			Change(crawler, crawl, crawl.handledBy);
		}
	}
}
