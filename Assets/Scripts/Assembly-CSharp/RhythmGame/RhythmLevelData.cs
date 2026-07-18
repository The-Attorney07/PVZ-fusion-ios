using System;
using System.Collections.Generic;

namespace RhythmGame
{
	[Serializable]
	public class RhythmLevelData
	{
		public MusicType musicType;

		public string musicName;

		public float fallTime;

		public float bpm;

		public float audioOffset;

		public List<NoteData> notes;
	}
}
