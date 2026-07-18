using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameLevel;
using GameLevel.OnLine;
using TMPro;
using UnityEngine.Networking;

public class CustomOnlineMenu : BaseMenu
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CDeleteLevelAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<OnlineLevelApiResponse> _003C_003Et__builder;

		public string levelId;

		public CustomOnlineMenu _003C_003E4__this;

		private UnityWebRequest _003Crequest_003E5__2;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CStart_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public CustomOnlineMenu _003C_003E4__this;

		private UniTask<string>.Awaiter _003C_003Eu__1;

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
	private struct _003CUpLoadLevel_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public CustomOnlineMenu _003C_003E4__this;

		private UniTask<OnlineLevelApiResponse>.Awaiter _003C_003Eu__1;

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
	private struct _003CUpdateLevelAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<OnlineLevelApiResponse> _003C_003Et__builder;

		public string levelId;

		public string levelName;

		public string authorName;

		public SerializedLevelData serializedLevelData;

		public CustomOnlineMenu _003C_003E4__this;

		private UnityWebRequest _003Crequest_003E5__2;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUploadLevelAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<OnlineLevelApiResponse> _003C_003Et__builder;

		public SerializedLevelData serializedLevelData;

		public string levelName;

		public string authorName;

		public CustomOnlineMenu _003C_003E4__this;

		private UnityWebRequest _003Crequest_003E5__2;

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

	public CustomLevelData levelData;

	public SerializedLevelData serializedLevelData;

	public TextMeshProUGUI title;

	public TextMeshProUGUI title2;

	private string levelId;

	private bool local;

	private static float time;

	private static string QQ_Group;

	private string ApiKey => null;

	[AsyncStateMachine(typeof(_003CStart_003Ed__8))]
	private void Start()
	{
	}

	public void EnterGame()
	{
	}

	public void EditLevel()
	{
	}

	public void DeleteLevel()
	{
	}

	[AsyncStateMachine(typeof(_003CUpLoadLevel_003Ed__12))]
	public void UpLoadLevel()
	{
	}

	[AsyncStateMachine(typeof(_003CUploadLevelAsync_003Ed__15))]
	public UniTask<OnlineLevelApiResponse> UploadLevelAsync(string levelName, string authorName, SerializedLevelData serializedLevelData)
	{
		return default(UniTask<OnlineLevelApiResponse>);
	}

	[AsyncStateMachine(typeof(_003CUpdateLevelAsync_003Ed__16))]
	public UniTask<OnlineLevelApiResponse> UpdateLevelAsync(string levelId, string levelName = null, string authorName = null, SerializedLevelData serializedLevelData = null)
	{
		return default(UniTask<OnlineLevelApiResponse>);
	}

	[AsyncStateMachine(typeof(_003CDeleteLevelAsync_003Ed__17))]
	public UniTask<OnlineLevelApiResponse> DeleteLevelAsync(string levelId)
	{
		return default(UniTask<OnlineLevelApiResponse>);
	}
}
