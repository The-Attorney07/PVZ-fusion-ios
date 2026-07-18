using TMPro;
using UnityEngine;

public class UltimateJalapeno : Plant
{
	private int count;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected virtual void LimCount()
	{
	}

	protected void GetEnergy(int max)
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	public virtual void OnDeath()
	{
	}

	public virtual void RecoverAll(Plant _plant)
	{
	}

	protected void OnZombieDeath(object value)
	{
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}
}
