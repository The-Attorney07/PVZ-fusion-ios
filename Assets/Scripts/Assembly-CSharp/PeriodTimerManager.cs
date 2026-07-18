using System;
using System.Collections.Generic;

[Serializable]
public class PeriodTimerManager
{
	[Serializable]
	private class Timer : IDisposable
	{
		public float Interval;

		public float RemainingTime;

		private Action action;

		public bool cycle;

		public bool end;

		private bool disposed;

		public Action Action => null;

		public Timer(float interval, Action action, bool startImmediately, bool cycle)
		{
		}

		public void OnUpdate()
		{
		}

		public void Dispose()
		{
		}
	}

	private readonly List<Timer> timers;

	public void OnUpdate()
	{
	}
}
