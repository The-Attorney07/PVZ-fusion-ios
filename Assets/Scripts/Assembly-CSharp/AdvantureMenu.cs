using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AdvantureMenu : BaseMenu
{
	public SceneType currentScene;

	public Stack<SceneType> sceneTypes;

	public Page page;

	public List<TextMeshProUGUI> title;

	public TextMeshProUGUI starCount;

	public TextMeshProUGUI difficulty;

	public TextMeshProUGUI chapterDifficulty;

	public GameObject lastSceneButton;

	public GameObject nextSceneButton;

	[Header("存储数据")]
	public AdvantureData data;

	private const int nextSceneNeedCount = 6;

	private static SceneType lastSceneType;

	private readonly Dictionary<SceneType, (SceneType nextScene, string thisTitle, AdvantureLevel needLevel)> sceneNeedLevel;

	protected override void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Start()
	{
	}

	private void InitScene()
	{
	}

	private void UpdateStarCount()
	{
	}

	public void ChangeDifficulty()
	{
	}

	private void UpdateChapterDifficulty()
	{
	}

	public void NextScene()
	{
	}

	public void LastScene()
	{
	}

	private void OnSceneChanged()
	{
	}

	private int GetChapterDifficulty()
	{
		return 0;
	}
}
