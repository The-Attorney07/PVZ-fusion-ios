public abstract class InvestBuffData : BaseBuff<InvestBuff>
{
	public override InvestBuff BuffType => default(InvestBuff);

	public virtual InvestBuff GetBuffType()
	{
		return default(InvestBuff);
	}
}
