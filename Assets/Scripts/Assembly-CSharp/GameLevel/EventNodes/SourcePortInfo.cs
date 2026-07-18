using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class SourcePortInfo
	{
		public EventNodeBase sourceNode;

		public string sourcePortName;

		public SourcePortInfo(EventNodeBase node, string port)
		{
		}
	}
}
