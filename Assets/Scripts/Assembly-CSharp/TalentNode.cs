using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TalentNode : TheButton
{
	public TalentData data;

	public TextMeshProUGUI nametextMesh;

	public Image icon;

	public Image _lock;

	public GameObject trophy;

	public bool locked;

	[Header("编辑器")]
	public TalentLayout talentLayout;

	public GameObject parentLine;

	public TalentNode requireTalents;

	public List<TalentNode> childTalents;

	public int layer;

	public int id;

	public TalentType TalentType => default(TalentType);

	private void Awake()
	{
	}

	public void Init()
	{
	}

	public void Lock()
	{
	}

	public void CheckLock()
	{
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
	}

	private void OnDestroy()
	{
	}

	private List<TalentNode> GetAllChildNodes(IEnumerable<TalentNode> childTalents)
	{
		return null;
	}

	public void ChangeCardSprite(PlantType thePlantType)
	{
	}
}
