using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class OnMouseClickNode : EventNodeBase
	{
		public string trigger_PortName;

		public string row_PortName;

		public string column_PortName;

		public string item_PortName;

		public string isLeftButton_PortName;

		private MouseClickData clickData;

		public override PortDefinition[] GetInputPorts()
		{
			return null;
		}

		public override PortDefinition[] GetOutputPorts()
		{
			return null;
		}

		public void SetClickData(MouseClickData data)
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
