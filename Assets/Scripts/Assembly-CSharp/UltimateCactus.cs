using TMPro;
using UnityEngine;

public class UltimateCactus : Cactus
{
	private float shootTimer;

	private float shootTimer2;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override void Awake()
	{
	}

	public override void KillZombie(Zombie zombie)
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	public override void Crashed(int level = 0, int soundID = 0, Zombie zombie = null)
	{
	}

	public override void OnCreate(int theColumn, int theRow)
	{
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	private void StartShooting()
	{
	}

	private void StopShooting()
	{
	}

	protected override void Update()
	{
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}
}
