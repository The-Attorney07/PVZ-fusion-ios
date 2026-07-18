using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

public class BigGardenPlant : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CGrow_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BigGardenPlant _003C_003E4__this;

		private float _003CtargetScale_003E5__2;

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
		public _003CGrow_003Ed__27(int _003C_003E1__state)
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

	[Header("属性")]
	public PlantType thePlantType;

	public int theColumn;

	public int theRow;

	[Header("引用")]
	public GameObject bubble;

	public GameObject body;

	public Animator anim;

	public Garden garden;

	public SortingGroup sortingGroup;

	public TreasureCardData data;

	public List<SpriteRenderer> spriteRenderers;

	[Header("培养属性")]
	public ToolType needTool;

	public bool satisfied;

	public long nextTime;

	public int stage;

	public int waterLevel;

	public int cultivateLevel;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void DemandUpdae()
	{
	}

	public void Cultivated(ToolType tool)
	{
	}

	private void GiveAward(ItemType itemType)
	{
	}

	public void HighLight(float light)
	{
	}

	public static BigGardenPlant CreatePlant(Garden garden, PlantType thePlantType, int theColumn, int theRow)
	{
		return null;
	}

	public static Vector3 GetPosition(Garden garden, int theColumn, int theRow)
	{
		return default(Vector3);
	}

	private void GetSpriteRenderers(GameObject obj)
	{
	}

	private void UpdateBubbleSprite()
	{
	}

	[IteratorStateMachine(typeof(_003CGrow_003Ed__27))]
	private IEnumerator Grow()
	{
		return null;
	}
}
