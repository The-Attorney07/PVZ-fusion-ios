using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace ZenGarden
{
	public class GardenPlant : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CGrow_003Ed__39 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GardenPlant _003C_003E4__this;

			private Vector3 _003CoriginalScale_003E5__2;

			private Vector3 _003CtargetScale_003E5__3;

			private float _003CelapsedTime_003E5__4;

			private float _003Cduration_003E5__5;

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
			public _003CGrow_003Ed__39(int _003C_003E1__state)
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

		public GardenPlantData data;

		public bool ready;

		public bool preview;

		public bool onWheelBarrow;

		public float battleTimer;

		public Vector2 plantScale;

		public GameObject plantObject;

		public Transform plantTargetAxis;

		public Transform plantAxis;

		public Transform axis;

		public Animator anim;

		public SortingGroup sortingGroup;

		private GameObject info;

		private TextMeshPro infoText;

		private float timeUpdater;

		private float brightness;

		private float infoShowTime;

		private GameObject Bubble;

		[SerializeField]
		private List<SpriteRenderer> spriteRenderers;

		public long CurrentTime => 0L;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void FixedUpdate()
		{
		}

		private void BattleUpdate()
		{
		}

		private void GardenUpdate()
		{
		}

		private void Update()
		{
		}

		public void EnableInfo()
		{
		}

		private void UpdateInfo()
		{
		}

		private void DisableInfo()
		{
		}

		public void Die()
		{
		}

		public void SetBrightness(float b)
		{
		}

		public void SetColor(float r, float g, float b, float a)
		{
		}

		private void TimeUpdate()
		{
		}

		private void Ready()
		{
		}

		public void Watered(GardenToolType tool)
		{
		}

		public void Fertized(GardenToolType tool)
		{
		}

		public void Develop(GardenToolType tool)
		{
		}

		private void Prize()
		{
		}

		[IteratorStateMachine(typeof(_003CGrow_003Ed__39))]
		private IEnumerator Grow()
		{
			return null;
		}
	}
}
