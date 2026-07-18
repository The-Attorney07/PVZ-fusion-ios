using System;
using UnityEngine;
using UnityEngine.UI;

public class TravelMenu : BaseMenu
{
	[Serializable]
	public class TravelConfig
	{
		public ZombieType routeBossType;

		public TravelDifficulty travelDifficulty;

		public TravelProcess travelProcess;
	}

	public ToggleGroup routeGroups;

	public ToggleGroup difficultyGroups;

	public ToggleGroup processGroups;

	public GameObject presetPage;

	public GameObject curstomPage;

	public static TravelConfig config;

	[SerializeField]
	private TravelConfig _config;

	private bool inputVaild;

	protected override void Awake()
	{
	}

	private void Update()
	{
	}

	public void SetUp()
	{
	}

	public void ChangePage()
	{
	}

	public void EnterGame()
	{
	}
}
