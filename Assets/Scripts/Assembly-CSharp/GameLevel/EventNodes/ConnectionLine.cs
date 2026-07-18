using UnityEngine;
using UnityEngine.UI;

namespace GameLevel.EventNodes
{
	public class ConnectionLine : MaskableGraphic
	{
		[Header("设置")]
		public float lineThickness;

		private RectTransform sourcePortRect;

		private RectTransform targetPortRect;

		private Vector2 offset;

		public NodeConnection Connection { get; private set; }

		public RuntimeEventNodeEditor Editor { get; set; }

		public bool IsTempLine { get; set; }

		public Vector2 TempTargetPosition { get; set; }

		public void Initialize(NodeConnection conn, RuntimeEventNodeEditor editor)
		{
		}

		private RectTransform FindPortRect(RuntimeNodeUI nodeUI, string portName, bool isInput)
		{
			return null;
		}

		public void UpdateLinePosition()
		{
		}

		private void UpdateTempLinePosition()
		{
		}

		public void SetSourcePort(RectTransform sourcePortRect)
		{
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
		}

		private Vector2 CalculateBezierPoint(float t, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
		{
			return default(Vector2);
		}

		private Vector2 GetLocalPoint(Vector3 worldPos)
		{
			return default(Vector2);
		}

		private void Update()
		{
		}
	}
}
