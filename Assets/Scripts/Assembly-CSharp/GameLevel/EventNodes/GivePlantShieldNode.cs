using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class GivePlantShieldNode : EventNodeBase
	{
		public string trigger_PortName;

		public string plant_PortName;

		public string shieldAmount_PortName;

		[NonSerialized]
		private EventNodeBase plantSourceNode;

		[NonSerialized]
		private string plantSourcePort;

		[NonSerialized]
		private EventNodeBase shieldAmountSourceNode;

		[NonSerialized]
		private string shieldAmountSourcePort;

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
