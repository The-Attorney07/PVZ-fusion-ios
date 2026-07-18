using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class IntToFloatNode : EventNodeBase
	{
		public string int_PortName;

		public string float_PortName;

		[NonSerialized]
		private EventNodeBase intSourceNode;

		[NonSerialized]
		private string intSourcePort;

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
