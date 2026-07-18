using System.Collections.Generic;
using UnityEngine;

public class LookingStar : MonoBehaviour
{
	public struct PreStar
	{
		public int theColumn;

		public int theRow;

		public PlantType thePlantType;

		public GameObject preview;
	}

	public LookingStar Instance;

	public readonly List<PreStar> preStars;

	public ChallengeLevel level;

	private Board board;

	private bool over;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void SetPlantPreview(int theColumn, int theRow, PlantType thePlantType)
	{
	}

	private bool CheckPlant(int theColumn, int theRow, PlantType thePlantType)
	{
		return false;
	}
}
