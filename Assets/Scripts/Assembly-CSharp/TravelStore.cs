using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TravelStore : BaseMenu
{
	public static TravelStore Instance;

	public List<TravelStoreWindow> buyPlantWindows;

	public List<TravelStoreWindow> buyBuffWindows;

	public List<TextMeshProUGUI> pointText;

	public List<TextMeshProUGUI> refreshText;

	public GameObject investTextContainer;

	public TextMeshProUGUI investText;

	public TextMeshProUGUI investTextshadow;

	public RectTransform textContent;

	[SerializeField]
	private int refreshCount;

	private bool buy;

	private List<TravelUnlocks> unlockPool;

	private List<object> pool;

	protected override void Awake()
	{
	}

	private void Start()
	{
	}

	private void InitBuffPool()
	{
	}

	private void InitUnlockPool()
	{
	}

	private void InitBuffPoolForStore()
	{
	}

	private void Update()
	{
	}

	public void UpdateInvestText()
	{
	}

	public void Exit()
	{
	}

	public void SelectBuff(TravelStoreWindow window)
	{
	}

	public void RefreshBuff()
	{
	}

	private void SetBuyPlant()
	{
	}

	private void SetBuyBuff()
	{
	}

	private void SetCost(TravelStoreWindow window)
	{
	}

	public override void OnHide()
	{
	}

	public override void OnBackEnter()
	{
	}
}
