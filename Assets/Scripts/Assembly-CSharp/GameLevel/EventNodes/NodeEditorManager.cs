using UnityEngine;

namespace GameLevel.EventNodes
{
	public class NodeEditorManager : MonoBehaviour
	{
		[Header("编辑器设置")]
		[SerializeField]
		private GameObject editorPanel;

		[SerializeField]
		private KeyCode toggleKey;

		[SerializeField]
		[Header("数据")]
		private SerializedLevelData levelData;

		private RuntimeEventNodeEditor editor;

		private bool isVisible;

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void ToggleEditor()
		{
		}

		public void SetLevelData(SerializedLevelData data)
		{
		}

		public void SaveToLevelData()
		{
		}
	}
}
