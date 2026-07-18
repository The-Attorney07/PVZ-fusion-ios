using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class RemovePlantTypeNode : EventNodeBase
	{
		public string list_PortName;

		public string plantType_PortName;

		public string resultList_PortName;

		public string success_PortName;

		[NonSerialized]
		private EventNodeBase listSourceNode;

		[NonSerialized]
		private string listSourcePort;

		[NonSerialized]
		private EventNodeBase plantTypeSourceNode;

		[NonSerialized]
		private string plantTypeSourcePort;

		[NonSerialized]
		private List<PlantType> resultList;

		[NonSerialized]
		private bool lastSuccess;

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
