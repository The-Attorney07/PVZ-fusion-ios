using System.Collections.Generic;
using GameLevel;
using TMPro;
using UnityEngine;

public class CustomMenu : BaseMenu
{
	public static CustomMenu Instance;

	public static SerializedLevelData _levelData;

	public SerializedLevelData levelData;

	[Header("场景设置")]
	public RectTransform ScenesContent;

	public RectTransform CurrentSceneContainer;

	public CustomButton_scene FirstSceneButton;

	[Header("波数设置")]
	public TMP_InputField waveInput;

	[Header("阳光设置")]
	public TMP_InputField sunInput;

	[Header("关卡名、编号等设置")]
	public TMP_InputField nameInput;

	public TMP_InputField levelNumberInput;

	[Header("设置页面")]
	public List<CustomMenu_page> pages;

	public Page page;

	public GameObject lastPage;

	public GameObject nextPage;

	public GameObject openPageButton;

	public GameObject closePageButton;

	public GameObject closeMenuButton;

	public SerializedLevelData LevelData => null;

	public void LoadOriginalSettings()
	{
	}

	public void EnterSettingLevel()
	{
	}

	public void SetSpawnZombie()
	{
	}

	public void SetWave()
	{
	}

	public void SetSun()
	{
	}

	public void SetName()
	{
	}

	public void SetNumber()
	{
	}

	public void SetScene(CustomButton_scene customButton_Scene)
	{
	}

	private void InitScene()
	{
	}

	protected override void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public void ExportLevel()
	{
	}

	public void GotoPage(int page)
	{
	}

	public void ClosePage()
	{
	}
}
