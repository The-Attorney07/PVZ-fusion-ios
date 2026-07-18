using UnityEngine;

public class Bullet_melonCannon2 : Bullet_cannon
{
	public GameObject subMelonPrefab;

	protected override bool CannonEffect()
	{
		return false;
	}
}
