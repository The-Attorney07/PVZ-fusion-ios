using UnityEngine;

public class ScreenShake : MonoBehaviour
{
	private static Vector3 originalPosition;

	private static float shakeDuration;

	private static readonly float shakeMagnitude;

	private static bool isShaking;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private static bool CheckShake()
	{
		return false;
	}

	public static void TriggerShake(float duration = 0.15f)
	{
	}
}
