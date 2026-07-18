using UnityEngine;

public class SlowTrigger : UIButton
{
	public bool clicked;

	public bool follow;

	public float clickedTimer;

	public float coolTimer;

	public RectTransform maskValue;

	private readonly float maxCoolTime;

	private bool active;

	private Collider2D col;

	private Animator anim;

	private void Awake()
	{
	}

	protected override void OnMouseUpAsButton()
	{
	}

	protected override void OnMouseDown()
	{
	}

	protected override void OnMouseUp()
	{
	}

	private void TriggerSlow()
	{
	}

	private void AnimHit()
	{
	}

	private void Update()
	{
	}

	private void Clicking()
	{
	}
}
