using UnityEngine;

public class Glove : MonoBehaviour
{
	public static Glove Instance;

	public bool isPickUp;

	public GameObject defaultParent;

	public float fullCD;

	public float CD;

	public bool avaliable;

	private RectTransform r;

	private float coolSpeed;

	protected Mouse m;

	public Sprite zombieGlove;

	public Sprite plantGlove;

	public bool isZombie;

	public void SwitchStatus()
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public void PickUp()
	{
	}

	public void PutDown()
	{
	}

	private void OnMouseEnter()
	{
	}

	private void OnMouseExit()
	{
	}

	private void Update()
	{
	}

	private void CDUpdate()
	{
	}
}
