using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class OnBoardStartNode : EventNodeBase
	{
		public string trigger_PortName;

		public override PortDefinition[] GetInputPorts()
		{
			return null;
		}

		public override PortDefinition[] GetOutputPorts()
		{
			return null;
		}

		public override void Execute()
		{
		}
	}
}
