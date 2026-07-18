using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class TheButton : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
{
	public UnityEvent theEvent;

	public UnityEvent theEvent_up;

	public Image image;

	public Sprite highLightSprite;

	public bool grave;

	public RectTransform background;

	private readonly Vector2 clickOffset;

	private Sprite originalSprite;

	private void Awake()
	{
	}

	public virtual void OnPointerEnter(PointerEventData eventData)
	{
	}

	public virtual void OnPointerExit(PointerEventData eventData)
	{
	}

	public virtual void OnPointerDown(PointerEventData eventData)
	{
	}

	public void OnPointerUp(PointerEventData eventData)
	{
	}

	public virtual void OnPointerClick(PointerEventData eventData)
	{
	}

	private void OnDisable()
	{
	}
}
