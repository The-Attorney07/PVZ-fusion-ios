using System;
using TMPro;
using UnityEngine;

public class LevelResultMenu : BaseMenu
{
	public static BoardStatistics boardStatistics;

	public DamageReporter damageReporter;

	public Action endAction;

	[Header("样板")]
	public RectTransform sampleParent;

	public TextMeshProUGUI sampleTitle;

	public TextMeshProUGUI sampleText;

	public GameObject sampleLine;

	[Header("游戏结果")]
	public TextMeshProUGUI resultText;

	[Header("游戏时长")]
	public TextMeshProUGUI durationText;

	public TextMeshProUGUI realdurationText;

	[Header("波次信息")]
	public TextMeshProUGUI waveText;

	[Header("战斗统计")]
	public TextMeshProUGUI zombiesKilledText;

	public TextMeshProUGUI zombiesMindControlledText;

	public TextMeshProUGUI zombieDamageText;

	[Header("植物统计")]
	public TextMeshProUGUI plantsPlantedText;

	public TextMeshProUGUI plantsDeathText;

	public TextMeshProUGUI plantsShoveledText;

	[Header("资源统计")]
	public TextMeshProUGUI finalSunText;

	public TextMeshProUGUI sunProducedText;

	public TextMeshProUGUI sunConsumedText;

	public TextMeshProUGUI finalMoneyText;

	public TextMeshProUGUI moneyEarnedText;

	public TextMeshProUGUI moneyConsumedText;

	[Header("扣分项")]
	public TextMeshProUGUI mowerUsedText;

	protected override void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Start()
	{
	}

	public void ShowResult(BoardStatistics stats)
	{
	}

	private void ShowGameResult(GameResult result)
	{
	}

	private void ShowDuration(float duration, long realDuration)
	{
	}

	private void ShowWaveInfo(int currentWave, int maxWave)
	{
	}

	private void ShowCombatStats(BoardStatistics stats)
	{
	}

	private void ShowPlantStats(BoardStatistics stats)
	{
	}

	private void ShowResourceStats(BoardStatistics stats)
	{
	}

	private void ShowPenaltyStats(BoardStatistics stats)
	{
	}

	private void ShowOther(BoardStatistics statistics)
	{
	}

	public void LookDamage()
	{
	}

	public override void OnExit()
	{
	}
}
