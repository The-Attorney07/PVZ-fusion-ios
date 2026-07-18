using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class ComparePlantTypeNode : EventNodeBase
	{
		public string plantTypeA_PortName;

		public string plantTypeB_PortName;

		public string equal_PortName;

		[NonSerialized]
		private EventNodeBase plantTypeASourceNode;

		[NonSerialized]
		private string plantTypeASourcePort;

		[NonSerialized]
		private EventNodeBase plantTypeBSourceNode;

		[NonSerialized]
		private string plantTypeBSourcePort;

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
