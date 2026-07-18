using System;
using UnityEngine;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class MouseClickData
	{
		public int row;

		public int column;

		public GameObject itemOnMouse;

		public bool isLeftButton;

		public MouseClickData(int row, int column, GameObject item, bool isLeft)
		{
		}
	}
}
