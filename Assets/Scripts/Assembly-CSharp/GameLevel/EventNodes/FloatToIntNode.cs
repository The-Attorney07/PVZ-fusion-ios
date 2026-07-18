using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class FloatToIntNode : EventNodeBase
	{
		public string float_PortName;

		public string int_PortName;

		[NonSerialized]
		private EventNodeBase floatSourceNode;

		[NonSerialized]
		private string floatSourcePort;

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
