using UnityEngine;

public class TorchPumpkin : Pumpkin
{
	protected int fireTimes;

	protected void OnTriggerEnter2D(Collider2D collision)
	{
	}

	protected virtual bool SummonPlant(int dmg = 300)
	{
		return false;
	}

	private bool CheckFire(Bullet bullet)
	{
		return false;
	}
}
