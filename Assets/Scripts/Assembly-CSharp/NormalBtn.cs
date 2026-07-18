using UnityEngine;
using UnityEngine.Events;

public class NormalBtn : MonoBehaviour
{
	public Sprite highLightSprite;

	public ButtonSoundType buttonSoundType;

	private Sprite originSprite;

	private Vector3 originPosition;

	private SpriteRenderer spriteRenderer;

	public UnityEvent clickEvent;

	private void Start()
	{
	}

	private void OnMouseEnter()
	{
	}

	private void OnMouseExit()
	{
	}

	private void OnMouseDown()
	{
	}

	protected virtual void OnMouseUpAsButton()
	{
	}
}
