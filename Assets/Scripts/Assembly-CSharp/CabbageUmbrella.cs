using UnityEngine;

public class CabbageUmbrella : CornUmbrella
{
	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	protected override void BlockEffect(Zombie zombie)
	{
	}

	private void AdjustBulletSpeed(Bullet bullet)
	{
	}

	protected Zombie UmbrellaSearchZombie()
	{
		return null;
	}
}
