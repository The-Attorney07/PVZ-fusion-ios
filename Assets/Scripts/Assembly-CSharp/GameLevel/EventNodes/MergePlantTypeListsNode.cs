using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class MergePlantTypeListsNode : EventNodeBase
	{
		public string listA_PortName;

		public string listB_PortName;

		public string mergedList_PortName;

		public string count_PortName;

		[NonSerialized]
		private EventNodeBase listASourceNode;

		[NonSerialized]
		private string listASourcePort;

		[NonSerialized]
		private EventNodeBase listBSourceNode;

		[NonSerialized]
		private string listBSourcePort;

		[NonSerialized]
		private List<PlantType> mergedList;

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
	}
}
