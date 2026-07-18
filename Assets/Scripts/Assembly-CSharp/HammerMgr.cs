using UnityEngine;

public class HammerMgr : MonoBehaviour
{
	public static HammerMgr Instance;

	public PlantType theHammerEffect;

	public bool isPickUp;

	public GameObject defaultParent;

	public float fullCD;

	public float CD;

	public bool avaliable;

	private RectTransform r;

	protected Mouse m;

	private Animator anim;

	private void Awake()
	{
	}

	public bool SwitchType(PlantType plantType)
	{
		return false;
	}

	private void SwitchUpdate()
	{
	}

	public void EffectZombie(Zombie zombie)
	{
	}

	private void Start()
	{
	}

	public void PickUp()
	{
	}

	public void PutDown()
	{
	}

	private void OnMouseEnter()
	{
	}

	private void OnMouseExit()
	{
	}

	private void Update()
	{
	}

	private void CDUpdate()
	{
	}

	public void CrushZombie()
	{
	}

	private void AnimCrush()
	{
	}
}
