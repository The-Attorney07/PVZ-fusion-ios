using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WaterShulk : Shulkflower
{
	public SpriteRenderer leaf;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override void AttackEffect(List<Zombie> zombies)
	{
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}
}
