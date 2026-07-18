using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using com.cyborgAssets.inspectorButtonPro;

public class ExploreGrid : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	public List<PrePlantData> plantData;

	public List<Image> images;

	public Vector2Int box;

	public ExploreMakeMenu menu;

	private void Start()
	{
	}

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	public void SetPlant(PlantType thePlantType)
	{
	}

	private void UpdateImages()
	{
	}

	private void SetIcon(Image icon, PlantType thePlantType)
	{
	}

	[ProButton]
	public void SetBox()
	{
	}
}
