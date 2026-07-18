using System;
using System.Collections.Generic;

namespace AlmanacData
{
	[Serializable]
	public class AlmanacData
	{
		public List<Details> details;

		public List<PlantInfo> plants;

		public List<ZombieInfo> zombies;
	}
}
