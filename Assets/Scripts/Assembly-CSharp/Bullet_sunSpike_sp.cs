using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;

public class Bullet_sunSpike_sp : Bullet_sunSpike
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CHitZombie_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public Zombie zombie;

		public Bullet_sunSpike_sp _003C_003E4__this;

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

	[AsyncStateMachine(typeof(_003CHitZombie_003Ed__0))]
	protected override void HitZombie(Zombie zombie)
	{
	}

	public override void HitLand()
	{
	}

	protected override void SetPenetrationTime()
	{
	}
}
