using System.Collections.Generic;
using UnityEngine;
using com.cyborgAssets.inspectorButtonPro;

public class EndlessData : MonoBehaviour
{
	public int round;

	public static readonly Dictionary<ZombieType, int> SandZombiePool;

	[ProButton]
	public void Test()
	{
	}

	public static List<ZombieType> GetSandZombieTypes(int round)
	{
		return null;
	}
}
