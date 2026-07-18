using UnityEngine.Rendering;

public class KelpMine_land : PotatoMine
{
	public SortingGroup grab;

	protected override void FixedUpdate()
	{
	}

	protected virtual void GrabUpdate()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	private void AnimKill()
	{
	}
}
