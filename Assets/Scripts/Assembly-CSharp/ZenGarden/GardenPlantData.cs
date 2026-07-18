using System;

namespace ZenGarden
{
	[Serializable]
	public class GardenPlantData
	{
		public int thePlantRow;

		public int thePlantColumn;

		public PlantType thePlantType;

		public int growStage;

		public int waterLevel;

		public int love;

		public long nextTime;

		public GardenToolType needTool;

		public int page;
	}
}
