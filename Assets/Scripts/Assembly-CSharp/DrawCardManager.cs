using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DrawCardManager : MonoBehaviour
{
	public static DrawCardManager Instance;

	private GameObject textHead;

	private readonly List<TextMeshProUGUI> texts;

	public PlantType up;

	private string upName;

	private float timer;

	private float updateTimer;

	private List<PlantType> NormalPool;

	private List<PlantType> WeakUltiPool;

	private List<PlantType> StrongUltiPool;

	private int pullCountSinceLastUlti;

	private const float BASE_ULTI_RATE = 0.02f;

	private const int PITY_COUNT = 90;

	private const int SOFT_PITY_START = 75;

	private const float SOFT_PITY_INCREMENT = 0.06f;

	private bool lastPullWasUlti;

	private string GetName()
	{
		return null;
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void UpdateText()
	{
	}

	public void InitializePools()
	{
	}

	private List<PlantType> GetNormalPool()
	{
		return null;
	}

	public List<PlantType> Pull(int pullCount)
	{
		return null;
	}

	private PlantType PerformSinglePull()
	{
		return default(PlantType);
	}

	private PlantType UltiPull()
	{
		return default(PlantType);
	}

	private PlantType GuaranteedUltiPull()
	{
		return default(PlantType);
	}

	public void SetUpPlant(PlantType upPlant)
	{
	}
}
