using System.Collections.Generic;
using UnityEngine;

public class CornCaltrop : Plant
{
	private readonly HashSet<Zombie> zombies;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
	}

	private bool IsValidZombie(Zombie zombie)
	{
		return false;
	}
}
