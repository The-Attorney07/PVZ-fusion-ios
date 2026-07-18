using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class NotNode : EventNodeBase
	{
		public string input_PortName;

		public string output_PortName;

		[NonSerialized]
		private EventNodeBase inputSourceNode;

		[NonSerialized]
		private string inputSourcePort;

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
