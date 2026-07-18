using TMPro;
using UnityEngine;

public class Apple : Plant
{
	public SpriteRenderer shield;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override void Start()
	{
	}

	protected override void GetSpriteRenderers()
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected override bool Instead(int theDamage)
	{
		return false;
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}
}
