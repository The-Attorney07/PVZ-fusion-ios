using System;
using GameLevel;
using UnityEngine;
using UnityEngine.Events;

public class AlmanacZombieMenu : AlmanacSecondMenu
{
	[Header("图鉴展示项")]
	public AlmanacZombieWindow window;

	[Header("资源")]
	public GameObject cardPrefab;

	public bool custom;

	public SerializedLevelData levelData;

	public UnityEvent<ZombieType> onClickZombieCard;

	private void Start()
	{
	}

	public void SelectCard(AlmanacCardUI card)
	{
	}

	private void InitCards()
	{
	}

	private void ShowZombieCards(Func<ZombieType, bool> condition)
	{
	}

	private void SetCard(Transform parent, ZombieType theZombieType)
	{
	}

	public void ShowAll()
	{
	}

	public void ShowUlti()
	{
	}

	public void ShowBoss()
	{
	}

	public void ShowLevel()
	{
	}
}
