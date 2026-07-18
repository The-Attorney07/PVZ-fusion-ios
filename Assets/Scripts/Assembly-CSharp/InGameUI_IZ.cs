using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InGameUI_IZ : BaseMenu
{
	public static InGameUI_IZ Instance;

	public CardUI[] cardOnBank;

	public GameObject[] seed;

	public List<ZombieType> customCards;

	public List<IZECard> zombieCards;

	private CardSlotManager _cardSlotManager;

	public TextMeshProUGUI sun;

	public GameObject shovel;

	public GameObject glove;

	public Transform sunPos;

	public List<CardUI> Cards => null;

	protected override void Awake()
	{
	}

	private void Update()
	{
	}

	public void ShowZombieCard()
	{
	}

	public bool AddCardToBank(CardUI card)
	{
		return false;
	}

	public void RemoveCardFromBank(CardUI card)
	{
	}

	public static IZData GetCustomIZData()
	{
		return null;
	}

	public static IZData GetCustomIZData(string name)
	{
		return null;
	}

	private void OnDestroy()
	{
	}
}
