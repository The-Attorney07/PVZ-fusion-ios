using System.Collections.Generic;
using UnityEngine;

public class DisablePlant : MonoBehaviour
{
	private Collider2D col;

	public Zombie Zombie;

	public int nearRow;

	private readonly HashSet<Plant> disabledPlants;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private bool CheckRow(Plant plant)
	{
		return false;
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
	}
}
