using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class LoonNut : MonoBehaviour
{
	public enum LoonDirection
	{
		Right = 0,
		Up = 1,
		Down = 2
	}

	public PlantType thePlantType;

	public int currentRow;

	public int damage;

	public SortingGroup sortingGroup;

	public LoonDirection direction;

	private float damageMultiplier;

	private Animator anim;

	private Board board;

	private int hitCount;

	private bool hit;

	private readonly List<float> ys;

	private void HitEffect(Zombie zombie)
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
	}

	private void HitUpdate(Collider2D collision)
	{
	}

	private void Update()
	{
	}

	private void PositionUpdate()
	{
	}

	private void GetDirection(int currentRow)
	{
	}
}
