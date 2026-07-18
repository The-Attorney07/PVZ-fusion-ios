using TMPro;
using UnityEngine;

public class HealthSlider : MonoBehaviour
{
	[SerializeField]
	private float _value;

	[SerializeField]
	private float _value2;

	public GameObject background;

	public SpriteRenderer fill;

	public SpriteRenderer fill_shield;

	public TextMeshPro text;

	public TextMeshPro healthText;

	public TextMeshPro healthTextShadow;

	public Transform textHead;

	private void OnEnable()
	{
	}

	private void Update()
	{
	}

	private void Start()
	{
	}

	public void UpdateValue(float theHealth, float theMaxHealth, float theSheildHealth)
	{
	}

	private Color Get2048Color(int value)
	{
		return default(Color);
	}
}
