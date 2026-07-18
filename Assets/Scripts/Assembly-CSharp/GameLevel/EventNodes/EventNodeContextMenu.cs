using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using YieldAwaitable = Cysharp.Threading.Tasks.YieldAwaitable;

namespace GameLevel.EventNodes
{
	public class EventNodeContextMenu : MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CStart_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public EventNodeContextMenu _003C_003E4__this;

			private Vector3 _003CcurrentPos_003E5__2;

			private YieldAwaitable.Awaiter _003C_003Eu__1;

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

		[Header("UI组件")]
		public RectTransform menuPanel;

		public GameObject categoryItemPrefab;

		[Header("功能按钮")]
		public Button copyNodeButton;

		public Button pasteNodeButton;

		public Button deleteNodeButton;

		public Image copyNodeButtonImage;

		public Image pasteNodeButtonImage;

		public Image deleteNodeButtonImage;

		public Color disabledColor;

		public Color normalColor;

		[Header("设置")]
		public Color categoryColor;

		public Color categoryTextColor;

		private bool isPortConnectionMode;

		private PortType connectionPortType;

		private bool connectionIsInput;

		private RuntimeNodeUI connectionSourceNodeUI;

		private PortDefinition connectionSourcePort;

		private Vector2 portDragEndScreenPosition;

		private RuntimeEventNodeEditor editor;

		public bool isVisible;

		private bool menuStructureCreated;

		private readonly Dictionary<int, GameObject> currentshows;

		[SerializeField]
		private int[] positions;

		public static EventNodeContextMenu Instance { get; private set; }

		private void Awake()
		{
		}

		[AsyncStateMachine(typeof(_003CStart_003Ed__28))]
		private void Start()
		{
		}

		private void CreateFunctionButtons()
		{
		}

		public void InitializeMenuStructure()
		{
		}

		public void SetEditor(RuntimeEventNodeEditor editor)
		{
		}

		public void Show(Vector2 localPosition)
		{
		}

		public void ShowFilteredMenu(Vector2 localPosition, PortType portType, bool isInput, RuntimeNodeUI sourceNodeUI, PortDefinition sourcePort, Vector2 dragEndScreenPos)
		{
		}

		private void UpdateDeleteButtonState()
		{
		}

		private void UpdateCopyButtonState()
		{
		}

		private void UpdatePasteButtonState()
		{
		}

		public void Hide()
		{
		}

		private void CreateMenuStructure()
		{
		}

		private void CreateCategoryMenuItem(string categoryName, List<NodeTypeInfo> nodes, Transform parent)
		{
		}

		private void CollapseAllCategories()
		{
		}

		private void RefreshMenuDisplay()
		{
		}

		private void HideFunctionButtons()
		{
		}

		private void ShowFunctionButtons()
		{
		}

		private void FilterExistingMenuStructure(PortType portType, bool isInput, RuntimeNodeUI sourceNodeUI, PortDefinition sourcePort)
		{
		}

		private void FilterCategoryMenu(Transform categoryContainer, PortType portType, bool isInput, RuntimeNodeUI sourceNodeUI, PortDefinition sourcePort)
		{
		}

		private bool FilterNodeMenu(Transform nodeContainer, PortType portType, bool isInput, RuntimeNodeUI sourceNodeUI, PortDefinition sourcePort)
		{
			return false;
		}

		private string GetNodeTypeNameFromButton(Button button)
		{
			return null;
		}

		private void RestoreAllMenuItems()
		{
		}

		private void RestoreCategoryMenu(Transform categoryContainer)
		{
		}

		private void RestoreNodeMenu(Transform nodeContainer)
		{
		}

		private bool HasAvailablePort(NodeTypeInfo nodeType, PortType targetPortType, bool targetIsInput)
		{
			return false;
		}

		private PortDefinition FindAvailablePort(EventNodeBase node, PortType targetType, bool isInput)
		{
			return null;
		}

		private bool IsPortInUse(EventNodeBase node, PortDefinition port, bool isInput)
		{
			return false;
		}

		private void PositionCategoryContainer(RectTransform container, int level)
		{
		}

		private void CreateNodeMenuItem(NodeTypeInfo nodeType, Transform parent)
		{
		}

		private void CreateNode(string nodeTypeName)
		{
		}

		private Vector2 GetSpawnPosition()
		{
			return default(Vector2);
		}

		private void OnCopyNodeClicked()
		{
		}

		private void OnPasteNodeClicked()
		{
		}

		private void OnDeleteNodeClicked()
		{
		}
	}
}
