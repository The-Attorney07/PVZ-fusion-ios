using UnityEngine;

public class NuclearSquash : Squash
{
	public GameObject radiationPrefab;

	protected override Vector2 Range => default(Vector2);

	protected override void Awake()
	{
	}

	protected override void AttackZombie()
	{
	}
}
