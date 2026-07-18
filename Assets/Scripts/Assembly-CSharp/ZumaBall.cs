using System.Collections.Generic;
using UnityEngine;

public class ZumaBall : MonoBehaviour
{
	public enum BallType
	{
		BrownBall = 0,
		IronBall = 1,
		DarkBall = 2,
		HyponoBall = 3,
		BlueBall = 4,
		ExplodeBall = 5
	}

	public enum BallStatus
	{
		Moving = 0,
		OnShooter = 1,
		OnRoad = 2,
		Waiting = 3
	}

	public float progress;

	public float lastProgress;

	public bool deleteFlag;

	public ZumaBall fallbackTarget;

	public Rigidbody2D rb;

	public BallType theBallType;

	public BallStatus theBallStatus;

	public ZumaBall Next { get; set; }

	public ZumaBall Pre { get; set; }

	public int SegmentIndex => 0;

	public ZumaBall Tail => null;

	public ZumaBall Head => null;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public int SameColorCount(out List<ZumaBall> list)
	{
		list = null;
		return 0;
	}

	private void CheckOutOfScreen()
	{
	}

	public void Die()
	{
	}

	public bool ISExitStartHole()
	{
		return false;
	}

	public bool IsArriveFailHole()
	{
		return false;
	}

	public bool IsCross(Vector3 targetPos, float distance)
	{
		return false;
	}
}
