using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIButton : MonoBehaviour
{
	public UnityEvent clickEvent;

	public Sprite highLightSprite;

	public Image image;

	public ButtonSoundType buttonSoundType;

	public RectTransform rectTransform;

	private Sprite originSprite;

	protected Vector3 originPosition;

	protected virtual void Start()
	{
	}

	protected virtual void OnMouseEnter()
	{
	}

	private void OnDisable()
	{
	}

	protected virtual void OnMouseExit()
	{
	}

	protected virtual void OnMouseUp()
	{
	}

	protected virtual void OnMouseDown()
	{
	}

	protected virtual void OnMouseUpAsButton()
	{
	}
}
