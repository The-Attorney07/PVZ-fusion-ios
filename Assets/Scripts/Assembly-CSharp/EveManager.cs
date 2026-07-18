using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class EveManager : MonoBehaviour
{
	[Serializable]
	public class CyclicTimer
	{
		public float timer;

		public float interval;

		public Action action;

		public CyclicTimer(float interval, Action action)
		{
		}

		public void OnUpdate()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CGameOver_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EveManager _003C_003E4__this;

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
		public _003CGameOver_003Ed__29(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CGameUpdate_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EveManager _003C_003E4__this;

		private float _003Ctimer_003E5__2;

		private float _003CtotalTime_003E5__3;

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
		public _003CGameUpdate_003Ed__31(int _003C_003E1__state)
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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CLimit_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public EveManager _003C_003E4__this;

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

	public static EveManager Instance;

	public bool newEve;

	private Board board;

	private readonly List<SceneType> SceneOrder;

	public NewEveData newEveData;

	public Coroutine gameUpdate;

	public List<CyclicTimer> cyclicTimers;

	private void Awake()
	{
	}

	public void StartEveMode()
	{
	}

	[AsyncStateMachine(typeof(_003CLimit_003Ed__5))]
	private void Limit()
	{
	}

	public void StartNewEveMode()
	{
	}

	public void StartEveGame()
	{
	}

	public void SaveThePlant()
	{
	}

	public void LoadPlants()
	{
	}

	public void SetPlant()
	{
	}

	public void AutoGame()
	{
	}

	public void ShowPlantCards()
	{
	}

	public void SaveCustomIZ()
	{
	}

	public void ChangeMap()
	{
	}

	private SceneType GetNextSceneType(SceneType currentScene)
	{
		return default(SceneType);
	}

	public static PlantType GetPlantType(int row)
	{
		return default(PlantType);
	}

	public void WantSelect()
	{
	}

	public void SelectTeam(int row)
	{
	}

	public void SelectConfirm()
	{
	}

	public void LookBuff(int row)
	{
	}

	public void GameStart()
	{
	}

	public void RoundOver()
	{
	}

	private int GetMaxPointIndex()
	{
		return 0;
	}

	private void ResetPlant()
	{
	}

	[IteratorStateMachine(typeof(_003CGameOver_003Ed__29))]
	private IEnumerator GameOver()
	{
		return null;
	}

	private void RandomZombieBuff()
	{
	}

	[IteratorStateMachine(typeof(_003CGameUpdate_003Ed__31))]
	private IEnumerator GameUpdate()
	{
		return null;
	}

	private void SetRandomZombies(float more)
	{
	}

	private void OnGameStart()
	{
	}
}
