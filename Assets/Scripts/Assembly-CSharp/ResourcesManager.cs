using System.Collections.Generic;
using UnityEngine;

public class ResourcesManager
{
	public readonly Dictionary<PlantType, GameObject> plantPrefabs;

	public readonly Dictionary<PlantType, List<GameObject>> _plantPrefabs;

	public readonly Dictionary<PlantType, GameObject> plantPreviews;

	public readonly Dictionary<PlantType, List<GameObject>> _plantPreviews;

	public readonly Dictionary<PlantType, int> plantSkinDic;

	public readonly Dictionary<ZombieType, GameObject> zombiePrefabs;

	public readonly Dictionary<ZombieType, Sprite> zombieSprites;

	public readonly Dictionary<BulletType, GameObject> bulletPrefabs;

	public readonly Dictionary<ParticleType, GameObject> particlePrefabs;

	public readonly Dictionary<GridItemType, GameObject> gridItemPrefabs;

	public readonly Dictionary<EquipmentType, GameObject> equipmentPrefabs;

	public readonly Dictionary<SceneType, GameObject> backgroundPrefabs;

	public readonly Dictionary<FunctionCardType, GameObject> specialCards;

	public readonly Dictionary<PetType, GameObject> petPrefabs;

	public readonly List<PlantType> allPlants;

	public readonly List<ZombieType> allZombieTypes;

	public readonly List<BulletType> allBullets;

	public readonly List<ParticleType> allParticles;

	public readonly List<GameObject> gravePrefabs;

	private void LoadNormalSkin()
	{
	}

	private void LoadSkin()
	{
	}

	private void LoadPlant()
	{
	}

	private void LoadPlant(PlantType thePlantType, string path)
	{
	}

	private void LoadBullet()
	{
	}

	private void LoadGraves()
	{
	}

	private void LoadGridItem()
	{
	}

	private void LoadGridItem(GridItemType theItemType, string path)
	{
	}

	public void SkinListToDic(List<PlantSkinData> list)
	{
	}

	public List<PlantSkinData> SkinDicToList()
	{
		return null;
	}

	public void SetSkin(PlantType thePlantType, int index)
	{
	}

	public int GetSkin(PlantType thePlantType)
	{
		return 0;
	}
}
