using System.Collections.Generic;
using UnityEngine;

public class SnakeManager : MonoBehaviour
{
	private enum Direction
	{
		Up = 0,
		Down = 1,
		Left = 2,
		Right = 3
	}

	public class SnakeLine
	{
		public LineRenderer line;

		public Plant plant1;

		public Plant plant2;

		public SnakeLine(Plant from, Plant to)
		{
		}

		public void UpdateLine()
		{
		}
	}

	public Board board;

	private Plant head;

	private Direction direction;

	private float moveTimer;

	private float summonTimer;

	private Present present;

	private int restPresent;

	private bool change;

	private List<SnakeLine> lines;

	private Plant Tail => null;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void MoveUpdate()
	{
	}

	private void MoveSnake(int theColumn, int theRow)
	{
	}

	private void UpdateLines()
	{
	}

	private void MoveBox(int theColumn, int theRow)
	{
	}

	private PlantType GetPlantType()
	{
		return default(PlantType);
	}

	private Vector2Int GetTargetGrid(int theColumn, int theRow)
	{
		return default(Vector2Int);
	}

	private void SummonUpdate()
	{
	}
}
