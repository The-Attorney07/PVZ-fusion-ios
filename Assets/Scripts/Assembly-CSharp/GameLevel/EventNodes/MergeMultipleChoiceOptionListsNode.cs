using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class MergeMultipleChoiceOptionListsNode : EventNodeBase
	{
		public string list1_PortName;

		public string list2_PortName;

		[NonSerialized]
		private EventNodeBase list1SourceNode;

		[NonSerialized]
		private string list1SourcePort;

		[NonSerialized]
		private EventNodeBase list2SourceNode;

		[NonSerialized]
		private string list2SourcePort;

		private List<MultipleChoiceOptionData> mergedList;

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

		public override T GetPortValue<T>(string portName, T defaultValue = default(T))
		{
			return default(T);
		}
	}
}
