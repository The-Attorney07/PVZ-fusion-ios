using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InGameUI : BaseMenu
{
	public static InGameUI Instance;

	[Header("卡槽系统")]
	public List<GameObject> seed;

	[Header("阳光显示")]
	public TextMeshProUGUI sun;

	public Transform sunPos;

	[Header("工具栏")]
	public GameObject ShovelBank;

	public GameObject GloveBank;

	public GameObject HammerBank;

	public GameObject MoneyBank;

	[Header("底部面板")]
	public GameObject Bottom;

	public GameObject SeedBank;

	public GameObject ConveyorBelt;

	public GameObject ShowCardBank;

	[Header("关卡进度")]
	public GameObject LevProgress;

	public GameObject ZombieNum;

	public GameObject Stars;

	public GameObject bossHealth;

	[Header("关卡名称")]
	public GameObject LevelName1;

	public GameObject LevelName2;

	public GameObject LevelName3;

	[Header("菜单按钮")]
	public GameObject BackToMenu;

	public GameObject IngameMenu;

	public GameObject StartBattle;

	[Header("功能按钮")]
	public GameObject SlowTrigger;

	public GameObject Difficulty;

	public GameObject missionButton;

	public GameObject changeTowards;

	public GameObject ChangeGlove;

	[Header("控制")]
	public GameObject CameraCtrl;

	public GameObject Inputs;

	[Header("查看功能")]
	public GameObject DrawCardsHead;

	public GameObject lookBuff;

	public GameObject lookNormalCard;

	public GameObject lookColorfulCard;

	[Header("游戏信息")]
	public GameObject ShowPlantHealth;

	public GameObject ShowZombieHealth;

	public GameObject grid;

	public GameObject progress2;

	[Header("其他")]
	public GameObject evacuate;

	[Header("布局")]
	public RectTransform showCardLayout;

	public RectTransform selectCardGroupLayout;

	[Header("关卡名称文本")]
	public List<TextMeshProUGUI> levelNameText;

	[Header("卡牌管理")]
	public List<CardUI> cards;

	public int avaliableCardCount;

	[Header("游戏设置")]
	public Towards towards;

	[SerializeField]
	private List<CanvasUpUI> ups;

	private Board board;

	private CardSlotManager _cardSlotManager;

	private float timer;

	private readonly Dictionary<int, string> levelDescriptions;

	private readonly Dictionary<SkinLevel, string> skinLevelDescription;

	public List<CardUI> Cards => null;

	public bool Full => false;

	public CardSlotManager CardSlotManager => null;

	protected override void Awake()
	{
	}

	private void Start()
	{
	}

	protected override void GetCol()
	{
	}

	private void OnDestroy()
	{
	}

	public override void OnExit()
	{
	}

	private void Update()
	{
	}

	private void UpdateSunDisplay()
	{
	}

	private void CheckPauseInput()
	{
	}

	private void UpdateTowerDefenseTimer()
	{
	}

	public bool AddCardToBank(CardUI card, bool quick = false)
	{
		return false;
	}

	public bool RemoveCardFromBank(CardUI card, bool quick = false)
	{
		return false;
	}

	public void MoveCardToTarget(CardUI card, bool quick = false)
	{
	}

	public bool UnlockCard(PlantType theSeedType)
	{
		return false;
	}

	private void GetCard(GameObject obj)
	{
	}

	public void SetLevelName(string name)
	{
	}

	public void SetUniqueText(List<TextMeshProUGUI> T)
	{
	}

	private string GetSurvivalLevelName()
	{
		return null;
	}

	private void ChangeString(List<TextMeshProUGUI> T, string name)
	{
	}

	public void UpperUI()
	{
	}

	public void LowerUI()
	{
	}

	public void PauseGame()
	{
	}

	public void ChangeTowards(GameObject head)
	{
	}

	public UIButton GetButtonToShowPlant(string buttonName, string textName)
	{
		return null;
	}

	public UIButton GetButtonSelectGroup(string buttonName, string textName)
	{
		return null;
	}

	public void Mission()
	{
	}

	public void SubmitMission()
	{
	}

	public void LookProgress()
	{
	}

	public void LookTalent()
	{
	}

	public void Evacuate()
	{
	}
}
