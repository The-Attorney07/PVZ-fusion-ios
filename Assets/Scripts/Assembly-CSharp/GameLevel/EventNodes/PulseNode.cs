using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class PulseNode : EventNodeBase
	{
		public string trigger_PortName;

		public string state_PortName;

		public string onPulse_PortName;

		[NonSerialized]
		private bool currentState;

		[NonSerialized]
		private List<EventNodeBase> onPulseTargets;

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

		public override T GetPortValue<T>(string portName, T defaultValue)
		{
			return default(T);
		}
	}
}
