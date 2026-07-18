using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Garden : MonoBehaviour
{
	public static Garden Instance;

	[Header("引用")]
	public Tilemap tilemap;

	public Tilemap treeTile;

	public Tilemap freeBox;

	public Tilemap waterBox;

	public GardenPlayer player;

	public BigGardenUI ui;

	[Header("鼠标位置")]
	public Vector2 mousePosition;

	public Vector2Int mouseCell;

	public Vector2Int mouseStartCell;

	public Vector2Int mouseEndCell;

	[Header("鼠标数据")]
	public bool free;

	public BaseTool toolOnMouse;

	public GardenCard cardOnMouse;

	public PropCard propCardOnMouse;

	public BigGardenPlant plantOnMouse;

	public GardenEquipment equipmentOnMouse;

	public GameObject previewFollowMouse;

	public GameObject previewOnWorld;

	[Header("框选数据")]
	public List<BigGardenPlant> plantOnFrame;

	public GameObject frameRange;

	[Header("植物数据")]
	public Dictionary<(int theColumn, int theRow), BigGardenPlant> plants;

	public BigGardenPlant highLightPlant;

	[Header("设备数据")]
	public Dictionary<(int theColumn, int theRow), GardenEquipment> equipments;

	public GardenEquipment highLightEquipment;

	[Header("私有变量")]
	private float freeBoxFlashTimer;

	private bool framing;

	[Header("常量")]
	private const int particleLayer = 2;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private void FlashUpdate()
	{
	}

	private void MouseUpdate()
	{
	}

	private void HighLightUpdate()
	{
	}

	private void MouseInputCheck()
	{
	}

	private void SelectFrame()
	{
	}

	private void RightClick()
	{
	}

	private void SetPlantByCard(GardenCard card, int theColumn, int theRow)
	{
	}

	private void SetPropByCard(PropCard card, int theColumn, int theRow)
	{
	}

	private void MovePlantByGlove(BigGardenPlant plant, int theColumn, int theRow)
	{
	}

	private void MoveEquipmentByGlove(GardenEquipment equipment, int theColumn, int theRow)
	{
	}

	private void MoveFrame()
	{
	}

	private void LoadPlants()
	{
	}

	private void LoadEquipments()
	{
	}

	private bool IsFreeBox(int theColumn, int theRow, PlantType thePlantType = PlantType.Nothing)
	{
		return false;
	}

	public BigGardenPlant GetPlant(int theColumn, int theRow)
	{
		return null;
	}

	public GardenEquipment GetGardenEquipment(int theColumn, int theRow)
	{
		return null;
	}

	public List<BigGardenPlant> GetPlants(int theColumn, int theRow, int range)
	{
		return null;
	}

	public (GameObject, GameObject) SetPreview(PlantType thePlantType)
	{
		return default((GameObject, GameObject));
	}

	public void SetPreview(EquipmentType theEquipmentType, int range = 3)
	{
	}

	public bool IsWaterBox(int theColumn, int theRow)
	{
		return false;
	}

	public bool IsWaterBox(Vector3Int box)
	{
		return false;
	}

	public GameObject SetParticle(ParticleType particleType, Vector2 position)
	{
		return null;
	}
}
