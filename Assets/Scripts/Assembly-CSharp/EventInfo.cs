using UnityEngine.Events;

public class EventInfo : IEventInfo
{
	public UnityAction actions;

	public EventInfo(UnityAction action)
	{
	}
}
public class EventInfo<T> : IEventInfo
{
	public UnityAction actions;

	public EventInfo(UnityAction action)
	{
	}
}
