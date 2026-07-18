using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameLevel.EventNodes
{
	public class RuntimePortUI : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
	{
		[Header("UI组件")]
		public Image portImage;

		public TextMeshProUGUI portNameText;

		public PortDefinition Port { get; private set; }

		public bool IsInput { get; private set; }

		public RuntimeNodeUI NodeUI { get; private set; }

		public RuntimeEventNodeEditor Editor { get; private set; }

		public void Initialize(PortDefinition port, bool isInput, RuntimeNodeUI nodeUI, RuntimeEventNodeEditor editor)
		{
		}

		private string GetPortTypeShortName(PortType type)
		{
			return null;
		}

		private Color GetPortColor(PortType type)
		{
			return default(Color);
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
		}

		public void OnDrag(PointerEventData eventData)
		{
		}

		public void OnEndDrag(PointerEventData eventData)
		{
		}
	}
}
