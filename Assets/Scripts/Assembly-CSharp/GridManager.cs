using UnityEngine;

public class GridManager : MonoBehaviour
{
	public Vector2 spacing;

	public int theNumberOfColumn;

	public bool allowMoving;

	public bool freezingX;

	public bool freezingY;

	public float minY;

	public float maxY;

	private Vector2 startPosition;

	private bool moving;

	private float offsetY;

	private void OnDrawGizmos()
	{
	}

	private void Update()
	{
	}

	private void PositionUpdate()
	{
	}
}
