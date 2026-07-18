using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExploreEnterWindow : UIButton
{
	[Header("属性")]
	public bool basicPlant;

	public int selfType;

	public PlantType targetType;

	public bool disabled;

	public PlantType mix1;

	public PlantType mix2;

	[Header("引用")]
	public Transform sceneHead;

	public Image plantIcon;

	public GameObject trophy;

	public TextMeshProUGUI nameText;

	private void Awake()
	{
	}

	protected override void Start()
	{
	}

	public void SetDisable(bool disabled)
	{
	}

	public void SetInfo(PlantType thePlantType)
	{
	}

	private void SetIcon(PlantType thePlantType)
	{
	}

	private SceneType GetPlantScene(PlantType thePlantType)
	{
		return default(SceneType);
	}
}
