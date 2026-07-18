using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class CreateZombieNode : EventNodeBase
	{
		public string trigger_PortName;

		public string row_PortName;

		public string zombieType_PortName;

		public string isMindControlled_PortName;

		public string column_PortName;

		public string onCreated_PortName;

		public string zombie_PortName;

		[NonSerialized]
		private EventNodeBase rowSourceNode;

		[NonSerialized]
		private string rowSourcePort;

		[NonSerialized]
		private EventNodeBase zombieTypeSourceNode;

		[NonSerialized]
		private string zombieTypeSourcePort;

		[NonSerialized]
		private EventNodeBase isMindControlledSourceNode;

		[NonSerialized]
		private string isMindControlledSourcePort;

		[NonSerialized]
		private EventNodeBase columnSourceNode;

		[NonSerialized]
		private string columnSourcePort;

		[NonSerialized]
		private List<EventNodeBase> onCreatedTargets;

		private Zombie createdZombie;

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
