using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AlmanacZombieWindow : MonoBehaviour
{
	public AlmanacPlantMenu menu;

	public ZombieType currentZombieType;

	public GameObject showedZombie;

	public Scrollbar zombieTextScrollbar;

	public Transform showedZombieAxis;

	public RectTransform zombieTextContent;

	public TextMeshProUGUI showedZombieIntroduce;

	public List<TextMeshProUGUI> showedZombieName;

	[Header("背景设置")]
	public Image background;

	public Sprite landBackground;

	public Sprite poolBackground;

	[Header("PVP砸罐子设置")]
	public GameObject pvpButton;

	public TextMeshProUGUI buttonText;

	public void InitWindow(ZombieType theZombieType)
	{
	}

	private void UpdateText(ZombieType theZombieType)
	{
	}

	private void SetBackground(ZombieType theZombieType)
	{
	}

	private void SetZombie(ZombieType theZombieType)
	{
	}

	private void PvPSetting()
	{
	}

	public void UpdatePvPSetting()
	{
	}
}
