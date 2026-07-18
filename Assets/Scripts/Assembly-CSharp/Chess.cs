using UnityEngine;

public class Chess : MonoBehaviour
{
	public ChessManager chessManager;

	public ChessType chessType;

	public Plant plant;

	public int Column => 0;

	public int Row => 0;

	public void CopyChessData(Chess chess)
	{
	}

	public bool TryMove(int theColumn, int theRow)
	{
		return false;
	}
}
