public class HypnoMagnet : Plant
{
	public BucketType itemType;

	public void Summon(BucketType type)
	{
	}

	public override bool UseItem(BucketType type, Bucket bucket)
	{
		return false;
	}

	private void AnimSummon()
	{
	}
}
