using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class WaveEventNode : EventNodeBase
	{
		public int waveValue;

		public string trigger_PortName;

		public string wave_PortName;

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

		public override void Execute()
		{
		}
	}
}
