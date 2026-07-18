using TMPro;
using UnityEngine;

public class LanternUmbrella : CornUmbrella
{
	private float recoverEnergyTimer;

	protected int maxEnergy;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected GameObject lanternLight;

	private Vector3 lightPos;

	private ParticleSystem par;

	protected override void Awake()
	{
	}

	protected override void BlockEffect(Zombie zombie)
	{
	}

	protected override void Start()
	{
	}

	public void AdjustEnergy(int cost)
	{
	}

	protected override int GetDamage(int damage)
	{
		return 0;
	}

	protected override void Update()
	{
	}

	protected virtual void RecoverEnergyUpdate()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
	{
	}

	public override void OnCreate(int theColumn, int theRow)
	{
	}

	public override GameObject InitText()
	{
		return null;
	}

	private void UpdateEnergyText()
	{
	}
}
