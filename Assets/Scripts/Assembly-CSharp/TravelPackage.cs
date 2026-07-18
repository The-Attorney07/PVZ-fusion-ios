using System.Collections.Generic;

public abstract class TravelPackage
{
	private readonly List<TravelDebuff> UniversalDebuffs;

	public virtual ZombieType RouteBossType { get; }

	public virtual bool LandRoute { get; }

	public virtual Dictionary<int, List<ZombieType>> Spawns { get; }

	public virtual List<TravelDebuff> Debuffs { get; }

	public virtual void Init()
	{
	}
}
