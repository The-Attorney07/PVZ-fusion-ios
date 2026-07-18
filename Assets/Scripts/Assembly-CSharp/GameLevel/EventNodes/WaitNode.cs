using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class WaitNode : EventNodeBase
	{
		public string trigger_PortName;

		public string duration_PortName;

		public string output_PortName;

		[NonSerialized]
		private EventNodeBase durationSourceNode;

		[NonSerialized]
		private string durationSourcePort;

		[NonSerialized]
		private List<EventNodeBase> outputTargets;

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
