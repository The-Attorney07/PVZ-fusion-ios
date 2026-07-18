using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class PortDefinition
	{
		public string portName;

		public PortType portType;

		public PortDirection direction;

		public PortDefinition(string name, PortType type, PortDirection dir)
		{
		}
	}
}
