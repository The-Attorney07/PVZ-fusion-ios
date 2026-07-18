using System;
using UnityEngine;

namespace GameLevel
{
	[Serializable]
	public class BoardConfig
	{
		public int izDropCount;

		public int redLineColumn;

		[Header("僵尸设置")]
		public float zombieHealthMultiplier;

		public float zombieDamageMultiplier;

		public float zombieSpeedMultiplier;

		public float zombieCountMultiplier;

		public float minOriginalSpeed;

		public float maxOriginalSpeed;

		[Header("波次")]
		public float waveInterval;

		public float firstWaveArrivedTimer;

		public float conveyInterval;

		public float gloveSpeed;

		[Header("开局提示词")]
		public string startTip;

		public float tipTime;

		[Header("随机设置")]
		public bool applyRandomData;

		public float plantModifyMin;

		public float plantModifyMax;

		public float plantSpeedMin;

		public float plantSpeedMax;

		public float plantSpeedAvg;

		public float zombieModifyMin;

		public float zombieModifyMax;

		public float zombieModifyAvg;

		public float zombieSpeedMin;

		public float zombieSpeedMax;

		public float zombieSpeedAvg;

		public float zombieScaleMin;

		public float zombieScaleMax;

		public float zombieScaleAvg;

		public BoardConfig Copy()
		{
			return null;
		}
	}
}
