using UnityEngine;

public class SuperPumpkin : BloverPumpkin
{
	protected LittleFly littleFly;

	protected LittleFly littleFly2;

	protected LittleFly littleFly3;

	protected override void Start()
	{
	}

	public void DelaySummon(float time)
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	protected virtual void CreateFly()
	{
	}

	public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
	{
	}

	protected virtual GameObject GetFly()
	{
		return null;
	}
}
