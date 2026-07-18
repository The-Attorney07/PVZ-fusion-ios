using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class ForEachPlantNode : EventNodeBase
	{
		public string trigger_PortName;

		public string plantList_PortName;

		public string loopBody_PortName;

		public string currentPlant_PortName;

		public string currentIndex_PortName;

		public string onCompleted_PortName;

		[NonSerialized]
		private EventNodeBase plantListSourceNode;

		[NonSerialized]
		private string plantListSourcePort;

		[NonSerialized]
		private List<EventNodeBase> loopBodyTargets;

		[NonSerialized]
		private List<EventNodeBase> onCompletedTargets;

		[NonSerialized]
		private Plant currentPlant;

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
