public class TreasureTask
{
	public enum TaskType
	{
		NormalEvacuate = 0,
		LoseBagEvacuate = 1,
		ClosesEvacuate = 2,
		MissionEvacuate = 3
	}

	public float a;

	public float timer;

	public TaskType taskType;

	public TreasureManager manager;

	public TreasureTask(TreasureManager manager, TaskType taskType)
	{
	}

	public bool Check()
	{
		return false;
	}
}
