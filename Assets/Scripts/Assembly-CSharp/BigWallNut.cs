using System.Collections.Generic;
using UnityEngine;

public class BigWallNut : Plant
{
	public struct DamageZombie
	{
		public Zombie Zombie;

		public int dmg;
	}

	private readonly List<DamageZombie> damageZombies;

	public bool ulti;

	public bool jala;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected virtual void Round()
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected override bool Instead(int theDamage)
	{
		return false;
	}

	protected override void Update()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
	}

	public override void Crashed(int type = 0, int soundid = 0, Zombie zombie = null)
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}
}
