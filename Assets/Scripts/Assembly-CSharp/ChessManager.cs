using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class ChessManager : MonoBehaviour
{
	private struct ZombieWithRow
	{
		public ZombieType zombieType;

		public int row;
	}

	[CompilerGenerated]
	private sealed class _003CStartSummonZombie_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ChessManager _003C_003E4__this;

		private float _003Ctimer_003E5__2;

		private Vector2 _003CfogEnd_003E5__3;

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
		public _003CStartSummonZombie_003Ed__20(int _003C_003E1__state)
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
	private sealed class _003CWaveEnd_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ChessManager _003C_003E4__this;

		private float _003Ctimer_003E5__2;

		private Vector2 _003CfogEnd_003E5__3;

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
		public _003CWaveEnd_003Ed__21(int _003C_003E1__state)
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

	public static ChessManager Instance;

	public Board board;

	public bool playerRound;

	public Chess 将;

	public int restMoveTimes;

	private GameObject fog;

	private List<ZombieWithRow> _newWaveZombies;

	private TextMeshPro textMesh;

	private readonly List<GameObject> zombiePreviews;

	private List<ZombieWithRow> NewWaveZombies
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void InitTextMesh()
	{
	}

	private void ShowZombiePreviews()
	{
	}

	private void ClearPreviews()
	{
	}

	private void SetZombiePreview(int row, Dictionary<ZombieType, int> zombieWithCount)
	{
	}

	public void MoveNext()
	{
	}

	[IteratorStateMachine(typeof(_003CStartSummonZombie_003Ed__20))]
	private IEnumerator StartSummonZombie()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CWaveEnd_003Ed__21))]
	private IEnumerator WaveEnd()
	{
		return null;
	}

	public void UpdateText()
	{
	}

	private void SetZombies()
	{
	}

	private List<ZombieWithRow> SetZombieRow(List<ZombieType> zombieTypes)
	{
		return null;
	}

	private List<ZombieType> GetZombies(int wave)
	{
		return null;
	}

	private void ResetBoard()
	{
	}

	private void SetChess(ChessType chessType, PlantType thePlantType, int theColumn, int theRow)
	{
	}

	public bool Rule_兵(Chess chess, int theColumn, int theRow)
	{
		return false;
	}

	public bool Rule_车(Chess chess, int theColumn, int theRow)
	{
		return false;
	}

	public bool Rule_马(Chess chess, int theColumn, int theRow)
	{
		return false;
	}

	public bool Rule_炮(Chess chess, int theColumn, int theRow)
	{
		return false;
	}

	public bool Rule_士(Chess chess, int theColumn, int theRow)
	{
		return false;
	}

	public bool Rule_象(Chess chess, int theColumn, int theRow)
	{
		return false;
	}

	public bool Rule_将(Chess chess, int theColumn, int theRow)
	{
		return false;
	}

	private bool IsInPalace(int column, int row)
	{
		return false;
	}

	private bool IsStraightPathClear(int fromCol, int fromRow, int toCol, int toRow)
	{
		return false;
	}

	private bool IsPositionOccupied(int theColumn, int theRow)
	{
		return false;
	}

	private bool OverRiver(int theColumn)
	{
		return false;
	}
}
