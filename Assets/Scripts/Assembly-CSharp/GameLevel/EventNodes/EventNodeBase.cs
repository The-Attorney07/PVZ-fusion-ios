using System;
using UnityEngine;

namespace GameLevel.EventNodes
{
	[Serializable]
	public abstract class EventNodeBase
	{
		public string nodeId;

		public string nodeType;

		public Vector2 position;

		public string nodeName;

		public EventNodeBase()
		{
		}

		public abstract PortDefinition[] GetInputPorts();

		public abstract PortDefinition[] GetOutputPorts();

		public virtual void Execute()
		{
		}

		public virtual void InitializeConnections(EventNodeGraph graph)
		{
		}

		public virtual void OnBoardStart(Board board)
		{
		}

		public virtual T GetPortValue<T>(string portName, T defaultValue)
		{
			return default(T);
		}

		protected void TriggerConnectedNodes(string portName)
		{
		}
	}
}
