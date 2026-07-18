using System;
using System.Collections.Generic;
using UnityEngine;

public class DelayAction : MonoBehaviour
{
	[Serializable]
	private class ActionClip
	{
		private float timer;

		private readonly Action action;

		public bool active;

		public ActionClip(Action action, float timer)
		{
		}

		public void Update()
		{
		}
	}

	[SerializeField]
	private List<ActionClip> actions;

	public void SetAction(Action action, float timer)
	{
	}

	private void Update()
	{
	}
}
