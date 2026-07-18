using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class NewEveData
{
	public int round;

	public int selectedRow;

	public List<int> points;

	public List<int> recoverTimes;

	public List<float> longDamageAdder;

	public List<List<EveBuff>> eveBuffs;

	public List<EveZombieBuff> zombieBuffs;

	[SerializeField]
	private List<EveBuff> buff1;

	[SerializeField]
	private List<EveBuff> buff2;

	[SerializeField]
	private List<EveBuff> buff3;

	[SerializeField]
	private List<EveBuff> buff4;

	[SerializeField]
	private List<EveBuff> buff5;

	public void GetBuff(EveBuff eveBuff, int row)
	{
	}

	public void GetPoint(int row, int point)
	{
	}

	public bool CheckBuff(EveBuff eveBuff, int row)
	{
		return false;
	}
}
