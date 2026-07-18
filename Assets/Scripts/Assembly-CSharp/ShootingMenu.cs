using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;

public class ShootingMenu : BaseMenu
{
	[CompilerGenerated]
	private sealed class _003CStart_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ShootingMenu _003C_003E4__this;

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
		public _003CStart_003Ed__3(int _003C_003E1__state)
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

	public List<ShootingSelectWindow> shootingSelectWindows;

	public List<TextMeshProUGUI> refreshCount;

	protected override void Awake()
	{
	}

	[IteratorStateMachine(typeof(_003CStart_003Ed__3))]
	private IEnumerator Start()
	{
		return null;
	}

	private void InitBuff()
	{
	}

	private void Update()
	{
	}

	public void Refresh()
	{
	}

	public void Cancel()
	{
	}

	public void SelectOption(ShootingSelectWindow shootingSelectWindow)
	{
	}

	private bool TryUpgradePlant(PlantType originalPlant, PlantType targetPlantType, out Plant newPlant)
	{
		newPlant = null;
		return false;
	}
}
