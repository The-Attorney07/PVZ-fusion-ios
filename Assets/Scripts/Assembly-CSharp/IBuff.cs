using System;

public interface IBuff<T> where T : Enum
{
	T BuffType { get; }

	string GetDescription();

	void OnBoardStart(Board board);

	void OnBoardLateStart(Board board);

	void OnBoardEnd(Board board);

	void OnSelect(Board board);

	void ReinforcePlant(Board board, Plant plant);

	void ReinforceZombie(Zombie zombie);
}
