using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class AddMultipleChoiceOptionNode : EventNodeBase
	{
		public string title;

		public string description;

		public PlantType plantType;

		public ZombieType zombieType;

		public string list_PortName;

		public string title_PortName;

		public string description_PortName;

		public string plantType_PortName;

		public string zombieType_PortName;

		public string optionSelected_PortName;

		[NonSerialized]
		private EventNodeBase listSourceNode;

		[NonSerialized]
		private string listSourcePort;

		[NonSerialized]
		private EventNodeBase titleSourceNode;

		[NonSerialized]
		private string titleSourcePort;

		[NonSerialized]
		private EventNodeBase descriptionSourceNode;

		[NonSerialized]
		private string descriptionSourcePort;

		[NonSerialized]
		private EventNodeBase plantTypeSourceNode;

		[NonSerialized]
		private string plantTypeSourcePort;

		[NonSerialized]
		private EventNodeBase zombieTypeSourceNode;

		[NonSerialized]
		private string zombieTypeSourcePort;

		[NonSerialized]
		private EventNodeGraph cachedGraph;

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

		public override T GetPortValue<T>(string portName, T defaultValue = default(T))
		{
			return default(T);
		}

		private void OnOptionClicked()
		{
		}
	}
}
