using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class BungiZombie : Zombie
{
	public GameObject BungeeCord;

	public GameObject bungeeTarget;

	public ZombieBoss boss;

	public int targetColumn;

	private Vector2 target;

	private readonly float moveSpeed;

	private float startY;

	private bool targetLand;

	public List<SortingGroup> hands;

	public SpriteRenderer s;

	public bool setZombie;

	public ZombieType theSetZombieType;

	private GameObject preZombie;

	protected override void Awake()
	{
	}

	private void Scream()
	{
	}

	public override void Garliced(bool playSound = false, bool certainRow = false)
	{
	}

	public override void EatGarlic(Plant plant, float time = 1f, bool withSound = true)
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	public void SetZombie()
	{
	}

	protected override void Start()
	{
	}

	private void GetZombiePlace()
	{
	}

	private void AnimPutZombie()
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	protected override void Update()
	{
	}

	public override void Die(int reason = 0)
	{
	}

	private void SetTarget()
	{
	}

	private void MoveToTarget()
	{
	}

	private void BungeeTargetPositonUpdate()
	{
	}

	private bool Stealable(Plant plant)
	{
		return false;
	}

	protected override void PositionUpdate()
	{
	}

	private bool FindUmbrella()
	{
		return false;
	}

	public virtual void Blocked()
	{
	}

	private void AnimCatch()
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected override void OnTriggerExit2D(Collider2D collision)
	{
	}

	protected override void CancelAttack()
	{
	}
}
