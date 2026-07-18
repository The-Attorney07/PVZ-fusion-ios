using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MagnetBox : Plant
{
	public int value;

	private readonly int outPutCount;

	private TextMeshPro valueText;

	[SerializeField]
	private List<MagnetInterface> interfaces;

	protected override void Awake()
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

	protected override void AttributeEvent()
	{
	}

	public override bool UseItem(BucketType type, Bucket bucket)
	{
		return false;
	}

	public void AddMagnet(BucketType bucketType, Bucket item)
	{
	}

	public override void UpdateMagnetCount(int count)
	{
	}

	private void InterfaceUpdate()
	{
	}
}
