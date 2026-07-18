using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameLevel.OnLine;

namespace GameLevel
{
	public class LevelManager
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CLoadOnlineLevelListAsync_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

			private UniTask<OnlineLevelListResponse>.Awaiter _003C_003Eu__1;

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
		private struct _003CLoadSingleOnlineLevelAsync_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<CustomLevelData> _003C_003Et__builder;

			public string levelId;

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

		private static LevelRegistry registry;

		private static LevelLoader loader;

		private static LevelSaver saver;

		private static LevelDeleter deleter;

		private static OnlineLevelLoader onlineLoader;

		public static List<OnlineLevelInfo> onlineLevelInfos;

		static LevelManager()
		{
		}

		private static void Initialize()
		{
		}

		public static void Active()
		{
		}

		public static void ReLoad()
		{
		}

		public static void Clear()
		{
		}

		public static bool TryGetLevelData(LevelType level, int levelNumber, out LevelData levelData)
		{
			levelData = null;
			return false;
		}

		public static bool TryGetLevelData(out LevelData levelData)
		{
			levelData = null;
			return false;
		}

		public static List<CustomLevelData> GetAllDynamicLevels()
		{
			return null;
		}

		public static void SaveLevelData(SerializedLevelData serializedLevelData)
		{
		}

		public static bool DeleteLevelData(LevelType levelType, int levelNumber, bool file = true)
		{
			return false;
		}

		public static List<OnlineLevelInfo> GetOnlineLevelInfos()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CLoadOnlineLevelListAsync_003Ed__17))]
		public static UniTask<int> LoadOnlineLevelListAsync()
		{
			return default(UniTask<int>);
		}

		[AsyncStateMachine(typeof(_003CLoadSingleOnlineLevelAsync_003Ed__18))]
		public static UniTask<CustomLevelData> LoadSingleOnlineLevelAsync(string levelId)
		{
			return default(UniTask<CustomLevelData>);
		}
	}
}
