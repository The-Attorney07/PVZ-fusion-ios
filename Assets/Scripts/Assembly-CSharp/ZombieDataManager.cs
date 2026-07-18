using System;
using System.Collections.Generic;

public class ZombieDataManager
{
	[Serializable]
	public class ZombieData
	{
		public ZombieType theZombieType;

		public int theAttackDamage;

		public int theMaxHealth;

		public int theFirstArmorMaxHealth;

		public int theSecondArmorMaxHealth;

		public int cost;

		public int summonLevel;

		public int summonWeight;

		public float armor;

		public float cd;

		public void LoadData(Zombie zombie)
		{
		}
	}

	public static Dictionary<ZombieType, ZombieData> zombieDataDic;

	public static ZombieData GetZombieData(ZombieType zombieType)
	{
		return null;
	}

	public static void LoadData()
	{
	}
}
