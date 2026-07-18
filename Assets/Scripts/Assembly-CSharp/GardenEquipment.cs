using System.Collections.Generic;
using UnityEngine;

public class GardenEquipment : MonoBehaviour
{
	public EquipmentData data;

	public Garden garden;

	public GameObject preview;

	public GameObject main;

	private List<SpriteRenderer> spriteRenderers;

	[Header("参数")]
	public float timer;

	public float period;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void HighLight(float light)
	{
	}

	protected virtual void TimeUp()
	{
	}

	public static GardenEquipment SetEquipment(Garden garden, EquipmentData data)
	{
		return null;
	}

	public static GameObject SetEquipmentPreviewWithShadow(EquipmentType type)
	{
		return null;
	}

	public static GameObject SetEquipmentPreview(Garden garden, EquipmentType type)
	{
		return null;
	}
}
