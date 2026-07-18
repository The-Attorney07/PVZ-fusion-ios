using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
	public enum ObstacleType
	{
		FireBall = 0,
		IceBall = 1,
		SilverZombie = 2,
		GoldZombie = 3,
		BigWeapon = 4
	}

	public ObstacleType obstacleType;

	public int theBallRow;

	protected float flashTime;

	private readonly List<SpriteRenderer> spriteRenderers;

	protected virtual void Awake()
	{
	}

	protected virtual void AddToList()
	{
	}

	private void GetSpriteRenderers(GameObject obj)
	{
	}

	private void FixedUpdate()
	{
	}

	private void FlashUpdate()
	{
	}

	protected void SetBrightness(float b)
	{
	}

	public virtual void Die()
	{
	}

	private void OnDestroy()
	{
	}
}
