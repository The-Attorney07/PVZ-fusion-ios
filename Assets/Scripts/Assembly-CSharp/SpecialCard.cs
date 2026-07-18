public class SpecialCard : CardUI
{
	public FunctionCardType theCardType;

	public float d;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override void CDUpdate()
	{
	}

	public virtual void ClickedEvent()
	{
	}

	public static SpecialCard GetCard(FunctionCardType functionCardType)
	{
		return null;
	}
}
