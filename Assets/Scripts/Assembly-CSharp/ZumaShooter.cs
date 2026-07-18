using System.Collections.Generic;
using UnityEngine;

public class ZumaShooter : MonoBehaviour
{
	public static ZumaShooter Instance;

	public List<ZumaBall> shootBallList;

	private ZumaBall currentBall;

	private ZumaBall nextball;

	public Transform cannonPos;

	private Transform cannonPos2;

	public bool freeMouse;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void Shoot(Vector2 direction, float speed)
	{
	}

	private void AddToList(ZumaBall ball)
	{
	}
}
