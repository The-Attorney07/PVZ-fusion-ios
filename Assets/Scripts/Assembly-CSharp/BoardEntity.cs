using System;
using System.Collections.Generic;
using ZenGarden;

[Serializable]
public class BoardEntity
{
	public List<Plant> plantArray;

	public List<Plant> hiddenPlants;

	public List<Plant> plantHead;

	public Dictionary<PlantType, List<Plant>> plantHeads;

	public List<GardenPlant> gardenPlants;

	public List<Bullet> bulletArray;

	public Dictionary<int, List<Zombie>> waveZombies;

	public void AddWaveZombie(int wave, Zombie zombie)
	{
	}
}
