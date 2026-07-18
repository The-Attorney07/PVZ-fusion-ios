using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExploreMakeMenu : BaseMenu
{
	public static ExploreMakeMenu Instance;

	public PlantType from1;

	public PlantType from2;

	public PlantType thePlantType;

	public List<TextMeshProUGUI> titleName;

	public RectTransform plantViewContent;

	[Header("预选植物")]
	public GameObject plantView;

	public List<RectTransform> selectPlantHeads;

	[Header("场景设置")]
	public PlantType selectedPlantType;

	public GameObject sceneView;

	public List<ExploreGrid> exploreGrids;

	public ExploreMakeSceneButton currentSelectScene;

	[Header("关卡设置")]
	public GameObject levelView;

	public TMP_InputField setSun;

	public TMP_InputField setWave;

	public TMP_InputField setZombieHealth;

	public TMP_InputField setZombieSpeed;

	public TMP_InputField setGloveCD;

	public TMP_InputField setConveyTime;

	public TMP_InputField setFirstWaveTime;

	public TMP_InputField setWaveInterval;

	public TMP_InputField setTip;

	public Toggle setConvey;

	[Header("出怪设置")]
	public GameObject zombieView;

	public RectTransform zombieViewContent;

	public RectTransform selectedZombieContent;

	public LevelData levelData;

	public LevelData originalData;

	private GameObject currentView;

	protected override void Awake()
	{
	}

	public void InitMenu()
	{
	}

	private void InitCards()
	{
	}

	private void InitZombieButtons()
	{
	}

	private void Start()
	{
	}

	public void ViewPlant()
	{
	}

	public void ViewScene()
	{
	}

	public void ViewLevel()
	{
	}

	public void ViewZombie()
	{
	}

	public void DeleteLevel()
	{
	}

	public void ClearRecord()
	{
	}

	public void TextLevel()
	{
	}

	public void EnterAlmanacToSelectPlant()
	{
	}

	public void SaveData(bool test)
	{
	}

	private void GetLevelSetting()
	{
	}

	private void SetUIText(LevelData data)
	{
	}

	private void OriginalSettings()
	{
	}

	public void UpdateContentSize()
	{
	}
}
