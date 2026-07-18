using System.Collections.Generic;
using UnityEngine.Rendering;

public class KelpFume : FumeShroom
{
	private List<SortingGroup> groups;

	protected override void Awake()
	{
	}

	public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
	{
	}

	public override void OnCreate(int theColumn, int theRow)
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override void Attack(Zombie zombie)
	{
	}

	protected override bool SearchUniqueZombie(Zombie zombie)
	{
		return false;
	}
}
