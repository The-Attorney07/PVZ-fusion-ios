using System;
using UnityEngine;

[Serializable]
public class AdvantureMission
{
	public Board board;

	public string description;

	public string complete1;

	public string complete2;

	public float timer;

	public bool end;

	public bool complete;

	public bool single;

	public MissionResult result;

	public MissionResult endResult;

	private MissionResult startEndResult;

	public Func<MissionResult> target;

	public Action onLook;

	public Func<(MissionResult result, int count)> onSubmit;

	public int needSubmitCount;

	public int submitCount;

	[SerializeField]
	private int count;

	public AdvantureLevel level;

	public int Count
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public void OnStart()
	{
	}

	public void Show(float time)
	{
	}

	public void OnUpdate()
	{
	}

	private void MissionComplete()
	{
	}

	public void Submit()
	{
	}

	public void LookProgress()
	{
	}

	public static void TryAddCount(AdvantureLevel level)
	{
	}

	public static void TryAddCount(AdvantureLevel level, int value)
	{
	}
}
