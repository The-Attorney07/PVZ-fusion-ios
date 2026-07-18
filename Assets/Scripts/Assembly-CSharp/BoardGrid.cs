using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BoardGrid
{
	public int theColumn;

	public int theRow;

	public int lightLevel;

	public int potNum;

	public int lilyNum;

	public int graveNum;

	public int pitNum;

	public float waterBoxY;

	public float waterBoxYDeviation;

	public bool existTreasure;

	public bool lavaWater;

	public BoxType boxType;

	public List<Plant> plants;

	public List<JigsawType> jigsaws;

	public Corner Corner { get; set; }

	public Vector2 Position => default(Vector2);

	public BoardGrid(int column, int row)
	{
	}

	public bool HasPlantOnLayer(PlantLayer plantLayer)
	{
		return false;
	}
}
