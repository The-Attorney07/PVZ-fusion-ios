using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameLevel.EventNodes
{
	public class EventNodeCanvas : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IScrollHandler, IPointerClickHandler
	{
		[Header("变换目标")]
		public RectTransform targetTransform;

		[Header("设置")]
		public float minZoom;

		public float maxZoom;

		public float zoomSpeed;

		[Header("右键菜单")]
		public EventNodeContextMenu contextMenu;

		[Header("框选")]
		public RectTransform selectionRect;

		public Image selectionRectImage;

		public Color selectionColor;

		private float currentZoom;

		private Vector2 panOffset;

		private bool isDragging;

		private bool isBoxSelecting;

		private Vector2 boxSelectionStart;

		private Vector2 boxSelectionEnd;

		private void Start()
		{
		}

		private void InitializeSelectionRect()
		{
		}

		public Vector2 GetPositionOnCanvas(PointerEventData eventData)
		{
			return default(Vector2);
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
		}

		public void OnDrag(PointerEventData eventData)
		{
		}

		public void OnEndDrag(PointerEventData eventData)
		{
		}

		public void OnPointerClick(PointerEventData eventData)
		{
		}

		public void OnScroll(PointerEventData eventData)
		{
		}

		private void UpdatePan()
		{
		}

		public void ResetView()
		{
		}

		public float GetZoom()
		{
			return 0f;
		}

		public void SetZoom(float zoom)
		{
		}

		private void UpdateSelectionBox()
		{
		}

		private void SelectNodesInBox()
		{
		}

		private bool IsPointerOverUI(PointerEventData eventData)
		{
			return false;
		}
	}
}
