using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Zuma : MonoBehaviour
{
	[Serializable]
	public struct BackSegment
	{
		public int segment;

		public float speed;

		public int combo;
	}

	[CompilerGenerated]
	private sealed class _003CStart_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Zuma _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CStart_003Ed__17(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public static Zuma Instance;

	public int nextLayer;

	public float maxSpeed;

	public float headSpeed;

	private readonly int maxBallCount;

	private int summonBallCount;

	private ZumaBall.BallType lastType;

	public bool gameOver;

	public List<GameObject> ballPrefab;

	public List<ZumaBall> ballSegmentList;

	[SerializeField]
	private bool isBomb;

	[SerializeField]
	private List<BackSegment> backSegmentList;

	[SerializeField]
	private float backTime;

	private readonly float backSpeed;

	private readonly List<ZumaBall> searchDestoryList;

	private readonly List<ZumaBall> fallBackList;

	private void Awake()
	{
	}

	[IteratorStateMachine(typeof(_003CStart_003Ed__17))]
	private IEnumerator Start()
	{
		return null;
	}

	private void Update()
	{
	}

	private void FirstSegmentMove()
	{
	}

	private void CheckGameFail()
	{
	}

	private void ShootBallInsert()
	{
	}

	private void SearchDestory()
	{
	}

	private void CheckFallbackBall()
	{
	}

	private void UpdateBallProgress(ZumaBall ball)
	{
	}

	private void BallSegmentConnect()
	{
	}

	private void StartBack(int segment, float speed, int combo = 1)
	{
	}

	private void BackSegments()
	{
	}

	private BackSegment SegmentBack(BackSegment segment, int index)
	{
		return default(BackSegment);
	}

	private void CheckVictory()
	{
	}

	private void Victory()
	{
	}

	public ZumaBall CreateBall(Vector2 position, Quaternion quaternion, ZumaBall.BallType ballType)
	{
		return null;
	}

	private ZumaBall.BallType GetRoadBallType()
	{
		return default(ZumaBall.BallType);
	}

	public static ZumaBall.BallType GetShootBallType()
	{
		return default(ZumaBall.BallType);
	}
}
