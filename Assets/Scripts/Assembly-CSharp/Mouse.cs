using System.Collections.Generic;
using UnityEngine;
using ZenGarden;

public class Mouse : MonoBehaviour
{
	public static Mouse Instance;

	public Renderer r;

	public int theMouseRow;

	public int theMouseColumn;

	public float theBoxXofMouse;

	public float theBoxYofMouse;

	public PlantType thePlantTypeOnMouse;

	public Towards plantTowards;

	public ZombieType theZombieTypeOnMouse;

	public GameObject preview;

	public GameObject theItemOnMouse;

	public CardUI theCardOnMouse;

	public MouseItemType mouseItemType;

	public IZECard theIZECardOnMouse;

	public Plant thePlantOnGlove;

	public Zombie theZombieOnGlove;

	public GardenPlant theGardenPlantOnGlove;

	public Plant cannonPlant;

	private float mouseX;

	private float mouseY;

	private Board board;

	public Vector2 MousePosition => default(Vector2);

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void TryToSetPlantByCard()
	{
	}

	public float GetLandY(float x, int theRow)
	{
		return 0f;
	}

	public int GetColumnFromX(float x)
	{
		return 0;
	}

	public int GetRowFromY(float x, float y)
	{
		return 0;
	}

	public float GetBoxXFromColumn(int theColumn)
	{
		return 0f;
	}

	public float GetBoxYFromRow(int theRow)
	{
		return 0f;
	}

	private void CreatePlantOnMouse(PlantType theSeedType)
	{
	}

	private void CreateZombieOnMouse(ZombieType theZombieType)
	{
	}

	private void DrawItemOnMouse()
	{
	}

	private void PlantPreviewUpdate()
	{
	}

	private void PreviewPositionUpdate()
	{
	}

	private Plant TryRepairPlant()
	{
		return null;
	}

	public Plant TryEatSeashroom(int theColumn, int theRow)
	{
		return null;
	}

	private Plant TryChomperPlant()
	{
		return null;
	}

	private Plant TrySubmarinePlant()
	{
		return null;
	}

	private Plant TryHamburgerPlant(PlantType thePlantType)
	{
		return null;
	}

	public bool MoveZombie(Zombie zombie, float x, int row)
	{
		return false;
	}

	private void TryToSetZombieByCard()
	{
	}

	private void TryToSetPlantByGlove()
	{
	}

	private void SetPlantLevel(Plant plant)
	{
	}

	private bool DisassemblePlant(Plant plant)
	{
		return false;
	}

	private void AdditionCard(PlantType type, Vector2 position, PlantType baseType)
	{
	}

	private void PutDownItem()
	{
	}

	private void MouseClick()
	{
	}

	private void LeftEvent()
	{
	}

	private void LeftClickWithNothing()
	{
	}

	private void LeftClickWithSomeThing()
	{
	}

	private void ReinforcePlant()
	{
	}

	private void FixedUpdate()
	{
	}

	private void LightUpPlantUnderMouse()
	{
	}

	private void TryToRemovePlant()
	{
	}

	private void PayBackSun(Plant plant)
	{
	}

	private void ReturnPlantToGarden(Plant plant)
	{
	}

	private void TryToPickPlant()
	{
	}

	private List<Plant> GetPlantsOnMouse(RaycastHit2D[] hits)
	{
		return null;
	}

	private List<Zombie> GetZombiesOnMouse(RaycastHit2D[] hits)
	{
		return null;
	}

	private void TryHammerZombie()
	{
	}

	public void ClickOnCard(CardUI card)
	{
	}

	public void ClickZombieCard(IZECard card)
	{
	}

	public void ClearItemOnMouse(bool clearItem = false)
	{
	}

	private bool HammerClick(CardUI card)
	{
		return false;
	}

	private bool ClickCard(CardUI card)
	{
		return false;
	}

	private bool Shooting5(CardUI card)
	{
		return false;
	}

	private bool BilliardBall2(CardUI card)
	{
		return false;
	}

	private void Shooting4(CardUI card)
	{
	}

	private void Bejeweled1(CardUI card)
	{
	}

	private void Single(CardUI card)
	{
	}

	private void Shooting1(CardUI card)
	{
	}

	private void Shooting2(CardUI card)
	{
	}

	private void Shooting3(CardUI card)
	{
	}

	private Plant[] TurnPlantsToNewPlants(CardUI card, PlantType newType, PlantType nextType)
	{
		return null;
	}

	private void ChangeCost(PlantType theSeedType, CardUI card)
	{
	}

	private void ChangeCardSprite(PlantType theSeedType, CardUI card)
	{
	}

	private void ResurrectionPlant(CardUI card)
	{
	}

	private void AddNewCard(PlantType theSeedType)
	{
	}
}
