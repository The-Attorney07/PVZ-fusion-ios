using System;

namespace GameLevel.EventNodes
{
	[Serializable]
	public class OnZombieSpawnNode : EventNodeBase
	{
		public string trigger_PortName;

		public string zombie_PortName;

		private Zombie currentZombie;

		public override PortDefinition[] GetInputPorts()
		{
			return null;
		}

		public override PortDefinition[] GetOutputPorts()
		{
			return null;
		}

		public void SetZombie(Zombie zombie)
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
