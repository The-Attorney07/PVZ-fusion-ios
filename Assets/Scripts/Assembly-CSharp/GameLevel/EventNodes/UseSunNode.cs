using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class UseSunNode : EventNodeBase
	{
		public string trigger_PortName;

		public string sunAmount_PortName;

		public string onSuccess_PortName;

		public string onFailed_PortName;

		[NonSerialized]
		private EventNodeBase sunAmountSourceNode;

		[NonSerialized]
		private string sunAmountSourcePort;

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
