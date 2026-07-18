using System.Collections.Generic;
using UnityEngine;

public class RiverBlock : MonoBehaviour
{
	public Vector2Int position;

	public Team team;

	public List<Corner> targetRows;

	private void OnTriggerStay2D(Collider2D collision)
	{
	}
}
