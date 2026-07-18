using UnityEngine;
using UnityEngine.Rendering;

public class IFVIronPuff : IronPuff
{
	private float sniperTimer;

	private float pultTimer;

	public Transform shoot_pult;

	public SortingGroup heart;

	private Transform heartTransform;

	public Transform pult;

	private Zombie targetZombie2;

	protected override void Awake()
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override Bullet Shoot2()
	{
		return null;
	}

	private void AnimShoot3()
	{
	}

	protected override void Update()
	{
	}

	private void PultUpdate()
	{
	}

	private Zombie TryGetFlyingZombie()
	{
		return null;
	}

	private bool CheckAir(Zombie zombie)
	{
		return false;
	}

	private void ExtraShootUpdate()
	{
	}

	private bool PultSearch()
	{
		return false;
	}

	private Zombie SniperSearch()
	{
		return null;
	}

	private bool CheckZombie(Zombie zombie)
	{
		return false;
	}
}
