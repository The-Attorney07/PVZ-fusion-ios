using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExploreMenu : BaseMenu
{
	public Transform upperHead;

	public Transform lowerHead;

	public ExploreEnterWindow sampleWindow;

	public List<ExploreEnterWindow> upperWindows;

	public List<ExploreEnterWindow> lowerWindows;

	public List<TextMeshProUGUI> titleText;

	public List<TextMeshProUGUI> trophyText;

	public List<TextMeshProUGUI> editModeText;

	public Image background;

	public SceneType UpperScene;

	public SceneType LowerScene;

	private static bool editMode;

	private readonly List<SceneType> SceneSwithSequence;

	private readonly Dictionary<SceneType, List<PlantType>> PlantsInScene;

	protected override void Awake()
	{
	}

	private void EditText()
	{
	}

	public void SwitchEditMode()
	{
	}

	public void EnterRandomLevel()
	{
	}

	public void UpdateScene()
	{
	}

	private void UpdateWindows()
	{
	}

	public void ResetWindows()
	{
	}

	public void ClickWindow(ExploreEnterWindow window)
	{
	}

	private void UpdateTitleText()
	{
	}

	public void SwitchUpperScene()
	{
	}

	public void SwithLowerScene()
	{
	}

	public Texture2D GetTexture(SceneType sceneType)
	{
		return null;
	}
}
