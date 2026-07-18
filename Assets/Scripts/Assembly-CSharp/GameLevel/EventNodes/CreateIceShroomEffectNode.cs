using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class CreateIceShroomEffectNode : EventNodeBase
	{
		public string trigger_PortName;

		public string duration_PortName;

		[NonSerialized]
		private EventNodeBase durationSourceNode;

		[NonSerialized]
		private string durationSourcePort;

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
