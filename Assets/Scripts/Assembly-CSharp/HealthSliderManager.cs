using System.Collections.Generic;
using UnityEngine;

public class HealthSliderManager : MonoBehaviour
{
	public static HealthSliderManager Instance;

	public List<BoardHealthSlider> sliders;

	public RectTransform content;

	private void Awake()
	{
	}

	private void Update()
	{
	}
}
