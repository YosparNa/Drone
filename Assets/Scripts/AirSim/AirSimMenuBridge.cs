using GraduationProject.Training;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace GraduationProject.AirSim
{
    [DefaultExecutionOrder(1000)]
    public class AirSimMenuBridge : MonoBehaviour
    {
        private static AirSimMenuBridge _instance;
        private TrainingCatalog _catalog;
        private Canvas _canvas;
        private Text _headerLabel;
        private Button _nextButton;
        private bool _overlayBuilt;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBridge()
        {
            string activeSceneName = SceneManager.GetActiveScene().name;
            if (activeSceneName != AirSimIntegrationConfig.SimModeSelectorScene &&
                activeSceneName != AirSimIntegrationConfig.DroneDemoScene)
            {
                return;
            }

            if (_instance != null)
            {
                return;
            }

            GameObject bridgeObject = new GameObject("AirSimMenuBridge");
            _instance = bridgeObject.AddComponent<AirSimMenuBridge>();
            DontDestroyOnLoad(bridgeObject);
        }

        private void Awake()
        {
            _catalog = TrainingCatalog.Load();
            EnsureEventSystem();
            BuildOverlay();
            RefreshOverlay();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void Update()
        {
            string activeSceneName = SceneManager.GetActiveScene().name;
            if (activeSceneName != AirSimIntegrationConfig.SimModeSelectorScene &&
                activeSceneName != AirSimIntegrationConfig.DroneDemoScene)
            {
                Destroy(gameObject);
                _instance = null;
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ReturnToMainMenu();
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartAirSimScene();
            }

            if (TrainingSessionState.SequenceMode && Input.GetKeyDown(KeyCode.N))
            {
                LoadNextSequenceScene();
            }

            if (_canvas != null)
            {
                _canvas.gameObject.SetActive(true);
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != AirSimIntegrationConfig.SimModeSelectorScene &&
                scene.name != AirSimIntegrationConfig.DroneDemoScene)
            {
                if (_canvas != null)
                {
                    _canvas.gameObject.SetActive(false);
                }

                return;
            }

            EnsureEventSystem();
            BuildOverlay();
            RefreshOverlay();
        }

        private void BuildOverlay()
        {
            if (_overlayBuilt)
            {
                return;
            }

            GameObject canvasObject = new GameObject("AirSimOverlayCanvas");
            canvasObject.transform.SetParent(transform, false);

            _canvas = canvasObject.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObject.AddComponent<GraphicRaycaster>();

            GameObject panel = new GameObject("OverlayPanel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvasObject.transform, false);

            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.02f, 0.87f);
            panelRect.anchorMax = new Vector2(0.48f, 0.98f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            Image panelImage = panel.GetComponent<Image>();
            panelImage.color = new Color(0.03f, 0.08f, 0.14f, 0.82f);

            _headerLabel = CreateText(panel.transform, string.Empty, 24, new Vector2(0.03f, 0.15f), new Vector2(0.97f, 0.85f), TextAnchor.MiddleLeft);

            CreateButton(canvasObject.transform, MainMenuTextConfig.TrainingMenuButton, new Vector2(0.83f, 0.93f), new Vector2(240f, 58f), ReturnToMainMenu);
            CreateButton(canvasObject.transform, MainMenuTextConfig.RestartButton, new Vector2(0.83f, 0.86f), new Vector2(240f, 58f), RestartAirSimScene);
            _nextButton = CreateButton(canvasObject.transform, MainMenuTextConfig.NextButton, new Vector2(0.83f, 0.79f), new Vector2(240f, 58f), LoadNextSequenceScene);

            DontDestroyOnLoad(canvasObject);
            _overlayBuilt = true;
        }

        private void RefreshOverlay()
        {
            if (_headerLabel == null)
            {
                return;
            }

            string mode = TrainingSessionState.SequenceMode ? MainMenuTextConfig.SequenceModeLabel : MainMenuTextConfig.SingleModeLabel;
            string levelName = SceneManager.GetActiveScene().name;
            string droneName = MainMenuTextConfig.UnconfiguredDrone;

            if (_catalog != null)
            {
                TrainingCatalog.LevelEntry level = _catalog.GetLevel(TrainingSessionState.ActiveLevelIndex);
                if (level != null && !string.IsNullOrEmpty(level.DisplayName))
                {
                    levelName = MainMenuTextConfig.GetLevelDisplayName(TrainingSessionState.ActiveLevelIndex, level.DisplayName);
                }

                TrainingCatalog.DroneEntry drone = _catalog.GetDrone(TrainingSessionState.SelectedDroneIndex);
                if (drone != null)
                {
                    droneName = MainMenuTextConfig.GetDroneDisplayName(TrainingSessionState.SelectedDroneIndex, drone.DisplayName);
                }
            }

            _headerLabel.text = string.Format(
                "{0}{1}\n{2}{3}\n{4}{5}\n{6}",
                MainMenuTextConfig.ModePrefix,
                mode,
                MainMenuTextConfig.LevelPrefix,
                levelName,
                MainMenuTextConfig.DronePrefix,
                droneName,
                MainMenuTextConfig.HotkeySummary);

            if (_nextButton != null)
            {
                bool canGoNext = TrainingSessionState.HasNextSequenceLevel(_catalog);
                _nextButton.gameObject.SetActive(TrainingSessionState.SequenceMode);

                Text label = _nextButton.GetComponentInChildren<Text>();
                if (label != null)
                {
                    label.text = canGoNext ? MainMenuTextConfig.NextButton : MainMenuTextConfig.CompleteTrainingButton;
                }
            }
        }

        private void RestartAirSimScene()
        {
            if (_catalog != null)
            {
                string sceneName = TrainingSessionState.GetActiveSceneName(_catalog);
                if (!string.IsNullOrEmpty(sceneName))
                {
                    SceneManager.LoadScene(sceneName);
                    return;
                }
            }

            SceneManager.LoadScene(AirSimIntegrationConfig.SimModeSelectorScene);
        }

        private void LoadNextSequenceScene()
        {
            if (_catalog == null || !TrainingSessionState.SequenceMode)
            {
                ReturnToMainMenu();
                return;
            }

            string nextScene = TrainingSessionState.MoveToNextSequenceLevel(_catalog);
            if (string.IsNullOrEmpty(nextScene))
            {
                ReturnToMainMenu();
                return;
            }

            SceneManager.LoadScene(nextScene);
        }

        private static void ReturnToMainMenu()
        {
            TrainingSessionState.ResetToMenu();
            TrainingSessionState.RequestDirectMenuEntry();
            SceneManager.LoadScene(AirSimIntegrationConfig.MainMenuScene);
        }

        private void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            eventSystem.AddComponent<InputSystemUIInputModule>();
#else
            eventSystem.AddComponent<StandaloneInputModule>();
#endif
        }

        private Text CreateText(Transform parent, string textValue, int fontSize, Vector2 anchorMin, Vector2 anchorMax, TextAnchor alignment)
        {
            GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);

            RectTransform rectTransform = textObject.GetComponent<RectTransform>();
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;

            Text text = textObject.GetComponent<Text>();
            text.font = TrainingUiFont.Get();
            text.text = textValue;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private Button CreateButton(Transform parent, string label, Vector2 anchor, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            GameObject buttonObject = new GameObject(label + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);

            RectTransform rectTransform = buttonObject.GetComponent<RectTransform>();
            rectTransform.anchorMin = anchor;
            rectTransform.anchorMax = anchor;
            rectTransform.sizeDelta = size;
            rectTransform.anchoredPosition = Vector2.zero;

            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.54f, 0.68f, 0.67f, 0.94f);

            Button button = buttonObject.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = image.color;
            colors.highlightedColor = new Color(0.67f, 0.8f, 0.78f, 1f);
            colors.pressedColor = new Color(0.43f, 0.57f, 0.56f, 1f);
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = new Color(0.72f, 0.72f, 0.72f, 0.7f);
            button.colors = colors;
            button.onClick.AddListener(onClick);
            buttonObject.AddComponent<MenuButtonHoverEffect>();

            GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(buttonObject.transform, false);

            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            Text text = textObject.GetComponent<Text>();
            text.font = TrainingUiFont.Get();
            text.text = label;
            text.fontSize = 24;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            return button;
        }
    }
}
