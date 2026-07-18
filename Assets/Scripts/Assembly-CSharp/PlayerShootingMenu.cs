using System.Collections.Generic;
using TMPro;

public class PlayerShootingMenu : BaseMenu
{
	public bool first;

	public List<PlayerShootingWindow> options;

	public List<TextMeshProUGUI> refreshText;

	private Player player;

	private List<PlayerWeaponType> firstWeapons;

	protected override void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SetOption(PlayerShootingWindow window)
	{
	}

	public void Refresh()
	{
	}

	private void InitOptions()
	{
	}

	private bool CheckUpgrade(PlayerWeaponType playerWeaponType)
	{
		return false;
	}
}
