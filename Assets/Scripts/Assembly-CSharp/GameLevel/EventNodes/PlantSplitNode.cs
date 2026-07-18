using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class PlantSplitNode : EventNodeBase
	{
		public string plant_PortName;

		public string column_PortName;

		public string row_PortName;

		public string plantType_PortName;

		[NonSerialized]
		private EventNodeBase plantSourceNode;

		[NonSerialized]
		private string plantSourcePort;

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
