using System.Collections.Generic;
using UnityEngine;

public class UltimateIceDoom : Plant
{
	public GameObject targetPrefab;

	public List<GameObject> bodies;

	public GameObject portalIn;

	public GameObject portalOut;

	private int targetColumn;

	private int targetRow;

	protected override void Start()
	{
	}

	protected override bool OnCrash()
	{
		return false;
	}

	protected override void AttributeEvent()
	{
	}

	public void SetTarget(int theColumn, int theRow)
	{
	}

	private void AnimPortal()
	{
	}

	private void AnimPreExplode()
	{
	}

	public bool LevelUp()
	{
		return false;
	}

	private void Explode(int theColumn, int theRow)
	{
	}

	private void UpdateSprite()
	{
	}
}
