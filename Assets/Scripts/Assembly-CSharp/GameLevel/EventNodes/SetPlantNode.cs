using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class SetPlantNode : EventNodeBase
	{
		public string trigger_PortName;

		public string column_PortName;

		public string row_PortName;

		public string plantType_PortName;

		public string forcePlant_PortName;

		public string onCreated_PortName;

		public string onCreateFailed_PortName;

		public string plant_PortName;

		[NonSerialized]
		private EventNodeBase columnSourceNode;

		[NonSerialized]
		private string columnSourcePort;

		[NonSerialized]
		private EventNodeBase rowSourceNode;

		[NonSerialized]
		private string rowSourcePort;

		[NonSerialized]
		private EventNodeBase plantTypeSourceNode;

		[NonSerialized]
		private string plantTypeSourcePort;

		[NonSerialized]
		private EventNodeBase forcePlantSourceNode;

		[NonSerialized]
		private string forcePlantSourcePort;

		[NonSerialized]
		private List<EventNodeBase> onCreatedTargets;

		[NonSerialized]
		private List<EventNodeBase> onCreateFailedTargets;

		private Plant createdPlant;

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
