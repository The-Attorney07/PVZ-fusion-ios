using System.Collections.Generic;

public class CreateMower
{
	private static readonly CreateMower _instance;

	private readonly Dictionary<MowerType, string> PathDic;

	public static CreateMower Instance => null;

	public void SetMowers(BoxType[] roadtype)
	{
	}

	private void SetMowerOnRoad(BoxType rowtype, int row)
	{
	}

	public Mower SetMower(MowerType mowerType, float x, int row)
	{
		return null;
	}

	private void SetTransform(Mower theMower, int theRow)
	{
	}
}
