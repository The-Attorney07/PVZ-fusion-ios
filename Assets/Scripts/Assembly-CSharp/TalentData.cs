using System;

[Serializable]
public class TalentData
{
	public int id;

	public int cost;

	public string name;

	public string description;

	public PlantType icon;

	public AdvantureLevel needLevel;

	public void Load(TalentNode node)
	{
	}
}
