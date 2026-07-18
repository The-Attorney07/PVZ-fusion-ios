using System.Collections.Generic;

namespace AlmanacData
{
	public static class AlmanacDataLoader
	{
		public static AlmanacData almanacData;

		private static readonly Dictionary<PlantType, PlantInfo> plantDatas;

		private static readonly Dictionary<ZombieType, ZombieInfo> zombieDatas;

		public static PlantInfo GetPlantData(PlantType type)
		{
			return null;
		}

		public static ZombieInfo GetZombieData(ZombieType type)
		{
			return null;
		}

		static AlmanacDataLoader()
		{
		}

		public static void Reload()
		{
		}

		private static void LoadPlantData()
		{
		}

		private static void LoadZombieData()
		{
		}

		private static void LoadDetailsData()
		{
		}
	}
}
