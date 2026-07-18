using System.Collections.Generic;
using RhythmGame;
using UnityEngine;

namespace RhythmGameEditor
{
	public class RhythmEditorDataManager : MonoBehaviour
	{
		public void SaveAsJSON(List<NoteData> notes, string songName, float bpm, float audioOffset, MusicType musicType)
		{
		}

		public RhythmLevelData LoadFromJSON(string path)
		{
			return null;
		}

		public string[] GetSavedCharts()
		{
			return null;
		}

		public string GenerateCSharpCode(List<NoteData> notes, string songName, float bpm)
		{
			return null;
		}

		public void CopyToClipboard(string text)
		{
		}
	}
}
