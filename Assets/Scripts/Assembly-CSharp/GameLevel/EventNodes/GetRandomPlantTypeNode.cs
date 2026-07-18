using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class GetRandomPlantTypeNode : EventNodeBase
	{
		public string list_PortName;

		public string result_PortName;

		[NonSerialized]
		private EventNodeBase listSourceNode;

		[NonSerialized]
		private string listSourcePort;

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
