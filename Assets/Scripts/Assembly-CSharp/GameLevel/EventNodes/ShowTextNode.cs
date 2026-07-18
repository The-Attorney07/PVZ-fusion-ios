using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class ShowTextNode : EventNodeBase
	{
		public string displayText;

		public float duration;

		public string trigger_PortName;

		public string text_PortName;

		public string duration_PortName;

		[NonSerialized]
		private EventNodeBase textSourceNode;

		[NonSerialized]
		private string textSourcePort;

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
