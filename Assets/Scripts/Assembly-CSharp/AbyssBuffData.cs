using System.Collections.Generic;

public class AbyssBuffData
{
	public static Dictionary<AbyssBuff, (string name, string introduce, float value)> buffDatas;

	public static float GetValue(AbyssBuff buff)
	{
		return 0f;
	}

	public static void LoadData()
	{
	}

	public static PlantType GetIcon(AbyssBuff theBuffType)
	{
		return default(PlantType);
	}

	public static AbyssBuffType GetBuffTypeFrom(AbyssBuff abyssBuff)
	{
		return default(AbyssBuffType);
	}
}
