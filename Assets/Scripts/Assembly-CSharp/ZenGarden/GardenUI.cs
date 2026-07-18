using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ZenGarden
{
	public class GardenUI : BaseMenu
	{
		public static GardenUI Instance;

		public int currentPage;

		public bool inStore;

		public bool inWorld;

		public GameObject gardenObject;

		public GardenTool toolOnMouse;

		public GardenPlant plantOnGlove;

		public GardenPlant plantOnWheel;

		public GameObject plantFollowMouse;

		public GameObject plantPreview;

		public List<GardenPlant> gardenPlants;

		public List<GardenBox> gardenBoxes;

		public GardenBox currentBox;

		public const int gardenMaxPage = 63;

		public GameObject helpText;

		public GameObject storeButton;

		public GameObject exitStoreButton;

		public GameObject refreshStoreButton;

		public TextMeshProUGUI currentPageText;

		private readonly HashSet<PlantType> StorePlants;

		protected override void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void Start()
		{
		}

		private void GetBoxes(GameObject obj)
		{
		}

		private void Update()
		{
		}

		private void FixedUpdate()
		{
		}

		private void LightPlant()
		{
		}

		private void LeftClickWithSomething()
		{
		}

		private void GetCurrentBox()
		{
		}

		private void MouseToolUpdate()
		{
		}

		private void MouseUpdate()
		{
		}

		private void MovePlant(GardenPlant plant, bool glove)
		{
		}

		private void TryMixPlant(GardenPlant plant1, GardenPlant plant2, int theColumn, int theRow)
		{
		}

		private void LeftClickWithNothing()
		{
		}

		private void RightClick()
		{
		}

		public void EnterStore()
		{
		}

		public void RefreshStore()
		{
		}

		private List<PlantType> GetStorePlants()
		{
			return null;
		}

		public void ExitStore()
		{
		}

		public override void PushMenuUp(string name)
		{
		}

		public override void BackToMainMenu()
		{
		}

		public void EnterGardenWorld()
		{
		}

		public void EnterNextPage()
		{
		}

		public void EnterLastPage()
		{
		}

		public void Help()
		{
		}
	}
}
