using System;
using System.Collections.Generic;

public static class ListExtensions
{
	private static readonly Random random;

	public static void Shuffle<T>(this IList<T> list)
	{
	}

	public static T GetRandom<T>(this List<T> list)
	{
		return default(T);
	}

	public static List<T> GetRandom<T>(this List<T> list, int count)
	{
		return null;
	}

	public static bool TryAddUnique<T>(this IList<T> list, T value)
	{
		return false;
	}
}
