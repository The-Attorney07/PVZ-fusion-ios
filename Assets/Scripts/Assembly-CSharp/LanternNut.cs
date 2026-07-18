using UnityEngine;

public class LanternNut : WallNut
{
	protected GameObject lanternLight;

	private Vector3 lightPos;

	protected override void AttributeEvent()
	{
	}

	protected override void Start()
	{
	}

	protected override void Update()
	{
	}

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
