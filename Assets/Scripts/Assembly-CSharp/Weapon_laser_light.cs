using UnityEngine;
using UnityEngine.Rendering;

public class Weapon_laser_light : MonoBehaviour
{
	public Weapon_laser weapon_Laser;

	public Zombie zombie;

	private LineRenderer lineRenderer;

	private SortingGroup sortingGroup;

	private void Awake()
	{
	}

	public void OnUpdate()
	{
	}
}
