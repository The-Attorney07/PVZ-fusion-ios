using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class ModifyZombieHealthNode : EventNodeBase
	{
		public string trigger_PortName;

		public string zombie_PortName;

		public string ratio_PortName;

		public string onModified_PortName;

		public string zombieOut_PortName;

		[NonSerialized]
		private EventNodeBase zombieSourceNode;

		[NonSerialized]
		private string zombieSourcePort;

		[NonSerialized]
		private EventNodeBase ratioSourceNode;

		[NonSerialized]
		private string ratioSourcePort;

		[NonSerialized]
		private List<EventNodeBase> onModifiedTargets;

		private Zombie targetZombie;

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

		public override void Execute()
		{
		}
	}
}
