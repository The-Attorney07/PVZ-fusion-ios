using System;
using System.Collections.Generic;

[Serializable]
public class TempAbyssData
{
	public List<AbyssBuff> buffs;

	public List<SavePlantData> plants;

	public int arrivedLevel;

	public int theSun;

	public int theMoney;

	public bool active;

	public void Copy(AbyssData abyssData)
	{
	}

	public bool Load(AbyssData abyssData)
	{
		return false;
	}
}
