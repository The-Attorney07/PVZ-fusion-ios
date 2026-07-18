using System;
using TMPro;

public class ActionCard : SpecialCard
{
	public Action<SpecialCard> clickAction;

	public TextMeshProUGUI cardText;

	public override void ClickedEvent()
	{
	}
}
