using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class DamageZombieNode : EventNodeBase
	{
		public string trigger_PortName;

		public string zombie_PortName;

		public string damage_PortName;

		[NonSerialized]
		private EventNodeBase zombieSourceNode;

		[NonSerialized]
		private string zombieSourcePort;

		[NonSerialized]
		private EventNodeBase damageSourceNode;

		[NonSerialized]
		private string damageSourcePort;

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
