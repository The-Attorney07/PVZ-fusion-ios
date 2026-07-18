using UnityEngine;
using UnityEngine.Rendering;
using com.cyborgAssets.inspectorButtonPro;

public class BambooDragon : Shooter
{
	public GameObject fireLinePrefab;

	public GameObject flyingDragonPrefab;

	private FireLine fireLine;

	public SortingGroup particle;

	private int hitCount;

	private void StartShooting()
	{
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}

	protected override void FixedUpdate()
	{
	}

	private void EndShooting()
	{
	}

	[ProButton]
	public void SummonFlying()
	{
	}
}
