using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace RhythmGame
{
	public class FallingNote : MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CFireZombies_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			private int _003Cj_003E5__2;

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
		private struct _003COnClick_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public FallingNote _003C_003E4__this;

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

		[Header("音符数据")]
		public float targetTime;

		public int trackIndex;

		public NoteType noteType;

		[Header("运动参数")]
		public float fallSpeed;

		public float spawnY;

		public float targetY;

		private bool isClicked;

		private bool hasMissed;

		public bool hasAutoPlayed;

		private bool isHolding;

		private bool holdCompleted;

		private GameObject holdBar;

		private GameObject holdTail;

		private float holdDuration;

		private float lastBeatJudgeTime;

		private float beatDuration;

		private const float MISS_WINDOW = 0.2f;

		public void Initialize(NoteData noteData, float notePreTime, float targetYPos)
		{
		}

		private void CreateHoldBar()
		{
		}

		private void InitializeHoldBarLength()
		{
		}

		private void CreateHoldTail()
		{
		}

		private void CreateHoldBarDynamic()
		{
		}

		private void Update()
		{
		}

		[AsyncStateMachine(typeof(_003COnClick_003Ed__23))]
		public void OnClick()
		{
		}

		private void OnMiss()
		{
		}

		[AsyncStateMachine(typeof(_003CFireZombies_003Ed__25))]
		private void FireZombies()
		{
		}

		private void HideNote()
		{
		}

		public float GetYPosition()
		{
			return 0f;
		}

		public bool IsClickable()
		{
			return false;
		}

		private void UpdateHoldNote(float currentTime)
		{
		}

		private void UpdateHoldBarLength(float currentTime, float endTime)
		{
		}

		private void TriggerHoldBeatJudge(float currentTime)
		{
		}

		public void OnHoldStart()
		{
		}

		private void OnHoldComplete()
		{
		}

		private void OnHoldFailed()
		{
		}
	}
}
