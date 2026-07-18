using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class ForLoopNode : EventNodeBase
	{
		public string trigger_PortName;

		public string count_PortName;

		public string output_PortName;

		public string index_PortName;

		[NonSerialized]
		private EventNodeBase countSourceNode;

		[NonSerialized]
		private string countSourcePort;

		[NonSerialized]
		private List<EventNodeBase> outputTargets;

		private int currentIndex;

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
