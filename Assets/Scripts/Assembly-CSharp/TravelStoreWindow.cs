using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TravelStoreWindow : BaseWindow
{
	private enum BgType
	{
		Day = 0,
		Night = 1,
		Pool = 2
	}

	public object buff;

	public int cost;

	public bool sold;

	public bool canBuy;

	public bool set;

	public List<TextMeshProUGUI> buttonText;

	public Image background;

	public void UpdateButtonText(string text, Color color)
	{
	}

	public void SetType(object buff)
	{
	}

	public void Clear()
	{
	}

	private void SetBackground(BgType bgType)
	{
	}
}
