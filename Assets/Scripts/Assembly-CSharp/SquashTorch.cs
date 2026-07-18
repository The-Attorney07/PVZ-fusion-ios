using UnityEngine;

public class SquashTorch : TorchWood
{
	protected int fireTimes;

	protected override void OnTriggerEnter2D(Collider2D collision)
	{
	}

	protected virtual bool SummonPlant(int dmg = 300)
	{
		return false;
	}
}
