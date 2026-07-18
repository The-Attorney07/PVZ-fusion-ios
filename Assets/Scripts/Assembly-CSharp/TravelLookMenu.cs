using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TravelLookMenu : BaseMenu
{
	public static TravelLookMenu Instance;

	private readonly List<TravelLookBuff> theBuffs;

	private TravelMgr manager;

	private Board board;

	public TextMeshProUGUI treasureText;

	public GameObject investButton;

	private int currentPage;

	private int maxPage;

	private BuffType displayType;

	public bool showAll;

	protected override void Awake()
	{
	}

	private void Update()
	{
	}

	private void Start()
	{
	}

	public void LookBuff(string buffType)
	{
	}

	public void NextPage()
	{
	}

	public void LastPage()
	{
	}

	private void ShowBuffs(bool refresh)
	{
	}

	private void InitBuffType(BuffType buffType, bool refresh)
	{
	}

	private List<TravelUnlocks> GetUnlocks()
	{
		return null;
	}

	private List<TravelDebuff> GetDebuffs()
	{
		return null;
	}

	private List<InvestBuff> GetInvestBuffs()
	{
		return null;
	}

	private (List<UltiBuff>, List<UltiBuff>) GetUltiBuffs()
	{
		return default((List<UltiBuff>, List<UltiBuff>));
	}

	private List<AdvBuff> GetAdvBuffs()
	{
		return null;
	}

	private void GetBuffs()
	{
	}

	public override void OnHide()
	{
	}

	public override void OnBackEnter()
	{
	}
}
