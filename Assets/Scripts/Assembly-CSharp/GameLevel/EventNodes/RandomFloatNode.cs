using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class RandomFloatNode : EventNodeBase
	{
		public string min_PortName;

		public string max_PortName;

		public string result_PortName;

		[NonSerialized]
		private EventNodeBase minSourceNode;

		[NonSerialized]
		private string minSourcePort;

		[NonSerialized]
		private EventNodeBase maxSourceNode;

		[NonSerialized]
		private string maxSourcePort;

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
