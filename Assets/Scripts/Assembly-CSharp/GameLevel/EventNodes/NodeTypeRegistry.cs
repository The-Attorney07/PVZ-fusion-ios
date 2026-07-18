using System.Collections.Generic;
using UnityEngine;

namespace GameLevel.EventNodes
{
	public class NodeTypeRegistry
	{
		private static Dictionary<string, NodeTypeInfo> nodeTypes;

		private static Dictionary<string, List<NodeTypeInfo>> categorizedNodes;

		static NodeTypeRegistry()
		{
		}

		private static void RegisterBuiltInNodes()
		{
		}

		public static void RegisterNode<T>(string category, string displayName, string description, Color color) where T : EventNodeBase
		{
		}

		public static NodeTypeInfo GetNodeInfo(string typeName)
		{
			return null;
		}

		public static IEnumerable<NodeTypeInfo> GetAllNodeTypes()
		{
			return null;
		}

		public static IEnumerable<NodeTypeInfo> GetNodesByCategory(string category)
		{
			return null;
		}

		public static IEnumerable<string> GetAllCategories()
		{
			return null;
		}

		public static EventNodeBase CreateNode(string typeName)
		{
			return null;
		}
	}
}
