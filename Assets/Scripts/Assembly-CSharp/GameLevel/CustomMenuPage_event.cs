using GameLevel.EventNodes;
using TMPro;
using UnityEngine;

namespace GameLevel
{
	public class CustomMenuPage_event : CustomMenu_page
	{
		[Header("节点编辑器")]
		public RectTransform nodeEditorPanel;

		public RectTransform nodeCanvasContainer;

		public EventNodeCanvas eventNodeCanvas;

		public GameObject nodePrefab;

		public GameObject portPrefab;

		public RectTransform connectionContainer;

		public GameObject contextMenuPrefab;

		[Header("信息显示（可选）")]
		public TextMeshProUGUI nodeCountText;

		private RuntimeEventNodeEditor nodeEditor;

		public override void LoadOriginalSettings()
		{
		}

		private void InitializeNodeEditor()
		{
		}

		private void UpdateNodeCount()
		{
		}

		private Transform CreateNodeContainer()
		{
			return null;
		}

		private Transform CreateConnectionContainer()
		{
			return null;
		}

		public override void OnExport()
		{
		}
	}
}
