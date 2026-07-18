using UnityEngine;

public class Bullet_cannon_jalaNut : Bullet_cannon
{
	public GameObject prefab;

	protected override bool CannonEffect()
	{
		return false;
	}
}
