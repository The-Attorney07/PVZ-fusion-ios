using System;
using System.Collections.Generic;

[Serializable]
public class BoardData
{
	public Board board;

	public int theSun;

	public int extraSun;

	public Dictionary<int, int> zombieLevelDic;

	public int GetZombieLevel()
	{
		return 0;
	}
}
