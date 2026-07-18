using System.Collections.Generic;
using UnityEngine;

public class BilliardManager : MonoBehaviour
{
	public static BilliardManager Instance;

	public List<GameObject> prefabs;

	public BilliardBall whiteBall;

	public BilliardRod billiardRod;

	public List<BilliardBall> billiardBalls;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public BilliardBall SetBall(int theColumn, int theRow, BilliardBall.BilliardBallType theBallType)
	{
		return null;
	}

	private void Update()
	{
	}

	private void RodUpdate()
	{
	}
}
