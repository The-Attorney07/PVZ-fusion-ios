using TMPro;
using UnityEngine;

public class UltimateWinterMelon : Shooter
{
	public GameObject stage2;

	public GameObject stage3_1;

	public GameObject stage3_2;

	public bool summoning;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
	{
	}

	public override void OnCreate(int theColumn, int theRow)
	{
	}

	protected override void Start()
	{
	}

	public void TrySummon()
	{
	}

	private void AnimSummon()
	{
	}

	public void UpdateStage()
	{
	}

	protected override void PlantShootUpdate()
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	private (float[], Plant) FindUmbrella(Vector2 startPosition)
	{
		return default((float[], Plant));
	}

	private bool CheckZombie(Zombie zombie)
	{
		return false;
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}
}
