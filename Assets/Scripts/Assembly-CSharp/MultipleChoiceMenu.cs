using System;
using System.Collections.Generic;
using UnityEngine.Events;

public class MultipleChoiceMenu : BaseMenu
{
	private class OptionData
	{
		public string title;

		public string text;

		public UnityAction call;

		public PlantType thePlantType;

		public ZombieType theZombieType;

		public OptionData(string title, string text, UnityAction call, PlantType thePlantType, ZombieType theZombieType)
		{
		}
	}

	public BaseWindow sampleBaseWindow;

	public TheButton refreshButton;

	public TheButton cancelButton;

	public Action actionOnExit;

	public Action actionOnRefresh;

	private bool quickSet;

	private int refreshCount;

	private readonly List<BaseWindow> windows;

	private readonly List<OptionData> optionDatas;

	protected override void Awake()
	{
	}

	private void Start()
	{
	}

	public void SetRefreshable(bool refreshable, int refreshCount = 0)
	{
	}

	public void SetCancelable(bool cancelable)
	{
	}

	public void RegisterWindow(int count)
	{
	}

	public void RegisterOption(string title, string text, UnityAction call, PlantType plantType = PlantType.EndoFlame, ZombieType zombieType = ZombieType.Nothing)
	{
	}

	public void RegisterOptions(List<MultipleChoiceOptionData> options)
	{
	}

	public void ClearOptions()
	{
	}

	private void UpdateWindow(BaseWindow window, OptionData optionData)
	{
	}

	private void OnSelect()
	{
	}

	private void Refresh()
	{
	}

	private void Cancel()
	{
	}
}
