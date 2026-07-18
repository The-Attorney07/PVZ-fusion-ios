using UnityEngine;

public class MinesweeperData : ScriptableObject
{
	[Header("地雷配置")]
	[Range(0f, 0.5f)]
	[Tooltip("地雷密度（0-1之间）")]
	public float mineDensity;

	[Tooltip("地雷伤害")]
	public int mineDamage;

	[Tooltip("地雷爆炸半径")]
	public float explosionRadius;

	[Tooltip("完成扫雷奖励的金钱")]
	[Header("奖励配置")]
	public int rewardMoney;

	[Tooltip("完成扫雷奖励的卡片类型")]
	public PlantType rewardPlantType;

	[Header("视觉效果")]
	[Tooltip("是否显示数字坚果")]
	public bool showNumberNuts;

	[Tooltip("地雷爆炸特效路径")]
	public string explosionEffectPath;

	[Header("游戏规则")]
	[Tooltip("是否允许踩到地雷后继续游戏")]
	public bool continueAfterMineHit;

	[Tooltip("是否在打开第一个格子时生成地雷（保证第一格安全）")]
	public bool safeFirstHit;

	[Tooltip("是否启用标记功能（右键标记疑似地雷）")]
	public bool enableFlagging;
}
