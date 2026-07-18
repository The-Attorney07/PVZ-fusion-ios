using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class MiniPet : MonoBehaviour
{
	[Header("参数")]
	public int thePetColumn;

	public int thePetRow;

	public int level;

	public float damage;

	public float attackRange;

	public float attackSpeed;

	public float attributeSpeed;

	public float attackInterval;

	public PetData data;

	public PetOriginalData originalData;

	[Header("倒计时")]
	public float attackTimer;

	public float attributeTimer;

	public float holdTimer;

	[Header("手动引用")]
	public Transform shoot;

	public GameObject lily;

	public GameObject levelIcon;

	public GameObject levelIcon2;

	[Header("引用")]
	public Mouse mouse;

	public Board board;

	public SortingGroup sortingGroup;

	public Animator anim;

	public Rigidbody2D rb;

	[Header("碰撞检测层级")]
	public LayerMask plantLayer;

	public LayerMask zombieLayer;

	[Header("运动属性")]
	public Vector2Int targetGrid;

	public Vector2 targetPosition;

	public bool moving;

	public bool player;

	public bool holdOn;

	public float moveSpeed;

	private static readonly Dictionary<PetType, PetOriginalData> PetOriginalDataDic;

	public virtual float Damage
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	protected virtual void AnimAttack()
	{
	}

	protected virtual void PetUpdate()
	{
	}

	protected virtual void AttackReady(bool moveOver)
	{
	}

	protected virtual void AttributeEvent()
	{
	}

	protected virtual void PositionUpdate()
	{
	}

	protected virtual void PlayerPositionUpdate()
	{
	}

	protected virtual bool CheckZombie(Zombie zombie, int row)
	{
		return false;
	}

	protected virtual bool CheckZombie(Zombie zombie)
	{
		return false;
	}

	protected virtual bool CheckZombie_Search(Zombie zombie)
	{
		return false;
	}

	protected virtual void SetTarget()
	{
	}

	public void GetExperience(int value)
	{
	}

	protected void LayerUpdate()
	{
	}

	private void AttackUpdate()
	{
	}

	private void AttributeUpdate()
	{
	}

	protected virtual void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public static MiniPet SetPet(Board board, Vector2 position, PetType petType)
	{
		return null;
	}

	protected int GetZombieMaxHealthRow()
	{
		return 0;
	}
}
