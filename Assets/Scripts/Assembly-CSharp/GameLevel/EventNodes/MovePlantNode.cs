using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class MovePlantNode : EventNodeBase
	{
		public string trigger_PortName;

		public string plant_PortName;

		public string column_PortName;

		public string row_PortName;

		public string force_PortName;

		public string onMoved_PortName;

		public string movedPlant_PortName;

		[NonSerialized]
		private EventNodeBase plantSourceNode;

		[NonSerialized]
		private string plantSourcePort;

		[NonSerialized]
		private EventNodeBase columnSourceNode;

		[NonSerialized]
		private string columnSourcePort;

		[NonSerialized]
		private EventNodeBase rowSourceNode;

		[NonSerialized]
		private string rowSourcePort;

		[NonSerialized]
		private EventNodeBase forceSourceNode;

		[NonSerialized]
		private string forceSourcePort;

		[NonSerialized]
		private List<EventNodeBase> onMovedTargets;

		private Plant movedPlant;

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
