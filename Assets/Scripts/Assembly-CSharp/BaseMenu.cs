using System.Collections.Generic;
using UnityEngine;

public class BaseMenu : MonoBehaviour
{
	[SerializeField]
	protected List<Collider2D> collider2Ds;

	protected Animator anim;

	public CanvasGroup canvasGroup;

	public UIType uIType;

	[SerializeField]
	private bool _interactable;

	public bool Interactable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private void OnTransformChildrenChanged()
	{
	}

	protected virtual void Awake()
	{
	}

	protected virtual void GetCol()
	{
	}

	public virtual void OnExit()
	{
	}

	public virtual void OnBackEnter()
	{
	}

	public virtual void OnHide()
	{
	}

	public void PopMenu()
	{
	}

	public virtual void BackToMainMenu()
	{
	}

	public void PopAllMenu()
	{
	}

	public virtual void PushMenuUp(string name)
	{
	}

	public void PopMenuWithAnim()
	{
	}

	public void PushMenuUpWithAnim(string name)
	{
	}
}
