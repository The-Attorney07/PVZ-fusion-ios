using UnityEngine;

public class CreateItem : MonoBehaviour
{
	public static CreateItem Instance;

	private void Awake()
	{
	}

	public static MoneyInGarden SetMoney(Vector2 position, ItemType theItemType, Transform transform, float scale = 0.6f)
	{
		return null;
	}

	public GameObject SetCoin(int theColumn, int theRow, int theItemType, int theMoveType, Vector3 pos = default(Vector3), bool freeSet = false)
	{
		return null;
	}

	private bool LimSet(int theCoinType)
	{
		return false;
	}

	private void SetLayer(GameObject coin)
	{
	}
}
