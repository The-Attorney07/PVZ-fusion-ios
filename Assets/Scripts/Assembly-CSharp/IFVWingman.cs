using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using com.cyborgAssets.inspectorButtonPro;

public class IFVWingman : MonoBehaviour
{
	private Animator anim;

	private SortingGroup sortingGroup;

	public Plant from;

	public Board board;

	public List<Transform> shoots;

	public Transform shadow;

	public PlantType fromType;

	private Vector2 shootRoad;

	private LayerMask zombieLayer;

	private Vector2Int targetGrid;

	private bool nearTarget;

	private bool hasTarget;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
	}

	private void SearchUpdate()
	{
	}

	[ProButton]
	public void SetTarget(Vector2Int target)
	{
	}

	private void PositionUpdate()
	{
	}

	private void AnimShoot()
	{
	}
}
