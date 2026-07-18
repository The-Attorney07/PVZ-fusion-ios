using TMPro;
using UnityEngine;

public class InGameText : MonoBehaviour
{
	private static InGameText _instance;

	private bool used;

	private float timer;

	public GameObject textHead;

	public TextMeshProUGUI textMesh;

	public static InGameText Instance => null;

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	public void TimeOver()
	{
	}

	public void ShowText(string text, float time, bool cover = false)
	{
	}

	public static string RemoveRichTextTags(string input)
	{
		return null;
	}

	public void DebugWarning(string text)
	{
	}
}
