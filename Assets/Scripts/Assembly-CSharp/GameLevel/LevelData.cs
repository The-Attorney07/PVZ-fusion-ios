using System.Collections.Generic;

namespace GameLevel
{
	public abstract class LevelData
	{
		public virtual VictoryType VictoryType { get; set; }

		public virtual int CardCount { get; set; }

		public virtual string Name { get; set; }

		public virtual int MaxWave { get; set; }

		public virtual SceneType SceneType { get; set; }

		public virtual LevelType LevelType { get; set; }

		public virtual int LevelNumber { get; set; }

		public virtual BoardConfig Config { get; set; }

		public virtual List<ZombieType> SpawnZombies { get; set; }

		public virtual List<PlantType> PreselectCards { get; set; }

		public virtual List<ZombieType> PreselectCards_zombie { get; set; }

		public virtual List<PlantDataManager.PlantData> PlantDatas { get; set; }

		public List<ZombieDataManager.ZombieData> ZombieDatas { get; set; }

		public virtual List<ScaryPotData> ScaryPotDatas { get; set; }

		public virtual List<OrderedSpawn> OrderedSpawns { get; set; }

		public virtual bool ClickCard(CardUI card)
		{
			return false;
		}

		public virtual void ReinforcePlant(Plant plant)
		{
		}

		public virtual void ReinforceZombie(Zombie zombie)
		{
		}

		public virtual void OnBoardStart(Board board)
		{
		}

		public virtual void OnBoardWin(Board board)
		{
		}

		public virtual void CustomMapEdit(Board board)
		{
		}

		public virtual void OnBoardAwake(Board board)
		{
		}

		public virtual void OnAnimUIOver(Board board)
		{
		}

		public virtual bool GameOver(Board board)
		{
			return false;
		}
	}
}
