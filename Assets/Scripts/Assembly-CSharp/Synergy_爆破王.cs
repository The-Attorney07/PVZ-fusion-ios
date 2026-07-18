using System.Collections.Generic;
using UnityEngine;

public class Synergy_爆破王 : BaseSynergyData
{
	private float damage;

	private float time;

	private Vector2 shootPos;

	private float cool;

	public override SynergyType GetSynergyType()
	{
		return default(SynergyType);
	}

	public override List<SynergyLevelData> GetAllData()
	{
		return null;
	}

	public override void OnBoardStart(Board board)
	{
	}

	private void OnZombieTakeDamage(object obj)
	{
	}
}
