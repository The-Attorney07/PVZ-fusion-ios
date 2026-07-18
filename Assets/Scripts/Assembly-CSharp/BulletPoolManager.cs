using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class BulletPoolManager : MonoBehaviour
{
	public static BulletPoolManager Instance;

	public Dictionary<BulletType, ObjectPool<Bullet>> pools;

	private Board board;

	private void Awake()
	{
	}

	private Bullet CreateBullet(BulletType theBulletType)
	{
		return null;
	}

	private void GetBullet(Bullet obj)
	{
	}

	private void ReleaseBullet(Bullet obj)
	{
	}

	private void DestoryBullet(Bullet obj)
	{
	}
}
