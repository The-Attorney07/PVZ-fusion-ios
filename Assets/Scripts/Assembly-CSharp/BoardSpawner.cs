public class BoardSpawner
{
	public Board board;

	private int theWave;

	public BoardSpawner(Board board)
	{
	}

	public void SummonZombies()
	{
	}

	private int CalculateZombieCount()
	{
		return 0;
	}

	private ZombieType AdjustZombieForTerrain(ZombieType originalType, ref int targetRow)
	{
		return default(ZombieType);
	}

	private ZombieType HandleWaterTerrain(ZombieType zombieType, ref int row)
	{
		return default(ZombieType);
	}

	private ZombieType HandleRiverTerrain(ZombieType zombieType, ref int row)
	{
		return default(ZombieType);
	}

	private ZombieType HandleLandTerrain(ZombieType zombieType, ref int row)
	{
		return default(ZombieType);
	}

	private void AdjustRowForSpecialZombies(ref ZombieType zombieType, ref int row)
	{
	}

	private void ApplyGameModeEffects(Zombie zombie, int spawnIndex)
	{
	}

	private void AwardPointsForTravelZombie(Zombie zombie)
	{
	}

	private void ApplyZombieTypeSpecificEffects(Zombie zombie)
	{
	}

	private int[] PickUniqueRandomNumbers(int min, int max, int count)
	{
		return null;
	}

	private int GetRandomLandRow()
	{
		return 0;
	}

	private int GetRandomWaterRow()
	{
		return 0;
	}
}
