using System;
using System.Collections.Generic;

public static class EventManager
{
	private static readonly Dictionary<GameEvent, Action> enumEventDictionary;

	private static readonly Dictionary<GameEvent, Action<object>> enumEventWithDataDictionary;

	private static readonly HashSet<Action> dontDestroyListeners;

	private static readonly HashSet<Action<object>> dontDestroyListenersWithData;

	public static void AddListener(GameEvent eventName, Action listener, bool dontDestroy = false)
	{
	}

	public static void AddListener_obj(GameEvent eventName, Action<object> listener, bool dontDestroy = false)
	{
	}

	public static void RemoveListener(GameEvent eventName, Action listener)
	{
	}

	public static void RemoveListener(GameEvent eventName, Action<object> listener)
	{
	}

	public static void AddListenerOnce(GameEvent eventName, Action listener)
	{
	}

	public static void TriggerEvent(GameEvent eventName)
	{
	}

	public static void TriggerEvent(GameEvent eventName, object data)
	{
	}

	public static void ClearAllEvents()
	{
	}

	public static int GetListenerCount(GameEvent eventName)
	{
		return 0;
	}

	public static bool HasListener(GameEvent eventName)
	{
		return false;
	}

	public static void ForceClearAllEvents()
	{
	}

	public static int GetDontDestroyListenerCount()
	{
		return 0;
	}
}
