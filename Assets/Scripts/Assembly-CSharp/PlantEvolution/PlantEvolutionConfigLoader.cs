using System;
using System.Collections.Generic;

namespace PlantEvolution
{
	public class PlantEvolutionConfigLoader
	{
		[Serializable]
		public class EvolutionConfig
		{
			public List<PlantConfigEntry> plants;
		}

		[Serializable]
		public class PlantConfigEntry
		{
			public string key;

			public PlantEvolutionConfig value;
		}

		[Serializable]
		public class PlantEvolutionConfig
		{
			public string basePlant;

			public List<RouteConfig> routes;
		}

		[Serializable]
		public class RouteConfig
		{
			public string routeName;

			public List<StageConfig> stages;

			public List<int> stageCost;
		}

		[Serializable]
		public class StageConfig
		{
			public string plantType;

			public int attackDamage;

			public float attackInterval;

			public int maxHealth;

			public int attackSpeedAdder;
		}

		private static EvolutionConfig _cachedConfig;

		public static EvolutionConfig LoadConfig()
		{
			return null;
		}

		public static void ReloadConfig()
		{
		}
	}
}
