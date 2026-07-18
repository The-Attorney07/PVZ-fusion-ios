using System.Collections.Generic;

public class UltimateTallNut : TallNutFootball
{
	public override int LimDamage => 0;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	protected override bool Instead(int theDamage)
	{
		return false;
	}

	private List<Plant> GetUltimateTallNuts()
	{
		return null;
	}
}
