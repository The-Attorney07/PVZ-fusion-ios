using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class FloatToStringNode : EventNodeBase
	{
		public string value_PortName;

		public string decimals_PortName;

		public string result_PortName;

		[NonSerialized]
		private EventNodeBase valueSourceNode;

		[NonSerialized]
		private string valueSourcePort;

		[NonSerialized]
		private EventNodeBase decimalsSourceNode;

		[NonSerialized]
		private string decimalsSourcePort;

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
