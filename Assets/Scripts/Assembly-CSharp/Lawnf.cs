using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class Lawnf : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CLoadAudioClipFromFile_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<AudioClip> _003C_003Et__builder;

		public string filePath;

		public CancellationToken cancellationToken;

		private TaskAwaiter<AudioClip> _003C_003Eu__1;

		private string[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private string _003CtestPath_003E5__4;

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
	private struct _003CTryLoadAudioClip_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<AudioClip> _003C_003Et__builder;

		public string fullPath;

		public CancellationToken cancellationToken;

		private UnityWebRequest _003Crequest_003E5__2;

		private UnityWebRequestAsyncOperation _003Coperation_003E5__3;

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

	public static Bounds GetRectWorldBounds(RectTransform rect)
	{
		return default(Bounds);
	}

	[AsyncStateMachine(typeof(_003CLoadAudioClipFromFile_003Ed__1))]
	public static Task<AudioClip> LoadAudioClipFromFile(string filePath, CancellationToken cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CTryLoadAudioClip_003Ed__2))]
	private static Task<AudioClip> TryLoadAudioClip(string fullPath, CancellationToken cancellationToken)
	{
		return null;
	}

	public static void BuildBuff<T, T2>(ref Dictionary<T, T2> dic) where T : Enum where T2 : IBuff<T>
	{
	}

	public static float GetRandomWithMean(float min, float max, float targetMean)
	{
		return 0f;
	}

	public static float GetRandomLogSymmetric(float minRatio, float maxRatio)
	{
		return 0f;
	}

	public static float[] CalculateProjectileParameters(Vector2 startPosition, float t1, Vector2 firstPlace, float t2, Vector2 secondPlace, float flightTime)
	{
		return null;
	}

	public static float[] CalculateProjectileWithSpeed(Vector2 projetilePosition, Vector2 targetVelocity, Vector2 targetCurrentPosition, float flightTime)
	{
		return null;
	}

	public static Vector2 CalculateProjectileWithGravity(Vector2 projectilePosition, Vector2 targetVelocity, Vector2 targetCurrentPosition, float flightTime, float gravity)
	{
		return default(Vector2);
	}

	public static void SetBulletTarget(Bullet bullet, Vector2 projetilePosition, Vector2 targetVelocity, Vector2 targetCurrentPosition, float flightTime)
	{
	}

	public static bool ValueBetween(float min, float value, float max)
	{
		return false;
	}

	public static Vector2 GetRandomGrid(int column, int row, out int Row, int columnRange, int rowRange)
	{
		Row = default(int);
		return default(Vector2);
	}

	public static int GetPlantCount(PlantType theSeedType, Board board)
	{
		return 0;
	}

	public static List<Plant> GetPlants(PlantType theSeedType, Board board, bool alloc = false)
	{
		return null;
	}

	public static Plant GetCertainPlant(int theColumn, int theRow, PlantType thePlantType, Board board)
	{
		return null;
	}

	public static List<Plant> GetAllPlants()
	{
		return null;
	}

	public static HashSet<PlantType> GetPlantTypes()
	{
		return null;
	}

	public static List<Zombie> GetAllZombies(bool isMindControlled = false)
	{
		return null;
	}

	public static List<Zombie> GetZombiesByRow(int row, bool isMindControlled = false)
	{
		return null;
	}

	public static void ZombieExplode(Vector2 position, Board board, bool isMindControlled, int theRow, Plant.DamageType damageType = Plant.DamageType.JackboxExplode, int dmgToZombie = 1800, int dmgToPlant = 1000000)
	{
	}

	public static bool TravelUnlock(TravelUnlocks unlocks)
	{
		return false;
	}

	public static bool TravelAdvanced(AdvBuff buff)
	{
		return false;
	}

	public static bool TravelUltimate(UltiBuff buff)
	{
		return false;
	}

	public static int TravelUltimateLevel(UltiBuff buff)
	{
		return 0;
	}

	public static bool TravelInvest(InvestBuff investmentBuff)
	{
		return false;
	}

	public static bool TravelDebuff(TravelDebuff buff)
	{
		return false;
	}

	public static bool TravelCurse()
	{
		return false;
	}

	public static bool EveBalaced()
	{
		return false;
	}

	public static List<Plant> GetRangePlants(int theColumn, int theRow, int range)
	{
		return null;
	}

	public static List<Plant> Get3x3Plants(int theColumn, int theRow)
	{
		return null;
	}

	public static List<Plant> Get1x1Plants(int theColumn, int theRow)
	{
		return null;
	}

	public static DroppedCard SetDroppedCard(Vector2 position, PlantType theSeedType, int theSeedCost = 0)
	{
		return null;
	}

	public static bool IsTravelLevel(LevelType theLevelType, int theLevelNumber)
	{
		return false;
	}

	public static bool WithTravelBuff(LevelType theLevelType, int theLevelNumber)
	{
		return false;
	}

	public static void FastBuffs(TravelMgr travel)
	{
	}

	public static void SetWaterSplat(Vector2 position, Vector2 scale, int row)
	{
	}

	public static List<SpriteRenderer> GetSprites(GameObject gameObject)
	{
		return null;
	}

	public static List<GameObject> GetChilds(Transform transform)
	{
		return null;
	}

	public static List<T> GetChilds<T>(Transform transform) where T : Component
	{
		return null;
	}

	public static void SetZombieHealth(Zombie zombie, float ratio)
	{
	}

	public static bool IsCurrentAnimationComplete(Animator animator, int layer = 0)
	{
		return false;
	}

	public static bool ZombieWithIron(Zombie zombie)
	{
		return false;
	}

	public static CardUI CreateCard(PlantType theSeedType, Vector2 position)
	{
		return null;
	}

	public static IZECard CreateZombieCardCard(ZombieType theZombieType, Vector2 position)
	{
		return null;
	}

	public static ZombieCardPackage SetZombieCardPackage(ZombieType theZombieType)
	{
		return null;
	}

	public static GameObject SetPlantCardPackage(PlantType thePlantType)
	{
		return null;
	}

	private static void ChangeCardSprite(PlantType theSeedType, GameObject card)
	{
	}

	public static void SetMusic(Board board)
	{
	}

	public static int GetMagnetValue(BucketType bucketType)
	{
		return 0;
	}

	public static float GetGloveCD()
	{
		return 0f;
	}

	public static void ConnectPlant(int column)
	{
	}

	public static void ClearPlant(PlantType thePlantType, Board board)
	{
	}

	public static Vector2Int GetRandomBox(Board board)
	{
		return default(Vector2Int);
	}

	public static List<Vector2Int> GetRandomBoxes(Board board, int count)
	{
		return null;
	}

	public static List<Vector2Int> GetRandomFreeBoxes(Board board, int count, Func<Plant, bool> func)
	{
		return null;
	}

	public static ZombieType GetRandomUltimateZombie(List<ZombieType> excludeTypes = null, List<ZombieType> extraTypes = null)
	{
		return default(ZombieType);
	}

	public static ZombieType GetRandomBungiType(bool ultimate)
	{
		return default(ZombieType);
	}

	public static Vector2 GetPlantPosition(Board board, int theColumn, int theRow, PlantType theSeedType, Vector2 pos)
	{
		return default(Vector2);
	}

	public static List<Plant> GetBejeweledConnect(Plant plant)
	{
		return null;
	}

	public static Plant GetPlant(int theColumn, int theRow, Board board)
	{
		return null;
	}

	public static void ExchangePlant(Plant plant1, Plant plant2, Board board)
	{
	}

	public static PrizeMgr SetAward(Board board, Vector2 position, bool killZombie = false, bool fake = false)
	{
		return null;
	}

	public static int GetScaryPotNum(Board board)
	{
		return 0;
	}

	public static List<PlantType> GetRandomPlant()
	{
		return null;
	}

	public static PlantType GetHappyRandomPlantType(Board board)
	{
		return default(PlantType);
	}

	public static bool PresentLim(PlantType theSeedType)
	{
		return false;
	}

	public static int GetRandomPlantLevel()
	{
		return 0;
	}

	public static int CheckPlantClass(PlantType thePlantType)
	{
		return 0;
	}

	public static bool IsSuperPlant(PlantType thePlantType)
	{
		return false;
	}

	public static bool IsSecondPlant(PlantType thePlantType)
	{
		return false;
	}

	public static bool IsBasicPlant(PlantType thePlantType)
	{
		return false;
	}

	public static bool IsUltiPlant(PlantType thePlantType, int include = 0)
	{
		return false;
	}

	public static bool BannedInAbyss(PlantType thePlantType)
	{
		return false;
	}

	public static AbyssStatistic GetAbyssStatistic(Board board)
	{
		return default(AbyssStatistic);
	}

	public static int GetSuperPlantCount(Board board)
	{
		return 0;
	}

	public static int GetPlantCount(Board board)
	{
		return 0;
	}

	public static int GetUltiPlantCount(Board board)
	{
		return 0;
	}

	public static int GetPlantUpgradeCost(PlantType thePlantType, int targetLevel)
	{
		return 0;
	}

	public static int GetUpgradedPlantCost(PlantType thePlantType, int targetLevel)
	{
		return 0;
	}

	public static UnlockType CheckIfPlantUnlock(PlantType thePlantType)
	{
		return default(UnlockType);
	}

	public static Quaternion GetRotateFromSpeed(Vector2 direction)
	{
		return default(Quaternion);
	}

	public static Vector2 GetVectorFromQuaternion(Quaternion quaternion)
	{
		return default(Vector2);
	}

	public static bool TravelHell()
	{
		return false;
	}

	public static bool RogueLevel()
	{
		return false;
	}

	public static List<PlantType> GetUltimatePlants()
	{
		return null;
	}

	public static List<PlantType> GetAllPlantTypes()
	{
		return null;
	}

	public static bool InDodgeStatus(ZombieStatus zombieStatus)
	{
		return false;
	}

	public static bool TryGetType<EnumType>(int id, out EnumType value)
	{
		value = default(EnumType);
		return false;
	}

	public static void LessThan(int min, ref int value)
	{
	}

	public static void MoreThan(int max, ref int value)
	{
	}

	public static void LessThan(float min, ref float value)
	{
	}

	public static Dictionary<TKey, Tvalue> GetDict<TKey, Tvalue>(string path) where TKey : Enum where Tvalue : UnityEngine.Object
	{
		return null;
	}

	public static List<Collider2D> GetColInCone(Vector2 origin, Vector2 direction, float maxDistance, float coneAngle, LayerMask layerMask, int rayCount = 10)
	{
		return null;
	}

	public static bool TowerPlant(PlantType thePlantType)
	{
		return false;
	}

	public static int GetMowerCount(Board board)
	{
		return 0;
	}

	public static int TryGetStrikeDamage(float dmg)
	{
		return 0;
	}

	public static CrackStatus GetCrackStatus(float value, float fullValue)
	{
		return default(CrackStatus);
	}

	public static void ChangeSprite(float value, float fullValue, GameObject obj)
	{
	}

	public static bool GetKeyDown(KeyCode keyCode)
	{
		return false;
	}

	public static bool GetKey(KeyCode keyCode)
	{
		return false;
	}

	public static float GetBoxXFromColumn(int theColumn)
	{
		return 0f;
	}

	public static float GetBoxYFromRow(int theRow, int rowNum = 5)
	{
		return 0f;
	}

	public static int GetRowFromY(float y)
	{
		return 0;
	}

	public static int GetColumnFromX(float x)
	{
		return 0;
	}

	public static Bounds GetBounds(Vector2Int box, int rowNum)
	{
		return default(Bounds);
	}

	public static bool InLandStatus(ZombieStatus status)
	{
		return false;
	}

	public static bool InLandUpStatus(ZombieStatus status)
	{
		return false;
	}

	public static bool ThrowLandStatus(ZombieStatus status)
	{
		return false;
	}

	public static int GetMultiply(float a, float b)
	{
		return 0;
	}

	public static bool UnlockRandomTravelBuff(Board board)
	{
		return false;
	}

	public static bool NearPlant3x3(Plant centerPlant, Vector2Int position, PlantType plantType)
	{
		return false;
	}

	public static AirProjectile GetAirProjectile(Vector2 center, float r, LayerMask layerMask)
	{
		return null;
	}

	public static List<AirProjectile> GetAirProjectiles(Vector2 center, float r, LayerMask layerMask)
	{
		return null;
	}

	public static Zombie GetNearestZombie(Board board, Vector2 position, Func<Zombie, bool> condition)
	{
		return null;
	}

	public static Zombie GetMostHealthZombie(Board board, Func<Zombie, bool> condition)
	{
		return null;
	}

	public static float GetZombieY(float x, int row)
	{
		return 0f;
	}

	public static bool InRange(float a, float range1, float range2)
	{
		return false;
	}

	public static List<T> GetRandom<T>(List<T> list, int count)
	{
		return null;
	}

	public static T[] GetEnumValues<T>() where T : Enum
	{
		return null;
	}

	public static string GetName(PlantType thePlantType)
	{
		return null;
	}

	public static string GetName(ZombieType theZombieType)
	{
		return null;
	}

	public static List<Plant> GetPlantsByRow(Board board, int row)
	{
		return null;
	}

	public static List<Zombie> GetCertainZombies(Board board, ZombieType zombieType)
	{
		return null;
	}

	public static PlantLayer GetPlantLayer(PlantType thePlantType)
	{
		return default(PlantLayer);
	}
}
