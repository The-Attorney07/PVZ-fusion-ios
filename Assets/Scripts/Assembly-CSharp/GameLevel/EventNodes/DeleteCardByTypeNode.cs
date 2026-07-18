using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class DeleteCardByTypeNode : EventNodeBase
	{
		public PlantType plantType;

		public string trigger_PortName;

		public string plantType_PortName;

		public string completed_PortName;

		[NonSerialized]
		private EventNodeBase plantTypeSourceNode;

		[NonSerialized]
		private string plantTypeSourcePort;

		[NonSerialized]
		private EventNodeGraph cachedGraph;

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

		private void TriggerCompletedPort()
		{
		}
	}
}
