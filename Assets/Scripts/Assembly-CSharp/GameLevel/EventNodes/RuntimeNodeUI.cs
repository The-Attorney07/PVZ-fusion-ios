using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using com.cyborgAssets.inspectorButtonPro;

namespace GameLevel.EventNodes
{
	public class RuntimeNodeUI : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CWaitSettingKey_003Ed__43 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<KeyCode> _003C_003Et__builder;

			public CancellationToken cancellationToken;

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

		[Header("UI组件")]
		public Image backgroundImage;

		public TextMeshProUGUI titleText;

		public RectTransform inputPortsContainer;

		public RectTransform outputPortsContainer;

		public RectTransform valueEditContainer;

		public RectTransform splitLine_mid;

		public RectTransform splitLine_lower;

		[Header("预制体")]
		public GameObject LeftPortPrefab;

		public GameObject rightPortPrefab;

		public GameObject inputFieldPrefab;

		public GameObject togglePrefab;

		public GameObject dropdownPrefab;

		public TheButton buttonPrefab;

		[SerializeReference]
		private EventNodeBase _node;

		private RectTransform rectTransform;

		private TMP_InputField valueInputField;

		[SerializeField]
		private bool isDragging;

		[SerializeField]
		private List<RuntimePortUI> ports;

		[Header("选中状态")]
		[SerializeField]
		private bool isSelected;

		private Outline outline;

		private Vector2 thisNodeInitialPosition;

		public EventNodeBase Node { get; private set; }

		public RuntimeEventNodeEditor Editor { get; private set; }

		public RectTransform RectTransform => null;

		public bool IsSelected
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		public void Initialize(EventNodeBase node, RuntimeEventNodeEditor editor)
		{
		}

		[ProButton]
		private void UpdateDisplay(int extraCount)
		{
		}

		private void CreatePorts(PortDefinition[] ports, RectTransform container, bool isInput)
		{
		}

		private bool IsPointerOverInputField(PointerEventData eventData)
		{
			return false;
		}

		private bool IsPointerOverPort(PointerEventData eventData)
		{
			return false;
		}

		private void UpdateSelectionVisual()
		{
		}

		private int CreateValueEditUI(EventNodeBase node)
		{
			return 0;
		}

		private void CreateKeyEditorUI(RectTransform container, OnKeyPressNode keyNode)
		{
		}

		[AsyncStateMachine(typeof(_003CWaitSettingKey_003Ed__43))]
		private UniTask<KeyCode> WaitSettingKey(CancellationToken cancellationToken)
		{
			return default(UniTask<KeyCode>);
		}

		private void CreateIntInputField(RectTransform container, IntValueNode node)
		{
		}

		private void CreateStringInputField(RectTransform container, StringValueNode node)
		{
		}

		private void CreateFloatInputField(RectTransform container, FloatValueNode node)
		{
		}

		private void CreateBoolToggle(RectTransform container, BoolValueNode node)
		{
		}

		private void EnsureToggleReceivesEvents(Toggle toggle)
		{
		}

		private void EnsureInputFieldReceivesEvents(TMP_InputField inputField)
		{
		}

		private void CreatePlantTypeListEditorUI(RectTransform container, SinglePlantTypeListNode plantNode)
		{
		}

		private void CreatePlantTypeValueEditorUI(RectTransform container, PlantTypeValueNode plantNode)
		{
		}

		private void CreateZombieTypeValueEditorUI(RectTransform container, ZombieTypeValueNode zombieNode)
		{
		}

		private void CreateTravelEntryEditUI(RectTransform container, PlantTypeListStorageNode node)
		{
		}

		private void CreateTravelEntryEditUI(RectTransform container, GetTravelEntryNode node)
		{
		}

		public void OnPointerClick(PointerEventData eventData)
		{
		}

		public void OnDrag(PointerEventData eventData)
		{
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
		}

		public void OnEndDrag(PointerEventData eventData)
		{
		}

		private void ShowContextMenuAtPosition(PointerEventData eventData)
		{
		}

		public RectTransform GetPortRect(string portName, bool isInput)
		{
			return null;
		}
	}
}
