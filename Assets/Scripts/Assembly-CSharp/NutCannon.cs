using UnityEngine;

public class NutCannon : MonoBehaviour
{
	public Transform cannonPos;

	public Transform shoot;

	public Transform wait;

	public bool auto;

	private NutCannon_bullet shootObj;

	private NutCannon_bullet waitObj;

	private Animator anim;

	private float timer;

	public void Shoot()
	{
	}

	private void Start()
	{
	}

	private PlantType GetPlantType()
	{
		return default(PlantType);
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
	}

	private NutCannon_bullet GetBullet(PlantType theSeedType)
	{
		return null;
	}
}
