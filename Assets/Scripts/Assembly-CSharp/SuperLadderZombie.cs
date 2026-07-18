using UnityEngine;

public class SuperLadderZombie : LadderZombie
{
	public Sprite redLadder;

	private GridLadder ladder;

	private int count;

	protected override void DieEvent(int reason = 0)
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	protected override void AnimSetLadder()
	{
	}
}
