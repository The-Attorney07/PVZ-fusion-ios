using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class SetZombieMindControlledNode : EventNodeBase
	{
		public string trigger_PortName;

		public string zombie_PortName;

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

		public override void Execute()
		{
		}
	}
}
