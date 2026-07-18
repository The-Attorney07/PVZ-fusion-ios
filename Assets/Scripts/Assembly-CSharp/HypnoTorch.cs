using UnityEngine;

public class HypnoTorch : TorchWood
{
	public override bool OnEat(Zombie zombie)
	{
		return false;
	}

	protected override void OnTriggerEnter2D(Collider2D collision)
	{
	}

	private void OnFirePea(int count)
	{
	}
}
