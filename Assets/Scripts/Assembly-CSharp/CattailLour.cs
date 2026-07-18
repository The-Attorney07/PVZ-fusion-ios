using UnityEngine;

public class CattailLour : CattailPlant
{
	public GameObject flyPrefab;

	public Transform flyPos;

	public bool skin;

	public void Supply(bool onion = false)
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}
}
