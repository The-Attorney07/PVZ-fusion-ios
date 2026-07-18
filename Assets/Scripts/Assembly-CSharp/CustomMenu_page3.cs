using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CustomMenu_page3 : CustomMenu_page
{
	[Header("预选植物")]
	public GameObject plantView;

	public RectTransform plantViewContent;

	public List<RectTransform> selectPlantHeads;

	[Header("高级选项")]
	public bool advancedMode;

	public bool dirty;

	public GameObject advancedContainer;

	public TextMeshProUGUI nameText;

	public TMP_InputField costInput;

	public TMP_InputField cdInput;

	public TheCard advancedCard;

	private bool isEditingZombie;

	private readonly Dictionary<PlantType, List<TheCard>> cardsDic;

	private readonly Dictionary<ZombieType, List<TheCard>> zombieCardsDic;

	private void AddCard(TheCard theCard)
	{
	}

	private void UpdateCardsText(PlantType thePlantType)
	{
	}

	private PlantDataManager.PlantData GetTempPlantData(PlantType thePlantType)
	{
		return null;
	}

	private ZombieDataManager.ZombieData GetTempZombieData(ZombieType theZombieType)
	{
		return null;
	}

	public void SaveModify()
	{
	}

	private void SavePreSelectCards()
	{
	}

	private void SaveAdvancedModify()
	{
	}

	private PlantDataManager.PlantData GetOrCreatePlantData(PlantType plantType)
	{
		return null;
	}

	private ZombieDataManager.ZombieData GetOrCreateZombieData(ZombieType zombieType)
	{
		return null;
	}

	private void UpdateZombieCardsText(ZombieType theZombieType)
	{
	}

	public void AdvancedMode()
	{
	}

	public void UpdateAdvancedInfo(PlantType thePlantType)
	{
	}

	public void UpdateAdvancedInfoZombie(ZombieType theZombieType)
	{
	}

	public void ResetCurrent()
	{
	}

	public void ResetAll()
	{
	}

	public void Dirty()
	{
	}

	public override void LoadOriginalSettings()
	{
	}

	private void RemoveExcessCardSlots()
	{
	}

	private void LoadPreSelectCards()
	{
	}

	public override void InitPage()
	{
	}

	private void InitCards(GameObject cardPrefab)
	{
	}

	private void CreatePlantCard(PlantType plantType, GameObject cardPrefab)
	{
	}

	private void CreateZombieCard(ZombieType zombieType, GameObject cardPrefab)
	{
	}

	private void TryAddToPreSelect(TheCard sampleCard, GameObject cardPrefab)
	{
	}

	public void ModifyCardCount(bool add)
	{
	}

	private void AddCardSlot()
	{
	}

	private void RemoveCardSlot()
	{
	}
}
