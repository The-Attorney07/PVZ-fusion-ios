using System.Collections.Generic;

public class ScaryPot4 : ScaryPotLevel
{
	public override string Name => null;

	protected override ChallengeLevel Level => default(ChallengeLevel);

	public override int EmptyColumns => 0;

	public override int NumberOfColumns => 0;

	public override int NumberOfRows => 0;

	public override int GreenCount => 0;

	public override int ObsidianCount => 0;

	public override List<PlantType> Plants => null;

	public override List<ZombieType> Zombies => null;

	public override void OnBoardStart(Board board)
	{
	}
}
