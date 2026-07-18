using System;
using System.Collections.Generic;
using GameLevel.EventNodes;
using PlantEvolution;
using RhythmGame;

namespace GameLevel
{
	[Serializable]
	public class SerializedLevelData
	{
		public List<ScaryPotData> scaryPots;

		public VictoryType victoryType;

		public BoardConfig boardConfig;

		public Board.BoardTag boardTag;

		public RhythmLevelData rhythmLevelData;

		public EventNodeGraph eventNodeGraph;

		public List<PlantDataManager.PlantData> plantDatas;

		public List<SavePlantData> plants;

		public List<PlantType> preSelectCards;

		public List<ZombieType> preSelectCards_zombie;

		public PlantEvolutionConfigLoader.EvolutionConfig GodShootingConfig;

		public List<AdvBuff> advBuffs;

		public List<UltiBuff> ultiBuffs2;

		public List<UltiBuff> ultiBuffs;

		public List<TravelDebuff> travelDebuffs;

		public List<ZombieDataManager.ZombieData> zombieDatas;

		public List<ZombieType> SpawnZombies;

		public List<OrderedSpawn> orderedSpawns;

		public SceneType sceneType;

		public LevelType levelType;

		public int levelNumber;

		public string name;

		public int startSun;

		public int maxWave;

		public int cardCount;

		public SerializedLevelData Copy()
		{
			return null;
		}

		public CustomLevelData BuildLevel()
		{
			return null;
		}

		private void OnBoardAwake(Board board)
		{
		}

		private void OnBoardStart(Board board)
		{
		}

		private void ApplyBuffs(Board board)
		{
		}

		private void SetVictoryCondition(Board board)
		{
		}

		private void InitScaryPots()
		{
		}
	}
}
