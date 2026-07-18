using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BejeweledManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CFakeExchange_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BejeweledManager _003C_003E4__this;

		public Plant plant1;

		public Plant plant2;

		private Vector3 _003Cposition1_003E5__2;

		private Vector3 _003Cposition2_003E5__3;

		private float _003Cspeed_003E5__4;

		private float _003Ctimer_003E5__5;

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
		public _003CFakeExchange_003Ed__29(int _003C_003E1__state)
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

	public static BejeweledManager Instance;

	public Board board;

	public Plant plantSelected;

	public Vector2 firstPosition;

	public float tipTime;

	public float bejeweledTimer;

	public readonly List<PlantType> currentPlants;

	public List<Plant> plantToFall;

	public List<Plant> plantToMove;

	public List<Plant> plantToMatch;

	public HashSet<Plant> plantToClear;

	public int combo;

	private bool fakeMoving;

	private readonly float moveSpeed;

	private int maxColumn;

	private readonly Dictionary<int, int> pitchDic;

	public List<List<PlantType>> Upgrades;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void FillBankOptimized()
	{
	}

	private void MoveRestPlantsInBejaw()
	{
	}

	private void SupplyPlantsInBejaw()
	{
	}

	private void MatchPlantUpdate()
	{
	}

	private void ClearPlant(Plant plant)
	{
	}

	private void SetPlantFall(Plant plant)
	{
	}

	private void FallingPlantUpdate()
	{
	}

	private void MovePlantUpdate()
	{
	}

	private void InputUpdate()
	{
	}

	private bool TryExchangePlant(Plant plant1, Plant plant2)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CFakeExchange_003Ed__29))]
	private IEnumerator FakeExchange(Plant plant1, Plant plant2)
	{
		return null;
	}

	private bool CheckMatch(Plant plant, bool tip = false)
	{
		return false;
	}

	private bool CheckSwapMatch(Plant plant1, Plant plant2, bool tip)
	{
		return false;
	}

	private bool CheckPlantMatch(Plant plant, bool tip)
	{
		return false;
	}

	private void BejeweledUpdate()
	{
	}

	public void RefrashBejeweldPlant()
	{
	}

	public void SetBejeweledPlant()
	{
	}

	private Plant SetPlant(int theColumn, int theRow, float offset = 10f)
	{
		return null;
	}

	private Plant SetPlantWithoutMatches(int theColumn, int theRow, float offset = 10f)
	{
		return null;
	}

	private void HeighLightPlant(List<Plant> plants)
	{
	}

	private void ExchangePlant(Plant plant1, Plant plant2)
	{
	}

	public PlantType GetBejeweledPlant()
	{
		return default(PlantType);
	}

	private int GetIndexFromUpgrades(PlantType thePlantType)
	{
		return 0;
	}

	private void InitPlants()
	{
	}

	private void Skill_1(Plant plant, bool upgraded)
	{
	}

	private void Skill_2(Plant plant, bool upgraded)
	{
	}

	private void Skill_3(Plant plant, bool upgraded)
	{
	}

	private void Skill_4(Plant plant, bool upgraded)
	{
	}

	private void Skill_5(Plant plant, bool upgraded)
	{
	}
}
