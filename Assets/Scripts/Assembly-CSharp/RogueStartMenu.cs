using System.Collections.Generic;
using TMPro;

public class RogueStartMenu : BaseMenu
{
	public RogueLeaderCard currentSelected;

	public TextMeshProUGUI leaderDescription;

	private static readonly Dictionary<LeaderType, string> LeaderDescriptionDic;

	public static readonly Dictionary<LeaderType, string> LeaderNameDic;

	public void EnterGame()
	{
	}

	public void SetLeader(RogueLeaderCard card)
	{
	}
}
