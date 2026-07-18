using System.Collections.Generic;
using UnityEngine;

namespace GameLevel.EventNodes
{
	public class RuntimeEventNodeEditor : MonoBehaviour
	{
		private class PortData
		{
			public string nodeId;

			public string portName;

			public PortType portType;

			public bool isInput;

			public RuntimeNodeUI nodeUI;
		}

		public static RuntimeEventNodeEditor Instance;

		[Header("UI容器")]
		public RectTransform nodeContainer;

		public RectTransform connectionContainer;

		[Header("预制体")]
		public GameObject nodePrefab;

		public GameObject portPrefab;

		[Header("设置")]
		public float zoom;

		public Vector2 scrollPosition;

		[Header("数据")]
		public EventNodeGraph graph;

		public Dictionary<string, RuntimeNodeUI> nodeUIs;

		private List<ConnectionLine> connectionLines;

		private ConnectionLine tempConnectionLine;

		private bool isDraggingNode;

		private string draggingNodeId;

		private PortData draggingPort;

		private Vector2 dragOffset;

		[Header("多选的节点")]
		public bool isDraggingMultiple;

		public List<RuntimeNodeUI> selectedNodes;

		public Dictionary<RuntimeNodeUI, Vector2> draggedNodesInitialPositions;

		[Header("剪贴板")]
		private List<EventNodeBase> clipboardNodes;

		private List<NodeConnection> clipboardConnections;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		public void Initialize(EventNodeGraph nodeGraph)
		{
		}

		private void ClearEditor()
		{
		}

		private void LoadGraph()
		{
		}

		private void CreateNodeUI(EventNodeBase node)
		{
		}

		private void CreateConnectionUI(NodeConnection connection)
		{
		}

		public void AddNode(string nodeType, Vector2 position)
		{
		}

		public void DeleteNode(string nodeId)
		{
		}

		public void StartPortDrag(RuntimeNodeUI nodeUI, PortDefinition port, bool isInput)
		{
		}

		private void CreateTempConnectionLine()
		{
		}

		public void UpdateTempConnectionLine()
		{
		}

		public void DestroyTempConnectionLine()
		{
		}

		public void EndPortDrop(RuntimeNodeUI targetNodeUI, PortDefinition targetPort, bool isInput)
		{
		}

		public void UpdateConnectionPositions()
		{
		}

		public void CreateNodeByType(string nodeTypeName, Vector2 position)
		{
		}

		public RuntimeNodeUI GetNodeUI(string nodeId)
		{
			return null;
		}

		private bool ArePortTypesCompatible(PortType sourceType, PortType targetType)
		{
			return false;
		}

		public void ShowContextMenuForPort(RuntimeNodeUI sourceNodeUI, PortDefinition sourcePort, bool isInput, Vector2 dragEndScreenPosition)
		{
		}

		public void ConnectNodes(RuntimeNodeUI sourceNodeUI, PortDefinition sourcePort, RuntimeNodeUI targetNodeUI, PortDefinition targetPort)
		{
		}

		public RuntimeNodeUI GetLatestNodeUI()
		{
			return null;
		}

		public void SelectNode(RuntimeNodeUI nodeUI, bool addToSelection = false)
		{
		}

		public void ToggleNodeSelection(RuntimeNodeUI nodeUI)
		{
		}

		public void DeselectAllNodes()
		{
		}

		public List<RuntimeNodeUI> GetSelectedNodes()
		{
			return null;
		}

		public RuntimeNodeUI GetFirstSelectedNode()
		{
			return null;
		}

		public bool HasSelectedNodes()
		{
			return false;
		}

		public bool HasClipboardContent()
		{
			return false;
		}

		public void CopySelectedNodes()
		{
		}

		public void PasteNodes()
		{
		}

		private EventNodeBase CloneNode(EventNodeBase source)
		{
			return null;
		}
	}
}
