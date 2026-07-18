using UnityEngine;

public class BombThrower : KirovAirship
{
	public GameObject patels1;

	public GameObject patels2;

	protected override void Awake()
	{
	}

	protected override void PlayMachineSound()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void CreateBomb()
	{
	}

	protected override void MoveUpdate()
	{
	}

	public override void TakeDamage(DmgType theDamageType, int theDamage, PlantType reportType = PlantType.Nothing, bool fix = false)
	{
	}
}
