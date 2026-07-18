using TMPro;
using UnityEngine;

public class ThreeGoldPlantern : ThreePlantern
{
	public GameObject laserPrefab;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
	{
	}

	public override void OnCreate(int theColumn, int theRow)
	{
	}

	public float GetDamageAmplification()
	{
		return 0f;
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}
}
