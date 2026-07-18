using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class HealPlantNode : EventNodeBase
	{
		public string trigger_PortName;

		public string plant_PortName;

		public string healAmount_PortName;

		public string onHealed_PortName;

		[NonSerialized]
		private EventNodeBase plantSourceNode;

		[NonSerialized]
		private string plantSourcePort;

		[NonSerialized]
		private EventNodeBase healAmountSourceNode;

		[NonSerialized]
		private string healAmountSourcePort;

		[NonSerialized]
		private List<EventNodeBase> onHealedTargets;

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
	}
}
