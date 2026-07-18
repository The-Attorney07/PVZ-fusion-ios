using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MixedPlant : Plant
{
	[CompilerGenerated]
	private sealed class _003CFusionAnimation_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public List<GameObject> materials;

		public Vector2 centerPos;

		public MixedPlant _003C_003E4__this;

		public int column;

		public int row;

		public PlantType resultPlant;

		private float _003Cduration_003E5__2;

		private float _003CelapsedTime_003E5__3;

		private int _003CmaterialCount_003E5__4;

		private float[] _003CstartAngles_003E5__5;

		private float[] _003CstartRadius_003E5__6;

		private float _003CrotateSpeed_003E5__7;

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
		public _003CFusionAnimation_003Ed__4(int _003C_003E1__state)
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

	protected override void Start()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	public override void Crashed(int level = 0, int soundID = 0, Zombie zombie = null)
	{
	}

	public void CreateAnim(Board board, int theColumn, int theRow, PlantType thePlantType)
	{
	}

	[IteratorStateMachine(typeof(_003CFusionAnimation_003Ed__4))]
	private IEnumerator FusionAnimation(List<GameObject> materials, Vector2 centerPos, PlantType resultPlant, Board board, int column, int row)
	{
		return null;
	}
}
