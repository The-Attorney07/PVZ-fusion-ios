using System.Collections.Generic;
using UnityEngine;

public class AbyssSwordStar : SwordStarfruit
{
	public static AbyssSwordStar Instance;

	private readonly List<BigSword> bigSwords;

	public GameObject bigSwordPrefab;

	protected override void Awake()
	{
	}

	public void SetStatus(PlantStatus plantStatus)
	{
	}

	private void SetSwords()
	{
	}

	public bool CheckStatus(Zombie zombie)
	{
		return false;
	}

	private void AttackZombie(Vector2 position)
	{
	}
}
