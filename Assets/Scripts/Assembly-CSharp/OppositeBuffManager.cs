using System.Collections.Generic;
using TMPro;

public class OppositeBuffManager : BaseMenu
{
	public struct OppositeBuff
	{
		public object goodBuff;

		public object badBuff;
	}

	private readonly List<object> goodPool;

	private readonly List<TravelDebuff> badPool;

	public OppositeBuff buffA;

	public OppositeBuff buffB;

	public List<TextMeshProUGUI> textA_good;

	public List<TextMeshProUGUI> textA_bad;

	public List<TextMeshProUGUI> textB_good;

	public List<TextMeshProUGUI> textB_bad;

	protected override void Awake()
	{
	}

	public void SelectA()
	{
	}

	public void SelectB()
	{
	}

	private void Select(OppositeBuff buff)
	{
	}

	private void SetText(TextMeshProUGUI text, object buff)
	{
	}

	private OppositeBuff SelectBuff()
	{
		return default(OppositeBuff);
	}

	private void InitBuffPool()
	{
	}
}
