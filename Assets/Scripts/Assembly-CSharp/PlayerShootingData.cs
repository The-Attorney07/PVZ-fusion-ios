using System;
using System.Collections.Generic;

public class PlayerShootingData
{
	public static List<PlayerWeaponType> UnlockedWeapons;

	public static int arrivedLevel;

	public static readonly Dictionary<PlayerWeaponBuff, (PlayerWeaponType, Action<PlayerWeapon>)> buffActions;

	public static readonly Dictionary<PlayerWeaponBuff, string> BuffData;

	public static readonly Dictionary<PlayerWeaponType, string> EvolutionDescription;

	public static readonly Dictionary<PlayerWeaponType, (int damage, float shootInterval, float loadingInterval)> WeaponDataDic;

	public static readonly Dictionary<PlayerWeaponType, PlantType> WeaponPlantPairs;

	public static readonly Dictionary<PlayerWeaponType, PlayerWeaponBuff[]> _weaponBuffsMap;

	public static readonly Dictionary<PlayerBuff, (string description, int count)> PlayerDescription;

	public static int GetWave(int level)
	{
		return 0;
	}
}
