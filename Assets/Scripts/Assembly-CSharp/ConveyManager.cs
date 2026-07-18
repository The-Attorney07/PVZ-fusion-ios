using System.Collections.Generic;
using UnityEngine;

public class ConveyManager : MonoBehaviour
{
	public List<RectTransform> belts;

	public static ConveyManager Instance;

	public List<CardUI> cardsOnBelt;

	public RectTransform cardParents;

	public GameObject clearButton;

	private float time;

	private readonly float speed;

	private float interval;

	public int cardCount;

	private List<PlantType> plants;

	private Board _board;

	private Board Board => null;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void ClearCards()
	{
	}

	private int GetCardCount(PlantType theSeedType)
	{
		return 0;
	}

	private void BeltUpdate()
	{
	}

	private void CardUpdate()
	{
	}

	private void NewCardUpdate()
	{
	}

	private void ElementCardEffect()
	{
	}

	private PlantType GetCardType()
	{
		return default(PlantType);
	}

	public List<PlantType> GetElementPlants()
	{
		return null;
	}

	private List<PlantType> GetCardPool()
	{
		return null;
	}

	private bool FlagConveyPlant(PlantType theSeedType)
	{
		return false;
	}
}
