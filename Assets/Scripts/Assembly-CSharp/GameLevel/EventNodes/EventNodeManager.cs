using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace GameLevel.EventNodes
{
	public class EventNodeManager : MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCycleAndTriggerAsync_003Ed__26 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public float interval;

			public string nodeId;

			public List<EventNodeBase> targetNodes;

			public CancellationToken cancellationToken;

			public string outputPortName;

			private float _003CsafeInterval_003E5__2;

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

		[CompilerGenerated]
		private sealed class _003CWaitAndTrigger_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float duration;

			public string nodeId;

			public string outputPortName;

			public EventNodeManager _003C_003E4__this;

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
			public _003CWaitAndTrigger_003Ed__25(int _003C_003E1__state)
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

		private static EventNodeManager _instance;

		public EventNodeGraph currentGraph;

		private readonly List<WaveEventNode> waveEventNodes;

		private readonly List<OnBoardStartNode> boardStartNodes;

		private readonly List<OnPlantCreateNode> plantCreateNodes;

		private readonly List<OnMouseClickNode> mouseClickNodes;

		private readonly List<OnZombieDieNode> zombieDieNodes;

		private readonly List<OnZombieSpawnNode> zombieSpawnNodes;

		private readonly List<OnPlantDieNode> plantDieNodes;

		private readonly List<OnPlantClickNode> plantClickNodes;

		public readonly List<OnKeyPressNode> keyPressNodes;

		public static EventNodeManager Instance => null;

		public void RegisterGraph(EventNodeGraph graph)
		{
		}

		public void Initialize()
		{
		}

		public void Unregister()
		{
		}

		private void OnWaveAdd()
		{
		}

		private void OnPlantCreate(object data)
		{
		}

		private void OnMouseClick(object data)
		{
		}

		private void OnZombieDeath(object data)
		{
		}

		private void OnZombieSpawn(object data)
		{
		}

		private void OnPlantDeath(object data)
		{
		}

		private void OnPlantClick(object data)
		{
		}

		public void StartWaitCoroutine(string nodeId, string outputPortName, float duration)
		{
		}

		public void StartCycleTask(string nodeId, string outputPortName, float interval, CancellationToken cancellationToken, List<EventNodeBase> targetNodes)
		{
		}

		[IteratorStateMachine(typeof(_003CWaitAndTrigger_003Ed__25))]
		private IEnumerator WaitAndTrigger(string nodeId, string outputPortName, float duration)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CCycleAndTriggerAsync_003Ed__26))]
		private UniTaskVoid CycleAndTriggerAsync(string nodeId, string outputPortName, float interval, CancellationToken cancellationToken, List<EventNodeBase> targetNodes)
		{
			return default(UniTaskVoid);
		}
	}
}
