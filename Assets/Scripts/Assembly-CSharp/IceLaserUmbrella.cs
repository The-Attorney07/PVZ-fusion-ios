using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class IceLaserUmbrella : CornUmbrella
{
	public GameObject lanternShine;

	public GameObject lightPrefab;

	private readonly Dictionary<int, LineRenderer> lineRenderers;

	private Dictionary<Zombie, float> zombieCheckings;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected GameObject lanternLight;

	protected Vector3 lightPos;

	protected override void BlockEffect(Zombie zombie)
	{
	}

	protected override void Update()
	{
	}

	private void LightUpdate()
	{
	}

	private void AnimShoot()
	{
	}

	private List<Zombie> GetZombies()
	{
		return null;
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}

	private LineRenderer GetLineRenderer(int id)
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

	protected override void Start()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
	{
	}

	public override void OnCreate(int theColumn, int theRow)
	{
	}
}
