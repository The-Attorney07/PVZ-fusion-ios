using System.Collections.Generic;
using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
	public Player player;

	public PlayerWeaponType theWeaponType;

	[Header("攻速参数")]
	public float shootTimer;

	public float shootInterval;

	[Header("装填参数")]
	public int magazine;

	public float loadingTimer;

	public float loadingInterval;

	[Header("伤害参数")]
	public int damage;

	[Header("升级参数")]
	public int maxMagazine;

	public int shootCount;

	public int level;

	public int evolution;

	public float loadingSpeed;

	public float shootSpeed;

	public float damageAdder;

	public Dictionary<PlayerWeaponBuff, int> BuffDic;

	protected float attributeTimer;

	protected LayerMask zombieLayer;

	protected int AttackDamage => 0;

	protected int FireDamage => 0;

	protected virtual void Awake()
	{
	}

	public virtual void OnEvoluted()
	{
	}

	public virtual void OnUpdate()
	{
	}

	private void Load()
	{
	}

	protected virtual void Shoot()
	{
	}

	protected virtual BulletType GetBulletType()
	{
		return default(BulletType);
	}

	public static PlayerWeapon GetWeapon(PlayerWeaponType playerWeaponType, Player player)
	{
		return null;
	}

	protected virtual void InitData()
	{
	}
}
