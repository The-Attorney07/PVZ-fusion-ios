using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CircleOutline : Shadow
{
	[SerializeField]
	private int outlineWidth;

	public int OutlineWidth
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	protected override void OnEnable()
	{
	}

	private void UpdateOutline()
	{
	}

	public override void ModifyMesh(VertexHelper vh)
	{
	}

	private void ApplyOutline(List<UIVertex> vertices, int startCount)
	{
	}
}
