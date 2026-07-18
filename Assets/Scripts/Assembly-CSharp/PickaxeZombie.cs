using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class PickaxeZombie : ConeZombie
{
	private enum PickaxeType
	{
		Iron = 0,
		Gold = 1,
		Diamond = 2
	}

	public Transform pickaxe;

	public Transform hat;

	public TextMeshPro progressText;

	private SortingGroup textGroup;

	private PickaxeType pickaxeType;

	private float digSpeed;

	private float progress;

	protected override void Awake()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	protected override void FirstArmorBroken()
	{
	}

	protected override void ZombieUpdate()
	{
	}

	private float GetLevelSpeed(int health)
	{
		return 0f;
	}

	protected override void CancelAttack()
	{
	}
}
