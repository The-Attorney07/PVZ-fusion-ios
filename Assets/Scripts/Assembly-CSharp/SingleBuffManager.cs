using System.Collections.Generic;
using UnityEngine;

public class SingleBuffManager : MonoBehaviour
{
	public enum BuffType
	{
		Damage = 0,
		IceShroom = 1,
		Jalapeno = 2,
		StealHealth = 3,
		ZombieSupport = 4,
		SunSupport = 5,
		WallNut = 6,
		BigStar = 7
	}

	public class SingleBuff
	{
		public BuffType buffType;

		public float timer;

		public void OnUpdate()
		{
		}
	}

	public static SingleBuffManager Instance;

	public List<SingleBuff> singleBuffs;

	private void Awake()
	{
	}

	public void AddNewBuff(BuffType type, Board board, Vector2 postion, int row)
	{
	}

	public static bool CheckBuff(BuffType type)
	{
		return false;
	}

	private void Update()
	{
	}
}
