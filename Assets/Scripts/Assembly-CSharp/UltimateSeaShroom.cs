using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class UltimateSeaShroom : Shooter
{
	public enum Status
	{
		Default = 0,
		Ice = 1,
		Hypno = 2,
		Doom = 3
	}

	public List<GameObject> heads;

	public List<GameObject> tentacles;

	public List<GameObject> iceTentacles;

	public Status status;

	public Transform stem;

	public SortingGroup g;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	private void AnimKnockBack()
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	public void EatSeaShroom(int count)
	{
	}

	protected override bool Instead(int theDamage)
	{
		return false;
	}

	protected override int GetDamage(int damage)
	{
		return 0;
	}

	public void ChangeStatus(PlantType thePlantType, bool eat = true)
	{
	}

	protected override Bullet Shoot2()
	{
		return null;
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}
}
