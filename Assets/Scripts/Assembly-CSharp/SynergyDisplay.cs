using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class SynergyDisplay : CanvasUpUI, IPointerClickHandler, IEventSystemHandler
{
	public RectTransform content;

	public TextMeshProUGUI text1;

	public TextMeshProUGUI text_shadow;

	public bool hide;

	public GameObject rightButton;

	public GameObject leftButton;

	protected override void Start()
	{
	}

	public void UpdateText()
	{
	}

	public static string GetText(string color = "black")
	{
		return null;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
	}
}
