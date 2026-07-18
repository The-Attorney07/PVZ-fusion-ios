using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace RhythmGame
{
	public class RhythmGameManager : MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CFindMusicFromFile_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<AudioClip> _003C_003Et__builder;

			public string name;

			public RhythmGameManager _003C_003E4__this;

			private TaskAwaiter<AudioClip> _003C_003Eu__1;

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
		private struct _003CStartGame_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RhythmGameManager _003C_003E4__this;

			private UniTask.Awaiter _003C_003Eu__1;

			private TaskAwaiter<AudioClip> _003C_003Eu__2;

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

		[Header("音频配置")]
		public AudioSource bgmSource;

		public float songStartTime;

		public float currentBGMTime;

		[Header("音符配置")]
		public List<NoteTrack> tracks;

		public GameObject notePrefab;

		[Header("关卡数据")]
		public RhythmLevelData currentLevel;

		private List<NoteData> pendingNotes;

		[Header("子系统")]
		public NoteJudgeSystem judgeSystem;

		public ComboManager comboManager;

		public TextMeshPro comboText;

		public TextMeshPro comboText2;

		private float targetScale;

		private float targetScale2;

		[Header("棋盘引用")]
		public Board board;

		[Header("游戏状态")]
		public bool isPlaying;

		public bool isPaused;

		public bool allSet;

		public bool[] holdKeyPressed;

		private Particle particle;

		private float pauseTime;

		private float pauseBGMTime;

		public static RhythmGameManager Instance { get; private set; }

		public float FallTime => 0f;

		public float CurrentTime => 0f;

		public bool IsPaused => false;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void InitializeSubSystems()
		{
		}

		public void StartRhythmGame(RhythmLevelData levelData)
		{
		}

		[AsyncStateMachine(typeof(_003CStartGame_003Ed__29))]
		private void StartGame()
		{
		}

		[AsyncStateMachine(typeof(_003CFindMusicFromFile_003Ed__30))]
		private Task<AudioClip> FindMusicFromFile(string name)
		{
			return null;
		}

		private void Update()
		{
		}

		private void ComboUpdate()
		{
		}

		private void CheckPauseState()
		{
		}

		private void UpdateMusicTime()
		{
		}

		private void SpawnNotes()
		{
		}

		private void AutoPlayNotes()
		{
		}

		private void CreateNote(NoteData noteData)
		{
		}

		public void OnNoteClicked(FallingNote note, float clickTime)
		{
		}

		public void OnNoteMissed(FallingNote note)
		{
		}

		private void Shoot(NoteJudgeSystem.JudgeResult result)
		{
		}

		public void PauseGame()
		{
		}

		public void ResumeGame()
		{
		}

		public bool IsHoldKeyPressed(int trackIndex)
		{
			return false;
		}

		public void OnHoldNoteStart(FallingNote note, float startTime)
		{
		}

		public void OnHoldNoteComplete(FallingNote note, float endTime)
		{
		}

		public void OnHoldNoteFailed(FallingNote note)
		{
		}

		public void OnHoldKeyReleased(int trackIndex)
		{
		}

		public void OnHoldBeatJudge(FallingNote note, float judgeTime)
		{
		}
	}
}
