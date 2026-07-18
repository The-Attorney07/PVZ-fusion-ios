using System;
using UnityEngine;

public class LaserBullet : MonoBehaviour
{
	private struct HitResult
	{
		public Vector2 hitPoint;

		public HitType hitType;

		public Plant threePlanternPlant;
	}

	private enum HitType
	{
		Normal = 0,
		Ice = 1,
		Doom = 2,
		Three = 3
	}

	private LineRenderer lineRenderer;

	private float lifeTime;

	private float maxLifeTime;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public static LaserBullet SetLaser(Board board, int row, Vector2 from, Vector2 direction, float distance, PlantType fromType, float lifeTime = 0.3f, Action action = null)
	{
		return null;
	}

	private static LaserBullet CreateLaserGameObject(Board board, int row, Vector2 from, Vector2 direction, float distance, float lifeTime)
	{
		return null;
	}

	private static HitResult DetectPlantsOnLaserPath(Vector2 from, Vector2 direction, float distance, int row)
	{
		return default(HitResult);
	}

	private static void ApplyHitTypeEffects(HitType hitType, Plant threePlanternPlant, RaycastHit2D[] zombieHits, int row, PlantType fromType, float distance, Board board)
	{
	}

	private static void ApplyIceEffect(RaycastHit2D[] hits, int row)
	{
	}

	private static void ApplyDoomEffect(RaycastHit2D[] hits, int row, PlantType fromType)
	{
	}

	private static void ApplyThreePlanternEffect(Plant threePlantern, RaycastHit2D[] hits, int row, PlantType fromType, float distance, Board board)
	{
	}

	private static void FireExtraLaserFromTransform(Transform shootTransform, int row, PlantType fromType, float distance, int damage, Board board, int laserRow)
	{
	}

	private static void ApplySpecialLevelDamage(RaycastHit2D[] hits, int row, PlantType fromType)
	{
	}

	private static void SetLaserColorGradient(LineRenderer line, HitType hitType, Vector2 from, Vector2 hitPoint, float totalDistance)
	{
	}

	private void UpdateAlpha()
	{
	}

	private static bool IsValidZombieTarget(RaycastHit2D hit, int row)
	{
		return false;
	}
}
