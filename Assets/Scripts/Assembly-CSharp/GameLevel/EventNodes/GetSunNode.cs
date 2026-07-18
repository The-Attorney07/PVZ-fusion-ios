using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class GetSunNode : EventNodeBase
	{
		public string trigger_PortName;

		public string sunAmount_PortName;

		[NonSerialized]
		private EventNodeBase sunAmountSourceNode;

		[NonSerialized]
		private string sunAmountSourcePort;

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
