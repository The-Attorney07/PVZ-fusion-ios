using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;

public class GameAPP : MonoBehaviour
{
	public struct EVEPlant
	{
		public int row;

		public int column;

		public PlantType type;
	}

	public struct LastCards
	{
		public PlantType theSeedType;

		public bool isExtra;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPlaySound_003Ed__71 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public int theSoundID;

		public float theVolume;

		public float pitch;

		private SoundType _003CsoundType_003E5__2;

		private TaskAwaiter<bool> _003C_003Eu__1;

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

	public static GameAPP Instance;

	public static Transform canvas;

	public static Transform canvasUp;

	public static GameObject board;

	public static GameObject[] particlePrefab;

	public static GameObject[] itemPrefab;

	public static Sprite[] spritePrefab;

	public static List<LastCards> lastCards;

	public static float currentMusicVolume;

	public static float currentDrumVolume;

	public static long theMoneyCount;

	public static bool[] advLevelCompleted;

	public static bool[] clgLevelCompleted;

	public static bool[] gameLevelCompleted;

	public static bool[] survivalLevelCompleted;

	public static HashSet<int> exploreLevelCompleted;

	public static HashSet<int> skinLevelCompleted;

	public static HashSet<int> customCompleted;

	public static int newAdvArrivedLevel;

	public static HashSet<string> nameLevelCompleted;

	public static int theBoardLevel;

	public static LevelType theBoardType;

	public static string theIZLevelName;

	public static GameStatus theGameStatus;

	public static bool developerMode;

	public static List<EVEPlant> plantEVE;

	public static bool mouseFlip;

	public static bool isFullScreen;

	public static string playerName;

	public static int advantureLevel;

	public static int advantureZhouMu;

	public static int towerLevel;

	public static List<PlantType> randomPlantInZhouMu;

	public static List<PlantType> bannedInPVPScaryPot;

	public static List<ZombieType> bannedInPVPScaryPot_zombie;

	public static bool almanalTextSafe;

	public static bool TravelMenu;

	public static ResourcesManager resourcesManager;

	public static CustomIZManager customIZManager;

	public static SoundManager soundManager;

	public static ItemManager itemManager;

	public static UIResourcesLoader UIManager;

	public static GameConfig config;

	public static KeyCode keyCode;

	public static List<KeyCode> keyCode2;

	public const float const_x = 1.35f;

	public const float const_y = 1.67f;

	public const float const_y2 = 1.45f;

	public const float mower_x = -6f;

	public const int MaxDamage = 1000000;

	public const float 屋顶X坐标 = 1.5f;

	public const float 屋顶斜率 = 0.22f;

	public const int 基础卡数量 = 41;

	public const int 字符串长度 = 64;

	public const float PotOffset = 0.1f;

	public const int ultimatePlantStartID = 900;

	public const int _1B = 1000000000;

	public static AudioSource music;

	public static AudioSource musicDrum;

	public static PreludeMusic prelude;

	public static DelayAction delayAction;

	public static TMP_FontAsset font;

	public static TMP_FontAsset font_col;

	private bool isDrumPlaying;

	public static long RealTime;

	private float realTimeUpdater;

	private void Awake()
	{
	}

	public static long GetTime()
	{
		return 0L;
	}

	private static string FormatTimestamp(long timestamp)
	{
		return null;
	}

	private void Start()
	{
	}

	public static void PlaySound(SoundType soundType, float theVolume = 0.5f, float pitch = 1f)
	{
	}

	[AsyncStateMachine(typeof(_003CPlaySound_003Ed__71))]
	public static void PlaySound(int theSoundID, float theVolume = 0.5f, float pitch = 1f)
	{
	}

	public void PlayMusic(MusicType id)
	{
	}

	private void LoadResources()
	{
	}

	private static void LoadParticle()
	{
	}

	private static void LoadSprite()
	{
	}

	private static void LoadItem()
	{
	}

	private void Update()
	{
	}

	private void MusicUpdate()
	{
	}

	private void DayMusicUpdate()
	{
	}

	private void NightMusicUpdate()
	{
	}

	private void SearchEnumBug()
	{
	}
}
