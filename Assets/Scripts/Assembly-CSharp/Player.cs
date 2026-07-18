using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Player : Entity
{
	public List<PlayerWeapon> playerWeapons;

	public List<Transform> weaponTransforms;

	public Transform center;

	public Transform backShoot;

	public SpriteSlider healthSlider;

	public float moveSpeed;

	public float basicDamage;

	public float defence;

	public float fireDamage;

	public float moreDamageByColumn;

	public float moreDamagePerColumn;

	public float strikeRate;

	public float strikeDamage;

	public int currentHealth;

	public int maxHealth;

	public int level;

	public int refreshCount;

	public bool cameraFollow;

	public bool moving;

	public Towards towards;

	public Dictionary<PlayerBuff, int> BuffCountDic;

	private IEffect flash;

	private Transform mainCamera;

	private SortingGroup sortingGroup;

	private float timer_summonZombie;

	private float timer_invisiable;

	public int Row => 0;

	public int Column => 0;

	private void Start()
	{
	}

	public void Upgrade()
	{
	}

	public bool TryGetWeapon(PlayerWeaponType playerWeaponType, out PlayerWeapon playerWeapon)
	{
		playerWeapon = null;
		return false;
	}

	private void FixedUpdate()
	{
	}

	private void Update()
	{
	}

	private void CheckPresent()
	{
	}

	private void SummonZombieUpdate()
	{
	}

	private void MoveUpdate()
	{
	}

	private void CameraUpdate()
	{
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
	}

	private void GetBuff(PlayerBuff playerBuff)
	{
	}

	public int GetBuffCount(PlayerBuff playerBuff)
	{
		return 0;
	}

	private void Die()
	{
	}

	private void TakeDamage(float lastDamage)
	{
	}

	private void Recover(int value)
	{
	}
}
