using UnityEngine;

public class Blow : MonoBehaviour
{
	private enum BlowType
	{
		Default = 0,
		BlowKirov = 1,
		BlowZombieOnWater = 2,
		BlowIronBalloon = 3,
		BombThrower = 4,
		BlowLevatation = 5
	}

	private Zombie zombie;

	private BlowType blowType;

	private float blowTime;

	private IronBalloonZombie ironBalloonZombie;

	private BombThrower bombThrower;

	private float vision;

	private bool blowing;

	private float blowForce;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
