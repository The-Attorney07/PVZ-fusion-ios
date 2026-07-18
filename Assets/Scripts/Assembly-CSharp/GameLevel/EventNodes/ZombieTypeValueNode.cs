using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class ZombieTypeValueNode : EventNodeBase
	{
		public ZombieType value;

		public string value_PortName;

		public override PortDefinition[] GetInputPorts()
		{
			return null;
		}

		public override PortDefinition[] GetOutputPorts()
		{
			return null;
		}

		public override T GetPortValue<T>(string portName, T defaultValue)
		{
			return default(T);
		}
	}
}
