using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AlmanacPlantWindow : MonoBehaviour
{
	public AlmanacPlantMenu menu;

	public PlantType currentPlantType;

	public GameObject skinButton;

	public GameObject showedPlant;

	public Scrollbar plantTextScrollbar;

	public Transform showedPlantAxis;

	public Transform showedPlantAxis2;

	public RectTransform plantTextContent;

	public TextMeshProUGUI showedPlantIntroduce;

	public List<TextMeshProUGUI> showedPlantName;

	[Header("背景设置")]
	public Image background;

	public Sprite landBackground;

	public Sprite poolBackground;

	[Header("PVP砸罐子设置")]
	public GameObject pvpButton;

	public TextMeshProUGUI buttonText;

	public void InitWindow(PlantType thePlantType)
	{
	}

	private void UpdateText(PlantType thePlantType)
	{
	}

	private void SetBackground(PlantType thePlantType)
	{
	}

	private void SkinSetting(PlantType thePlantType)
	{
	}

	private void SetPlant(PlantType thePlantType)
	{
	}

	public void LeftSkin()
	{
	}

	public void RightSkin()
	{
	}

	private void PvPSetting()
	{
	}

	public void UpdatePvPSetting()
	{
	}
}
