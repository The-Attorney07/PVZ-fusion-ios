using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AlmanacSecondMenu : BaseMenu
{
	[Header("卡牌设置")]
	public RectTransform basicCardContent;

	public RectTransform basicCardHead;

	public Scrollbar cardScrollbar;

	[Header("生成以后的卡牌设置")]
	public List<AlmanacCardUI> cards;
}
