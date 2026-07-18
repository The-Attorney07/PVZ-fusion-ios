using UnityEngine;

public class Portal : MonoBehaviour
{
	public int thePortalRow;

	public Portal next;

	public Portal pre;

	private Transform axis;

	public Towards Towards;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	public void Die()
	{
	}

	public static Portal CreatePortal(int theColumn, int theRow)
	{
		return null;
	}
}
