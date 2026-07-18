using System.Collections.Generic;
using UnityEngine;
using com.cyborgAssets.inspectorButtonPro;

public class BallLauncher : MonoBehaviour
{
	public GameObject ballPrefab;

	public Transform topPoint;

	public Transform bottomPoint;

	public readonly List<BrickBall> balls;

	public float launchSpeed;

	private bool waiting;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void Supply()
	{
	}

	[ProButton]
	public void CreateNewBall(PlantType plantType = PlantType.WallNut)
	{
	}

	private void LaunchBall(BrickBall ball)
	{
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
	}
}
