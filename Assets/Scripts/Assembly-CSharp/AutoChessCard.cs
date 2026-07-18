using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AutoChessCard : MonoBehaviour
{
	public bool selling;

	public bool inStore;

	public int cost;

	public int level;

	public List<PlantType> containedPlantTypes;

	[SerializeField]
	private PlantType _plantType;

	[Header("引用")]
	public AutoChessBank bank;

	public Image cardIcon;

	public Image cardBackground;

	public TextMeshProUGUI costText;

	[Header("背景")]
	public List<Sprite> backgrounds;

	public PlantType PlantType
	{
		get
		{
			return default(PlantType);
		}
		set
		{
		}
	}

	private void Start()
	{
	}

	private void SetIcon()
	{
	}

	private void OnMouseEnter()
	{
	}

	private void OnMouseDown()
	{
	}

	private void OnMouseDrag()
	{
	}

	private void OnMouseUp()
	{
	}

	private void OnMouseExit()
	{
	}
}
