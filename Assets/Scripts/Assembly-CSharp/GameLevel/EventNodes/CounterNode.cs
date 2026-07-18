using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class CounterNode : EventNodeBase
	{
		public string trigger_PortName;

		public string shouldReset_PortName;

		public string count_PortName;

		public string onCount_PortName;

		public int startValue;

		[NonSerialized]
		private int currentCount;

		[NonSerialized]
		private bool initialized;

		[NonSerialized]
		private List<EventNodeBase> onCountTargets;

		[NonSerialized]
		private EventNodeBase shouldResetSourceNode;

		[NonSerialized]
		private string shouldResetSourcePort;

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

		public void Reset()
		{
		}
	}
}
