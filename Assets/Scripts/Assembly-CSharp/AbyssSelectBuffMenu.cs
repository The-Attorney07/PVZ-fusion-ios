using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AbyssSelectBuffMenu : BaseMenu
{
	private int restCount;

	[SerializeField]
	private int refreshCount;

	public List<AbyssSelectBuffWindow> windows;

	public List<TextMeshProUGUI> refreshTexts;

	protected override void Awake()
	{
	}

	public void Refresh()
	{
	}

	public void SetBuffs()
	{
	}

	public void SelectBuff(AbyssSelectBuffWindow window)
	{
	}
}
