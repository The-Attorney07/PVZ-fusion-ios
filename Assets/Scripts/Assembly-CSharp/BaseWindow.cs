using System;
using TMPro;
using UnityEngine;

public class BaseWindow : UIButton
{
	public Transform axis;

	public TextMeshProUGUI title;

	public TextMeshProUGUI introduce;

	public GameObject show;

	public Action onAnimOver;

	protected Animator anim;

	protected virtual void Awake()
	{
	}

	public virtual void OnAnimOver()
	{
	}

	public void SetDescription(string text)
	{
	}

	public GameObject ResetPlant(PlantType thePlantType)
	{
		return null;
	}

	public GameObject SetPlant(PlantType thePlantType)
	{
		return null;
	}

	public void SetZombie(ZombieType theZombieType, float scale = 1f)
	{
	}
}
