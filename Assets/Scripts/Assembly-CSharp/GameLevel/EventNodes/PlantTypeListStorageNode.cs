using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class PlantTypeListStorageNode : EventNodeBase
	{
		public string trigger_PortName;

		public string list_PortName;

		public string plantType_PortName;

		public string currentList_PortName;

		public string count_PortName;

		public string onComplete_PortName;

		public ListStorageOperation operation;

		public bool initializeEmpty;

		[NonSerialized]
		private List<PlantType> storedList;

		[NonSerialized]
		private EventNodeBase listSourceNode;

		[NonSerialized]
		private string listSourcePort;

		[NonSerialized]
		private EventNodeBase plantTypeSourceNode;

		[NonSerialized]
		private string plantTypeSourcePort;

		[NonSerialized]
		private List<EventNodeBase> onCompleteTargets;

		[NonSerialized]
		private bool initialized;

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

		public override void OnBoardStart(Board board)
		{
		}

		public override void Execute()
		{
		}

		private void SetList()
		{
		}

		private void AddPlantType()
		{
		}

		private void RemovePlantType()
		{
		}

		public override T GetPortValue<T>(string portName, T defaultValue)
		{
			return default(T);
		}
	}
}
