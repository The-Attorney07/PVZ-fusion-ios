using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class GetNearestZombieNode : EventNodeBase
	{
		public string row_PortName;

		public string column_PortName;

		public string zombie_PortName;

		[NonSerialized]
		private EventNodeBase rowSourceNode;

		[NonSerialized]
		private string rowSourcePort;

		[NonSerialized]
		private EventNodeBase columnSourceNode;

		[NonSerialized]
		private string columnSourcePort;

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
