using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TreasureEquipmentMenu : BaseMenu
{
	public static TreasureEquipmentMenu Instance;

	public Transform library;

	public GameObject samplePage;

	public Transform equipedLibrary;

	public TextMeshProUGUI armament;

	private readonly List<TreasureCard> localCards;

	protected override void Awake()
	{
	}

	public void UpdateCards()
	{
	}

	private void InitCards(int show = 0)
	{
	}
}
