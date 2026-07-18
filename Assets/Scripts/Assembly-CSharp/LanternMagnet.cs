using UnityEngine;

public class LanternMagnet : Magnetshroom
{
	private ParticleSystem lightShine;

	protected override void Awake()
	{
	}

	protected override void MagnetUpdate()
	{
	}

	protected virtual void SetRange()
	{
	}

	protected override Bucket AttrackItem(GameObject item, int theRow)
	{
		return null;
	}
}
