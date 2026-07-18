using UnityEngine;

public class UltimateStarTorch : UltimateTorch
{
	protected override void OnTriggerEnter2D(Collider2D collision)
	{
	}

	protected override bool SummonPlant(int dmg = 300)
	{
		return false;
	}

	private void FireStar(Bullet bullet)
	{
	}
}
