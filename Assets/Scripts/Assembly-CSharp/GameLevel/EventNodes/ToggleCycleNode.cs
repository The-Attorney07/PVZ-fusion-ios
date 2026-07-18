using System;
using System.Collections.Generic;
using System.Threading;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class ToggleCycleNode : EventNodeBase
	{
		public string trigger_PortName;

		public string interval_PortName;

		public string cycle_PortName;

		public string onEnable_PortName;

		public string onDisable_PortName;

		[NonSerialized]
		private EventNodeBase intervalSourceNode;

		[NonSerialized]
		private string intervalSourcePort;

		[NonSerialized]
		private List<EventNodeBase> cycleTargets;

		[NonSerialized]
		private List<EventNodeBase> onEnableTargets;

		[NonSerialized]
		private List<EventNodeBase> onDisableTargets;

		[NonSerialized]
		private bool isEnabled;

		[NonSerialized]
		private CancellationTokenSource cancellationTokenSource;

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
