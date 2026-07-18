using System;
using UnityEngine;
using UnityEngine.Rendering;

public class LittleSquash : MonoBehaviour
{
	private enum Status
	{
		Default = 0,
		Moving = 1,
		Waiting = 2,
		Crashing = 3,
		Crashed = 4
	}

	public Transform axis;

	private Transform shadow;

	public int theRow;

	public int theDamage;

	public PlantType thePlantType;

	public Board board;

	public int maxCrashCount;

	private Status status;

	private float timer;

	private LayerMask zombieLayer;

	private Animator anim;

	private Vector3 jumpTargetPosition;

	private SortingGroup sortingGroup;

	private int crashCount;

	private readonly float moveSpeed;

	public Action<int, int> crashAction;

	public Action<int, int> lastAction;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void PositionUpdate()
	{
	}

	private void NextStatus()
	{
	}

	private void AnimJump()
	{
	}

	private Zombie SearchZombie()
	{
		return null;
	}

	private void AdjustPosition(Vector3 targetPosition)
	{
	}

	private void AnimCrash()
	{
	}

	private void CrashEvent()
	{
	}

	private void LastEvent()
	{
	}
}
