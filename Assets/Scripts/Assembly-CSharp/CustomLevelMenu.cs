using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class CustomLevelMenu : BaseMenu
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CLoadOnlineFiles_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public CustomLevelMenu _003C_003E4__this;

		private UniTask<int>.Awaiter _003C_003Eu__1;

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

	public CustomButton_enterGame sampleLevel;

	public GameObject samplePage;

	public Transform pageHead;

	private bool loading;

	private List<CustomButton_enterGame> levels;

	public List<Transform> containers;

	public static bool local;

	protected override void Awake()
	{
	}

	public void ReloadFiles()
	{
	}

	[AsyncStateMachine(typeof(_003CLoadOnlineFiles_003Ed__9))]
	public void LoadOnlineFiles()
	{
	}

	private void InitOnlineWindow()
	{
	}

	private void InitLocalWindows()
	{
	}

	public void OpenFile()
	{
	}

	public void LookAll()
	{
	}

	public void Shooting()
	{
	}

	public void ScaryPot()
	{
	}

	public void IZ()
	{
	}

	public void SuperRandom()
	{
	}
}
