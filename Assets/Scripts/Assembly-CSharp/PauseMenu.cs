using UnityEngine;

public class PauseMenu : BaseMenu
{
	public static PauseMenu Instance;

	public GameObject checkQuit;

	public GameObject checkRestart;

	public GameObject btnLookAlmanac;

	public GameObject btnRestart;

	public GameObject btnQuit;

	public GameObject backToGame;

	public GameObject travelBuff;

	public GameObject lookBuff;

	public GameObject save;

	public GameObject lookCrisis;

	public GameObject lookJigs;

	public GameObject lookTreasure;

	public GameObject lookAbyssBuff;

	public GameObject lookDamage;

	public GameObject lookOption;

	public GameObject showPlantHealth;

	public GameObject showZombieHealth;

	public bool isRecheck;

	protected override void Awake()
	{
	}

	private void Update()
	{
	}

	public void SwitchJigs()
	{
	}

	public void LookTreasure()
	{
	}
}
