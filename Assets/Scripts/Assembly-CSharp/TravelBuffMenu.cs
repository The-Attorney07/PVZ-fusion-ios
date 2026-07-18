using System.Collections.Generic;
using UnityEngine;

public class TravelBuffMenu : BaseMenu
{
	private readonly List<TravelBuffOptionButton> options;

	public GameObject cancelButton;

	public bool leader;

	public bool withDebuff;

	public bool isDebuff;

	private int selectBuffCount;

	public int debuffNeedCount;

	public bool temp;

	private List<object> pool;

	private List<TravelDebuff> debuffPool;

	private TravelMgr manager;

	protected override void Awake()
	{
	}

	private void InitBuffPool()
	{
	}

	private void InitDebuffPool()
	{
	}

	private void InitPlantBuffPool()
	{
	}

	private void Start()
	{
	}

	private void GetOptions()
	{
	}

	public override void OnHide()
	{
	}

	public override void OnBackEnter()
	{
	}

	public void RefeshOptions(bool refresh = false)
	{
	}

	private void SetDebuff(bool refresh)
	{
	}

	private void SetProbability(ref List<object> advancedPool)
	{
	}

	public void SelectBuff(TravelBuffOptionButton option)
	{
	}

	public void GiveUpBuff()
	{
	}

	public void Quit()
	{
	}
}
