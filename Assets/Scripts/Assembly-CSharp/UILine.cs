using UnityEngine;
using UnityEngine.UI;
using com.cyborgAssets.inspectorButtonPro;

[RequireComponent(typeof(Image))]
public class UILine : MonoBehaviour
{
	private Image image;

	public Vector2 startPosition;

	public Vector2 endPosition;

	public float width;

	private void Awake()
	{
	}

	public void SetColor(Color color)
	{
	}

	[ProButton]
	public void UpdatePosition()
	{
	}

	[ProButton]
	public void UpdateRectPosition()
	{
	}
}
