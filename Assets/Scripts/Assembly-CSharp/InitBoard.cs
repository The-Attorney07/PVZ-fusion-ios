using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class InitBoard : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDecreaseVolume_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CDecreaseVolume_003Ed__14(int _003C_003E1__state)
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
	private sealed class _003CDisLookTheLawn_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Vector3 target;

		public GameObject obj;

		public float moveSpeed;

		public InitBoard _003C_003E4__this;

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
		public _003CDisLookTheLawn_003Ed__27(int _003C_003E1__state)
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
	private sealed class _003CLookTheLawn_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public InitBoard _003C_003E4__this;

		public Vector3 target;

		public GameObject obj;

		public float moveSpeed;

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
		public _003CLookTheLawn_003Ed__26(int _003C_003E1__state)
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
	private sealed class _003CMoveDirection_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float distance;

		public GameObject obj;

		public int direction;

		private float _003Cduration_003E5__2;

		private Vector3 _003CendPosition_003E5__3;

		private Vector3 _003CstartPosition_003E5__4;

		private float _003CelapsedTime_003E5__5;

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
		public _003CMoveDirection_003Ed__22(int _003C_003E1__state)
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
	private sealed class _003CMoveMowers_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject mower;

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
		public _003CMoveMowers_003Ed__16(int _003C_003E1__state)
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
	private sealed class _003CMoveObject_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject obj;

		public Vector3 endPos;

		public float speed;

		public InitBoard _003C_003E4__this;

		public string direction;

		private Vector3 _003CstartPos_003E5__2;

		private float _003CmoveTime_003E5__3;

		private float _003CelapsedTime_003E5__4;

		private TextMeshProUGUI _003ClevelText_003E5__5;

		private Color _003Ccolor_003E5__6;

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
		public _003CMoveObject_003Ed__11(int _003C_003E1__state)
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

	private Board board;

	public static InitBoard Instance;

	public bool lookingLawn;

	private bool moving;

	private Vector2 cameraPosition;

	private void Awake()
	{
	}

	private void QuickInGame()
	{
	}

	public void StartInit()
	{
	}

	public void ContinueLevel()
	{
	}

	private void RightMoveCamera()
	{
	}

	private void LeftMoveCamera()
	{
	}

	[IteratorStateMachine(typeof(_003CMoveObject_003Ed__11))]
	private IEnumerator MoveObject(Vector3 endPos, float speed, string direction, GameObject obj)
	{
		return null;
	}

	private void MoveOverEvent(string direction)
	{
	}

	public void InitMower()
	{
	}

	[IteratorStateMachine(typeof(_003CDecreaseVolume_003Ed__14))]
	private IEnumerator DecreaseVolume()
	{
		return null;
	}

	private void ReadySetPlant()
	{
	}

	[IteratorStateMachine(typeof(_003CMoveMowers_003Ed__16))]
	private IEnumerator MoveMowers(GameObject mower)
	{
		return null;
	}

	private float EaseInOut(float t)
	{
		return 0f;
	}

	private bool CheckIfOptionalCard()
	{
		return false;
	}

	public void InitSelectUI()
	{
	}

	private void PreSelectCard()
	{
	}

	public CardUI PreSelect(PlantType theSeedType)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CMoveDirection_003Ed__22))]
	private IEnumerator MoveDirection(GameObject obj, float distance, int direction)
	{
		return null;
	}

	private void ShowUI()
	{
	}

	public void RemoveUI()
	{
	}

	public void LookLawn()
	{
	}

	[IteratorStateMachine(typeof(_003CLookTheLawn_003Ed__26))]
	private IEnumerator LookTheLawn(Vector3 target, GameObject obj, float moveSpeed)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CDisLookTheLawn_003Ed__27))]
	private IEnumerator DisLookTheLawn(Vector3 target, GameObject obj, float moveSpeed)
	{
		return null;
	}

	private void Update()
	{
	}

	private void InitZombieFromList()
	{
	}

	private void ResetLayer(GameObject obj, int baseLayer)
	{
	}

	private void AddCard()
	{
	}

	public CardUI CreateCard(PlantType theSeedType, bool shadow = true)
	{
		return null;
	}

	public CardUI CreateCard(FunctionCardType functionCardType)
	{
		return null;
	}

	public IZECard CreateCard(ZombieType theSeedType, bool shadow = true)
	{
		return null;
	}
}
