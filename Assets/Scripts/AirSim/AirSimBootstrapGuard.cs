using GraduationProject.AirSim;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace GraduationProject.AirSim
{
    [DefaultExecutionOrder(-10000)]
    public class AirSimBootstrapGuard : MonoBehaviour
    {
        [SerializeField] private bool _stopPlayModeWhenWrapperMissing = true;

        private void Awake()
        {
            if (!AirSimIntegrationConfig.HasWrapperDll())
            {
                Debug.LogError(
                    "AirSim wrapper missing. Expected native plugin at: " +
                    AirSimIntegrationConfig.EditorPluginDllPath +
                    ". Build official AirSim Unity wrapper first, then copy AirsimWrapper.dll into Assets/Plugins.");

#if UNITY_EDITOR
                if (_stopPlayModeWhenWrapperMissing)
                {
                    EditorApplication.isPlaying = false;
                }
#endif
                return;
            }

            if (!AirSimIntegrationConfig.HasSettingsJson())
            {
                Debug.LogWarning(
                    "AirSim settings.json not found at project root. Expected path: " +
                    AirSimIntegrationConfig.ProjectSettingsJsonPath +
                    ". A default file can be created automatically by SimModeSelector.");
                return;
            }

            if (!AirSimIntegrationConfig.SyncSettingsToUserDocuments())
            {
                Debug.LogWarning(
                    "AirSim settings.json could not be synchronized to Documents. Expected destination: " +
                    AirSimIntegrationConfig.UserSettingsJsonPath +
                    ". Native AirSim may fall back to an outdated user configuration.");
            }
        }
    }
}
