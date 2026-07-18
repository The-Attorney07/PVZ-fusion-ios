using System.Collections.Generic;
using UnityEngine;

public static class GameMaterial
{
	private static readonly Dictionary<MaterialType, Material> MaterialsDic;

	public static MaterialPropertyBlock propBlock;

	static GameMaterial()
	{
	}

	public static Material GetMaterial(MaterialType materialType)
	{
		return null;
	}

	public static void SetMaterial(this SpriteRenderer renderer, MaterialType materialType)
	{
	}

	public static void SetMaterial(this List<SpriteRenderer> renderer, MaterialType materialType)
	{
	}

	public static void SetBrightness(this SpriteRenderer renderer, float brightness)
	{
	}

	public static void SetBrightness(this List<SpriteRenderer> renderers, float brightness)
	{
	}

	public static void SetBrightness(this SpriteRenderer[] renderers, float brightness)
	{
	}
}
