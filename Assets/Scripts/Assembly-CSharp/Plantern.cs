using UnityEngine;

public class Plantern : Plant
{
	protected GameObject lanternLight;

	protected Vector3 lightPos;

	protected override void Start()
	{
	}

	protected virtual GameObject GetLight()
	{
		return null;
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
