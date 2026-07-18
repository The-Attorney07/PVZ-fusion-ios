using UnityEngine;
using UnityEngine.Rendering;

public class SolarCabbage : Thrower
{
	private SortingGroup back;

	public GameObject solarBombPrefab;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override void UniqueEffect(Bullet bullet)
	{
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	public override bool SuperSkill()
	{
		return false;
	}

	public override void OnCreate(int theColumn, int theRow)
	{
	}

	public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
	{
	}

	private void SuperStart()
	{
	}

	private void SuperEnd()
	{
	}
}
