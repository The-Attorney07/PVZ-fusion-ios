using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SeedLibrary : MonoBehaviour
{
	private const int pageSize = 54;

	public static SeedLibrary Instance;

	public Board board;

	[Header("卡牌设置")]
	public RectTransform cardPagesContainer;

	public GameObject sampleGrid;

	[Header("翻页设置")]
	public UIButton lastPage;

	public UIButton nextPage;

	public Page page;

	[Header("安全箱设置")]
	public GameObject safeBox;

	public bool safeMode;

	public List<TextMeshProUGUI> safeText;

	private readonly Dictionary<UIButton, SavedCardGroup> savedGroupPairs;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void SetAllCards()
	{
	}

	public void ChangeSafeMode()
	{
	}

	public void OnStartGame()
	{
	}

	public void ShowCards(string name)
	{
	}

	public void HideCards(string name)
	{
	}

	private Transform CreateCardContainer(string name)
	{
		return null;
	}

	private Transform CreateCardPage(Transform container)
	{
		return null;
	}

	public Transform LateCreateCardPage(string name)
	{
		return null;
	}

	private CardUI CreateCard(PlantType thePlantType, Transform parent)
	{
		return null;
	}

	public void CreateNewTypeofCards(string cardsTypeName, List<PlantType> plants, Action<CardUI> cardAction, bool createButton, string buttonName)
	{
	}

	private void CreateNewTypeofCards(string cardsTypeName, List<ZombieType> zombies, bool createButton, string buttonName)
	{
	}

	public CardUI SetTreasureCard(TreasureCardData data, Transform page)
	{
		return null;
	}

	private void SetTreasureCards()
	{
	}

	private void SetEvolutitonCards()
	{
	}

	public void SetUltimateCards()
	{
	}

	private void OnCreateUltimateCard(CardUI card)
	{
	}

	private void InitCardGroup()
	{
	}

	private void RegisterGroupButton(string name, SavedCardGroup group)
	{
	}

	public void RemoveCardGroup(UIButton groupButton)
	{
	}

	public void SaveCardGroup()
	{
	}
}
