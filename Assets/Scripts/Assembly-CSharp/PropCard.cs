using TMPro;
using UnityEngine;

public class PropCard : MonoBehaviour
{
	[Header("引用")]
	public Garden garden;

	public GameObject shadow;

	public EquipmentData data;

	public TextMeshProUGUI countText;

	[Header("属性")]
	public EquipmentType theEquipmentType;

	public int restCount;

	private void Start()
	{
	}

	private void Init()
	{
	}

	public bool Check()
	{
		return false;
	}

	public void UseOnce()
	{
	}

	private void OnMouseEnter()
	{
	}

	private void OnMouseExit()
	{
	}
}
