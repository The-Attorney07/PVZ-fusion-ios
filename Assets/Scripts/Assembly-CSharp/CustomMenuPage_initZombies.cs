using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CustomMenuPage_initZombies : CustomMenu_page
{
	public RectTransform content;

	public RectTransform content2;

	public TextMeshProUGUI currentWaveText;

	private int currentWave;

	public TMP_InputField input;

	private int Row => 0;

	public override void LoadOriginalSettings()
	{
	}

	private void UpdateWaveText()
	{
	}

	public void AddWave()
	{
	}

	public void SubWave()
	{
	}

	public override void InitPage()
	{
	}

	private void InitShowedZombieCards(List<ZombieSpawnData> zombies)
	{
	}

	private void CreateZombieCard(ZombieType zombieType, GameObject cardPrefab)
	{
	}

	private void CreateShowCard(ZombieSpawnData data, GameObject cardPrefab)
	{
	}

	private void RemoveZombieTypeFromWave(ZombieSpawnData data, int wave)
	{
	}

	private ZombieSpawnData AddZombieTypeToWave(ZombieType zombieType, int wave)
	{
		return null;
	}
}
