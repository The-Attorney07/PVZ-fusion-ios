using UnityEngine;
using com.cyborgAssets.inspectorButtonPro;

public class Corner : MonoBehaviour
{
	public int theColumn;

	public int theRow;

	public Corner next;

	public bool jump;

	public bool turn;

	[Range(5f, 6f)]
	public int road;

	private void OnDrawGizmos()
	{
	}

	private void SetPositionOnGizmozs()
	{
	}

	public void SetPosition()
	{
	}

	public void OnTriggerStay2D(Collider2D collision)
	{
	}

	public void Die()
	{
	}

	public static Towards GetDirection(Corner from, Corner to)
	{
		return default(Towards);
	}

	[ProButton]
	public void MoveRight()
	{
	}

	[ProButton]
	public void MoveLeft()
	{
	}

	[ProButton]
	public void MoveUp()
	{
	}

	[ProButton]
	public void MoveDown()
	{
	}
}
