using PlantEvolution;
using TMPro;
using UnityEngine;

public class CustomMenuPage_shooting : CustomMenu_page
{
	public TMP_InputField input_plantType;

	public GameObject samplePlantInfo;

	public RectTransform scollContent;

	private PlantEvolutionConfigLoader.EvolutionConfig config;

	private PlantType currentType;

	private void Awake()
	{
	}

	public void SearchAllRoute()
	{
	}

	public void SearchRoute()
	{
	}

	public void CreateRoute()
	{
	}

	public void CreateStage()
	{
	}

	public void DeleteRoute()
	{
	}

	public void SaveCurent()
	{
	}

	private bool CheckInput(out PlantType thePlantType)
	{
		thePlantType = default(PlantType);
		return false;
	}

	private void CreatePlantInfoEditor(PlantType thePlantType, PlantEvolutionConfigLoader.StageConfig config, int cost)
	{
	}

	private void ClearShow()
	{
	}
}
