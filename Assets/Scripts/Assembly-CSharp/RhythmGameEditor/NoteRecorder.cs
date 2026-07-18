using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RhythmGameEditor
{
	public class NoteRecorder : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CPlayOneBeatCoroutine_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public NoteRecorder _003C_003E4__this;

			public float targetTime;

			private float _003CstopTime_003E5__2;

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
			public _003CPlayOneBeatCoroutine_003Ed__21(int _003C_003E1__state)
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

		[Tooltip("是否启用拍子吸附（自动对齐到最近的1/4拍）")]
		[Header("录制设置")]
		public bool enableSnap;

		[Header("按键映射")]
		[Tooltip("轨道按键映射")]
		public KeyCode[] trackKeys;

		public Action<int, float, float> OnNoteRecorded;

		public Action OnPauseToggle;

		public Action OnStepForward;

		public Action OnStepBackward;

		public Action OnNoteDeleted;

		private AudioSource audioSource;

		private float bpm;

		private bool isRecording;

		public void Initialize(AudioSource source, float beatsPerMinute)
		{
		}

		public void SetBPM(float newBpm)
		{
		}

		public void StartRecording()
		{
		}

		public void StopRecording()
		{
		}

		private void Update()
		{
		}

		private void DetectTrackKeys()
		{
		}

		private int GetTrackIndexFromKey(KeyCode key)
		{
			return 0;
		}

		public void RecordNote(int trackIndex)
		{
		}

		public float SnapToBeat(float time)
		{
			return 0f;
		}

		private void DetectControlKeys()
		{
		}

		public void PlayOneBeat()
		{
		}

		[IteratorStateMachine(typeof(_003CPlayOneBeatCoroutine_003Ed__21))]
		private IEnumerator PlayOneBeatCoroutine(float targetTime)
		{
			return null;
		}

		public void GoBackOneBeat()
		{
		}

		public void TogglePause()
		{
		}
	}
}
