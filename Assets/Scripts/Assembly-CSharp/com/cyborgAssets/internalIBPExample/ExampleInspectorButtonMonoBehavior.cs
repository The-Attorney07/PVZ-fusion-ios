using UnityEngine;
using com.cyborgAssets.inspectorButtonPro;

namespace com.cyborgAssets.internalIBPExample
{
	public class ExampleInspectorButtonMonoBehavior : MonoBehaviour
	{
		public GameObject[] targets;

		[ProButton]
		private string GetGameObjectName()
		{
			return null;
		}

		[ProButton]
		private void SpecialAttack(float attackPower)
		{
		}

		[ProPlayButton]
		private static void LoadScene(int sceneIndex)
		{
		}

		[ProPlayButton]
		private void DestroyAllEnemies()
		{
		}
	}
}
