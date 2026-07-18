using System;
using System.Collections.Generic;

[Serializable]
public class CustomizedPlant
{
	public PlantType thePlantType;

	public float attackInterval;

	public int attackDamage;

	public int theHealth;

	public int cost;

	public float cd;

	public float strikeRate;

	public float strikeDamage;

	public float damageMultiplier;

	public List<Empowerment> empowerments;

	public void Copy(CustomizedPlant data)
	{
	}
}
