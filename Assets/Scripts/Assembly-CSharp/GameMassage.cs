using System.Collections.Generic;
using UnityEngine.Events;

public class GameMassage
{
	private static GameMassage _instance;

	private readonly Dictionary<string, EventInfo> _eventDic;

	public static GameMassage Instance => null;

	public void AddEventListener(string name, UnityAction action)
	{
	}

	public void EventTrigger(string name)
	{
	}

	public void AddEventListener<T>(string name, UnityAction action)
	{
	}

	public void EventTrigger<T>(string name)
	{
	}

	public void RemoveEventLister(string name, UnityAction action)
	{
	}

	public void Clear()
	{
	}
}
