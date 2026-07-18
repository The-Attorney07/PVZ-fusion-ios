using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelProgress : MonoBehaviour
{
	private Board board;

	private Zombie zombie;

	public Slider slider;

	public GridLayoutGroup layout;

	public GameObject sampleFlag;

	private readonly List<(GameObject flag, int upWave)> flags;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void FlagUpdate()
	{
	}

	private void Update()
	{
	}

	private Zombie GetBoss()
	{
		return null;
	}
}
