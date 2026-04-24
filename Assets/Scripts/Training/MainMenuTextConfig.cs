namespace GraduationProject.Training
{
    public static class MainMenuTextConfig
    {
        public const string SplashTitle = "\u65E0\u4EBA\u673A\u8BAD\u7EC3\u7CFB\u7EDF";
        public const string SplashSubtitle = "\u6BD5\u4E1A\u8BBE\u8BA1\u8BAD\u7EC3\u5165\u53E3";
        public const string SplashHint = "\u6309\u4EFB\u610F\u952E\u8FDB\u5165\u4E3B\u754C\u9762";

        public const string MainTitle = "\u4E3B\u754C\u9762";
        public const string CurrentDronePrefix = "\u5F53\u524D\u65E0\u4EBA\u673A: ";
        public const string MainDroneHint = "\u70B9\u51FB\u5899\u4E0A\u65E0\u4EBA\u673A\u53EF\u5207\u6362\u5F53\u524D\u673A\u578B";
        public const string SinglePanelDescription = "\u4ECE\u4E0B\u65B9\u5217\u8868\u4E2D\u76F4\u63A5\u9009\u62E9\u4E00\u4E2A\u8BAD\u7EC3\u5173\u5361\u3002";

        public const string SingleTrainingButton = "\u5355\u4E00\u5173\u5361\u8BAD\u7EC3";
        public const string SequenceTrainingButton = "\u987A\u5E8F\u5173\u5361\u8BAD\u7EC3";
        public const string ExitGameButton = "\u9000\u51FA\u6E38\u620F";
        public const string BackToMainButton = "\u8FD4\u56DE\u4E3B\u754C\u9762";
        public const string StartSequenceButton = "\u5F00\u59CB\u987A\u5E8F\u8BAD\u7EC3";

        public const string SinglePanelTitle = "\u5355\u4E00\u5173\u5361\u8BAD\u7EC3";
        public const string SequencePanelTitle = "\u987A\u5E8F\u5173\u5361\u8BAD\u7EC3";
        public const string SequenceDescription = "\u6309\u76EE\u5F55\u987A\u5E8F\u4F9D\u6B21\u8FDB\u5165\u6240\u6709\u8BAD\u7EC3\u573A\u666F\u3002";

        public const string TrainingMenuButton = "\u8FD4\u56DE\u4E3B\u83DC\u5355";
        public const string RestartButton = "\u91CD\u65B0\u5F00\u59CB";
        public const string NextButton = "\u4E0B\u4E00\u5173";
        public const string CompleteTrainingButton = "\u5B8C\u6210\u8BAD\u7EC3";
        public const string SequenceModeLabel = "\u987A\u5E8F\u8BAD\u7EC3";
        public const string SingleModeLabel = "\u5355\u5173\u8BAD\u7EC3";
        public const string ModePrefix = "\u6A21\u5F0F: ";
        public const string LevelPrefix = "\u5173\u5361: ";
        public const string DronePrefix = "\u65E0\u4EBA\u673A: ";
        public const string HotkeySummary = "\u5FEB\u6377\u952E: Esc \u8FD4\u56DE\u83DC\u5355 / R \u91CD\u5F00 / N \u4E0B\u4E00\u5173";
        public const string UnconfiguredDrone = "\u672A\u914D\u7F6E";
        public const string MissingCatalogMessage = "\u8BF7\u5148\u521B\u5EFA TrainingCatalog \u8D44\u6E90\u3002";

        private static readonly string[] DroneDisplayNames =
        {
            "Buzzer",
            "Parrot",
            "Phantom",
            "Racer"
        };

        private static readonly string[] LevelDisplayNames =
        {
            "\u8BAD\u7EC3\u573A\u5730 1",
            "\u8BAD\u7EC3\u573A\u5730 2",
            "\u8BAD\u7EC3\u573A\u5730 3",
            "\u8BAD\u7EC3\u573A\u5730 4",
            "\u8BAD\u7EC3\u573A\u5730 5"
        };

        public static string GetDroneDisplayName(int index, string fallback)
        {
            if (index >= 0 && index < DroneDisplayNames.Length && !string.IsNullOrEmpty(DroneDisplayNames[index]))
            {
                return DroneDisplayNames[index];
            }

            return fallback;
        }

        public static string GetLevelDisplayName(int index, string fallback)
        {
            if (index >= 0 && index < LevelDisplayNames.Length && !string.IsNullOrEmpty(LevelDisplayNames[index]))
            {
                return LevelDisplayNames[index];
            }

            return fallback;
        }
    }
}
