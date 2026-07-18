using UnityEngine;

public class SpriteSlider : MonoBehaviour
{
	[Range(0f, 1f)]
	public float value;

	public Vector2 startPosition;

	public Vector2 originalSize;

	public SpriteRenderer spriteRenderer;

	private void OnDrawGizmos()
	{
	}

	private void Update()
	{
	}
}
