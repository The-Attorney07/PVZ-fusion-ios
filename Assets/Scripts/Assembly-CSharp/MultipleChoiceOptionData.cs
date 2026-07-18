using System;
using UnityEngine.Events;

[Serializable]
public class MultipleChoiceOptionData
{
	public string title;

	public string text;

	public UnityAction call;

	public PlantType plantType;

	public ZombieType zombieType;

	public MultipleChoiceOptionData(string title, string text, UnityAction call, PlantType plantType = PlantType.EndoFlame, ZombieType zombieType = ZombieType.Nothing)
	{
	}
}
