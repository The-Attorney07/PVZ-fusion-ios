using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class Zombie : Entity
{
	public enum KnockBackReason
	{
		ByUmbrella = 0,
		Normal = 1,
		ByJalapeno = 2,
		ByTangleKelp = 3
	}

	public enum FirstArmorType
	{
		Nothing = 0,
		Cone = 1,
		Bucket = 2,
		Doll = 3,
		FootballHelmet = 4,
		WallNut = 5,
		TallNut = 6,
		TallNutFootball = 7,
		BucketNut = 8,
		Balloon = 9,
		IronBalloon = 10
	}

	public enum SecondArmorType
	{
		Nothing = 0,
		Door = 1,
		Paper = 2,
		Ladder = 3,
		SnowShield = 4,
		Protal = 5,
		RedLadder = 6
	}

	public enum UniqueItemType
	{
		Nothing = 0,
		Jackbox = 1,
		Jumper = 2,
		Pickaxe = 3,
		IronHead = 4,
		RedIronHead = 5
	}

	public enum ZombieColor
	{
		Default = 0,
		Cold = 1,
		MindConrolled = 2,
		Jalaed = 3,
		Doom = 4,
		Poison = 5,
		Poison_with_cold = 6,
		Ember = 7,
		Jala_with_ember = 8,
		Gold = 9,
		Lunar = 10
	}

	[CompilerGenerated]
	private sealed class _003CDeLayGarliced_003Ed__219 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float during;

		public Zombie _003C_003E4__this;

		public bool playSound;

		public bool certainRow;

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
		public _003CDeLayGarliced_003Ed__219(int _003C_003E1__state)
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
	private sealed class _003CDecreaseTransparent_003Ed__180 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Zombie _003C_003E4__this;

		private Material _003Cmaterial_003E5__2;

		private float _003Ci_003E5__3;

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
		public _003CDecreaseTransparent_003Ed__180(int _003C_003E1__state)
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

	public ZombieType theZombieType;

	public FirstArmorType theFirstArmorType;

	public SecondArmorType theSecondArmorType;

	public UniqueItemType theUniqueItemType;

	public ZombieStatus theStatus;

	public Towards towards;

	public GameObject theFirstArmor;

	public GameObject theSecondArmor;

	public List<GameObject> theUniqueItems;

	public List<Transform> changeSprites;

	public Transform shoot;

	public int theHealth;

	public int theMaxHealth;

	public int theFirstArmorHealth;

	public int theFirstArmorMaxHealth;

	public int theSecondArmorHealth;

	public int theSecondArmorMaxHealth;

	public int theAttackDamage;

	public int level;

	public int freezeMaxLevel;

	public int theZombieRow;

	public int freezeLevel;

	public int poisonLevel;

	public int attributeCount;

	public int awardLevel;

	public int kelpTimes;

	public float theArmor;

	[Header("速度")]
	public float theSpeed;

	public float theOriginSpeed;

	public float freezeSpeed;

	public float coldSpeed;

	public float butterSpeed;

	public float kelpSpeed;

	public float garlicSpeed;

	public float uniqueSpeed;

	public float holeSpeed;

	[Header("倒计时")]
	public float dogeTime;

	public float attributeCountDown;

	public float existTime;

	public float ladderTime;

	public bool inWater;

	public bool isMindControlled;

	public bool isChangingRow;

	public bool isAttacking;

	public bool ultiEmbered;

	public bool isDoom;

	public bool garlicDoom;

	public bool isSmall;

	public bool doomWithPit;

	public bool beforeDying;

	public bool isSplited;

	public bool isGold;

	public bool isBlowed;

	public bool isPreview;

	public bool isIdle;

	public bool fragile;

	public bool revived;

	public bool[] controlledLevel;

	public GameObject theAttackTarget;

	public Rigidbody2D rb;

	public Collider2D col;

	public SortingGroup sortingGroup;

	public WaterSpray waterSpray;

	public SpriteRenderer headGarlic;

	public SpriteRenderer jawGarlic;

	public TextMeshPro healthText;

	public TextMeshPro healthTextShadow;

	public TimeBomb timeBomb;

	public Tentacle tentacle;

	public Zombie pre;

	public Zombie next;

	public Corner targetCorner;

	public Action defaultAction;

	public HashSet<EveZombieBuff> eveBuffs;

	public Dictionary<ZombieTimer, float> timers;

	public Dictionary<ArmorBonus, float> armorBonus;

	protected LayerMask plantLayer;

	protected LayerMask zombieLayer;

	protected LayerMask mindControlledZombieLayer;

	protected int theFirstArmorBroken;

	protected int theSecondArmorBroken;

	protected int takeDamageTimes;

	protected int lastMaxDamage;

	public const int butterLayer = 140;

	public const int kelpLayer = 139;

	public const int iceLayer = 138;

	protected float hugeDamage;

	protected float vx;

	protected float vy;

	protected float flashTime;

	protected float takeDmgMultiplier;

	protected float lastTakeDamageDuring;

	protected float deadRight;

	protected float deadLeft;

	protected readonly float dy;

	protected bool loseHand;

	private int dieReason;

	private int fireFlyedCount;

	private bool droppedSun;

	private bool eatGarlic;

	private Sprite headOriginalSprite;

	private GameObject fireFly;

	public GameObject butterHead;

	private GameObject zombieJaw;

	private Color currentColor;

	private Vector2 lastLadder;

	private readonly List<Color> colorsBuffers;

	private static readonly Dictionary<ZombieColor, Color> ColorDictionary;

	public int CurrentFirstHealth => 0;

	public int CurrentAllHealth => 0;

	public int TotalAllHealth => 0;

	public float TotalFirstHealth => 0f;

	public float DamageMultiplier => 0f;

	public bool Alive => false;

	public int Column => 0;

	public BoxType BoxType => default(BoxType);

	public Vector2 Velocity => default(Vector2);

	public Vector2 ColliderPosition => default(Vector2);

	protected override void Awake()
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

	public void ModifyArmor(ArmorBonus bonusType, float value, bool add = false, float lim = 0f)
	{
	}

	private void WhenLeaderDie()
	{
	}

	private void InitArmor()
	{
	}

	protected bool CheckExist(ZombieType zombieType)
	{
		return false;
	}

	protected virtual void ZombieUpdate()
	{
	}

	protected virtual void PlayEatSound2()
	{
	}

	protected virtual void OnFixedUpdate()
	{
	}

	protected virtual void OverRangeDie()
	{
	}

	protected virtual void MoveUpdate()
	{
	}

	private void UpdateSpeed()
	{
	}

	protected virtual void PositionUpdate()
	{
	}

	protected void LadderPositionUpdate()
	{
	}

	private void AttributeUpdate()
	{
	}

	protected virtual void AttributeEvent()
	{
	}

	public void DamagedByPoison(float damageMultiplier = 1f)
	{
	}

	public void ChangeRow(int theTargetRow)
	{
	}

	public virtual void Die(int reason = 0)
	{
	}

	private void RemoveFromLink()
	{
	}

	private void EmberExplode()
	{
	}

	public void JalaedExplode(bool jala = true, int damage = 100)
	{
	}

	private void DropGardenPlant()
	{
	}

	protected virtual void DieEvent(int reason = 0)
	{
	}

	protected virtual bool Instead(int damage)
	{
		return false;
	}

	public virtual void TakeDamage(DmgType theDamageType, int theDamage, PlantType reportType = PlantType.Nothing, bool fix = false)
	{
	}

	public void ApplyDamage(DmgType theDamageType, int dmg)
	{
	}

	protected virtual void OnDodge()
	{
	}

	public virtual int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	private void OnTakeDamage()
	{
	}

	private float GetTravelAdder(TravelMgr travelMgr)
	{
		return 0f;
	}

	private float GetAbyssAdder()
	{
		return 0f;
	}

	public void Scared()
	{
	}

	protected virtual void SecondArmorFall()
	{
	}

	private void FindAndDestoryZombieHand(GameObject obj)
	{
	}

	protected void FindAndDestoryZombieHead(GameObject obj)
	{
	}

	protected virtual void AnimLoseActive(Transform obj)
	{
	}

	private void FindAndReplaceArmUpperSprite(GameObject obj)
	{
	}

	protected virtual void ChangeArmSpirte(GameObject arm)
	{
	}

	private void FindJaw()
	{
	}

	protected virtual void BodyTakeDamage(int theDamage)
	{
	}

	protected virtual void LoseHeadEvent()
	{
	}

	protected void FlashUpdate()
	{
	}

	protected void SetBrightness(float b)
	{
	}

	protected virtual void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected virtual void OnTriggerExit2D(Collider2D collision)
	{
	}

	protected virtual bool GetLadder(Plant plant)
	{
		return false;
	}

	protected virtual void CancelAttack()
	{
	}

	public virtual void PlayFallSound()
	{
	}

	public virtual void DestoryZombie()
	{
	}

	[IteratorStateMachine(typeof(_003CDecreaseTransparent_003Ed__180))]
	private IEnumerator DecreaseTransparent()
	{
		return null;
	}

	public virtual void PlayEatSound()
	{
	}

	public void ChangeStatus(ZombieStatus targetStatus)
	{
	}

	private void AttackBrain(Brain brain)
	{
	}

	private void AttackZombie(Zombie zombie)
	{
	}

	protected void DropItem()
	{
	}

	private void DropKilledAward()
	{
	}

	private void ShootingDropSun()
	{
	}

	private void DropWheat()
	{
	}

	private void DropCardInRandomTravel()
	{
	}

	private void DropCard()
	{
	}

	public virtual void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}

	private void SetCarred()
	{
	}

	private bool ExistAnim()
	{
		return false;
	}

	public virtual void SetMindControl(int controlLevel = 0)
	{
	}

	private void SetLayerMask()
	{
	}

	public void AdjustPosition(Vector3 position)
	{
	}

	public virtual void UpdateColor(ZombieColor zombieColor = ZombieColor.Default)
	{
	}

	private Color GetMixColor(List<Color> colors)
	{
		return default(Color);
	}

	private Color GetColor(ZombieColor colorType)
	{
		return default(Color);
	}

	public bool RemoveBuff(EffectType effectType)
	{
		return false;
	}

	public bool HasBuff(EffectType effectType)
	{
		return false;
	}

	protected void KillDebuff()
	{
	}

	public virtual void Unfreezing()
	{
	}

	public void AddfreezeLevel(int level)
	{
	}

	public virtual void SetPortaled(float timer = 1.5f)
	{
	}

	public void SetGold()
	{
	}

	public virtual void SetJalaed()
	{
	}

	public virtual void SetEmbered(bool ulti = false)
	{
	}

	public virtual void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public virtual void SetPoison(float time = 10f)
	{
	}

	public virtual void AddPoisonLevel()
	{
	}

	public virtual void SetCold(float time, int coldLevel = 0, bool fromFreeze = false)
	{
	}

	public virtual void SetKelped(float time, bool land = false)
	{
	}

	public void Warm()
	{
	}

	public virtual void Buttered(float time = 4f, bool sprite = true)
	{
	}

	private bool CheckButtered()
	{
		return false;
	}

	protected virtual void UnButtered()
	{
	}

	public virtual void EatGarlic(Plant plant, float time = 1f, bool withSound = true)
	{
	}

	[IteratorStateMachine(typeof(_003CDeLayGarliced_003Ed__219))]
	private IEnumerator DeLayGarliced(float during, bool playSound, bool certainRow)
	{
		return null;
	}

	public virtual void Garliced(bool playSound = false, bool certainRow = false)
	{
	}

	private void RecoverGarliced()
	{
	}

	private GameObject FindZombieHead()
	{
		return null;
	}

	protected void SetMaskLayer()
	{
	}

	public virtual GameObject DropArmor()
	{
		return null;
	}

	protected virtual void FirstArmorBroken()
	{
	}

	protected virtual void FirstArmorFall()
	{
	}

	protected virtual int FirstArmorTakeDamage(int theDamage)
	{
		return 0;
	}

	protected virtual void SecondArmorBroken()
	{
	}

	protected virtual int SecondArmorTakeDamage(int theDamage)
	{
		return 0;
	}

	protected virtual Plant CrashEntity(Collider2D collision, bool inWater = false, float knockBack = 1f)
	{
		return null;
	}

	protected int GetAvaliableRow(int originalRow)
	{
		return 0;
	}

	protected int GetCertainRow(int originalRow)
	{
		return 0;
	}

	private void AttackPlant(Plant plant)
	{
	}

	protected virtual void AttackEffect(Plant plant)
	{
	}

	private bool EatEffect(Plant plant)
	{
		return false;
	}

	public virtual void BeSmall(float scale = 0.7f)
	{
	}

	public virtual void RealKnockBack(float x)
	{
	}

	public virtual void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	public void InitHealth()
	{
	}

	private GameObject GetHealth(string name, int order)
	{
		return null;
	}

	public virtual void UpdateHealthText()
	{
	}

	public virtual void KillByCaltrop()
	{
	}

	public void Recover(float value)
	{
	}

	public void AddTimer(ZombieTimer zombieTimer, float value)
	{
	}

	public float GetTimer(ZombieTimer zombieTimer)
	{
		return 0f;
	}

	public void FireFlyed(int count)
	{
	}
}
