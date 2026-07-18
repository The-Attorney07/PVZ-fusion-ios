using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AutoChessMenu : BaseMenu
{
	public static AutoChessMenu Instance;

	public AutoChessData data;

	[Header("预制体")]
	public GameObject cardPrefab;

	[Header("按钮")]
	public GameObject core;

	public GameObject startButton;

	public GameObject storePanel;

	[Header("卡牌容器")]
	public List<AutoChessBank> cardBanks_wait;

	public List<AutoChessBank> cardBanks_front;

	public List<AutoChessBank> cardBanks_back;

	public RectTransform storeGrid;

	[Header("文本显示")]
	public TextMeshProUGUI experienceTextMesh;

	public TextMeshProUGUI moneyTextMesh;

	[Header("鼠标相关")]
	public AutoChessCard cardOnMouse;

	public Image sellGird;

	private bool storeOn;

	protected override void Awake()
	{
	}

	private void Update()
	{
	}

	public AutoChessCard CreateCard(PlantType thePlantType, Transform parent)
	{
		return null;
	}

	public void StartNewGame()
	{
	}

	public void BuyExperience()
	{
	}

	public void OpenStore()
	{
	}

	public bool BuyCard(AutoChessCard storeCard)
	{
		return false;
	}

	public void RefreshStore(bool free)
	{
	}

	public void SellCard(AutoChessCard card)
	{
	}

	public void LockStore()
	{
	}

	public void StartBattle()
	{
	}

	private void OnExperienceUpdated()
	{
	}
}
