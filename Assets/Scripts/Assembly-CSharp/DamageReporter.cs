using System;
using System.Collections.Generic;

[Serializable]
public class DamageReporter
{
	[Serializable]
	public class SavedBody
	{
		public List<DamageBody> damageBodies;
	}

	[Serializable]
	public class DamageBody
	{
		public PlantType thePlantType;

		public long damage;

		public string name;

		public DamageBody(PlantType thePlantType, long damage)
		{
		}
	}

	public Board board;

	public PlantType maxDamageType;

	public Dictionary<PlantType, long> ReportDic;

	public List<DamageBody> damageBodies;

	public void Report(PlantType thePlantType, int damage)
	{
	}

	private void OnReport(PlantType thePlantType, int damage)
	{
	}

	private void StealHealth(float health)
	{
	}

	public void ReportToFile()
	{
	}

	public void UpdateLook()
	{
	}
}
