using System.Collections.Generic;
using UnityEngine;

public class JalaStar : Plant
{
	public List<Transform> shoots;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	public override void Crashed(int level = 0, int soundID = 0, Zombie zombie = null)
	{
	}
}
