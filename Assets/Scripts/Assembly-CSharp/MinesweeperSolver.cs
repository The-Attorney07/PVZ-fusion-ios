using System.Collections.Generic;
using UnityEngine;

public static class MinesweeperSolver
{
	private class Constraint
	{
		public List<Vector2Int> variables;

		public int sum;

		public Constraint(List<Vector2Int> vars, int s)
		{
		}
	}

	private class GameState
	{
		public bool[,] revealed;

		public bool[,] flagged;

		public int[,] revealedNumbers;

		public int rows;

		public int cols;

		public GameState(int r, int c)
		{
		}

		public GameState(GameState other)
		{
		}

		public bool IsAllSafeCellsRevealed(bool[,] mineGrid)
		{
			return false;
		}

		public int GetUnrevealedSafeCount(bool[,] mineGrid)
		{
			return 0;
		}
	}

	public static bool IsSolvable(bool[,] mineGrid, int firstRow, int firstCol)
	{
		return false;
	}

	private static bool OpenCell(int row, int col, GameState state, bool[,] mineGrid)
	{
		return false;
	}

	private static void CascadeOpenZeroCells(int startRow, int startCol, GameState state, bool[,] mineGrid)
	{
	}

	private static List<Constraint> BuildConstraintsFromRevealed(GameState state)
	{
		return null;
	}

	private static bool ApplyConstraintPropagation(List<Constraint> constraints, GameState state, bool[,] mineGrid)
	{
		return false;
	}

	private static bool ApplyAdvancedInference(List<Constraint> constraints, GameState state, bool[,] mineGrid)
	{
		return false;
	}

	private static bool ApplyOverlapInference(List<Constraint> constraints, GameState state, bool[,] mineGrid)
	{
		return false;
	}

	private static bool ApplyTrueProbabilityInference(List<Constraint> constraints, GameState state, bool[,] mineGrid)
	{
		return false;
	}

	private static int CountSurroundingMines(bool[,] mineGrid, int row, int col)
	{
		return 0;
	}

	private static bool IsSubset(List<Vector2Int> list1, List<Vector2Int> list2)
	{
		return false;
	}

	private static List<Vector2Int> Difference(List<Vector2Int> list1, List<Vector2Int> list2)
	{
		return null;
	}

	private static List<Vector2Int> Intersection(List<Vector2Int> list1, List<Vector2Int> list2)
	{
		return null;
	}
}
