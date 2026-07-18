using UnityEngine;
using com.cyborgAssets.inspectorButtonPro;

namespace com.cyborgAssets.internalIBPExample
{
	public class ExampleInspectorButtonScriptableObject : ScriptableObject
	{
		[ProButton]
		private float Add2Numbers(int a, int b)
		{
			return 0f;
		}

		[ProPlayButton]
		private void LoadScene(int sceneIndex)
		{
		}
	}
}
