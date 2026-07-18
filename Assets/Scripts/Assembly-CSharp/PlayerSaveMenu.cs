using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSaveMenu : BaseMenu
{
	[Serializable]
	public class PlayerData
	{
		public TheButton button;

		public string name;
	}

	public const string defaultName = "Player";

	public GameObject sampleName;

	public RectTransform content;

	public PlayerData currentSelect;

	public List<PlayerData> allPlayers;

	private List<TheButton> dynamicallyCreatedButtons;

	protected override void Awake()
	{
	}

	private void SetupDefaultPlayerButton()
	{
	}

	public void ResetName()
	{
	}

	public void CreatePlayerData()
	{
	}

	public void DeletePlayerData()
	{
	}

	public void OK()
	{
	}

	private void NewPlayerData(string name)
	{
	}

	private void RemovePlayerData(string name)
	{
	}

	private void RenamePlayerData(string oldName, string newName)
	{
	}

	private string GetPath(string name)
	{
		return null;
	}

	private void CreateButton(PlayerData playerData)
	{
	}

	private void OnPlayerButtonClicked(PlayerData clickedPlayerData)
	{
	}

	public void RefreshPlayerList()
	{
	}

	private void ClearDynamicButtons()
	{
	}

	private void UpdateButtonsSelectionState()
	{
	}
}
