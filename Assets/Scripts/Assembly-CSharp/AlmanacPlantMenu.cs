using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class AlmanacPlantMenu : AlmanacSecondMenu
{
	[CompilerGenerated]
	private sealed class _003CPerformSearchDelayed_003Ed__37 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AlmanacPlantMenu _003C_003E4__this;

		public string searchText;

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
		public _003CPerformSearchDelayed_003Ed__37(int _003C_003E1__state)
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

	[Header("卡牌设置")]
	public RectTransform basicCardHead2;

	[Header("图鉴展示项")]
	public AlmanacPlantWindow window;

	public GameObject button_lookMix;

	public GameObject button_lookBack;

	[Header("资源")]
	public GameObject cardPrefab;

	[Header("其他显示")]
	public TextMeshProUGUI tips;

	public UnityEvent<PlantType> onClickPlantCard;

	private readonly Stack<PlantType> plantStack;

	[Header("输入相关")]
	private Coroutine _searchCoroutine;

	private readonly float _searchDelay;

	private readonly List<string> Tips;

	protected override void Awake()
	{
	}

	private void Update()
	{
	}

	private void InitCards()
	{
	}

	private void SetCard(Transform parent, PlantType thePlantType)
	{
	}

	public void ClassicMix(PlantType thePlantType)
	{
	}

	private void ShowPlants(List<PlantType> plantTypes)
	{
	}

	public void SelectCard(AlmanacCardUI card)
	{
	}

	public void ShowPlants(Func<PlantType, bool> condition)
	{
	}

	public void LookMix()
	{
	}

	public void BackLook()
	{
	}

	public void LookFirst()
	{
	}

	public void LookSuper()
	{
	}

	public void LookUlti()
	{
	}

	public void LookTravelUlti(bool isStrongUltimate)
	{
	}

	public void LookTower()
	{
	}

	public void LookIron()
	{
	}

	public void LookNut()
	{
	}

	public void LookUnlocked()
	{
	}

	public void LookWater()
	{
	}

	public void LookColorFul()
	{
	}

	public void LookWhite()
	{
	}

	public void LookFly()
	{
	}

	public void LookMagnet()
	{
	}

	public void LookBig()
	{
	}

	public void LookGold()
	{
	}

	public void LookRed()
	{
	}

	public void SearchChanged(TMP_InputField inputField)
	{
	}

	[IteratorStateMachine(typeof(_003CPerformSearchDelayed_003Ed__37))]
	private IEnumerator PerformSearchDelayed(string searchText)
	{
		return null;
	}

	private void PerformSearch(string searchText)
	{
	}
}
