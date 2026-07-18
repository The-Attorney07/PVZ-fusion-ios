using UnityEngine;
using ZenGarden;

public class CreatePlant : MonoBehaviour
{
	private Board board;

	public static CreatePlant Instance;

	private LayerMask bulletLayer;

	private void Awake()
	{
	}

	public static GardenPlant SetPlantInGarden(int column, int row, PlantType theSeedType, Transform parent, bool preview = false, bool inGarden = true, bool inWorld = false)
	{
		return null;
	}

	private static void DestoryParticle(GameObject obj)
	{
	}

	public static GameObject CreatePlantPreview(PlantType theSeedType, Color color, Transform parent, Vector2 position)
	{
		return null;
	}

	public static GameObject SetPlantInAlmamac(Vector3 position, int theSeedType)
	{
		return null;
	}

	public Plant SetPlant(int newColumn, int newRow, PlantType theSeedType, Plant targetPlant = null, Vector2 puffV = default(Vector2), bool isFreeSet = false, bool withEffect = true, Plant hidplant = null)
	{
		return null;
	}

	private void CreatePlantParticle(int column, int row, Vector3 position)
	{
	}

	public void AdjustLightLevel(int boxX, int boxY, int level, int range = 2)
	{
	}

	private void AddToList(Plant plant)
	{
	}

	public bool CheckBox(int theBoxColumn, int theBoxRow, PlantType theSeedType)
	{
		return false;
	}

	private bool DoubleBoxCheck(int theColumn, int theRow, PlantType theCurrentPlantType)
	{
		return false;
	}

	private Plant[] FindNeedPlants(int theColumn, int theRow, PlantType needTheSeedType, PlantType theCurrentPlantType)
	{
		return null;
	}

	private bool PotCheck(int theColumn, int theRow)
	{
		return false;
	}

	private bool CheckFlying(int theBoxColumn, int theBoxRow)
	{
		return false;
	}

	public bool OnHardLand(PlantType theSeedType)
	{
		return false;
	}

	private bool CheckPuff(int theColumn, int theRow)
	{
		return false;
	}

	private Plant CheckMix(int theColumn, int theRow, PlantType theUsedType)
	{
		return null;
	}

	private bool MixFail(int theBoxColumn, int theBoxRow, PlantType newPlantType)
	{
		return false;
	}

	private bool PumpkinCheck(int theBoxColumn, int theBoxRow)
	{
		return false;
	}

	private bool PresentCheck(int theBoxColumn, int theBoxRow)
	{
		return false;
	}

	private bool MixBombCheck(int theBoxColumn, int theBoxRow)
	{
		return false;
	}

	public void SetLayer(Plant plant, int theColumn, int theRow)
	{
	}

	private void SetPlantAttributes(Plant plant)
	{
	}

	private void SetTransform(Plant plant, Vector3 position)
	{
	}

	public void SetPuffTransform(Plant plant)
	{
	}

	public void SetPuffLayer(GameObject plant, bool isLower, int theRow)
	{
	}

	private bool Lim(PlantType theSeedType)
	{
		return false;
	}

	public bool LimTravel(PlantType theSeedType)
	{
		return false;
	}

	private void MixEvent(PlantType theSeedType, Plant plant, int theRow)
	{
	}

	private void UniqueEvent(PlantType theSeedType, Plant plant, int theRow)
	{
	}

	public bool IsPuff(PlantType theSeedType)
	{
		return false;
	}

	public bool InTheSameBox(Plant p1, Plant p2)
	{
		return false;
	}
}
