using System;
using UnityEngine;

namespace com.cyborgAssets.inspectorButtonPro
{
	public class ProButtonAttribute : Attribute, IButtonAttribute
	{
		public string Error => null;

		public bool PerformCheck(UnityEngine.Object obj)
		{
			return false;
		}
	}
}
