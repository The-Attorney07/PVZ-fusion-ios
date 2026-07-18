using UnityEngine;

namespace ZenGarden
{
	public class GardenTool : MonoBehaviour
	{
		public GardenToolType type;

		private RectTransform parent;

		private Collider2D _collider2D;

		private Vector3 originalPosition;

		private RectTransform rectTransform;

		public GardenUI gardenManager;

		public GardenPlant plantOnWheel;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void InputUpdate()
		{
		}

		public void PickUp()
		{
		}

		public void PutDown()
		{
		}

		public void Use(GardenPlant plant, Vector2 position = default(Vector2))
		{
		}

		private void Update()
		{
		}

		private void CreatePreview(GardenPlant plant)
		{
		}

		private void OnMouseEnter()
		{
		}

		private void OnMouseExit()
		{
		}
	}
}
