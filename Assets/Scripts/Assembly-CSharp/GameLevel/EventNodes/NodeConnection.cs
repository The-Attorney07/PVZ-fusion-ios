using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class NodeConnection
	{
		public string sourceNodeId;

		public string sourcePortName;

		public string targetNodeId;

		public string targetPortName;

		public NodeConnection()
		{
		}

		public NodeConnection(string sourceNode, string sourcePort, string targetNode, string targetPort)
		{
		}
	}
}
