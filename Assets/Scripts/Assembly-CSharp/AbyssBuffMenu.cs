using TMPro;
using UnityEngine;

public class AbyssBuffMenu : BaseMenu
{
	public bool almanac;

	public GameObject sampleWindow;

	public RectTransform gridHead;

	public TextMeshProUGUI buffTitle;

	public TextMeshProUGUI buffDescription;

	public TextMeshProUGUI nothing;

	public AbyssBuffWindow currentSelectedWindow;

	public AbyssBuffType favoriteBuffType;

	public TextMeshProUGUI favoriteText;

	protected override void Awake()
	{
	}

	public void SelectWindow(AbyssBuffWindow window)
	{
	}

	public void SetFavorite()
	{
	}

	private void ShowBuffWindows()
	{
	}
}
