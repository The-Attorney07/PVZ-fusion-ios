using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using GameLevel;
using UnityEngine;
using UnityEngine.Events;

public class Board : MonoBehaviour
{
	[Serializable]
	public struct BoardTag
	{
		public bool rhythmGame;

		public bool imZombieBoss;

		public bool allScaryPotShow;

		public bool customEdit;

		public bool allCards;

		public bool isIZ;

		public bool HorseBoss;

		public bool Iz_ai;

		public bool rShowHealth;

		public bool lessSun;

		public bool lessMoney;

		public bool zombieDropSun;

		public bool disableNormalSun;

		public bool zombieRevive;

		public bool isScaredyDream;

		public bool isTowerDefence;

		public bool isShooting;

		public bool rogueShooting;

		public bool newShooting;

		public bool isSeedRain;

		public bool isIndestructible;

		public bool isColumn;

		public bool isSuperRandom;

		public bool isElementRandom;

		public bool isDrawCards;

		public bool isUltimateSuperRandom;

		public bool isNight;

		public bool isBigMap;

		public bool freeCamera;

		public bool isEndless;

		public bool isTravel;

		public bool isEasyTravel;

		public bool randomTravel;

		public bool superCustomEditorMode;

		public bool enableTravelPlant;

		public bool enableAllTravelPlant;

		public bool enableTravelBuff;

		public bool isRoof;

		public bool isGarden;

		public bool isMirror;

		public bool isConvey;

		public bool isExchange;

		public bool shooting_loon;

		public bool isBoss;

		public bool isBoss2;

		public bool isFreeCardSelect;

		public bool isTutor;

		public bool isObsidianImp;

		public bool isDixMix;

		public bool isSingle;

		public bool bungiBattle;

		public bool isBejeweled;

		public bool isBubbleGame;

		public bool isScaryPot;

		public bool isMidMap;

		public bool isChess;

		public bool isMidMap2;

		public bool isLookStar;

		public bool isGardenBattle;

		public bool isRandomMix;

		public bool isRandomMix2;

		public bool freeGloveZombie;

		public bool disableMower;

		public bool isHappyRandom;

		public bool oppsiteBuff;

		public bool pvpScaryPot;

		public bool pvpRandom;

		public bool ultimateEndless;

		public bool isHammerZombie;

		public bool fastZombie;

		public bool isHugeGravity;

		public bool zombieSplit;

		public bool fullStrike;

		public bool billiardBall;

		public bool isSnake;

		public bool isSquash;

		public bool zombieBattle;

		public bool plantingZombie;

		public bool is2048;

		public bool isRogue;

		public bool isFruitNinjia;

		public bool isFruitNinjia2;

		public bool lightShadow;

		public bool isLoonGame;

		public bool snowBoss;

		public bool playerShooting;

		public bool smallZombie;

		public bool isFlagGame;

		public bool isTreasure;

		public bool isBrick;

		public bool disableSummonZombie;

		public bool disableSelectCard;

		public bool disableInInterlude;
	}

	[CompilerGenerated]
	private sealed class _003CCheckZombieNum_003Ed__165 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Board _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CCheckZombieNum_003Ed__165(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CSmoothlyChangeMap_003Ed__137 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Board _003C_003E4__this;

		public SceneType sceneType;

		private GameObject _003Cmap_003E5__2;

		private List<SpriteRenderer> _003CnewR_003E5__3;

		private List<SpriteRenderer> _003CoriginalR_003E5__4;

		private List<Plant> _003Ctemp_003E5__5;

		private float _003Ctimer_003E5__6;

		private List<BaseMenu> _003Cmenus_003E5__7;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CSmoothlyChangeMap_003Ed__137(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CTempAddLightLevel_003Ed__174 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public Board _003C_003E4__this;

		public float time;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CTravelNextRound_003Ed__169 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public Board _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Header("管理类")]
	public BoardVictory boardVicotry;

	public BoardConfig config;

	public BoardSpawner boardSpawner;

	public BoardData boardData;

	public BoardEntity boardEntity;

	public BoardAction boardAction;

	public BoardStatistics boardStatistics;

	public GridSystem gridSystem;

	public IBoardEnvironment boardEnvironment;

	public static Board Instance;

	public List<Zombie> zombieArray;

	public List<Zombie> zombieHead;

	public Dictionary<ZombieType, List<Zombie>> zombieHeads;

	public List<Obstacle> zombieBalls;

	public List<GridItem> griditemArray;

	public List<Mower> mowerArray;

	public FireLine[] fireLineArray;

	public GameObject fog;

	public List<IceRoad> iceRoads;

	public List<BlackHole> blackHoles;

	public MiniPet pet;

	public BoxType[] roadType;

	public List<PlantType> seedPool;

	public float plantMaxVisionX;

	public float boardMaxY;

	public float boardMinY;

	public float boardMaxX;

	public float boardMinX;

	public float zombieMaxX;

	public float zombieMinX;

	public List<JigSawData> jigSawDatas;

	public int maxSun;

	public int maxMoney;

	public float sunEfficiency;

	public float moneyEfficiency;

	public int theSun;

	public int extraSun;

	public int theMoney;

	public int enermyCount;

	public int theTotalNumOfZombie;

	public int theTotalNumOfCoin;

	public int theTotalNumOfPlant;

	public int plantedCount;

	public int theCurrentPlantCount;

	public int theLimPlantCount;

	public int theWave;

	public int theMaxWave;

	public int theSurvivalMaxRound;

	public int theCurrentSurvivalRound;

	public int currentBulletNum;

	public int musicType;

	public int rowNum;

	public int columnNum;

	public int savedID;

	public int cannonNutCount;

	public int cardCountLimit;

	public float thePoints;

	public float currentRoundPoint;

	public float zombieTotalHealth;

	public float zombieCurrentWaveHealth;

	public float zombieSpawnHealth;

	public float zombieHealthUpdater;

	public float holdOnTime;

	public float iceDoomFreezeTime;

	public float bulletStrikeP;

	public float bulletStrikeMultiplier;

	public float timeUntilNextWave;

	public float happyRandomCardTimer;

	public float happyRecoverTimer;

	public float punishTime;

	public float bigStarPassiveCountDown;

	public float solarCountDown;

	public float solarMaxTime;

	public float bigStarPassiveMaxTime;

	public float bigStarActiveCountDown;

	public float bigStarActiveMaxTime;

	public float ultimateStarCountDown;

	public float ultimateStarMaxTime;

	public float lastRandomBuffTime;

	public float randomPresentTime;

	public bool isEveStart;

	public bool isEveStarted;

	public bool isAutoEve;

	public bool evebalance;

	public bool over;

	public bool freeCD;

	public bool droppedGardenPlant;

	public bool cardBank;

	public int showPlantHealth;

	public bool showZombieHealth;

	public bool fallSun;

	public bool happyRandomCard;

	public bool boss2;

	public bool goldHypnoAward;

	public bool fakeTrophy;

	public List<Transform> plane;

	public List<Transform> planeRoof;

	public Dictionary<ZombieType, int> enermyCountDic;

	public Plant maxShieldPlant;

	public Plant controledPlant;

	public GameObject background;

	public BrainManager brainManager;

	public DamageReporter damageReporter;

	public BoardTag boardTag;

	public BoardGame boardGame;

	public SceneType sceneType;

	private float theFallingSunCountDown;

	private float hugeWaveCountDown;

	private bool isHugeWave;

	private float eveCountDown;

	public float eveCurrentTime;

	private float randomDataUpdateTimer;

	public float zombieDefenseMultiplier;

	public HashSet<EveZombieBuff> eveZombieBuffs;

	public int maxMatchCount;

	public int matchCount;

	public int lockedDifficulty;

	public Transform UIParent;

	public UnityEvent DieEvent;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void SetVictoryCondition()
	{
	}

	public void GetJigsawFromList()
	{
	}

	public void SaveJiasawToList()
	{
	}

	private void Update()
	{
	}

	public void SetSun(int count)
	{
	}

	public void UseSun(float count)
	{
	}

	public void GetSun(float count, bool save = true)
	{
	}

	private void OnGetSun()
	{
	}

	public void SetMoney(int value)
	{
	}

	public void UseMoney(int value)
	{
	}

	public void GetMoney(float count)
	{
	}

	public void GetPoint(float count, bool killZombie = false)
	{
	}

	private void MoveControlPlant(int index)
	{
	}

	private void ControledPlantUpdate()
	{
	}

	public void ShowPlantHealth()
	{
	}

	public void ShowZombieHealth()
	{
	}

	[IteratorStateMachine(typeof(_003CSmoothlyChangeMap_003Ed__137))]
	public IEnumerator SmoothlyChangeMap(SceneType sceneType)
	{
		return null;
	}

	public void ChangeMap(GameObject map)
	{
	}

	private void GetPlane()
	{
	}

	private void SetBoundaries()
	{
	}

	private void SetUniqueLevel()
	{
	}

	private void SetPrePlants()
	{
	}

	private void SetFreezedPlant()
	{
	}

	private void SetGrave()
	{
	}

	private void InitIZSettings()
	{
	}

	private void EveUpdate()
	{
	}

	private void SetRandomZombies(float t)
	{
	}

	private bool WheatLimit(PlantType plantType)
	{
		return false;
	}

	public Plant SetEvePlants(int theColumn, int theRow, bool fromWheat = false)
	{
		return null;
	}

	private void LevelUpdate()
	{
	}

	private void LevelUpUpdate()
	{
	}

	private void RefreshHappyRandomCards()
	{
	}

	public void GetHappyRandomCard()
	{
	}

	private void SinglePresentUpdate()
	{
	}

	private void CreateRandomPresent()
	{
	}

	private void UpdateZombieHealth()
	{
	}

	private void SunUpdate()
	{
	}

	private void SeedRainUpdate()
	{
	}

	private void InitSeedPool()
	{
	}

	private void NewZombieUpdate()
	{
	}

	private void SupplyGrave()
	{
	}

	private void HammerSummonZombie()
	{
	}

	private void SurvivalPunish()
	{
	}

	public void SetHealthInTravel(Zombie z)
	{
	}

	[IteratorStateMachine(typeof(_003CCheckZombieNum_003Ed__165))]
	private IEnumerator CheckZombieNum()
	{
		return null;
	}

	public void EnterNextRound()
	{
	}

	private void Travel()
	{
	}

	private void ShowChoice(int round)
	{
	}

	[AsyncStateMachine(typeof(_003CTravelNextRound_003Ed__169))]
	public void TravelNextRound()
	{
	}

	public void StartNextRound()
	{
	}

	public void ClearTheBoard()
	{
	}

	private void SetSuperTorch()
	{
	}

	private void SetSuperKelp()
	{
	}

	[AsyncStateMachine(typeof(_003CTempAddLightLevel_003Ed__174))]
	public void TempAddLightLevel(float time)
	{
	}

	public void AddLightLevel(int level = 4)
	{
	}

	private void MeteoriteUpdate()
	{
	}

	private void CreateSolar()
	{
	}

	private void CreateLunar()
	{
	}

	private void PassiveCreateMeteorite()
	{
	}

	public void ActiveCreateMeteorite()
	{
	}

	private void CreatePassiveMateorite()
	{
	}

	private void CreateActiveMateorite()
	{
	}

	private void PassiveUltimateMeteorite()
	{
	}

	private void CreateUltimateMateorite2()
	{
	}

	private void CreateUltimateMateorite()
	{
	}

	public void EnableTravelBuff(bool add = true, bool zombie = false)
	{
	}

	public void OnPlantCreate(Plant plant)
	{
	}

	public void OnPlantDie(Plant plant, Plant.DieReason plantDieReason)
	{
	}

	public void UpdateRandomData(bool showText = false)
	{
	}

	private void HugeWaveEvent(int currentWave)
	{
	}

	public void SetRedLine(int theColumn)
	{
	}

	public BoxType GetBoxType(int theColumn, int theRow)
	{
		return default(BoxType);
	}

	public void UpdateBox(int theColumn, int theRow)
	{
	}

	private void OnDestroy()
	{
	}

	public void Die()
	{
	}
}
