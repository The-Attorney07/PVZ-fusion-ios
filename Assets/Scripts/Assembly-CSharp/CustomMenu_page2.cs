using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CustomMenu_page2 : CustomMenu_page
{
	[Header("开关选项")]
	public Toggle superRandom;

	public Toggle isColumn;

	public Toggle isConvey;

	public Toggle isSeedRain;

	public Toggle isDream;

	public Toggle fastZombie;

	public Toggle disableMower;

	public Toggle isIndestructible;

	public Toggle enableAllTravelPlant;

	public Toggle disableNormalSun;

	public Toggle disableSummonZombie;

	public Toggle disableSelectCard;

	public Toggle isIZ;

	public Toggle disableInInterlude;

	public Toggle oppsiteBuff;

	public Toggle isRandomMix2;

	public Toggle isScaryPot;

	public Toggle allScaryPotShow;

	public Toggle isShooting;

	public Toggle smallZombie;

	public Toggle isTowerDefence;

	public Toggle rhythmGame;

	[Header("输入选项")]
	public TMP_InputField zombieHealth;

	public TMP_InputField zombieSpeed;

	public TMP_InputField gloveSpeed;

	public TMP_InputField convayInterval;

	public TMP_InputField firstWaveArrivedTimer;

	public TMP_InputField waveInterval;

	public TMP_InputField startTip;

	public TMP_InputField redLineColumn;

	public override void OnExport()
	{
	}

	public override void LoadOriginalSettings()
	{
	}

	private void UpdateToggles()
	{
	}

	private void LoadInputFields()
	{
	}

	private void UpdateInputs()
	{
	}
}
