using System.Collections.Generic;
using UnityEngine;
using com.cyborgAssets.inspectorButtonPro;

public class BubbleGameItem : MonoBehaviour
{
	public enum BubbleType
	{
		Default = 0,
		Cherry = 1,
		Ice = 2,
		Machine = 3,
		Hypno = 4,
		Iron = 5
	}

	public BubbleGameManager manager;

	public Collider2D col;

	public Rigidbody2D rb;

	public BubbleType bubbleType;

	public int theColumn;

	public int theRow;

	public bool odd;

	public bool onShooter;

	public bool dying;

	private void Awake()
	{
	}

	public void Die()
	{
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
	}

	[ProButton]
	public bool CheckNear()
	{
		return false;
	}

	private List<BubbleGameItem> FindConnectedBubbles()
	{
		return null;
	}

	private List<BubbleGameItem> GetNeighbors(BubbleGameItem bubble)
	{
		return null;
	}

	private bool Near(BubbleGameItem a, BubbleGameItem b)
	{
		return false;
	}

	[ProButton]
	private void CheckFloatingBubbles()
	{
	}

	private HashSet<BubbleGameItem> FindBubblesConnectedToTop()
	{
		return null;
	}
}
