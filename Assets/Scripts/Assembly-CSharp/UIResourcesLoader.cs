using System.Collections.Generic;
using UnityEngine;

public class UIResourcesLoader
{
	private readonly Dictionary<UIType, GameObject> UIPrefabs;

	private readonly Stack<List<BaseMenu>> menuStack;

	public BaseMenu Push(UIType uIType, Transform transform, bool group = false)
	{
		return null;
	}

	public BaseMenu Push(UIType uIType, bool group = false)
	{
		return null;
	}

	public void SetThisMenuDisable()
	{
	}

	public List<BaseMenu> Peak()
	{
		return null;
	}

	public void Pop()
	{
	}

	public void PopTo(UIType uIType)
	{
	}

	public void PopAll()
	{
	}
}
