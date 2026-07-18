using System.Collections.Generic;
using UnityEngine;

public class MagnetLineMgr : MonoBehaviour
{
	public static MagnetLineMgr Instance;

	public List<MagnetLine> magnetLines;

	private void Awake()
	{
	}

	public MagnetLine GetLine(int column0, int row0, int column1, int row1)
	{
		return null;
	}

	private bool SameLine(MagnetLine magnetLine, int column0, int row0, int column1, int row1)
	{
		return false;
	}

	public MagnetLine DestoryLine(int column0, int row0, int column1, int row1)
	{
		return null;
	}
}
