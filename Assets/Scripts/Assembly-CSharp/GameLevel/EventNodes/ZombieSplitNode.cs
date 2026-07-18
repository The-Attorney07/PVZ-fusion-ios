using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class ZombieSplitNode : EventNodeBase
	{
		public string zombie_PortName;

		public string column_PortName;

		public string row_PortName;

		public string zombieType_PortName;

		public string isHypnotized_PortName;

		[NonSerialized]
		private EventNodeBase zombieSourceNode;

		[NonSerialized]
		private string zombieSourcePort;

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
