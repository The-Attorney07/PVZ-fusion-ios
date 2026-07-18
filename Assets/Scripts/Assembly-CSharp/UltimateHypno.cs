using UnityEngine;

public class UltimateHypno : Shooter
{
	public GameObject mag1;

	public GameObject mag2;

	public GameObject mag3;

	public CherrySubmarine cherrySubmarine;

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override void PlantShootUpdate()
	{
	}

	protected override void Update()
	{
	}

	protected override void AttributeEvent()
	{
	}

	public override bool UseItem(BucketType type, Bucket bucket)
	{
		return false;
	}
}
