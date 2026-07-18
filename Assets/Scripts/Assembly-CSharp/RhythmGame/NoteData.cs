using System;

namespace RhythmGame
{
	[Serializable]
	public class NoteData
	{
		public float time;

		public int track;

		public NoteType type;

		[NonSerialized]
		public bool spawned;

		public float endTime;

		public float duration => 0f;
	}
}
