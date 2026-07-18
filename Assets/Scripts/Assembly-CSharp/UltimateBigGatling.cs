using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

public class UltimateBigGatling : BigGatling
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CMoreShoot_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public UltimateBigGatling _003C_003E4__this;

		public CancellationTokenSource token;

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

	public ParticleSystem shootFire;

	public ParticleSystem shootFire2;

	public Color startColor1;

	public Color startColor2;

	public Color endColor1;

	public Color endColor2;

	private CancellationTokenSource CancellationTokenSource;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	private void OnPlantInjued(object obj)
	{
	}

	private void StartBigShoot()
	{
	}

	[AsyncStateMachine(typeof(_003CMoreShoot_003Ed__12))]
	private void MoreShoot(CancellationTokenSource token)
	{
	}

	public void OnBigShoot()
	{
	}

	private void CheckCollidersInSector()
	{
	}

	public void EndBigShoot()
	{
	}

	public void GetEnergy(int value)
	{
	}

	protected override void ModifyAttackSpeed()
	{
	}

	public void ShootInterval()
	{
	}

	protected override void PlantShootUpdate()
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	private void Shoot()
	{
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}
}
