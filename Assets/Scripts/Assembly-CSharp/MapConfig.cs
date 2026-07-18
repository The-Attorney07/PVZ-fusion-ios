using System.Collections.Generic;
using UnityEngine;

public class MapConfig : MonoBehaviour
{
	public static MapConfig Instance;

	public List<Vector3> pathPointList;

	public readonly float minDistance;

	public float EndPoint { get; private set; }

	private void Awake()
	{
	}

	public Vector3 GetPosition(float progress)
	{
		return default(Vector3);
	}

	public void InitMapConfig()
	{
	}
}
