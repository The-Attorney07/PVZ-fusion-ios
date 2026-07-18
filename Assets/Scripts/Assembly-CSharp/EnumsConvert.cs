using System;

public static class EnumsConvert
{
	public static bool TryConvertTo<T>(this Enum _enum, out T result) where T : Enum
	{
		result = default(T);
		return false;
	}
}
