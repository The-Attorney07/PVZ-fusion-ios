using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AbyssLevelEnter : UIButton
{
	public AbyssMenu abyssMenu;

	public TextMeshProUGUI levelName;

	public int level;

	public bool available;

	public Image background;

	public GameObject arrow;

	public void SetLevel(int level, AbyssMenu abyssMenu)
	{
	}
}
