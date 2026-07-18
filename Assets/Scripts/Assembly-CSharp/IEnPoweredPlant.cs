using System.Collections.Generic;

public interface IEnPoweredPlant
{
	float StrikeRate { get; set; }

	float StrikeDamage { get; set; }

	float DamageMultiplier { get; set; }

	List<Empowerment> Empowerments { get; set; }

	void InitData(CustomizedPlant data)
	{
	}

	int GetLastDamage(float damage);
}
