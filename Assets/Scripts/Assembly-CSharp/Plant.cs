using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using com.cyborgAssets.inspectorButtonPro;

public class Plant : Entity
{
	public struct PlantHealthChangeData
	{
		public Plant plant;

		public int value;
	}

	public enum DamageType
	{
		Default = 0,
		CherryExplode = 1,
		JackboxExplode = 2,
		UltimateTallNutAll = 3,
		EndlessFire = 4,
		DoomExplode = 5,
		NormalExplode = 6,
		UltimateBamboo = 7
	}

	[Serializable]
	public struct PlantTag
	{
		public bool flyingPlant;

		public bool hardLandPlant;

		public bool waterPlant;

		public bool pumpkinPlant;

		public bool lanternPlant;

		public bool smallLanternPlant;

		public bool puffPlant;

		public bool nutPlant;

		public bool tallNutPlant;

		public bool potatoPlant;

		public bool caltropPlant;

		public bool tanglekelpPlant;

		public bool magnetPlant;

		public bool potPlant;

		public bool doubleBoxPlant;

		public bool spickRockPlant;

		public bool icePlant;

		public bool firePlant;
	}

	public enum DieReason
	{
		Default = 0,
		ByWheat = 1,
		ByMix = 2,
		ByDisMix = 3,
		ByLevelUp = 4,
		BySteal = 5,
		ByBejeweled = 6,
		ByShovel = 7,
		BySelf = 8,
		ByFreeze = 9,
		Hid = 10,
		CrashInWater = 11,
		Crash = 12
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CModifySpeed_003Ed__183 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public Plant _003C_003E4__this;

		public PlantSpeedAdder index;

		public float value;

		public float during;

		private float _003Coffset_003E5__2;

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
	private struct _003CModifyTempDamage_003Ed__181 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public Plant _003C_003E4__this;

		public PlantDamageAdder index;

		public float value;

		public float during;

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

	[Header("引用")]
	public List<JigsawType> jigsawType;

	protected List<Zombie> zombieList;

	public SortingGroup sortingGroup;

	public HealthSlider healthSlider;

	public GameObject levelIcon;

	public GameObject cheatIcon;

	public Plant targetPlant;

	public Zombie targetZombie;

	public Zombie cursedZombie;

	public Transform shoot;

	public Transform shoot2;

	public Plant next;

	public Plant pre;

	public Plant snakeNext;

	public Plant snakePre;

	public Rigidbody2D rb;

	public Plant connectPlant;

	public Plant jalapuff;

	[Header("基本信息1")]
	public int skinType;

	public int thePlantMaxHealth;

	public int thePlantHealth;

	public int theShieldHealth;

	public int attackDamage;

	public int thePlantColumn;

	public int thePlantRow;

	public int magnetCount;

	public int theLevel;

	public int wheatType;

	public int disableCount;

	public int attributeCount;

	public int shootingLevel;

	public int killCount;

	public int puffPlace;

	public int baseLayer;

	public int currentLightLevel;

	public int butterP;

	public int thePlantStage;

	[Header("基本信息2")]
	public float defence;

	public float moveSpeed;

	public float thePlantAttackInterval;

	public float thePlantProduceInterval;

	public float thePlantSpeed;

	public float brightness;

	public float moveTime;

	public float attackSpeedAdder;

	public float attributeSpeed;

	public float attributeFloat;

	protected float theOriginSpeed;

	protected float vision;

	[Header("基本信息3")]
	public Vector3 startPos;

	public Vector3 cannonTarget;

	public PlantTag plantTag;

	public PlantStatus theStatus;

	public PlantType thePlantType;

	public PlantType theLilyType;

	public PlantType firstParent;

	public PlantType secondParent;

	public HashSet<EveBuff> eveBuffs;

	public Action defaultAction;

	public LayerMask zombieLayer;

	public LayerMask plantLayer;

	public LayerMask bulletLayer;

	public LayerMask potLayer;

	public LayerMask airLayer;

	[Header("倒计时")]
	public float thePlantAttackCountDown;

	public float thePlantProduceCountDown;

	public float attributeCountdown;

	public float lightCountDown;

	public float flashCountDown;

	public float wheatTime;

	public float lastTakeDamgeTime;

	[Header("开关")]
	public bool isLily;

	public bool imitatless;

	public bool invincible;

	public bool isShort;

	public bool dying;

	public bool alwaysLightUp;

	public bool isCrashed;

	public bool melonSputter;

	public bool dieMeansLose;

	public bool isGray;

	public bool isConnected;

	public bool keepShooting;

	public bool waitingDestory;

	public bool isGhost;

	public bool hid;

	public bool uncrashable;

	public bool isFlashing;

	public bool undead;

	public bool garlic;

	public bool freeMoving;

	public bool starUp;

	public readonly Dictionary<PlantDamageAdder, float> damageAdder;

	public readonly Dictionary<PlantHealthAdder, float> healthAdder;

	public readonly Dictionary<PlantSpeedAdder, float> speedAdder;

	private float[] _timers;

	public bool Active => false;

	public BoxType BoxType => default(BoxType);

	public float[] Timers => null;

	public virtual int LimDamage => 0;

	public bool WithGoldPot => false;

	public PlantType PotType => default(PlantType);

	public Plant Pumpkin => null;

	public PlantType PumpkinType => default(PlantType);

	public GridItem Ladder => null;

	public Plant SameUpper => null;

	public Plant SameLower => null;

	public Plant SameLeft => null;

	public Plant SameRight => null;

	protected override void Awake()
	{
	}

	public void Hid()
	{
	}

	protected virtual void Start()
	{
	}

	protected virtual void Update()
	{
	}

	protected virtual void FixedUpdate()
	{
	}

	protected virtual void OnFixedUpdate()
	{
	}

	public virtual void KillZombie(Zombie zombie)
	{
	}

	public virtual void Charge()
	{
	}

	public virtual void TryBeDisable(float timer = 0f)
	{
	}

	private bool FindPineFunrce()
	{
		return false;
	}

	public virtual void TryBeActive()
	{
	}

	private bool CheckOrActive()
	{
		return false;
	}

	private void OnDestroy()
	{
	}

	public void SetGray()
	{
	}

	public void SetWheat()
	{
	}

	private void FlashUpdate()
	{
	}

	private void PlantUpdate()
	{
	}

	private void PositionUpdate()
	{
	}

	private void MovePosition(Vector2 position)
	{
	}

	private bool Near(Vector2 startPosition, Vector2 endPosition)
	{
		return false;
	}

	public void MoveBox(int theColumn, int theRow)
	{
	}

	protected virtual void AttributeEvent()
	{
	}

	public virtual GameObject InitText()
	{
		return null;
	}

	protected TextMeshPro SetPlantText(string name, Color color, Vector2 localPosition, Transform parent, string str, int order = 0)
	{
		return null;
	}

	public virtual void UpdateText()
	{
	}

	public void RealTakeDamage(int damage)
	{
	}

	protected bool CheckJackbox()
	{
		return false;
	}

	public virtual void TakeDamage(int damage, int damageType = 0)
	{
	}

	protected virtual void DecreaseHealth(int value)
	{
	}

	protected virtual int GetDamage(int damage)
	{
		return 0;
	}

	protected virtual bool Instead(int theDamage)
	{
		return false;
	}

	private void WheatUpdate()
	{
	}

	public void FlashOnce()
	{
	}

	public virtual void Die(DieReason reason = DieReason.Default)
	{
	}

	public virtual void Crashed(int level = 0, int soundID = 0, Zombie zombie = null)
	{
	}

	protected virtual bool OnCrash()
	{
		return false;
	}

	protected void RemoveFromList()
	{
	}

	protected virtual GameObject SearchZombie()
	{
		return null;
	}

	protected virtual void PlantShootUpdate()
	{
	}

	protected virtual void UpdateAttackCountDown()
	{
	}

	protected virtual bool Shootable()
	{
		return false;
	}

	protected bool SearchGoldMagnet()
	{
		return false;
	}

	public virtual void ProducerUpdate()
	{
	}

	public void SetBrightness(float b)
	{
	}

	public virtual void Recover(float health, DamageType damageType = DamageType.Default, bool particle = true)
	{
	}

	public virtual void GetShield(float value)
	{
	}

	private bool InsteadRecover()
	{
		return false;
	}

	protected virtual void LimHealth()
	{
	}

	protected virtual void ReplaceSprite()
	{
	}

	public void Broken()
	{
	}

	public virtual bool SuperSkill()
	{
		return false;
	}

	protected virtual void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	private void GiveSunInIZ()
	{
	}

	protected virtual bool SearchUniqueZombie(Zombie zombie)
	{
		return false;
	}

	protected bool AttackLandZombie(Zombie zombie)
	{
		return false;
	}

	public void SetColor(Color color)
	{
	}

	public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
	{
	}

	public virtual void OnCreate(int theColumn, int theRow)
	{
	}

	public void AdjustPosition(Vector3 targetPosition)
	{
	}

	public void AdjustPositionY(float y)
	{
	}

	public void AdjustY(float y)
	{
	}

	protected virtual void AnimSuperShoot()
	{
	}

	protected virtual GameObject SearchBoss()
	{
		return null;
	}

	public virtual bool UseItem(BucketType type, Bucket bucket)
	{
		return false;
	}

	public virtual void UpdateMagnetCount(int count)
	{
	}

	[AsyncStateMachine(typeof(_003CModifyTempDamage_003Ed__181))]
	public void ModifyTempDamage(PlantDamageAdder index, float value, float during)
	{
	}

	public void ModifyDamage(PlantDamageAdder index, float value, bool add = false)
	{
	}

	[AsyncStateMachine(typeof(_003CModifySpeed_003Ed__183))]
	public void ModifySpeed(PlantSpeedAdder index, float value, float during = 0f)
	{
	}

	public virtual void ModifyHealth(PlantHealthAdder index, float value, bool add = false)
	{
	}

	public void AdjustDamage()
	{
	}

	public virtual int GetMaxHealth(PlantType thePlantType)
	{
		return 0;
	}

	public virtual void InitPlant()
	{
	}

	public virtual void Connected(Plant plant)
	{
	}

	public virtual void DisConnected()
	{
	}

	public bool Upgrade(int targetLevel, bool free = false, bool abyss = false)
	{
		return false;
	}

	[ProButton]
	public void StarUp()
	{
	}

	protected virtual bool OnStarUp()
	{
		return false;
	}

	public virtual bool OnClicked(Mouse mouse)
	{
		return false;
	}

	public virtual void SetTargetByMouse(Mouse mouse)
	{
	}

	private void UpdateStarIcon()
	{
	}

	protected virtual void UpgradeEvent(int theCurrentLevel)
	{
	}

	public virtual bool OnEat(Zombie zombie)
	{
		return false;
	}
}
