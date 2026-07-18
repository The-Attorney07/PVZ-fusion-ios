using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class ModifyPlantHealthNode : EventNodeBase
	{
		public string trigger_PortName;

		public string plant_PortName;

		public string multiplier_PortName;

		public string onModified_PortName;

		public string plantOut_PortName;

		[NonSerialized]
		private EventNodeBase plantSourceNode;

		[NonSerialized]
		private string plantSourcePort;

		[NonSerialized]
		private EventNodeBase multiplierSourceNode;

		[NonSerialized]
		private string multiplierSourcePort;

		[NonSerialized]
		private List<EventNodeBase> onModifiedTargets;

		private Plant targetPlant;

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

		public override T GetPortValue<T>(string portName, T defaultValue)
		{
			return default(T);
		}

		public override void Execute()
		{
		}
	}
}
