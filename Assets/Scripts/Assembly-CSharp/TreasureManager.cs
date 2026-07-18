using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TreasureManager : MonoBehaviour
{
	public static TreasureManager Instance;

	public Board board;

	public float maxTimer;

	public bool first;

	public bool evacuated;

	public List<TreasureCardData> cardData;

	public List<TextMeshProUGUI> evaText;

	public TreasureTask.TaskType taskType;

	public Queue<TreasureTask> tasks;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public void GetCard(TreasureCardData data)
	{
	}

	private void Update()
	{
	}

	public void GetTask(TreasureTask.TaskType taskType)
	{
	}

	private void TaskUpdate()
	{
	}

	public void Evacuate()
	{
	}
}
