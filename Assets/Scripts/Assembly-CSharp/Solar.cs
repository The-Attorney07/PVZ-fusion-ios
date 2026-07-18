using UnityEngine;

public class Solar : MonoBehaviour
{
	public static Solar Instance;

	public int damage;

	public float deathTime;

	public GameObject solarBomb;

	private float timer;

	private float timer2;

	private readonly Vector2 targetPosition;

	private bool arrived;

	private ParticleSystem particleSystem1;

	private ParticleSystem particleSystem2;

	private Board board;

	private void Awake()
	{
	}

	public void SetDamage()
	{
	}

	private bool God()
	{
		return false;
	}

	private void Update()
	{
	}
}
