using System.Collections.Generic;
using TMPro;

public class EveOptionWindow : BaseWindow
{
	public List<TextMeshProUGUI> buttonText;

	public bool selected;

	public EveBuff buffType;

	protected override void Awake()
	{
	}

	public void SetType(EveBuff eveBuff)
	{
	}

	public override void OnAnimOver()
	{
	}

	public void SelectedByRow(int row)
	{
	}
}
