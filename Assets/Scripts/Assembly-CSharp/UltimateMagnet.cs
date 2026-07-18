using System.Collections.Generic;
using UnityEngine;

public class UltimateMagnet : LanternMagnet
{
	private class AttrackedBucket
	{
		public Bucket bucket;

		public Vector2 targetPosition;

		public bool die;

		public int damage;

		public int count;

		public float angle;

		public float existTimer;

		private readonly Transform centerPoint;

		private readonly float radius;

		private readonly float angularSpeed;

		public AttrackedBucket(Transform centerPoint, float radius, Bucket bucket, float angularSpeed)
		{
		}

		public void Update()
		{
		}

		public void BulletUpdate()
		{
		}
	}

	private readonly float period;

	private readonly List<AttrackedBucket> buckets;

	private readonly List<AttrackedBucket> bullets;

	protected override void SetRange()
	{
	}

	protected override void SearchZombieWithIron()
	{
	}

	protected override bool MoreAttrack(Zombie zombie)
	{
		return false;
	}

	private void BucketsUpdate()
	{
	}

	private void AddToBullets(AttrackedBucket bucket)
	{
	}

	private void Shoot(AttrackedBucket bucket)
	{
	}

	protected override Bucket AttrackItem(GameObject item, int theRow)
	{
		return null;
	}

	protected override void AttributeEvent()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	protected override void Update()
	{
	}
}
