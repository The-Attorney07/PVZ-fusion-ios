using System;
using RhythmGame;
using UnityEngine;
using UnityEngine.UI;

namespace RhythmGameEditor
{
	public class NoteObject : MonoBehaviour
	{
		[Header("音符数据")]
		public NoteData noteData;

		public int noteIndex;

		[Header("渲染组件")]
		public UILine bodyLine;

		public Image headImage;

		[Header("Hold音符专用")]
		public GameObject tailObject;

		public UILine tailLine;

		public Image tailEndImage;

		[Header("拖动控制")]
		public bool isDraggingHead;

		public bool isDraggingTail;

		[Header("拖动回调")]
		public Action<int, Vector2, Vector2, bool> onDragWhole;

		public Action<int, Vector2, Vector2, bool> onDragTail;

		private Vector2 dragOffset;

		private Camera uiCamera;

		private TimelineRendererLineRenderer lineRenderer;

		public void Initialize(NoteData note, int index, Camera camera, TimelineRendererLineRenderer renderer)
		{
		}

		private void CreateNormalNoteVisuals()
		{
		}

		private void CreateHoldNoteVisuals()
		{
		}

		public void UpdatePosition()
		{
		}

		private UILine CreateLineRenderer(string name, Color color, float width)
		{
			return null;
		}

		private Image CreateCircleImage(string name, Color color, int size)
		{
			return null;
		}

		private Sprite CreateCircleSprite()
		{
			return null;
		}

		private UILine CreateLineRendererForParent(Transform parent, string name, Color color, float width)
		{
			return null;
		}

		private Image CreateCircleImageForParent(Transform parent, string name, Color color, int size)
		{
			return null;
		}

		public void SetHighlight(bool isHighlighted)
		{
		}

		public void StartDragHead(Vector2 mousePosition)
		{
		}

		public void StartDragTail(Vector2 mousePosition)
		{
		}

		public void OnDrag(Vector2 mousePosition, bool enableSnap)
		{
		}

		public void StopDrag()
		{
		}
	}
}
