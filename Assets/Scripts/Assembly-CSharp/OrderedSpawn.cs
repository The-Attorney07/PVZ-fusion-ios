using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class OrderedSpawn
{
	public int wave;

	[SerializeField]
	private List<ZombieType> zombies;

	[SerializeField]
	private List<ZombieSpawnData> zombiesWithRow;

	public List<ZombieSpawnData> Zombies => null;

	private void ConvertOldData()
	{
	}
}
