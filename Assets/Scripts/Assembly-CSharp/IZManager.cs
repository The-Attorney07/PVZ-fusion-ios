using System;
using System.Collections.Generic;
using UnityEngine;

public class IZManager : MonoBehaviour
{
	[Serializable]
	public class AICard
	{
		public PlantType thePlantType;

		public int cost;

		public float cd;

		public float fullcd;

		public bool Avaliable => false;

		public void Update()
		{
		}

		public bool Use(int theColumn, int theRow)
		{
			return false;
		}
	}

	public Board board;

	public List<AICard> cards;

	public int sunCount;

	public int[] damageLevel;

	public int[] dangerLevel;

	public int[] subLevel;

	public Zombie[] leftestZombie;

	public int minValue;

	public int targetRow;

	private float timer;

	private readonly List<PlantType> avaliablePlants;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public void InitZombieCard()
	{
	}

	private void InitCards()
	{
	}

	private void ObservalUpdate()
	{
	}

	private void Update()
	{
	}

	private void ActionUpdate()
	{
	}

	private void CardUpdate()
	{
	}
}
