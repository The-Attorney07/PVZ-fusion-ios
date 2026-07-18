using System;
using System.Collections.Generic;
using UnityEngine;

public class Doom : MonoBehaviour
{
	public GameObject sprit;

	public DoomType doomType;

	private static readonly Dictionary<DoomType, string> dic;

	public void Start()
	{
	}

	public static Doom SetDoom(Board board, Vector2 position, DoomType doomType, Action action = null, bool sprit = true)
	{
		return null;
	}

	private void Die()
	{
	}
}
