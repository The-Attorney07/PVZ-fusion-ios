using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class CreateCherryExplodeNode : EventNodeBase
	{
		public string trigger_PortName;

		public string column_PortName;

		public string row_PortName;

		public string damage_PortName;

		[NonSerialized]
		private EventNodeBase columnSourceNode;

		[NonSerialized]
		private string columnSourcePort;

		[NonSerialized]
		private EventNodeBase rowSourceNode;

		[NonSerialized]
		private string rowSourcePort;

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
