using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TreasureCard : MonoBehaviour
{
	public enum Status
	{
		WareHouse = 0,
		Store = 1,
		Game = 2,
		Equipment = 3,
		Upgrade = 4
	}

	[SerializeField]
	private PlantType _plantType;

	[SerializeField]
	private int _durability;

	[SerializeField]
	private int _maxDurability;

	[Header("引用")]
	public TreasureCardData data;

	public List<Sprite> sprites;

	private Image cardIcon;

	private Image back;

	private TextMeshProUGUI durText;

	[Header("属性")]
	public int cost;

	public CardLevel level;

	public Status theStatus;

	public PlantType PlantType
	{
		get
		{
			return default(PlantType);
		}
		set
		{
		}
	}

	public int Durability
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int MaxDurability
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int RealCost => 0;

	private void Awake()
	{
	}

	public void Init()
	{
	}

	private void Start()
	{
	}

	private void OnMouseEnter()
	{
	}

	private void OnMouseExit()
	{
	}

	private void OnMouseDown()
	{
	}

	private void SetIcon()
	{
	}

	public void Sell()
	{
	}
}
