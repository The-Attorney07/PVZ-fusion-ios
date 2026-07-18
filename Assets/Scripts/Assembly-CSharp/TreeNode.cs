using System.Collections.Generic;
using UnityEngine;
using com.cyborgAssets.inspectorButtonPro;

public class TreeNode : MonoBehaviour
{
	public TreeNode parent;

	public List<TreeNode> childs;

	[ProButton]
	public void Clear()
	{
	}

	[ProButton]
	public void AddNode()
	{
	}

	private TreeNode GetHead()
	{
		return null;
	}
}
