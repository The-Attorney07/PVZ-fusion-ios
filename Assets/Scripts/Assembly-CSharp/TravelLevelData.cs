using System.Collections.Generic;
using GameLevel;

public class TravelLevelData : SurvivalLevelData
{
	private static readonly Dictionary<int, SceneType> LandScenes;

	private static readonly Dictionary<int, List<ZombieType>> LandSpawns;

	private static readonly Dictionary<int, SceneType> WaterScenes;

	private static readonly Dictionary<int, List<ZombieType>> WaterSpawns;

	protected override SurvivalLevel Level => default(SurvivalLevel);

	public override string Name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override int MaxWave => 0;

	public override SceneType SceneType
	{
		get
		{
			return default(SceneType);
		}
		set
		{
		}
	}

	public override List<ZombieType> SpawnZombies
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override void OnBoardAwake(Board board)
	{
	}

	public override void OnAnimUIOver(Board board)
	{
	}
}
