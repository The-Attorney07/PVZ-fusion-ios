using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class GameOverNode : EventNodeBase
	{
		public string trigger_PortName;

		public string reason_PortName;

		[NonSerialized]
		private EventNodeBase reasonSourceNode;

		[NonSerialized]
		private string reasonSourcePort;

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
