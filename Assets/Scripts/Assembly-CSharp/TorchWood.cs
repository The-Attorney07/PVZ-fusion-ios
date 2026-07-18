using UnityEngine;

public class TorchWood : Plant
{
	protected virtual void OnTriggerEnter2D(Collider2D collision)
	{
	}

	protected bool CheckFire(Bullet bullet)
	{
		return false;
	}
}
