using UnityEngine;

public class PotatoMine : Plant
{
	public bool isAready;

	private GameObject nearestZombie;

	protected float flashInterval;

	protected float flashTime;

	private bool explode;

	protected override void Awake()
	{
	}

	protected override bool OnCrash()
	{
		return false;
	}

	protected override void Update()
	{
	}

	protected virtual void PotatoUpdate()
	{
	}

	protected virtual void OnFlash()
	{
	}

	protected virtual void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected virtual bool PotatoSearchZombie(Zombie zombie)
	{
		return false;
	}

	public void AnimStartRise(float timer = 1f)
	{
	}

	public void AnimRiseOver()
	{
	}

	public virtual void Explode()
	{
	}

	protected virtual void BombEffect()
	{
	}

	protected void SetFlash()
	{
	}

	protected virtual GameObject GetNearestZombie()
	{
		return null;
	}
}
