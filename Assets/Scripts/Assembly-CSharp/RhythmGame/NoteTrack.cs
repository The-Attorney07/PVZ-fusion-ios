using System.Collections.Generic;
using UnityEngine;

namespace RhythmGame
{
	public class NoteTrack : MonoBehaviour
	{
		[Header("视觉配置")]
		public KeyCode keyCode;

		public Sprite trackSprite;

		public Sprite highlightSprite;

		public SpriteRenderer trackRenderer;

		public LineRenderer lineRenderer;

		public List<FallingNote> activeNotes;

		public FallingNote currentHoldNote;

		public int trackIndex;

		private void Start()
		{
		}

		public void AddNote(FallingNote note, NoteData noteData)
		{
		}

		public void RemoveNote(FallingNote note)
		{
		}

		public List<FallingNote> GetActiveNotes()
		{
			return null;
		}

		private void Update()
		{
		}

		private int GetTrackIndex()
		{
			return 0;
		}

		private void OnKeyDown()
		{
		}

		private void OnKeyUp()
		{
		}

		private void OnMouseDown()
		{
		}

		private FallingNote GetHoldNoteAtJudgmentLine()
		{
			return null;
		}

		private FallingNote FindBottomMostNote()
		{
			return null;
		}

		public void Highlight()
		{
		}

		public void ResetHighlight()
		{
		}
	}
}
