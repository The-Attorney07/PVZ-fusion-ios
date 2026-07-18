using TMPro;
using UnityEngine;

public class MagnetInterface : Plant
{
	public int energy;

	public readonly int fullEnergy;

	private BucketType setType;

	private TextMeshPro valueText;

	private GameObject theBucket;

	public override bool UseItem(BucketType type, Bucket bucket)
	{
		return false;
	}

	public int Supply(int value)
	{
		return 0;
	}

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override void Update()
	{
	}

	protected override void Start()
	{
	}

	private void InitValueText()
	{
	}
}
