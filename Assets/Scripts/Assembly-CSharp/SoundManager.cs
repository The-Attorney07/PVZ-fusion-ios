using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class SoundManager
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPlaySound_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public AudioClip clip;

		public float volume;

		public float pitch;

		public float startTime;

		private AudioSource _003Csource_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public Dictionary<SoundType, AudioClip> sounds;

	public Dictionary<MusicType, AudioClip> musics;

	public static Dictionary<SoundType, (int count, float time)> currentSoundCount;

	private readonly Dictionary<MusicType, MusicType> drumPairs;

	public static Dictionary<MusicType, string> MusicNames;

	private void LoadSound()
	{
	}

	private void LoadMusic()
	{
	}

	public bool TryGetMusicDrum(MusicType theMusicType, out AudioClip drumMusicType)
	{
		drumMusicType = null;
		return false;
	}

	public static float GetSoundPitch(int soundID, float defaultPitch)
	{
		return 0f;
	}

	public static float GetSoundStartTime(int soundID)
	{
		return 0f;
	}

	[AsyncStateMachine(typeof(_003CPlaySound_003Ed__9))]
	public static Task<bool> PlaySound(AudioClip clip, float volume = 1f, float pitch = 1f, float startTime = 0f)
	{
		return null;
	}
}
