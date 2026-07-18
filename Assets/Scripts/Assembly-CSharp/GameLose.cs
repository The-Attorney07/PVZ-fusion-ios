using System.Collections.Generic;
using UnityEngine;

public class GameLose : MonoBehaviour
{
	private const float TotemCooldownTime = 3f;

	private const int HideActiveReward = 10000;

	private const float TotemKnockbackDistance = 100f;

	private const float SecondChanceGracePeriod = 1.5f;

	private float cooldownTimer;

	private bool canTriggerLose;

	private readonly List<Zombie> secondChanceZombies;

	private float secondChanceTimer;

	private bool secondChanceActive;

	private void Update()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	private void UpdateCooldownTimer()
	{
	}

	private void SetCooldown(float time)
	{
	}

	private bool ShouldCheckZombieEnter()
	{
		return false;
	}

	private bool ShouldIgnoreZombie(Zombie zombie)
	{
		return false;
	}

	private bool IsSpecialZombieType(ZombieType zombieType)
	{
		return false;
	}

	private void ProcessZombieEnter(Zombie zombie)
	{
	}

	private bool TryHandleHideActiveBuff(Board board)
	{
		return false;
	}

	private bool TryHandleTotemBuff(Board board)
	{
		return false;
	}

	private bool TryHandleTurnTheTide(Board board)
	{
		return false;
	}

	private bool TryHandleSecondChance(Zombie zombie)
	{
		return false;
	}

	private void UpdateSecondChanceTimer()
	{
	}

	private bool TryHandlePVPMode(Zombie zombie)
	{
		return false;
	}

	private void HandleGameLose(Board board)
	{
	}
}
