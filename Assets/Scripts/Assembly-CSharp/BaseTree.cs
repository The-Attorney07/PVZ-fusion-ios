using System;
using UnityEngine;

public class BaseTree : MonoBehaviour
{
	public TreeNode head;

	public void Traverse(Action<TreeNode> action)
	{
	}

	public void AddNode(TreeNode parent, TreeNode treeNode)
	{
	}
}
