using UnityEngine;

namespace GraduationProject.Training
{
    public static class TrainingSessionState
    {
        private const string SelectedDroneKey = "GraduationProject.SelectedDroneIndex";
        private const string SelectedLevelKey = "GraduationProject.SelectedLevelIndex";
        private const string SequenceModeKey = "GraduationProject.SequenceMode";
        private const string SequenceIndexKey = "GraduationProject.SequenceIndex";
        private const string SkipSplashOnceKey = "GraduationProject.SkipSplashOnce";

        public static int SelectedDroneIndex
        {
            get { return PlayerPrefs.GetInt(SelectedDroneKey, 0); }
            set
            {
                PlayerPrefs.SetInt(SelectedDroneKey, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        public static int SelectedLevelIndex
        {
            get { return PlayerPrefs.GetInt(SelectedLevelKey, 0); }
            set
            {
                PlayerPrefs.SetInt(SelectedLevelKey, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        public static bool SequenceMode
        {
            get { return PlayerPrefs.GetInt(SequenceModeKey, 0) == 1; }
            private set
            {
                PlayerPrefs.SetInt(SequenceModeKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static int SequenceIndex
        {
            get { return PlayerPrefs.GetInt(SequenceIndexKey, 0); }
            private set
            {
                PlayerPrefs.SetInt(SequenceIndexKey, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        public static int ActiveLevelIndex
        {
            get { return SequenceMode ? SequenceIndex : SelectedLevelIndex; }
        }

        public static void StartSingleLevel(int levelIndex)
        {
            SelectedLevelIndex = levelIndex;
            SequenceMode = false;
            SequenceIndex = levelIndex;
        }

        public static void StartSequence()
        {
            SequenceMode = true;
            SequenceIndex = 0;
            SelectedLevelIndex = 0;
        }

        public static string GetActiveSceneName(TrainingCatalog catalog)
        {
            if (catalog == null)
            {
                return string.Empty;
            }

            TrainingCatalog.LevelEntry level = catalog.GetLevel(ActiveLevelIndex);
            return level != null ? level.SceneName : string.Empty;
        }

        public static bool HasNextSequenceLevel(TrainingCatalog catalog)
        {
            if (!SequenceMode || catalog == null)
            {
                return false;
            }

            return SequenceIndex + 1 < catalog.Levels.Count;
        }

        public static string MoveToNextSequenceLevel(TrainingCatalog catalog)
        {
            if (!HasNextSequenceLevel(catalog))
            {
                SequenceMode = false;
                return string.Empty;
            }

            SequenceIndex += 1;
            SelectedLevelIndex = SequenceIndex;
            TrainingCatalog.LevelEntry nextLevel = catalog.GetLevel(SequenceIndex);
            return nextLevel != null ? nextLevel.SceneName : string.Empty;
        }

        public static void ResetToMenu()
        {
            SequenceMode = false;
            SequenceIndex = SelectedLevelIndex;
        }

        public static void RequestDirectMenuEntry()
        {
            PlayerPrefs.SetInt(SkipSplashOnceKey, 1);
            PlayerPrefs.Save();
        }

        public static bool ConsumeDirectMenuEntry()
        {
            bool shouldSkipSplash = PlayerPrefs.GetInt(SkipSplashOnceKey, 0) == 1;
            if (shouldSkipSplash)
            {
                PlayerPrefs.SetInt(SkipSplashOnceKey, 0);
                PlayerPrefs.Save();
            }

            return shouldSkipSplash;
        }
    }
}
