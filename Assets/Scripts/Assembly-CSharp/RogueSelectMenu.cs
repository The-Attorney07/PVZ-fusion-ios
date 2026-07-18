using System.Collections.Generic;
using UnityEngine;

public class RogueSelectMenu : BaseMenu
{
	public List<RogueSelectCard> selectedWeakUltis;

	public List<RogueSelectCard> selectedStrongUltis;

	public bool randomStrongUlti;

	public Transform weakHead;

	public Transform strongHead;

	public GameObject cardPrefab;

	protected override void Awake()
	{
	}

	private void ShowCards()
	{
	}

	public void SelectPlant(RogueSelectCard card)
	{
	}

	public void Confirm()
	{
	}
}
