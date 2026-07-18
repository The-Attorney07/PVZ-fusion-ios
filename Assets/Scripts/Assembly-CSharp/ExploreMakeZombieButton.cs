using TMPro;
using UnityEngine.EventSystems;

public class ExploreMakeZombieButton : TheButton
{
	public ZombieType theZombieType;

	public TextMeshProUGUI sceneText;

	public bool selected;

	private ExploreMakeMenu menu;

	private void Start()
	{
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
	}
}
