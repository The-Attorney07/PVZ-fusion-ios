using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class SaveMenu : BaseMenu
{
	public static SaveMenu Instance;

	public List<SaveMenuBtn> levels;

	public bool inGame;

	public TextMeshProUGUI title;

	public TextMeshProUGUI title_shadow;

	public List<GameObject> close;

	public UnityEvent actionOnCreateNewLevel;

	public SurvivalLevel theLevel;

	protected override void Awake()
	{
	}

	private void Start()
	{
	}

	private void InitLevels()
	{
	}

	public static void InitSaveMenu(SurvivalLevel level)
	{
	}
}
