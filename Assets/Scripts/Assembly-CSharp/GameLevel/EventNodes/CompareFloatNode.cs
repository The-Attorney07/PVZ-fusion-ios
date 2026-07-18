using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class CompareFloatNode : EventNodeBase
	{
		public string valueA_PortName;

		public string valueB_PortName;

		public string greater_PortName;

		public string less_PortName;

		public string equal_PortName;

		[NonSerialized]
		private EventNodeBase valueASourceNode;

		[NonSerialized]
		private string valueASourcePort;

		[NonSerialized]
		private EventNodeBase valueBSourceNode;

		[NonSerialized]
		private string valueBSourcePort;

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
