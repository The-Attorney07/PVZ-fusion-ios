using System;
using UnityEngine;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class OnKeyPressNode : EventNodeBase
	{
		public KeyCode targetKey;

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
