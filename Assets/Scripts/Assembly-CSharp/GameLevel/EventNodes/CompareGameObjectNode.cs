using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class CompareGameObjectNode : EventNodeBase
	{
		public string gameObjectA_PortName;

		public string gameObjectB_PortName;

		public string equal_PortName;

		[NonSerialized]
		private EventNodeBase gameObjectASourceNode;

		[NonSerialized]
		private string gameObjectASourcePort;

		[NonSerialized]
		private EventNodeBase gameObjectBSourceNode;

		[NonSerialized]
		private string gameObjectBSourcePort;

		public override PortDefinition[] GetInputPorts()
		{
			return null;
		}

		public override PortDefinition[] GetOutputPorts()
		{
			return null;
		}

		public override void InitializeConnections(EventNodeGraph graph)
		{
		}

		public override T GetPortValue<T>(string portName, T defaultValue)
		{
			return default(T);
		}
	}
}
