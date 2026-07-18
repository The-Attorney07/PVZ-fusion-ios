using System.Collections.Generic;
using UnityEngine;

namespace ZenGarden
{
	public class GardenData
	{
		public static void SaveGardenData(GardenUI gardenUI)
		{
		}

		public static string GetPath(int page)
		{
			return null;
		}

		public static GardenAllData GetGardenData(int page)
		{
			return null;
		}

		public static void LoadGardenData(Transform parent, ref List<GardenPlant> plants, int page)
		{
		}

		public static bool AddNewPlantOutOfGarden(GardenPlantData plantData = null)
		{
			return false;
		}

		private static PlantType GetPlantType()
		{
			return default(PlantType);
		}

		public static void SaveFromCurrentData(GardenAllData data, int page)
		{
		}
	}
}
