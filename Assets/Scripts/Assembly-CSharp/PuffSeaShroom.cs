using System.Collections.Generic;
using UnityEngine;

public class PuffSeaShroom : SmallPuff
{
	public List<Transform> shoots;

	public List<GameObject> head;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}
}
