using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Bullet : MonoBehaviour
{
	public Board board;

	public SortingGroup sortingGroup;

	public Transform shadow;

	public Rigidbody2D rb;

	public Collider2D col;

	public BulletHelper hitHelper;

	public LayerMask zombieLayer;

	public BulletType theBulletType;

	public float minX;

	public float minY;

	public float maxX;

	public float maxY;

	public BulletMovement bulletMovement;

	public Zombie targetZombie;

	public Plant targetPlant;

	public List<AirProjectile> targetProjectiles;

	public Plant torchWood;

	public Plant from;

	public Zombie from_zombie;

	public PlantType fromType;

	public BlackHole blackHole;

	public BulletStatus theStatus;

	public int rogueStatus;

	public Vector2 cannonPos;

	public int theBulletRow;

	public bool shootByZombie;

	[SerializeField]
	private BulletMoveWay _moveWay;

	public int _damage;

	public int hitTimes;

	public int penetrationTimes;

	public int indexInArray;

	public int shootingLevel;

	public bool hit;

	public bool fromEnermy;

	public bool isLand;

	public bool melonSputter;

	public bool umbrellaed;

	public bool goldMagneted;

	public bool goldThreeTorch;

	public bool accelerate;

	public float Vx;

	public float Vy;

	public float detaVx;

	public float detaVy;

	public float trackSpeed;

	public float normalSpeed;

	public float magnetNutAngle;

	public float theExistTime;

	private float height;

	private bool dying;

	public BulletMoveWay MoveWay
	{
		get
		{
			return default(BulletMoveWay);
		}
		set
		{
		}
	}

	public int Damage
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public virtual void InitData()
	{
	}

	public void OnMoveWayChanged(BulletMoveWay moveWay)
	{
	}

	protected virtual void Awake()
	{
	}

	public void Die()
	{
	}

	private void DelayDie()
	{
	}

	protected virtual void Update()
	{
	}

	public void TrackZombieSingleRow(Zombie zombie)
	{
	}

	public virtual void JumpLand()
	{
	}

	protected virtual bool CannonEffect()
	{
		return false;
	}

	protected Zombie GetSingleRowFlyingZombie()
	{
		return null;
	}

	public void TrackSingleRowUpdate()
	{
	}

	private Zombie GetNearestLandZombie()
	{
		return null;
	}

	protected virtual Zombie GetNearestZombie()
	{
		return null;
	}

	protected virtual bool NearestZombieCondition(Zombie zombie)
	{
		return false;
	}

	protected Zombie GetNearestFlyingZombie()
	{
		return null;
	}

	protected virtual void FixedUpdate()
	{
	}

	protected virtual void MoveDieUpdate(Vector2 currentPosition)
	{
	}

	private void HitLandUpdate()
	{
	}

	public virtual void HitLand()
	{
	}

	public virtual void HitBlock()
	{
	}

	protected virtual void OnTriggerEnter2D(Collider2D collision)
	{
	}

	public virtual void KeepHiting(Zombie zombie)
	{
	}

	public virtual void TrackZombie(Zombie zombie)
	{
	}

	private void CheckPlant(Plant plant)
	{
	}

	private void Rebound(Plant plant)
	{
	}

	private void HitPlantInDream(Shooter shooter)
	{
	}

	private bool AllowUp(PlantType type)
	{
		return false;
	}

	private bool AllowDown(PlantType type)
	{
		return false;
	}

	private void Rotate(GameObject obj, int angle)
	{
	}

	protected virtual void CheckZombie(Zombie zombie)
	{
	}

	private void OnThrowHit()
	{
	}

	protected bool HitZombieCondition(ZombieStatus theZombieStatus)
	{
		return false;
	}

	protected virtual void HitPlant(Plant plant)
	{
	}

	protected virtual void HitZombie(Zombie zombie)
	{
	}

	protected void PlaySound(Zombie zombie)
	{
	}

	public void FireZombie(Zombie zombie, bool warm = true)
	{
	}

	private void FireOtherZombie(Zombie targetZombie, bool warm)
	{
	}

	private bool AllowSputter(Zombie zombie)
	{
		return false;
	}

	public void JumpUpdate()
	{
	}

	public void RightUpdate()
	{
	}

	public void RollingUpdate()
	{
	}

	public void FreeUpdate()
	{
	}

	public void ThreeUpUpdate()
	{
	}

	public void ThreeDownUpdate()
	{
	}

	public virtual void TrackUpdate()
	{
	}

	public void LeftUpdate()
	{
	}

	public void ThrowBulletUpdate()
	{
	}

	public void CannonBulletUpdate()
	{
	}

	public void RightFreeUpdate()
	{
	}

	public void ConvoluteUpdate()
	{
	}
}
