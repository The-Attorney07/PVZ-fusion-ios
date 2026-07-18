using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class GetMoneyNode : EventNodeBase
	{
		public string trigger_PortName;

		public string moneyAmount_PortName;

		[NonSerialized]
		private EventNodeBase moneyAmountSourceNode;

		[NonSerialized]
		private string moneyAmountSourcePort;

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
