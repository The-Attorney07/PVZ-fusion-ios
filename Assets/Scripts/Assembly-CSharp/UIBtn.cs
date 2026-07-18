using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIBtn : MonoBehaviour
{
	public Sprite highLightSprite;

	public ButtonSoundType buttonSoundType;

	public RectTransform rectTransform;

	public UnityEvent clickEvent;

	private Sprite originSprite;

	private Image image;

	private Vector3 originPosition;

	protected virtual void Awake()
	{
	}

	protected virtual void OnMouseEnter()
	{
	}

	protected virtual void OnMouseExit()
	{
	}

	private void OnMouseDown()
	{
	}

	protected virtual void OnMouseUpAsButton()
	{
	}
}
