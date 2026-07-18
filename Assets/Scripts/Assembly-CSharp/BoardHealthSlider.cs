using UnityEngine;
using UnityEngine.UI;
using com.cyborgAssets.inspectorButtonPro;

public class BoardHealthSlider : MonoBehaviour
{
	public ZombieType zombieType;

	public Slider slider;

	public float targetValue;

	public Image backImage;

	public void OnUpdate()
	{
	}

	private void BackUpdate()
	{
	}

	private void UpdateSlider()
	{
	}

	[ProButton]
	public void SetZombieType()
	{
	}
}
