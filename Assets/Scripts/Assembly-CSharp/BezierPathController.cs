using System.Collections.Generic;
using UnityEngine;

public class BezierPathController : MonoBehaviour
{
	public static BezierPathController Instance;

	public Transform t;

	public bool debug;

	public GameObject ballPrefab;

	public List<GameObject> controlPointList;

	public int segmentsPerCurve;

	public float r;

	public List<Vector3> ballPointList;

	public float distance;

	private void Awake()
	{
	}

	private void OnDrawGizmos()
	{
	}

	private List<Vector3> GetDrawingPoints(List<Vector3> controlPoints, int segmentsPerCurve)
	{
		return null;
	}

	private Vector3 CalculateBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
	{
		return default(Vector3);
	}
}
