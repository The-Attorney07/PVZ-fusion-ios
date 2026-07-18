using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TravelBuffOptionButton : UIButton
{
	private enum BgType
	{
		Day = 0,
		Night = 1,
		Pool = 2
	}

	public Transform axis;

	public TextMeshProUGUI introduce;

	public TravelMgr manager;

	private Image background;

	public bool set;

	public object buff;

	public object refreshedbuffIndex;

	public GameObject show;

	private void Awake()
	{
	}

	protected override void Start()
	{
	}

	public virtual void Clear()
	{
	}

	public virtual void SetBuff(object buff, bool refresh = false)
	{
	}

	private void SetPlant()
	{
	}

	private void SetPlant(PlantType thePlantType)
	{
	}

	private void SetZombie(ZombieType theZombieType)
	{
	}

	public void OnAnimOver()
	{
	}

	private void SetBackground(BgType bgType)
	{
	}
}
