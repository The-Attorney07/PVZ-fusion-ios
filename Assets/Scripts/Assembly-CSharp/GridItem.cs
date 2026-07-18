using System.Collections.Generic;
using UnityEngine;

public class GridItem : MonoBehaviour
{
	public GridItemType theItemType;

	public int theItemRow;

	public int theItemColumn;

	public Board board;

	private List<SpriteRenderer> _r;

	protected float lightCountDown;

	protected List<SpriteRenderer> R => null;

	protected void FlashUpdate()
	{
	}

	private void Flash(float b)
	{
	}

	public virtual void Die()
	{
	}

	protected virtual void DieEvent()
	{
	}

	public static GridItem SetGridItem(int theColumn, int theRow, GridItemType theType, GraveType graveType = GraveType.Default)
	{
		return null;
	}

	private static void SetLayer(GridItem gridItem, int theRow, GridItemType type, int theColumn)
	{
	}

	private static void AddToList(Board board, GridItem item)
	{
	}
}
