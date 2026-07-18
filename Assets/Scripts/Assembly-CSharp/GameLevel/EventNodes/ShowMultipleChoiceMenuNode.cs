using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class ShowMultipleChoiceMenuNode : EventNodeBase
	{
		public bool refreshable;

		public int refreshCount;

		public bool cancelable;

		public int windowCount;

		public string trigger_PortName;

		public string options_PortName;

		public string refreshable_PortName;

		public string refreshCount_PortName;

		public string cancelable_PortName;

		public string windowCount_PortName;

		public string actionOnExit_PortName;

		public string actionOnRefresh_PortName;

		[NonSerialized]
		private EventNodeBase optionsSourceNode;

		[NonSerialized]
		private string optionsSourcePort;

		[NonSerialized]
		private EventNodeBase refreshableSourceNode;

		[NonSerialized]
		private string refreshableSourcePort;

		[NonSerialized]
		private EventNodeBase refreshCountSourceNode;

		[NonSerialized]
		private string refreshCountSourcePort;

		[NonSerialized]
		private EventNodeBase cancelableSourceNode;

		[NonSerialized]
		private string cancelableSourcePort;

		[NonSerialized]
		private EventNodeBase windowCountSourceNode;

		[NonSerialized]
		private string windowCountSourcePort;

		[NonSerialized]
		private EventNodeGraph cachedGraph;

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

		private void ShowMenu(List<MultipleChoiceOptionData> options, bool refreshable, int refreshCountValue, bool cancelable, int windowCountValue)
		{
		}

		private void OnMenuExit()
		{
		}

		private void OnMenuRefresh()
		{
		}
	}
}
