using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AlmanacCardUI : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerClickHandler, IPointerDownHandler, IPointerExitHandler
{
	private PlantType _plantType;

	private ZombieType _zombieType;

	public PlantType realType;

	[Header("引用")]
	public AlmanacSecondMenu menu;

	public Image image;

	public Image shadowMask;

	public TextMeshProUGUI cost;

	public Image background;

	public Sprite originalSprite;

	public Sprite selectedSprite;

	public PlantType PlantType
	{
		get
		{
			return default(PlantType);
		}
		set
		{
		}
	}

	public ZombieType ZombieType
	{
		get
		{
			return default(ZombieType);
		}
		set
		{
		}
	}

	private void Awake()
	{
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
	}

	public void OnPointerClick(PointerEventData eventData)
	{
	}

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	public void OnPointerExit(PointerEventData eventData)
	{
	}

	private void ChangeSprite(Sprite sprite)
	{
	}

	private void ChangeSprite(PlantType thePlantType)
	{
	}

	private void ChangeSprite(ZombieType theZombieType)
	{
	}

	public void FakeHide()
	{
	}

	public void UnHide()
	{
	}
}
