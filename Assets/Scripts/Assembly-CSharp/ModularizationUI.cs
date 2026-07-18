using UnityEngine;
using com.cyborgAssets.inspectorButtonPro;

public class ModularizationUI : MonoBehaviour
{
	private const string Path = "UI/Modularization/";

	public BaseMenu buildingMenu;

	[ProButton]
	public void CreateUI(string name)
	{
	}

	[ProButton]
	public void CreateButton()
	{
	}

	[ProButton]
	public void CreateEnter()
	{
	}
}
