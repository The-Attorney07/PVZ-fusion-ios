using UnityEngine;

public class FruitObject : MonoBehaviour
{
	public int scoreValue;

	public GameObject slicedPrefab;

	public FruitType fruitType;

	public FruitNinjaManager manager;

	public Rigidbody2D rb;

	public bool split;

	private int baseDamage;

	private bool isSliced;

	private void Awake()
	{
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
	}

	private void FixedUpdate()
	{
	}

	private void Slice()
	{
	}

	private void SliceEvent()
	{
	}
}
