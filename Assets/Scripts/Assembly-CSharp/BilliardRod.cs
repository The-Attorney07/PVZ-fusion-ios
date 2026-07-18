using UnityEngine;

public class BilliardRod : MonoBehaviour
{
	public float force;

	private bool forcing;

	private float currentForce;

	private float timer;

	public GameObject sprites;

	public LineRenderer line;

	private int level;

	private bool clicking;

	private void Awake()
	{
	}

	public void OnUpdate()
	{
	}

	public bool Upgrade()
	{
		return false;
	}

	private void ForceUpdate()
	{
	}

	private void HitBall()
	{
	}

	public void PositionUpdate()
	{
	}
}
