using UnityEngine;

public class SaveInfo : MonoBehaviour
{
	public static SaveInfo Instance;

	private const string LAST_SAVE_KEY = "LastSelectedSave";

	private string FilePath => null;

	private void Awake()
	{
	}

	private void LoadLastSelectedSave()
	{
	}

	public static void SaveLastSelectedSave(string saveName)
	{
	}

	public static string GetDataPath()
	{
		return null;
	}

	public void LoadPlayerData()
	{
	}

	public void SavePlayerData()
	{
	}

	public void SaveSurvivalData(SurvivalData data, int level, int id)
	{
	}

	public void SaveSurvivalData(int level, bool clear = false, int id = -1)
	{
	}

	public int GetMaxRound(int level, int id = -1)
	{
		return 0;
	}

	private string GetPath(int level, int id)
	{
		return null;
	}

	public SurvivalData GetSurvivalData(int level, int id = -1)
	{
		return null;
	}
}
