using UnityEngine;
using UnityEngine.Rendering;

public class LaserUmbrella : LanternUmbrella
{
	private readonly Zombie[] targetZombies;

	private readonly Plant[] targetPlants;

	private readonly LineRenderer[] theLight;

	private readonly ParticleSystem[] particleSystems;

	private readonly SortingGroup[] sortingGroups;

	public GameObject theLightPrefab;

	public GameObject ballPrefab;

	public GameObject lightBall;

	public bool main;

	private float explodeTimer;

	private float healTimer;

	protected override void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void HealUpdate()
	{
	}

	protected override void Start()
	{
	}

	protected override void Update()
	{
	}

	private void Explode(Vector2 position, int row)
	{
	}

	private void SearchPlant()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	protected override void PlantShootUpdate()
	{
	}

	private void SearchZombieUpdate()
	{
	}

	private bool CheckZombie(Zombie zombie)
	{
		return false;
	}

	private bool CheckAir(Zombie zombie)
	{
		return false;
	}

	private bool CheckLand(Zombie zombie)
	{
		return false;
	}

	private void AttackZombie()
	{
	}

	private void UpdateLight()
	{
	}

	private bool CheckPlant(Plant plant)
	{
		return false;
	}

	private bool AddZombie(Zombie zombie)
	{
		return false;
	}

	private bool AddPlant(Plant plant)
	{
		return false;
	}

	public override void Connected(Plant plant)
	{
	}

	public override void DisConnected()
	{
	}
}
