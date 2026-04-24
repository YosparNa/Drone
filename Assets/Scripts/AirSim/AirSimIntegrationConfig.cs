using System.IO;
using UnityEngine;

namespace GraduationProject.AirSim
{
    public static class AirSimIntegrationConfig
    {
        public const string MainMenuScene = "MainMenu";
        public const string SimModeSelectorScene = "SimModeSelector";
        public const string DroneDemoScene = "DroneDemo";
        public const string WrapperDllName = "AirsimWrapper.dll";

        public static string ProjectSettingsJsonPath
        {
            get
            {
                return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "settings.json"));
            }
        }

        public static string EditorPluginDllPath
        {
            get
            {
                return Path.Combine(Application.dataPath, "Plugins", WrapperDllName);
            }
        }

        public static string UserSettingsJsonPath
        {
            get
            {
                string documentsPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);
                return Path.Combine(documentsPath, "AirSim", "settings.json");
            }
        }

        public static bool HasWrapperDll()
        {
            return File.Exists(EditorPluginDllPath);
        }

        public static bool HasSettingsJson()
        {
            return File.Exists(ProjectSettingsJsonPath);
        }

        public static bool SyncSettingsToUserDocuments()
        {
            if (!HasSettingsJson())
            {
                return false;
            }

            string userSettingsDirectory = Path.GetDirectoryName(UserSettingsJsonPath);
            if (string.IsNullOrEmpty(userSettingsDirectory))
            {
                return false;
            }

            Directory.CreateDirectory(userSettingsDirectory);

            string projectContent = File.ReadAllText(ProjectSettingsJsonPath);
            if (File.Exists(UserSettingsJsonPath))
            {
                string userContent = File.ReadAllText(UserSettingsJsonPath);
                if (userContent == projectContent)
                {
                    return true;
                }
            }

            File.Copy(ProjectSettingsJsonPath, UserSettingsJsonPath, true);
            return true;
        }
    }
}
