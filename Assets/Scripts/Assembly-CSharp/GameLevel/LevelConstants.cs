namespace GameLevel
{
	public static class LevelConstants
	{
		public const string JsonExtension = "*.json";

		public const int DefaultStartSun = 500;

		public const int DefaultMaxWave = 10;

		public const int DefaultCardCount = 14;

		public const string ErrorDeserializeFailed = "反序列化失败，数据为空";

		public const string ErrorFileNotFound = "文件不存在: {0}";

		public const string ErrorDeleteFailed = "删除关卡失败: {0}";

		public const string ErrorReadFileFailed = "读取文件失败: {0}\n错误信息: {1}";

		public const string WarningDuplicateLevel = "发现重复关卡：{0}-{1}，已覆盖";

		public const string WarningOverwriteFile = "已经有一个同名文件了，这次会覆盖他";

		public const string SuccessFolderCreated = "创建关卡存档文件夹: {0}";

		public const string SuccessLevelLoaded = "从文件中读取到关卡：{0}，类型:{1}，编号:{2}";

		public const string SuccessLevelSaved = "已生成关卡文件: {0}";

		public const string SuccessLevelOverwritten = "已覆盖并删除原关卡文件，新文件：{0}";

		public static string LevelFolderPath => null;
	}
}
