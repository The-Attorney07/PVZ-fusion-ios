using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class ForEachPlantTypeNode : EventNodeBase
	{
		public string trigger_PortName;

		public string plantTypeList_PortName;

		public string loopBody_PortName;

		public string currentPlantType_PortName;

		public string currentIndex_PortName;

		public string onCompleted_PortName;

		[NonSerialized]
		private EventNodeBase plantTypeListSourceNode;

		[NonSerialized]
		private string plantTypeListSourcePort;

		[NonSerialized]
		private List<EventNodeBase> loopBodyTargets;

		[NonSerialized]
		private List<EventNodeBase> onCompletedTargets;

		[NonSerialized]
		private PlantType currentPlantType;

		[NonSerialized]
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

		public override T GetPortValue<T>(string portName, T defaultValue)
		{
			return default(T);
		}

		public override void Execute()
		{
		}
	}
}
