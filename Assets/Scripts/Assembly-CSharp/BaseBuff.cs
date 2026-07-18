using System;

public abstract class BaseBuff<T> : IBuff<T> where T : Enum
{
	public virtual T BuffType => default(T);

	public virtual string GetDescription()
	{
		return null;
	}

	public virtual void OnBoardEnd(Board board)
	{
	}

	public virtual void OnBoardStart(Board board)
	{
	}

	public virtual void OnBoardLateStart(Board board)
	{
	}

	public virtual void OnSelect(Board board)
	{
	}

	public virtual void ReinforcePlant(Board board, Plant plant)
	{
	}

	public virtual void ReinforceZombie(Zombie zombie)
	{
	}
}
