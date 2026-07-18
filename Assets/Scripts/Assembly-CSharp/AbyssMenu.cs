using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AbyssMenu : BaseMenu
{
	public List<AbyssLevelEnter> entrances;

	public List<TextMeshProUGUI> levelInfo;

	public List<Sprite> backgroundSprites;

	public Image backgroundImage;

	public TextMeshProUGUI maxLevel;

	public TextMeshProUGUI checkPointText;

	public ToggleGroup toggleGroup;

	[SerializeField]
	private int currentSelectLevel;

	public readonly Dictionary<SceneType, int> BgDic;

	protected override void Awake()
	{
	}

	public void EnterGame()
	{
	}

	private int GetActiveToggleIndex()
	{
		return 0;
	}

	public void ResetProgress()
	{
	}

	public void BackToCheckPoint()
	{
	}

	private void SetLevel(int level)
	{
	}

	private void UpdateLevelInfo(int level)
	{
	}

	public void EnterMenu(string name)
	{
	}

	public void SelectLevel(AbyssLevelEnter enter)
	{
	}

	public void MoveNext()
	{
	}

	public void MovePre()
	{
	}

	private int GetMaxLevel()
	{
		return 0;
	}

	private int GetMinLevel()
	{
		return 0;
	}
}
