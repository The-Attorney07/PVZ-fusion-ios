using System;
using System.Collections.Generic;
using UnityEngine;
using com.cyborgAssets.inspectorButtonPro;

public class CheatKey : MonoBehaviour
{
	[SerializeField]
	private string key;

	private float timer;

	private readonly Dictionary<string, Action> CheatKeys;

	public static KeyCode[] keyCodes;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private void CheckCheatCodes()
	{
	}

	[ProButton]
	public void Test(PetType petType)
	{
	}
}
