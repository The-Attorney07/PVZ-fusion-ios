using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameLevel;
using GameLevel.OnLine;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CustomButton_enterGame : TheButton
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CLoadOnlineLevelAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CustomButton_enterGame _003C_003E4__this;

		private UniTask<CustomLevelData>.Awaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnPointerClick_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public CustomButton_enterGame _003C_003E4__this;

		public PointerEventData eventData;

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

	public TextMeshProUGUI levelName;

	public GameObject trophy;

	public CustomLevelData levelData;

	public GameLevel.LevelData _levelData;

	public SerializedLevelData serializedLevel;

	public Image icon;

	public bool useOriginalAction;

	private OnlineLevelInfo onlineLevelInfo;

	private bool isOnlineLevel;

	public void SetOnlineLevelInfo(OnlineLevelInfo levelInfo)
	{
	}

	[AsyncStateMachine(typeof(_003COnPointerClick_003Ed__10))]
	public override void OnPointerClick(PointerEventData eventData)
	{
	}

	[AsyncStateMachine(typeof(_003CLoadOnlineLevelAsync_003Ed__11))]
	private UniTask LoadOnlineLevelAsync()
	{
		return default(UniTask);
	}

	public void Init(string name, PlantType icon)
	{
	}
}
