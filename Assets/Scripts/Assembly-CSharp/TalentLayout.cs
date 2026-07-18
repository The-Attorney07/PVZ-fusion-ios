using System.Collections.Generic;
using UnityEngine;
using com.cyborgAssets.inspectorButtonPro;

public class TalentLayout : MonoBehaviour
{
	public List<TalentNode> talentNodes;

	public GameObject nodePrefab;

	public RectTransform nodeContainer;

	public GameObject linePrefab;

	public RectTransform lineContainer;

	[ProButton]
	public void LoadData()
	{
	}
}
