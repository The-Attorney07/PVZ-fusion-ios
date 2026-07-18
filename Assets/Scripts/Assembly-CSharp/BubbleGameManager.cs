using System.Collections.Generic;
using TMPro;
using UnityEngine;
using com.cyborgAssets.inspectorButtonPro;

public class BubbleGameManager : MonoBehaviour
{
	public List<GameObject> allBalls;

	public List<GameObject> restBalls;

	public int maxColumn;

	public int maxRow;

	public Board board;

	public List<BubbleGameItem> bubbles;

	public Queue<BubbleGameItem> destoryBubbles;

	public readonly float bubbleRadius;

	public bool firstOdd;

	public bool clearing;

	public int punishCount;

	public int difficulty;

	public TextMeshPro restText;

	private readonly Vector3 offset;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public void FailClear()
	{
	}

	private void FixedUpdate()
	{
	}

	private void UpdateRestType()
	{
	}

	[ProButton]
	public void AddColumn(int count)
	{
	}

	private void InitBalls()
	{
	}

	private void CreateBubbleAtPosition(int column, int row, bool odd)
	{
	}

	private Vector3 GetPosition(int column, int row, bool offset = true)
	{
		return default(Vector3);
	}

	public BubbleGameItem GetBubble(Vector3 spawnPosition)
	{
		return null;
	}

	public void AttachToGrid(BubbleGameItem bubble, bool land)
	{
	}

	private bool IsPositionOccupied(int theColumn, int theRow)
	{
		return false;
	}

	private Vector2Int FindEmptyAdjacentPosition(int gridX, int gridY)
	{
		return default(Vector2Int);
	}
}
