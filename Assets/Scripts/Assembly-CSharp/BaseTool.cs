using UnityEngine;

public class BaseTool : MonoBehaviour
{
	public ToolType toolType;

	public bool take;

	private Collider2D col;

	private Transform parent;

	private void Awake()
	{
	}

	protected virtual void Update()
	{
	}

	public void Use(GardenEquipment equipment)
	{
	}

	public void Use(BigGardenPlant plant)
	{
	}

	public void Take()
	{
	}

	public void PutDown()
	{
	}
}
