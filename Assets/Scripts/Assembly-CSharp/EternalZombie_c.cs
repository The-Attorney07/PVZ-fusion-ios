using System.Collections.Generic;
using UnityEngine;

public class EternalZombie_c : EternalZombie_a
{
	private readonly Queue<Plant> targets;

	private Vector2 startPosition;

	private Vector2 targetPosition;

	private bool isMovingBetweenPlants;

	private int plantsToMoveBetween;

	private readonly float moveDuration;

	private float moveTimer;

	private readonly float speed;

	private bool alternateDirection;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	private void EnterMoving()
	{
	}

	private void SetNextTargetPosition()
	{
	}

	protected override void MoveUpdate()
	{
	}

	private void EndSpecialMove()
	{
	}

	private void SearchPlant()
	{
	}
}
