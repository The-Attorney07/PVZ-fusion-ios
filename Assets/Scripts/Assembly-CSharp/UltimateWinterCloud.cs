using UnityEngine;

public class UltimateWinterCloud : MonoBehaviour
{
	public static UltimateWinterCloud Instance;

	public bool raised;

	public PlantStatus theStatus;

	public bool melonSputter;

	private Board board;

	private float shootTimer;

	private float timer;

	private readonly float maxTimer;

	private Zombie targetZombie;

	private bool lianxie;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public static void SetCloud(bool melonSputter)
	{
	}
}
