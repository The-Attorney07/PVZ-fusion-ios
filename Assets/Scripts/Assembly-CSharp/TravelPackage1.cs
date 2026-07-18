using System.Collections.Generic;

public class TravelPackage1 : TravelPackage
{
	public override bool LandRoute => false;

	public override ZombieType RouteBossType => default(ZombieType);

	public override Dictionary<int, List<ZombieType>> Spawns { get; }

	public override List<TravelDebuff> Debuffs { get; }
}
