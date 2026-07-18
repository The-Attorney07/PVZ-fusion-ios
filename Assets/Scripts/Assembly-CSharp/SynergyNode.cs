using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SynergyNode : MonoBehaviour
{
	public SynergyType synergyType;

	public List<PlantType> plantTypes_unlocked;

	public List<PlantType> plantTypes_all;

	public TextMeshProUGUI synergyTitle;

	public TheCard sampleCard;

	public Transform cardContainer;

	public void InitNode()
	{
	}
}
