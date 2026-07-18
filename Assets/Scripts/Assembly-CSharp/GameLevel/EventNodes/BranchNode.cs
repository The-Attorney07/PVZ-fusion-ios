using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class BranchNode : EventNodeBase
	{
		public string trigger_PortName;

		public string condition_PortName;

		public string then_PortName;

		public string else_PortName;

		[NonSerialized]
		private EventNodeBase conditionSourceNode;

		[NonSerialized]
		private string conditionSourcePort;

		[NonSerialized]
		private List<EventNodeBase> thenTargets;

		[NonSerialized]
		private List<EventNodeBase> elseTargets;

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
