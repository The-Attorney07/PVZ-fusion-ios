using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class IZBottomMenu : BaseMenu
{
	public static IZBottomMenu Instance;

	public GameObject zombieLibary;

	public GameObject plantLibrary;

	public GameObject switchModeButton;

	public GameObject eveModeButton;

	public GameObject newEveModeButton;

	public GameObject customModeButton;

	public GameObject lookBuffButton;

	public List<TextMeshProUGUI> levelName;

	protected override void Awake()
	{
	}

	private void Update()
	{
	}

	public void SetSun(TMP_InputField field)
	{
	}

	public void SetDropSun(TMP_InputField field)
	{
	}

	public void PauseGame()
	{
	}

	public void SelectAll()
	{
	}

	public void NormalMode()
	{
	}

	public void EveMode()
	{
	}

	public void EditMode()
	{
	}

	public void NewEveMode()
	{
	}

	public void Balance()
	{
	}

	private void SetLevelName()
	{
	}

	public void ChangeString(string name)
	{
	}
}
