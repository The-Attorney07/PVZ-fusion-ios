using System.Collections.Generic;
using UnityEngine;

public class AirProjectile : MonoBehaviour
{
	public int theRow;

	public int damage;

	public int theHealth;

	public Collider2D col;

	public Rigidbody2D rb;

	private readonly List<SpriteRenderer> spriteRenderers;

	protected float flashTimer;

	public float dy;

	protected virtual void Awake()
	{
	}

	public int TakeDamage(int damage)
	{
		return 0;
	}

	protected void Die()
	{
	}

	private void Start()
	{
	}

	protected virtual void OnFixedUpdate()
	{
	}

	private void FixedUpdate()
	{
	}

	private void FlashUpdate()
	{
	}

	public virtual void SetLumen(float b)
	{
	}
}
