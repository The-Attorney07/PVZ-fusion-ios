using TMPro;
using UnityEngine;

public class IceCherry : Plant
{
	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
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
