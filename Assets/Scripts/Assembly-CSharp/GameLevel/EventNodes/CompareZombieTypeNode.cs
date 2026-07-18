using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class CompareZombieTypeNode : EventNodeBase
	{
		public string zombieTypeA_PortName;

		public string zombieTypeB_PortName;

		public string equal_PortName;

		[NonSerialized]
		private EventNodeBase zombieTypeASourceNode;

		[NonSerialized]
		private string zombieTypeASourcePort;

		[NonSerialized]
		private EventNodeBase zombieTypeBSourceNode;

		[NonSerialized]
		private string zombieTypeBSourcePort;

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
