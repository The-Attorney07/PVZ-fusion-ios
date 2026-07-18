using System.Collections.Generic;
using GameLevel;

public abstract class ScaryPotLevel : ChallengeLevelData
{
	public override SceneType SceneType => default(SceneType);

	public override LevelType LevelType => default(LevelType);

	public virtual int EmptyColumns { get; }

	public virtual int NumberOfColumns { get; }

	public virtual int NumberOfRows { get; }

	public virtual int GreenCount { get; }

	public virtual int HypnoCount => 0;

	public virtual int ObsidianCount => 0;

	public virtual List<ZombieType> Zombies { get; }

	public virtual List<PlantType> Plants { get; }

	public override void OnBoardAwake(Board board)
	{
	}

	public override void OnBoardStart(Board board)
	{
	}
}
