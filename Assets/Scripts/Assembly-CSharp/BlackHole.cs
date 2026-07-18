using UnityEngine;
using UnityEngine.Rendering;

public class BlackHole : MonoBehaviour
{
	private int _row;

	public PlantType fromType;

	public int theDamage;

	public bool main;

	public bool gold;

	public SortingGroup g;

	private float timer;

	private float existTime;

	private Animator anim;

	private ParticleSystem particle;

	private bool dying;

	private LayerMask zombieLayer;

	private LayerMask bulletLayer;

	private float baseTime;

	private bool lianxie;

	private bool garlic;

	public int Row
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
	}

	private void AttrackUpdate()
	{
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
	}

	private void Die()
	{
	}

	public void AnimDesotry()
	{
	}
}
