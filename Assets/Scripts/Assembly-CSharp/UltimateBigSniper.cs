using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class UltimateBigSniper : Shooter
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CKillLine_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public UltimateBigSniper _003C_003E4__this;

		public bool quick;

		private List<LineRenderer> _003ClasersToDestroy_003E5__2;

		private float _003Ctimer_003E5__3;

		private Color _003Ccolor_003E5__4;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const float ExtraLaserAngleOffset = 10f;

	private const float LaserRangeMultiplier = 2f;

	private const int BerzerkerThreshold = 500;

	private const int BerzerkerImmuneThreshold = 1000;

	public Transform headPos;

	public GameObject laserPrefab;

	public Transform laserStart;

	[SerializeField]
	private List<LineRenderer> allLasers;

	private float angle;

	private readonly float maxAngle;

	protected override void Update()
	{
	}

	protected override void PlantShootUpdate()
	{
	}

	private int GetAttackDamage()
	{
		return 0;
	}

	private float CalculateBaseDamage()
	{
		return 0f;
	}

	private float ApplyLowHealthBonus(float dmg)
	{
		return 0f;
	}

	private float ApplyUltimateBuffs(float dmg)
	{
		return 0f;
	}

	private void ConsumeHealthIfHigh()
	{
	}

	protected override int GetDamage(int damage)
	{
		return 0;
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	private void DrawLines()
	{
	}

	private void DrawLine(Vector2 start, Vector2 end, bool isExtra, GameObject prefab = null)
	{
	}

	private void FadeLine()
	{
	}

	[AsyncStateMachine(typeof(_003CKillLine_003Ed__22))]
	private void KillLine(bool quick)
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	private void RestShoots()
	{
	}

	private void HitZombies(Vector2 startPositon, float angle, PlantType hitType = PlantType.Nothing)
	{
	}

	private void LookAtTargetPlant()
	{
	}

	private float CalculateAngle(Vector2 targetPosition)
	{
		return 0f;
	}

	private float ClampAngle(float angle, float maxAngle)
	{
		return 0f;
	}

	private bool CanHitZombie(Zombie zombie)
	{
		return false;
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}

	protected override bool Instead(int theDamage)
	{
		return false;
	}

	public override bool OnClicked(Mouse mouse)
	{
		return false;
	}

	public override void SetTargetByMouse(Mouse mouse)
	{
	}

	private void ValidateTargetPlant()
	{
	}
}
