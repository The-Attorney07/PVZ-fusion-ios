using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class UseMoneyNode : EventNodeBase
	{
		public string trigger_PortName;

		public string moneyAmount_PortName;

		public string onSuccess_PortName;

		public string onFailed_PortName;

		[NonSerialized]
		private EventNodeBase moneyAmountSourceNode;

		[NonSerialized]
		private string moneyAmountSourcePort;

		[NonSerialized]
		private List<EventNodeBase> onSuccessTargets;

		[NonSerialized]
		private List<EventNodeBase> onFailedTargets;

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
