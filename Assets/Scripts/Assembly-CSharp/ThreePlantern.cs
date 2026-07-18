using UnityEngine;

public class ThreePlantern : Plantern
{
	public Transform shoot3;

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
	{
	}

	public override void OnCreate(int theColumn, int theRow)
	{
	}
}
