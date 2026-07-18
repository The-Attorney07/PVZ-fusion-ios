using UnityEngine;

public class AdvantureManager : MonoBehaviour
{
	public static AdvantureManager Instance;

	public AdvantureAward award;

	public Board board;

	public AdvantureMission mission;

	public AdvantureLevel level;

	public bool hardMode;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void ReinforcePlant(Plant plant)
	{
	}

	public void LevelComplete(AdvantureLevel level)
	{
	}

	public void OnBoardStart(AdvantureLevel level)
	{
	}

	public void OnGameStart()
	{
	}
}
