using System.Reflection;
using DroneController;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace GraduationProject.Training
{
    public class TrainingBootstrap : MonoBehaviour
    {
        private TrainingCatalog _catalog;
        private Text _headerLabel;
        private Button _nextButton;

        private void Start()
        {
            _catalog = TrainingCatalog.Load();
            ApplySelectedDrone();
            EnsureEventSystem();
            BuildOverlay();
            RefreshOverlay();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ReturnToMenu();
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartScene();
            }

            if (TrainingSessionState.SequenceMode && Input.GetKeyDown(KeyCode.N))
            {
                LoadNextSequenceScene();
            }
        }

        private void ApplySelectedDrone()
        {
            if (_catalog == null)
            {
                return;
            }

            TrainingCatalog.DroneEntry selectedDrone = _catalog.GetDrone(TrainingSessionState.SelectedDroneIndex);
            if (selectedDrone == null || selectedDrone.Prefab == null)
            {
                return;
            }

            DroneMovement[] drones = FindObjectsOfType<DroneMovement>(true);
            if (drones.Length == 0)
            {
                return;
            }

            Transform template = drones[0].transform;
            Vector3 position = template.position;
            Quaternion rotation = template.rotation;
            Transform parent = template.parent;

            GameObject spawnedDrone = Instantiate(selectedDrone.Prefab, position, rotation, parent);
            spawnedDrone.name = selectedDrone.Prefab.name;

            for (int i = 0; i < drones.Length; i++)
            {
                Destroy(drones[i].gameObject);
            }

            UpdateCameraTargets(spawnedDrone.transform);
        }

        private void UpdateCameraTargets(Transform droneTransform)
        {
            FieldInfo followField = typeof(CameraMovement).GetField("_objecToFollow", BindingFlags.Instance | BindingFlags.NonPublic);
            if (followField == null)
            {
                return;
            }

            CameraMovement[] cameraMovements = FindObjectsOfType<CameraMovement>(true);
            for (int i = 0; i < cameraMovements.Length; i++)
            {
                followField.SetValue(cameraMovements[i], droneTransform);
            }
        }

        private void BuildOverlay()
        {
            GameObject canvasObject = new GameObject("TrainingOverlayCanvas");
            canvasObject.transform.SetParent(transform, false);

            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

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

            CreateButton(canvasObject.transform, MainMenuTextConfig.TrainingMenuButton, new Vector2(0.83f, 0.93f), new Vector2(240f, 58f), ReturnToMenu);
            CreateButton(canvasObject.transform, MainMenuTextConfig.RestartButton, new Vector2(0.83f, 0.86f), new Vector2(240f, 58f), RestartScene);
            _nextButton = CreateButton(canvasObject.transform, MainMenuTextConfig.NextButton, new Vector2(0.83f, 0.79f), new Vector2(240f, 58f), LoadNextSequenceScene);
        }

        private void RefreshOverlay()
        {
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

            if (_headerLabel != null)
            {
                _headerLabel.text = string.Format("{0}{1}\n{2}{3}\n{4}{5}\n{6}", MainMenuTextConfig.ModePrefix, mode, MainMenuTextConfig.LevelPrefix, levelName, MainMenuTextConfig.DronePrefix, droneName, MainMenuTextConfig.HotkeySummary);
            }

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

        private void RestartScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private void ReturnToMenu()
        {
            TrainingSessionState.ResetToMenu();
            TrainingSessionState.RequestDirectMenuEntry();
            SceneManager.LoadScene("MainMenu");
        }

        private void LoadNextSequenceScene()
        {
            if (_catalog == null || !TrainingSessionState.SequenceMode)
            {
                ReturnToMenu();
                return;
            }

            string nextScene = TrainingSessionState.MoveToNextSequenceLevel(_catalog);
            if (string.IsNullOrEmpty(nextScene))
            {
                ReturnToMenu();
                return;
            }

            SceneManager.LoadScene(nextScene);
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
