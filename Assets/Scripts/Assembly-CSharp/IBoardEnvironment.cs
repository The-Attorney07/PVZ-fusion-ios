public interface IBoardEnvironment
{
	void OnUpdate();

	void OnFreeze();

	void OnFire(int row);
}
