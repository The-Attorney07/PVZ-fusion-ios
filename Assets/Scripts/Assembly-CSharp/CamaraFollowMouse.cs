using UnityEngine;

public class CamaraFollowMouse : MonoBehaviour
{
	public float moveSpeed;

	public static CamaraFollowMouse Instance;

	public Vector2 minPosition;

	public Vector2 maxPosition;

	private Vector3 lastMousePosition;

	[SerializeField]
	private bool isFollowing;

	private Camera Camera;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void AdjustCameraPosition()
	{
	}

	public void ResetCamera()
	{
	}
}
