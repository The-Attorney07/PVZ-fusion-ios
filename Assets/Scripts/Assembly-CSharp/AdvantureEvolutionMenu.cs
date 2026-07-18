using System.Collections.Generic;
using TMPro;
using UnityEngine;
using com.cyborgAssets.inspectorButtonPro;

public class AdvantureEvolutionMenu : BaseMenu
{
	public PlantType thePlantType;

	public CustomizedPlant customizedPlant;

	public CustomizedPlant rolledCustomizedPlant;

	[Header("原来的植物")]
	public Transform axis;

	public Transform axis2;

	public List<TextMeshProUGUI> plantName;

	public TextMeshProUGUI dataText;

	public GameObject plantObject;

	[Header("超进化植物")]
	public Transform axis_new;

	public Transform axis2_new;

	public List<TextMeshProUGUI> plantName_new;

	public TextMeshProUGUI dataText_new;

	public GameObject plantObject_new;

	public TextMeshProUGUI normalStarCount;

	public TextMeshProUGUI hardStarCount;

	[ProButton]
	public void Save()
	{
	}

	protected override void Awake()
	{
	}

	public void RollEvolution()
	{
	}

	public void RollEvolutionGood()
	{
	}

	private void UpdateText(CustomizedPlant data, TextMeshProUGUI textMesh)
	{
	}

	private string GetDiffText(float diff, bool reverseColor = false)
	{
		return null;
	}

	private string GetPercentDiffText(float diff)
	{
		return null;
	}

	private void ApplyFromDataOrigin(CustomizedPlant data)
	{
	}

	public void UseRolledData()
	{
	}

	private void SetPlant(PlantType thePlantType)
	{
	}

	private void SetPlant2(PlantType thePlantType)
	{
	}

	private CustomizedPlant GetOriginalData()
	{
		return null;
	}
}
