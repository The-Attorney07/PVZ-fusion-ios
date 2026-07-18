using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class EventNodeGraph
	{
		[SerializeReference]
		public List<EventNodeBase> nodes;

		public List<NodeConnection> connections;

		[NonSerialized]
		private Dictionary<string, List<EventNodeBase>> connectionCache;

		[NonSerialized]
		private Dictionary<string, List<SourcePortInfo>> reverseConnectionCache;

		[NonSerialized]
		private Dictionary<string, EventNodeBase> nodeCache;

		public T AddNode<T>(Vector2 position) where T : EventNodeBase, new()
		{
			return null;
		}

		public void Connect(string sourceNodeId, string sourcePort, string targetNodeId, string targetPort)
		{
		}

		public void Disconnect(string sourceNodeId, string sourcePort, string targetNodeId, string targetPort)
		{
		}

		public void RemoveNode(string nodeId)
		{
		}

		public void BuildCache()
		{
		}

		public void ClearCache()
		{
		}

		public List<EventNodeBase> GetConnectedNodes(string sourceNodeId, string portName)
		{
			return null;
		}

		public EventNodeBase GetNodeById(string nodeId)
		{
			return null;
		}

		public List<SourcePortInfo> GetSourceNodes(string targetNodeId, string targetPortName)
		{
			return null;
		}
	}
}
