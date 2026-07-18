using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class OnPlantClickNode : EventNodeBase
	{
		public string trigger_PortName;

		public string plant_PortName;

		private Plant clickedPlant;

		public override PortDefinition[] GetInputPorts()
		{
			return null;
		}

		public override PortDefinition[] GetOutputPorts()
		{
			return null;
		}

		public void SetPlant(Plant plant)
		{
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
