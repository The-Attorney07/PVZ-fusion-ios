using UnityEngine;

public class BigStar : MonoBehaviour
{
	public enum BigStarType
	{
		Default = 0,
		SuperStar = 1,
		UltimateStar = 2,
		IronStar = 3,
		PickaxeStar = 4,
		SolarStar = 5,
		DoomStar = 6
	}

	private readonly float g;

	private float speedX;

	private float speedY;

	private bool isLand;

	private float minY;

	public BigStarType type;

	public bool zombie;

	public int baseDamage;

	public int skinType;

	private bool sun;

	public PlantType fromType;

	private void Awake()
	{
	}

	public static void SetStar(BigStarType bigStarType)
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void ZombieCrash()
	{
	}

	private void Crash()
	{
	}

	private void CreateStars(BulletType bulletType)
	{
	}
}
