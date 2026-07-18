using System;
using UnityEngine;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class NodeTypeInfo
	{
		public string typeName;

		public string displayName;

		public string category;

		public string description;

		public Color nodeColor;

		public NodeTypeInfo(string type, string display, string cat, string desc, Color color)
		{
		}
	}
}
