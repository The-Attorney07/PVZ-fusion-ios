using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BoardAction
{
	[CompilerGenerated]
	private sealed class _003CFireLineDamage_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int damage;

		public BoardAction _003C_003E4__this;

		public int theFireRow;

		public PlantType fromType;

		public bool fix;

		public Action<Zombie> action;

		private int _003Ci_003E5__2;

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
		public _003CFireLineDamage_003Ed__6(int _003C_003E1__state)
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

	public void SetDoom(int theColumn, int theRow, bool setPit, bool iceDoom = false, Vector2 position = default(Vector2), int damage = 1800, int effect = 0, Action<Zombie> action = null, bool existParticle = true, PlantType fromType = PlantType.Nothing)
	{
	}

	public void SetSmallDoom(Vector2 position, int theRow, Team team, int damage = 1800)
	{
	}

	public void CreateFreeze(Vector2 pos, float timer = 4f)
	{
	}

	public void CreateFireLineVision(int theRow)
	{
	}

	public void CreateFireLine(int theFireRow, int damage = 1800, bool fromZombie = false, bool fix = false, bool shake = true, Action<Zombie> action = null, PlantType fromType = PlantType.Nothing)
	{
	}

	[IteratorStateMachine(typeof(_003CFireLineDamage_003Ed__6))]
	private IEnumerator FireLineDamage(int theFireRow, int damage, bool fix, Action<Zombie> action, PlantType fromType)
	{
		return null;
	}

	private void CreateFireAnim(int row)
	{
	}

	public Bullet FirePeas(Bullet ob, Plant torch, int damage, BulletType theBulletType)
	{
		return null;
	}

	public Crater SetPit(int theColumn, int theRow)
	{
		return null;
	}

	public BombCherry CreateCherryExplode(Vector2 v, int theRow, CherryBombType bombType = CherryBombType.Normal, int damage = 1800, PlantType fromType = PlantType.Nothing, Action<Zombie> action = null, bool immediately = true)
	{
		return null;
	}
}
