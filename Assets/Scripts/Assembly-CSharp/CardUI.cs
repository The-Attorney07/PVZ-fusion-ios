using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardUI : MonoBehaviour
{
	public int theSeedType;

	public int theSeedCost;

	public bool isSelected;

	public int theNumberInCardSort;

	public int thePlantLevel;

	public GameObject parent;

	public bool isAvailable;

	public float CD;

	public float fullCD;

	public int usedTimes;

	public int maxUsedTimes;

	public bool preSelected;

	public bool safe;

	public bool fromSystem;

	public bool isPickUp;

	public bool isExtra;

	public bool disabled;

	public bool onCardBank;

	protected Slider slider;

	public TextMeshProUGUI text;

	protected TextMeshProUGUI textBg;

	public PlantType thePlantType;

	public ZombieType theZombieType;

	public List<Sprite> sprites;

	public Action<Plant> plantAction;

	public Plant p_plant;

	public CardUI p_card;

	public Board board;

	public TreasureCardData data;

	public bool useLimited;

	public bool mixAnim;

	public int Durability;

	public int MaxDurability;

	protected virtual void Awake()
	{
	}

	protected virtual void Start()
	{
	}

	public void MushroomExtraCost(int value)
	{
	}

	private void LevelLim()
	{
	}

	protected virtual void Update()
	{
	}

	protected virtual void CDUpdate()
	{
	}

	private void OnMouseEnter()
	{
	}

	private void OnMouseExit()
	{
	}

	protected virtual void OnMouseDown()
	{
	}

	public virtual bool PickUp()
	{
		return false;
	}

	public void PutDown()
	{
	}

	public void SetLevel(int index)
	{
	}

	public void SetImage(int index)
	{
	}

	public void Die()
	{
	}

	public void ChangeCardSprite()
	{
	}

	public void UseOnce()
	{
	}
}
