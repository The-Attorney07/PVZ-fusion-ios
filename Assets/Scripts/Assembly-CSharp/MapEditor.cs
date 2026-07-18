using System.Collections.Generic;
using UnityEngine;

public class MapEditor : MonoBehaviour
{
	public bool build;

	public int theTotalColumn;

	public int theTotalRow;

	public int startColumn;

	public int endColumn;

	public int startRow;

	public int endRow;

	private readonly List<GameObject> objs;

	private readonly List<GameObject> objs2;

	private void OnDrawGizmos()
	{
	}

	private void Build()
	{
	}
}
