using System.Collections.Generic;
using UnityEngine;

public class FlashAbility : IEffect
{
	[SerializeField]
	private float flashTimer;

	[SerializeField]
	private List<SpriteRenderer> spriteRenderers;

	public FlashAbility(List<SpriteRenderer> spriteRenderers)
	{
	}

	public void Main()
	{
	}

	public void OnFixedUpdate()
	{
	}

	private void SetBrightness(float b)
	{
	}

	public void OnUpdate()
	{
	}
}
