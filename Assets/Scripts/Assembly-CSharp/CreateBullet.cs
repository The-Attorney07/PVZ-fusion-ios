using System.Collections.Generic;
using UnityEngine;

public class CreateBullet : MonoBehaviour
{
	public static CreateBullet Instance;

	private Board board;

	private BoardEntity boardEntity;

	private readonly Queue<int> _availableIndices;

	private void Awake()
	{
	}

	public Bullet SetBullet(float x, float y, int theRow, BulletType theBulletType, BulletMoveWay theMovingWay, bool fromEnermy = false)
	{
		return null;
	}

	private void AddToList(Bullet bullet)
	{
	}

	public void RemoveFromList(Bullet bullet)
	{
	}

	public void SetLayer(Bullet bullet, int theRow)
	{
	}
}
