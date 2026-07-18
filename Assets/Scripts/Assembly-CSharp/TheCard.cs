using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class TheCard : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler
{
	public UnityEvent<TheCard> clickEvent;

	public Image icon;

	public GameObject highLight;

	public GameObject shadow;

	public TextMeshProUGUI costText;

	public PlantType thePlantType;

	public ZombieType theZombieType;

	public bool isZombieCard;

	private void Start()
	{
	}

	public void SetIcon(ZombieType theZombieType)
	{
	}

	public void SetIcon(PlantType thePlantType)
	{
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
	}

	public void OnPointerExit(PointerEventData eventData)
	{
	}

	public virtual void OnPointerDown(PointerEventData eventData)
	{
	}
}
