using System.Collections.Generic;
using UnityEngine;
using com.cyborgAssets.inspectorButtonPro;

public class QuestNode : MonoBehaviour
{
	public QuestNode parent;

	public List<QuestNode> childs;

	[Header("任务描述")]
	public int id;

	public string questName;

	public string questDescription;

	[Header("任务目标")]
	public QuestType questType;

	public QuestTarget questTarget;

	public int target;

	[Header("任务奖励")]
	public QuestAward questAward;

	public int award;

	[Header("任务状态")]
	public bool onTask;

	public bool completed;

	public bool Check()
	{
		return false;
	}

	[ProButton]
	public void AddQuest()
	{
	}
}
