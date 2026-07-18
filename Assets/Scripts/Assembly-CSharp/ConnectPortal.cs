using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using YieldAwaitable = Cysharp.Threading.Tasks.YieldAwaitable;

public class ConnectPortal : MonoBehaviour
{
	[Serializable]
	public class PortalBall
	{
		public enum Direction
		{
			InToOut = 0,
			OutToIn = 1
		}

		public Transform transform;

		public ConnectPortal portal;

		public Transform sprite;

		public ParticleSystem particle;

		public Direction direction;

		private float moveSpeed;

		private float rotateSpeed;

		public Vector2 Target => default(Vector2);

		public void OnUpdate()
		{
		}

		public void OnFixedUpdate()
		{
		}

		public PortalBall(ConnectPortal portal)
		{
		}

		public void Die()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAcceptBall_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public ConnectPortal _003C_003E4__this;

		public PortalBall ball;

		private YieldAwaitable.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CDie_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public float timer;

		public ConnectPortal _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CShooting_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public ConnectPortal connectPortal;

		public int count;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public List<ConnectPortal> connectPortals;

	public List<PortalBall> balls;

	public GameObject portal_in;

	public GameObject portal_out;

	public int damage;

	[Range(5f, 15f)]
	public float distance;

	public bool main;

	public void Shoot()
	{
	}

	[AsyncStateMachine(typeof(_003CAcceptBall_003Ed__8))]
	public void AcceptBall(PortalBall ball)
	{
	}

	private void Start()
	{
	}

	private void OnDrawGizmosSelected()
	{
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
	}

	private CancellationToken GetCancellationToken()
	{
		return default(CancellationToken);
	}

	[AsyncStateMachine(typeof(_003CDie_003Ed__14))]
	public void Die(float timer)
	{
	}

	public static ConnectPortal CreatePortalGroups(int portalCount, int shootCount, float x, float lifeTime, int damage)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CShooting_003Ed__17))]
	public static void Shooting(ConnectPortal connectPortal, int count)
	{
	}

	private static ConnectPortal CreateSingleGroup(Vector2 center)
	{
		return null;
	}
}
