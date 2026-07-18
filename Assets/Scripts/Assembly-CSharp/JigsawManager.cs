using System;
using System.Collections.Generic;
using UnityEngine;

public class JigsawManager : MonoBehaviour
{
	public static JigsawManager Instance;

	public JigsawClip jigsawOnMouse;

	public Action endAction;

	public List<JigsawClip> jigsawClips;

	private Board board;

	public const int JigLength = 3;

	public bool showJig;

	private static readonly Dictionary<JigsawType, (Color color, int index, string name)> JigColor;

	private void Awake()
	{
	}

	public void SwitchJigs()
	{
	}

	public void GetRandomShape()
	{
	}

	private void InitCurrentJig()
	{
	}

	private void Update()
	{
	}

	private void QuitJigStatus()
	{
	}

	private Vector2 GetBoxCenter(int theColumn, int theRow)
	{
		return default(Vector2);
	}

	private JigsawType GetRandomJigsawType()
	{
		return default(JigsawType);
	}

	private JigsawClip GetJigsaw()
	{
		return null;
	}

	public static Color GetJigColor(JigsawType jigsawType)
	{
		return default(Color);
	}

	public static string GetJigName(JigsawType jigsawType)
	{
		return null;
	}

	public static int GetJigIndex(JigsawType jigsawType)
	{
		return 0;
	}
}
