using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class AddPlantCardNode : EventNodeBase
	{
		public PlantType plantType;

		public float cooldown;

		public int cost;

		public bool useDefaultData;

		public string trigger_PortName;

		public string plantType_PortName;

		public string cooldown_PortName;

		public string cost_PortName;

		public string useDefaultData_PortName;

		public string success_PortName;

		public string failed_PortName;

		public string onPlant_PortName;

		public string plantedPlant_PortName;

		[NonSerialized]
		private EventNodeBase plantTypeSourceNode;

		[NonSerialized]
		private string plantTypeSourcePort;

		[NonSerialized]
		private EventNodeBase cooldownSourceNode;

		[NonSerialized]
		private string cooldownSourcePort;

		[NonSerialized]
		private EventNodeBase costSourceNode;

		[NonSerialized]
		private string costSourcePort;

		[NonSerialized]
		private EventNodeBase useDefaultDataSourceNode;

		[NonSerialized]
		private string useDefaultDataSourcePort;

		[NonSerialized]
		private EventNodeGraph cachedGraph;

		[NonSerialized]
		private Plant plantedPlant;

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

		private void OnPlant(Plant plant)
		{
		}

		public override T GetPortValue<T>(string portName, T defaultValue = default(T))
		{
			return default(T);
		}

		private void TriggerPort(string portName)
		{
		}
	}
}
