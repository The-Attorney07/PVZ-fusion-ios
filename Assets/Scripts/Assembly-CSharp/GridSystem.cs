using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

[Serializable]
public class GridSystem : IEnumerable<BoardGrid>, IEnumerable
{
	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__35 : IEnumerator<BoardGrid>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private BoardGrid _003C_003E2__current;

		public GridSystem _003C_003E4__this;

		private int _003Ci_003E5__2;

		private int _003Cj_003E5__3;

		BoardGrid IEnumerator<BoardGrid>.Current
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
		public _003CGetEnumerator_003Ed__35(int _003C_003E1__state)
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

	public Board board;

	public List<BoardGrid> viewable;

	private BoardGrid[,] grids;

	public int ColumnCount => 0;

	public int RowCount => 0;

	public void UpdateGrid(int columnCount, int rowCount)
	{
	}

	private void InitBoxInfo()
	{
	}

	public bool HasPit(int theColumn, int theRow)
	{
		return false;
	}

	public bool HasGrave(int theColumn, int theRow)
	{
		return false;
	}

	public bool HasPot(int theColumn, int theRow)
	{
		return false;
	}

	public bool HasLily(int theColumn, int theRow)
	{
		return false;
	}

	public bool HasPlant(int theColumn, int theRow)
	{
		return false;
	}

	public void AddPlant(Plant plant, int theColumn, int theRow)
	{
	}

	public void AddPlant(Plant plant)
	{
	}

	public void RemovePlant(Plant plant, int theColumn, int theRow)
	{
	}

	public void RemovePlant(Plant plant)
	{
	}

	public void AddPit(int theColumn, int theRow)
	{
	}

	public void RemovePit(int theColumn, int theRow)
	{
	}

	public void AddGrave(int theColumn, int theRow)
	{
	}

	public void RemoveGrave(int theColumn, int theRow)
	{
	}

	public void AddPot(int theColumn, int theRow)
	{
	}

	public void RemovePot(int theColumn, int theRow)
	{
	}

	public void AddLily(int theColumn, int theRow)
	{
	}

	public void RemoveLily(int theColumn, int theRow)
	{
	}

	public BoardGrid GetGrid(int theColumn, int theRow)
	{
		return null;
	}

	public BoxType GetBoxType(int theColumn, int theRow)
	{
		return default(BoxType);
	}

	public int GetPitNum(int theColumn, int theRow)
	{
		return 0;
	}

	public int GetGraveNum(int theColumn, int theRow)
	{
		return 0;
	}

	public int GetPotNum(int theColumn, int theRow)
	{
		return 0;
	}

	public int GetLilyNum(int theColumn, int theRow)
	{
		return 0;
	}

	public void OnUpdate()
	{
	}

	private void WaterYUpdate()
	{
	}

	[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__35))]
	public IEnumerator<BoardGrid> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
