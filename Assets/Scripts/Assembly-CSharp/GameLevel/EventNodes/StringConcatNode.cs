using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class StringConcatNode : EventNodeBase
	{
		public string a_PortName;

		public string b_PortName;

		public string result_PortName;

		[NonSerialized]
		private EventNodeBase aSourceNode;

		[NonSerialized]
		private string aSourcePort;

		[NonSerialized]
		private EventNodeBase bSourceNode;

		[NonSerialized]
		private string bSourcePort;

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
