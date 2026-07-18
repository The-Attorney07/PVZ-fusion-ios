using UnityEngine;

public class LittleFly : MonoBehaviour
{
	protected Zombie target;

	protected float shootCountDown;

	protected Animator anim;

	protected bool onTarget;

	protected readonly float moveSpeed;

	protected readonly float rotationSpeed;

	protected Vector3 offset;

	protected Transform axis;

	public GameObject shoot;

	public int theFlyRow;

	public Plant parentPlant;

	public float positionOffset;

	public PlantType fromType;

	protected virtual void Awake()
	{
	}

	protected virtual void Update()
	{
	}

	protected void ShootUpdate()
	{
	}

	protected void FollowingTarget(Vector3 position)
	{
	}

	protected virtual Zombie GetZombie()
	{
		return null;
	}

	protected virtual void AnimShoot()
	{
	}

	protected void SetLayer(GameObject obj)
	{
	}

	public virtual void Die()
	{
	}
}
