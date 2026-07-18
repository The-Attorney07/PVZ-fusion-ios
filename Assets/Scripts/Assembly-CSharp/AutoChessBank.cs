using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class AutoChessBank : MonoBehaviour
{
	public AutoChessCard card;

	private BoxCollider2D col;

	private void Awake()
	{
	}

	public bool TryAddCard(AutoChessCard card)
	{
		return false;
	}

	public void RemoveCard()
	{
	}

	private void ExChangeOrMix(AutoChessCard currentCard, ref AutoChessCard card)
	{
	}
}
