using UnityEngine.UI;

public class OptionMenu : BaseMenu
{
	public Toggle strongUltiZombieInRandom;

	public Toggle leaderInRandom;

	public Toggle levelZombieInRandom;

	public Toggle enableBossHealthSlider;

	public Toggle autoEnterGame;

	public Toggle easyTravel;

	public Toggle realEndless;

	public Toggle disableBoardStatistics;

	protected override void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public override void OnExit()
	{
	}

	public void OnLockAlmanacMenu()
	{
	}
}
