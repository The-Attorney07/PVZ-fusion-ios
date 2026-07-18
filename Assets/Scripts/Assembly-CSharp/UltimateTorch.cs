using UnityEngine;

public class UltimateTorch : SquashTorch
{
	protected override void Awake()
	{
	}

	protected override void OnTriggerEnter2D(Collider2D collision)
	{
	}

	protected override bool SummonPlant(int dmg = 300)
	{
		return false;
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}
}
