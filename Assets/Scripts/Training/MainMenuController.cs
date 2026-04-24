using System.Collections.Generic;
using Coffee.UIEffects;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace GraduationProject.Training
{
    public class MainMenuController : MonoBehaviour
    {
        private const float CardWidth = 640f;
        private const float WideCardWidth = 720f;
        private const float ButtonSpacing = 12f;

        private readonly List<GameObject> _panels = new List<GameObject>();

        private readonly Color _cardColor = new Color(0.965f, 0.965f, 0.955f, 0.9f);
        private readonly Color _cardShadowColor = new Color(0.02f, 0.03f, 0.04f, 0.14f);
        private readonly Color _outlineColor = new Color(1f, 1f, 1f, 0.22f);
        private readonly Color _textPrimary = new Color(0.1f, 0.11f, 0.12f, 1f);
        private readonly Color _textSecondary = new Color(0.38f, 0.4f, 0.42f, 1f);
        private readonly Color _buttonColor = new Color(0.12f, 0.14f, 0.17f, 1f);
        private readonly Color _buttonHoverColor = new Color(0.18f, 0.2f, 0.23f, 1f);
        private readonly Color _buttonPressedColor = new Color(0.08f, 0.09f, 0.11f, 1f);
        private readonly Color _buttonTextColor = Color.white;
        private readonly Color _infoChipColor = new Color(1f, 1f, 1f, 0.78f);
        private readonly Color _droneStandbyColor = new Color(0.76f, 0.14f, 0.12f, 1f);
        private readonly Color _droneSelectedColor = new Color(0.14f, 0.63f, 0.21f, 1f);
        private readonly Color _droneLabelCardColor = new Color(0.08f, 0.09f, 0.1f, 0.9f);
        private readonly Color _droneLabelShadowColor = new Color(0.02f, 0.02f, 0.03f, 0.2f);
        private readonly Color _droneLabelTextColor = new Color(0.98f, 0.98f, 0.98f, 1f);
        private readonly Color _droneLabelAccentColor = new Color(1f, 1f, 1f, 0.18f);

        private readonly Vector2 _primaryButtonSize = new Vector2(300f, 58f);
        private readonly Vector2 _secondaryButtonSize = new Vector2(240f, 54f);
        private readonly Vector2 _levelButtonSize = new Vector2(420f, 54f);

        private TrainingCatalog _catalog;
        private Canvas _canvas;
        private RectTransform _canvasRect;
        private Camera _menuCamera;

        private GameObject _splashPanel;
        private GameObject _mainPanel;
        private GameObject _singleLevelPanel;
        private GameObject _sequencePanel;

        private Text _currentDroneLabel;
        private Text _singleLevelDroneLabel;
        private Text _sequenceDroneLabel;

        private RectTransform[] _droneLabelRoots;
        private Text[] _droneLabelTexts;
        private Transform[] _droneLabelAnchors;
        private Image[] _droneLabelCards;

        private void Awake()
        {
            _catalog = TrainingCatalog.Load();
            EnsureMenuCamera();
            EnsureEventSystem();
            BuildUi();
            RefreshDroneSelectionVisuals();

            if (TrainingSessionState.ConsumeDirectMenuEntry())
            {
                ShowPanel(_mainPanel);
            }
            else
            {
                ShowSplash();
            }
        }

        private void Update()
        {
            if (_splashPanel != null && _splashPanel.activeSelf)
            {
                if (Input.anyKeyDown || Input.GetMouseButtonDown(0))
                {
                    ShowPanel(_mainPanel);
                }

                return;
            }

            if (Input.GetMouseButtonDown(0) && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))
            {
                TrySelectDroneFromScene();
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ShowPanel(_mainPanel);
            }

            UpdateDroneLabels();
        }

        private void BuildUi()
        {
            _canvas = CreateCanvas();
            _canvasRect = _canvas.GetComponent<RectTransform>();

            _splashPanel = CreateSplashPanel();
            _mainPanel = CreateMainPanel();
            _singleLevelPanel = CreateSingleLevelPanel();
            _sequencePanel = CreateSequencePanel();
            CreateDroneLabels();
        }

        private Canvas CreateCanvas()
        {
            GameObject canvasObject = new GameObject("MainMenuCanvas");
            canvasObject.transform.SetParent(transform, false);

            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = _menuCamera;
            canvas.planeDistance = 1f;
            canvas.pixelPerfect = true;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            scaler.referencePixelsPerUnit = 100f;

            canvasObject.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private GameObject CreateSplashPanel()
        {
            GameObject panel = CreateMenuPanel("SplashPanel");
            Transform card = CreateCard(panel.transform, "SplashCard", new Vector2(0.5f, 0.56f), new Vector2(760f, 260f)).transform;
            VerticalLayoutGroup layout = AddVerticalLayout(card.gameObject, 18f, new RectOffset(48, 48, 34, 34), TextAnchor.MiddleCenter);

            CreateSpacer(card, 4f);
            Text title = CreateLayoutText(card, MainMenuTextConfig.SplashTitle, 58, FontStyle.Bold, TextAnchor.MiddleCenter, 660f, 74f);
            ConfigureTitleEffect(title);

            Text subtitle = CreateLayoutText(card, MainMenuTextConfig.SplashSubtitle, 28, FontStyle.Normal, TextAnchor.MiddleCenter, 520f, 40f);
            subtitle.color = _textSecondary;

            Text hint = CreateLayoutText(card, MainMenuTextConfig.SplashHint, 28, FontStyle.Bold, TextAnchor.MiddleCenter, 620f, 42f);
            hint.color = _textSecondary;
            ConfigurePromptEffect(hint);

            layout.CalculateLayoutInputVertical();
            return panel;
        }

        private GameObject CreateMainPanel()
        {
            GameObject panel = CreateMenuPanel("MainPanel");
            Transform card = CreateCard(panel.transform, "MainCard", new Vector2(0.5f, 0.54f), new Vector2(CardWidth, 520f)).transform;
            AddVerticalLayout(card.gameObject, 14f, new RectOffset(48, 48, 34, 34), TextAnchor.UpperCenter);

            Text title = CreateLayoutText(card, MainMenuTextConfig.MainTitle, 44, FontStyle.Bold, TextAnchor.MiddleCenter, 420f, 56f);
            ConfigureTitleEffect(title);

            _currentDroneLabel = CreateInfoChip(card, 420f);

            Text hint = CreateLayoutText(card, MainMenuTextConfig.MainDroneHint, 19, FontStyle.Normal, TextAnchor.MiddleCenter, 500f, 34f);
            hint.color = _textSecondary;

            CreateSpacer(card, 10f);

            Transform buttonStack = CreateVerticalButtonStack(card, "MainButtonStack", 340f, ButtonSpacing);
            CreateLayoutButton(buttonStack, MainMenuTextConfig.SingleTrainingButton, _primaryButtonSize, ShowSingleLevelPanel);
            CreateLayoutButton(buttonStack, MainMenuTextConfig.SequenceTrainingButton, _primaryButtonSize, ShowSequencePanel);
            CreateLayoutButton(buttonStack, MainMenuTextConfig.ExitGameButton, _primaryButtonSize, ExitGame);

            return panel;
        }

        private GameObject CreateSingleLevelPanel()
        {
            GameObject panel = CreateMenuPanel("SingleLevelPanel");
            Transform card = CreateCard(panel.transform, "SingleLevelCard", new Vector2(0.5f, 0.52f), new Vector2(WideCardWidth, 760f)).transform;
            AddVerticalLayout(card.gameObject, 12f, new RectOffset(48, 48, 30, 30), TextAnchor.UpperCenter);

            Text title = CreateLayoutText(card, MainMenuTextConfig.SinglePanelTitle, 42, FontStyle.Bold, TextAnchor.MiddleCenter, 520f, 54f);
            ConfigureTitleEffect(title);

            _singleLevelDroneLabel = CreateInfoChip(card, 400f);

            Text description = CreateLayoutText(card, MainMenuTextConfig.SinglePanelDescription, 20, FontStyle.Normal, TextAnchor.MiddleCenter, 540f, 34f);
            description.color = _textSecondary;

            CreateSpacer(card, 6f);

            Transform levelStack = CreateVerticalButtonStack(card, "SingleLevelStack", 450f, ButtonSpacing);
            if (_catalog != null)
            {
                for (int i = 0; i < _catalog.Levels.Count; i++)
                {
                    int levelIndex = i;
                    TrainingCatalog.LevelEntry level = _catalog.Levels[i];
                    string displayName = MainMenuTextConfig.GetLevelDisplayName(i, level.DisplayName);
                    string label = string.Format("{0}. {1}", i + 1, displayName);
                    CreateLayoutButton(levelStack, label, _levelButtonSize, delegate
                    {
                        StartSingleLevel(levelIndex);
                    });
                }
            }

            CreateSpacer(card, 4f);

            Transform footerStack = CreateVerticalButtonStack(card, "SingleFooterStack", 280f, ButtonSpacing);
            CreateLayoutButton(footerStack, MainMenuTextConfig.BackToMainButton, _secondaryButtonSize, delegate
            {
                ShowPanel(_mainPanel);
            });

            return panel;
        }

        private GameObject CreateSequencePanel()
        {
            GameObject panel = CreateMenuPanel("SequencePanel");
            Transform card = CreateCard(panel.transform, "SequenceCard", new Vector2(0.5f, 0.52f), new Vector2(WideCardWidth, 680f)).transform;
            AddVerticalLayout(card.gameObject, 12f, new RectOffset(48, 48, 30, 30), TextAnchor.UpperCenter);

            Text title = CreateLayoutText(card, MainMenuTextConfig.SequencePanelTitle, 42, FontStyle.Bold, TextAnchor.MiddleCenter, 520f, 54f);
            ConfigureTitleEffect(title);

            _sequenceDroneLabel = CreateInfoChip(card, 400f);

            Text description = CreateLayoutText(card, MainMenuTextConfig.SequenceDescription, 20, FontStyle.Normal, TextAnchor.MiddleCenter, 560f, 38f);
            description.color = _textSecondary;

            CreateSpacer(card, 8f);

            Transform listStack = CreateVerticalButtonStack(card, "SequenceListStack", 520f, 8f);
            if (_catalog != null)
            {
                for (int i = 0; i < _catalog.Levels.Count; i++)
                {
                    string displayName = MainMenuTextConfig.GetLevelDisplayName(i, _catalog.Levels[i].DisplayName);
                    Text line = CreateLayoutText(listStack, string.Format("{0}. {1}", i + 1, displayName), 22, FontStyle.Normal, TextAnchor.MiddleCenter, 520f, 30f);
                    line.color = _textPrimary;
                }
            }

            CreateSpacer(card, 8f);

            Transform footerStack = CreateVerticalButtonStack(card, "SequenceFooterStack", 340f, ButtonSpacing);
            CreateLayoutButton(footerStack, MainMenuTextConfig.StartSequenceButton, _primaryButtonSize, StartSequenceTraining);
            CreateLayoutButton(footerStack, MainMenuTextConfig.BackToMainButton, _secondaryButtonSize, delegate
            {
                ShowPanel(_mainPanel);
            });

            return panel;
        }

        private GameObject CreateMenuPanel(string name)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform));
            panel.transform.SetParent(_canvas.transform, false);
            Stretch(panel.GetComponent<RectTransform>());
            panel.SetActive(false);
            _panels.Add(panel);
            return panel;
        }

        private GameObject CreateCard(Transform parent, string name, Vector2 anchor, Vector2 size)
        {
            GameObject shadow = CreateImageObject(name + "Shadow", parent, _cardShadowColor);
            RectTransform shadowRect = shadow.GetComponent<RectTransform>();
            shadowRect.anchorMin = anchor;
            shadowRect.anchorMax = anchor;
            shadowRect.sizeDelta = size;
            shadowRect.anchoredPosition = new Vector2(12f, -12f);

            GameObject card = CreateImageObject(name, parent, _cardColor);
            RectTransform cardRect = card.GetComponent<RectTransform>();
            cardRect.anchorMin = anchor;
            cardRect.anchorMax = anchor;
            cardRect.sizeDelta = size;
            cardRect.anchoredPosition = Vector2.zero;

            Outline outline = card.AddComponent<Outline>();
            outline.effectColor = _outlineColor;
            outline.effectDistance = new Vector2(1f, -1f);

            return card;
        }

        private VerticalLayoutGroup AddVerticalLayout(GameObject target, float spacing, RectOffset padding, TextAnchor alignment)
        {
            VerticalLayoutGroup layout = target.AddComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.padding = padding;
            layout.childAlignment = alignment;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            ContentSizeFitter fitter = target.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
            return layout;
        }

        private Transform CreateVerticalButtonStack(Transform parent, string name, float width, float spacing)
        {
            GameObject stackObject = new GameObject(name, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter), typeof(LayoutElement));
            stackObject.transform.SetParent(parent, false);

            LayoutElement layoutElement = stackObject.GetComponent<LayoutElement>();
            layoutElement.preferredWidth = width;

            VerticalLayoutGroup layoutGroup = stackObject.GetComponent<VerticalLayoutGroup>();
            layoutGroup.spacing = spacing;
            layoutGroup.padding = new RectOffset(0, 0, 0, 0);
            layoutGroup.childAlignment = TextAnchor.UpperCenter;
            layoutGroup.childControlWidth = false;
            layoutGroup.childControlHeight = false;
            layoutGroup.childForceExpandWidth = false;
            layoutGroup.childForceExpandHeight = false;

            ContentSizeFitter fitter = stackObject.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            return stackObject.transform;
        }

        private Text CreateLayoutText(Transform parent, string textValue, int fontSize, FontStyle style, TextAnchor alignment, float width, float height)
        {
            GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
            textObject.transform.SetParent(parent, false);

            LayoutElement layoutElement = textObject.GetComponent<LayoutElement>();
            layoutElement.preferredWidth = width;
            layoutElement.preferredHeight = height;

            Text text = textObject.GetComponent<Text>();
            text.text = textValue;
            text.font = TrainingUiFont.Get();
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.alignment = alignment;
            text.color = _textPrimary;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.resizeTextForBestFit = false;
            return text;
        }

        private Text CreateInfoChip(Transform parent, float width)
        {
            GameObject chip = CreateImageObject("InfoChip", parent, _infoChipColor);
            chip.AddComponent<LayoutElement>().preferredWidth = width;
            chip.GetComponent<LayoutElement>().preferredHeight = 50f;
            ConfigureInfoCardEffect(chip);

            Text text = CreateText(chip.transform, string.Empty, 26, new Vector2(0.5f, 0.5f), new Vector2(width - 28f, 40f), FontStyle.Bold);
            text.color = _textSecondary;
            ConfigureInfoTextEffect(text);
            return text;
        }

        private void CreateSpacer(Transform parent, float height)
        {
            GameObject spacer = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
            spacer.transform.SetParent(parent, false);
            LayoutElement layoutElement = spacer.GetComponent<LayoutElement>();
            layoutElement.preferredWidth = 10f;
            layoutElement.preferredHeight = height;
        }

        private Button CreateLayoutButton(Transform parent, string label, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            GameObject buttonRoot = new GameObject(label + "ButtonRoot", typeof(RectTransform), typeof(LayoutElement));
            buttonRoot.transform.SetParent(parent, false);

            LayoutElement rootLayout = buttonRoot.GetComponent<LayoutElement>();
            rootLayout.preferredWidth = size.x;
            rootLayout.preferredHeight = size.y;

            GameObject shadowObject = CreateImageObject(label + "ButtonShadow", buttonRoot.transform, new Color(0.03f, 0.08f, 0.12f, 0.18f));
            RectTransform shadowRect = shadowObject.GetComponent<RectTransform>();
            shadowRect.anchorMin = new Vector2(0.5f, 0.5f);
            shadowRect.anchorMax = new Vector2(0.5f, 0.5f);
            shadowRect.sizeDelta = size;
            shadowRect.anchoredPosition = new Vector2(8f, -8f);

            GameObject buttonObject = new GameObject(label + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(buttonRoot.transform, false);

            RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
            buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
            buttonRect.sizeDelta = size;
            buttonRect.anchoredPosition = Vector2.zero;

            Image image = buttonObject.GetComponent<Image>();
            image.color = _buttonColor;

            Outline outline = buttonObject.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 1f, 1f, 0.08f);
            outline.effectDistance = new Vector2(1f, -1f);

            Button button = buttonObject.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = _buttonColor;
            colors.highlightedColor = _buttonHoverColor;
            colors.pressedColor = _buttonPressedColor;
            colors.selectedColor = _buttonHoverColor;
            colors.disabledColor = new Color(0.65f, 0.65f, 0.65f, 0.7f);
            colors.fadeDuration = 0.14f;
            button.colors = colors;
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);
            buttonObject.AddComponent<MenuButtonHoverEffect>();

            int fontSize = label.Length > 12 ? 25 : 28;
            Text buttonText = CreateText(buttonObject.transform, label, fontSize, new Vector2(0.5f, 0.5f), size - new Vector2(28f, 8f), FontStyle.Bold);
            buttonText.color = _buttonTextColor;

            Shadow textShadow = buttonText.gameObject.AddComponent<Shadow>();
            textShadow.effectColor = new Color(0f, 0f, 0f, 0.28f);
            textShadow.effectDistance = new Vector2(0f, -1f);

            return button;
        }

        private GameObject CreateImageObject(string name, Transform parent, Color color)
        {
            GameObject imageObject = new GameObject(name, typeof(RectTransform), typeof(Image));
            imageObject.transform.SetParent(parent, false);
            imageObject.GetComponent<Image>().color = color;
            return imageObject;
        }

        private Text CreateText(Transform parent, string textValue, int fontSize, Vector2 anchor, Vector2 size, FontStyle fontStyle = FontStyle.Normal)
        {
            GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);

            RectTransform rectTransform = textObject.GetComponent<RectTransform>();
            rectTransform.anchorMin = anchor;
            rectTransform.anchorMax = anchor;
            rectTransform.sizeDelta = size;
            rectTransform.anchoredPosition = Vector2.zero;

            Text text = textObject.GetComponent<Text>();
            text.text = textValue;
            text.font = TrainingUiFont.Get();
            text.fontSize = fontSize;
            text.fontStyle = fontStyle;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = _textPrimary;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.resizeTextForBestFit = false;
            return text;
        }

        private void ShowSplash()
        {
            foreach (GameObject panel in _panels)
            {
                panel.SetActive(false);
            }

            _splashPanel.SetActive(true);
            SetDroneLabelsVisible(false);
            RefreshLabels();
        }

        private void ShowPanel(GameObject targetPanel)
        {
            foreach (GameObject panel in _panels)
            {
                panel.SetActive(panel == targetPanel);
            }

            SetDroneLabelsVisible(true);
            RefreshLabels();
            UpdateDroneLabels();
        }

        private void ShowSingleLevelPanel()
        {
            ShowPanel(_singleLevelPanel);
        }

        private void ShowSequencePanel()
        {
            ShowPanel(_sequencePanel);
        }

        private void StartSingleLevel(int levelIndex)
        {
            if (_catalog == null)
            {
                return;
            }

            TrainingSessionState.StartSingleLevel(levelIndex);
            string sceneName = TrainingSessionState.GetActiveSceneName(_catalog);
            if (!string.IsNullOrEmpty(sceneName))
            {
                SceneManager.LoadScene(sceneName);
            }
        }

        private void StartSequenceTraining()
        {
            if (_catalog == null)
            {
                return;
            }

            TrainingSessionState.StartSequence();
            string sceneName = TrainingSessionState.GetActiveSceneName(_catalog);
            if (!string.IsNullOrEmpty(sceneName))
            {
                SceneManager.LoadScene(sceneName);
            }
        }

        private void SelectDrone(int droneIndex)
        {
            TrainingSessionState.SelectedDroneIndex = droneIndex;
            RefreshLabels();
            RefreshDroneSelectionVisuals();
        }

        private void RefreshLabels()
        {
            string droneName = MainMenuTextConfig.UnconfiguredDrone;

            if (_catalog != null)
            {
                TrainingCatalog.DroneEntry drone = _catalog.GetDrone(TrainingSessionState.SelectedDroneIndex);
                if (drone != null)
                {
                    droneName = MainMenuTextConfig.GetDroneDisplayName(TrainingSessionState.SelectedDroneIndex, drone.DisplayName);
                }
            }

            string summary = MainMenuTextConfig.CurrentDronePrefix + droneName;

            if (_currentDroneLabel != null)
            {
                _currentDroneLabel.text = summary;
            }

            if (_singleLevelDroneLabel != null)
            {
                _singleLevelDroneLabel.text = summary;
            }

            if (_sequenceDroneLabel != null)
            {
                _sequenceDroneLabel.text = summary;
            }
        }

        private void ExitGame()
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void EnsureMenuCamera()
        {
            Camera existingCamera = Camera.main != null ? Camera.main : FindObjectOfType<Camera>();
            if (existingCamera != null)
            {
                _menuCamera = existingCamera;
                ConfigureMenuCamera(_menuCamera);
                return;
            }

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(transform, false);

            Camera cameraComponent = cameraObject.AddComponent<Camera>();
            ConfigureMenuCamera(cameraComponent);
            cameraObject.AddComponent<AudioListener>();
            _menuCamera = cameraComponent;
        }

        private void ConfigureMenuCamera(Camera cameraComponent)
        {
            cameraComponent.clearFlags = CameraClearFlags.SolidColor;
            cameraComponent.backgroundColor = new Color(0.12f, 0.18f, 0.24f, 1f);
            cameraComponent.fieldOfView = 29f;
            cameraComponent.nearClipPlane = 0.3f;
            cameraComponent.farClipPlane = 200f;
            cameraComponent.transform.position = new Vector3(0f, 2.7f, -12.6f);
            cameraComponent.transform.rotation = Quaternion.Euler(1.5f, 0f, 0f);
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

        private void TrySelectDroneFromScene()
        {
            if (_menuCamera == null)
            {
                return;
            }

            Ray ray = _menuCamera.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                return;
            }

            int droneIndex = ResolveDroneIndex(hit.transform);
            if (droneIndex >= 0)
            {
                SelectDrone(droneIndex);
            }
        }

        private int ResolveDroneIndex(Transform hitTransform)
        {
            if (_catalog == null)
            {
                return -1;
            }

            Transform current = hitTransform;
            while (current != null)
            {
                string objectName = current.name;
                if (objectName.StartsWith("DroneMount_"))
                {
                    if (int.TryParse(objectName.Substring("DroneMount_".Length), out int mountIndex))
                    {
                        return mountIndex;
                    }
                }

                if (objectName.StartsWith("DroneHitbox_"))
                {
                    if (int.TryParse(objectName.Substring("DroneHitbox_".Length), out int hitboxIndex))
                    {
                        return hitboxIndex;
                    }
                }

                if (objectName.StartsWith("WallDrone_"))
                {
                    string droneName = objectName.Substring("WallDrone_".Length);
                    for (int i = 0; i < _catalog.Drones.Count; i++)
                    {
                        TrainingCatalog.DroneEntry drone = _catalog.GetDrone(i);
                        if (drone != null && MainMenuTextConfig.GetDroneDisplayName(i, drone.DisplayName) == droneName)
                        {
                            return i;
                        }
                    }
                }

                current = current.parent;
            }

            return -1;
        }

        private void CreateDroneLabels()
        {
            if (_catalog == null)
            {
                return;
            }

            int droneCount = _catalog.Drones.Count;
            _droneLabelRoots = new RectTransform[droneCount];
            _droneLabelTexts = new Text[droneCount];
            _droneLabelAnchors = new Transform[droneCount];
            _droneLabelCards = new Image[droneCount];

            for (int i = 0; i < droneCount; i++)
            {
                GameObject labelRoot = new GameObject("DroneLabel_" + i, typeof(RectTransform));
                labelRoot.transform.SetParent(_canvas.transform, false);
                RectTransform rootRect = labelRoot.GetComponent<RectTransform>();
                rootRect.sizeDelta = new Vector2(180f, 56f);

                GameObject shadowObject = CreateImageObject("Shadow", labelRoot.transform, _droneLabelShadowColor);
                RectTransform shadowRect = shadowObject.GetComponent<RectTransform>();
                Stretch(shadowRect);
                shadowRect.anchoredPosition = new Vector2(0f, -5f);
                shadowRect.sizeDelta = new Vector2(0f, -2f);

                GameObject cardObject = CreateImageObject("Card", labelRoot.transform, _droneLabelCardColor);
                RectTransform cardRect = cardObject.GetComponent<RectTransform>();
                Stretch(cardRect);

                Outline cardOutline = cardObject.AddComponent<Outline>();
                cardOutline.effectColor = new Color(1f, 1f, 1f, 0.08f);
                cardOutline.effectDistance = new Vector2(1f, -1f);

                GameObject accentObject = CreateImageObject("Accent", cardObject.transform, _droneLabelAccentColor);
                RectTransform accentRect = accentObject.GetComponent<RectTransform>();
                accentRect.anchorMin = new Vector2(0.5f, 1f);
                accentRect.anchorMax = new Vector2(0.5f, 1f);
                accentRect.sizeDelta = new Vector2(120f, 3f);
                accentRect.anchoredPosition = new Vector2(0f, -4f);

                string fallbackName = _catalog.GetDrone(i) != null ? _catalog.GetDrone(i).DisplayName : string.Empty;
                Text label = CreateText(cardObject.transform, MainMenuTextConfig.GetDroneDisplayName(i, fallbackName), 24, new Vector2(0.5f, 0.5f), new Vector2(152f, 34f), FontStyle.Bold);
                label.color = _droneLabelTextColor;

                Shadow textShadow = label.gameObject.AddComponent<Shadow>();
                textShadow.effectColor = new Color(0f, 0f, 0f, 0.24f);
                textShadow.effectDistance = new Vector2(0f, -1f);

                _droneLabelRoots[i] = rootRect;
                _droneLabelTexts[i] = label;
                _droneLabelAnchors[i] = FindSceneTransform("MenuShowroom/DroneLabelAnchor_" + i);
                _droneLabelCards[i] = cardObject.GetComponent<Image>();
            }
        }

        private void UpdateDroneLabels()
        {
            if (_droneLabelRoots == null || _menuCamera == null || _canvasRect == null)
            {
                return;
            }

            for (int i = 0; i < _droneLabelRoots.Length; i++)
            {
                RectTransform labelRoot = _droneLabelRoots[i];
                Transform anchor = _droneLabelAnchors[i];
                if (labelRoot == null || anchor == null)
                {
                    continue;
                }

                Vector3 screenPoint = _menuCamera.WorldToScreenPoint(anchor.position);
                bool visible = screenPoint.z > 0f;
                labelRoot.gameObject.SetActive(visible);
                if (!visible)
                {
                    continue;
                }

                RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRect, screenPoint, _menuCamera, out Vector2 localPoint);
                labelRoot.anchoredPosition = localPoint;
            }
        }

        private void SetDroneLabelsVisible(bool visible)
        {
            if (_droneLabelRoots == null)
            {
                return;
            }

            for (int i = 0; i < _droneLabelRoots.Length; i++)
            {
                if (_droneLabelRoots[i] != null)
                {
                    _droneLabelRoots[i].gameObject.SetActive(visible);
                }
            }
        }

        private void RefreshDroneSelectionVisuals()
        {
            if (_catalog == null)
            {
                return;
            }

            int selectedIndex = Mathf.Clamp(TrainingSessionState.SelectedDroneIndex, 0, _catalog.Drones.Count - 1);
            for (int i = 0; i < _catalog.Drones.Count; i++)
            {
                Transform mount = FindSceneTransform("MenuShowroom/DroneMount_" + i + "/BackPlate");
                if (mount == null)
                {
                    continue;
                }

                Renderer renderer = mount.GetComponent<Renderer>();
                if (renderer == null)
                {
                    continue;
                }

                renderer.material.color = i == selectedIndex ? _droneSelectedColor : _droneStandbyColor;
            }

            if (_droneLabelCards == null || _droneLabelTexts == null)
            {
                return;
            }

            for (int i = 0; i < _droneLabelCards.Length; i++)
            {
                if (_droneLabelCards[i] == null || _droneLabelTexts[i] == null)
                {
                    continue;
                }

                _droneLabelCards[i].color = i == selectedIndex ? _droneSelectedColor : _droneStandbyColor;
                _droneLabelTexts[i].color = _droneLabelTextColor;
            }
        }

        private Transform FindSceneTransform(string path)
        {
            GameObject root = GameObject.Find("MenuShowroom");
            if (root == null)
            {
                return null;
            }

            string relativePath = path.Replace("MenuShowroom/", string.Empty);
            return root.transform.Find(relativePath);
        }

        private void Stretch(RectTransform rectTransform)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }

        private void ConfigureTitleEffect(Text text)
        {
            UIEffect effect = GetOrAddComponent<UIEffect>(text.gameObject);
            effect.shadowMode = ShadowMode.Shadow3;
            effect.shadowDistance = new Vector2(0f, -1f);
            effect.shadowIteration = 2;
            effect.shadowFade = 0.72f;
            effect.shadowBlurIntensity = 0.5f;
            effect.shadowColorFilter = ColorFilter.Replace;
            effect.shadowColor = new Color(0f, 0f, 0f, 0.2f);
            effect.gradationMode = GradationMode.Vertical;
            effect.gradationIntensity = 0.2f;
            effect.gradationColorFilter = GradationColorFilter.MultiplyAdditive;
            effect.gradationColor1 = new Color(1f, 1f, 1f, 0.14f);
            effect.gradationColor2 = new Color(0f, 0f, 0f, 0.1f);
            effect.edgeMode = EdgeMode.None;
        }

        private void ConfigurePromptEffect(Text text)
        {
            UIEffect effect = GetOrAddComponent<UIEffect>(text.gameObject);
            effect.shadowMode = ShadowMode.Shadow;
            effect.shadowDistance = new Vector2(0f, -1f);
            effect.shadowIteration = 2;
            effect.shadowFade = 0.78f;
            effect.shadowBlurIntensity = 0.55f;
            effect.shadowColorFilter = ColorFilter.Replace;
            effect.shadowColor = new Color(0f, 0f, 0f, 0.2f);
            effect.edgeMode = EdgeMode.Shiny;
            effect.edgeWidth = 0.38f;
            effect.edgeColorFilter = ColorFilter.Replace;
            effect.edgeColor = new Color(1f, 1f, 1f, 0.18f);
            effect.edgeShinyRate = 0.08f;
            effect.edgeShinyWidth = 0.18f;
            effect.edgeShinyAutoPlaySpeed = 0.2f;
        }

        private void ConfigureInfoCardEffect(GameObject infoCard)
        {
            UIEffect effect = GetOrAddComponent<UIEffect>(infoCard);
            effect.shadowMode = ShadowMode.Shadow;
            effect.shadowDistance = new Vector2(0f, -1f);
            effect.shadowIteration = 2;
            effect.shadowFade = 0.7f;
            effect.shadowBlurIntensity = 0.45f;
            effect.shadowColorFilter = ColorFilter.Replace;
            effect.shadowColor = new Color(0f, 0f, 0f, 0.16f);
            effect.gradationMode = GradationMode.Vertical;
            effect.gradationIntensity = 0.14f;
            effect.gradationColorFilter = GradationColorFilter.MultiplyAdditive;
            effect.gradationColor1 = new Color(1f, 1f, 1f, 0.08f);
            effect.gradationColor2 = new Color(0f, 0f, 0f, 0.08f);
            effect.edgeMode = EdgeMode.None;
        }

        private void ConfigureInfoTextEffect(Text text)
        {
            UIEffect effect = GetOrAddComponent<UIEffect>(text.gameObject);
            effect.colorFilter = ColorFilter.Contrast;
            effect.colorIntensity = 0.1f;
            effect.color = new Color(0.08f, 0.08f, 0.08f, 1f);
            effect.shadowMode = ShadowMode.None;
            effect.edgeMode = EdgeMode.None;
            effect.gradationMode = GradationMode.None;
        }

        private static T GetOrAddComponent<T>(GameObject target) where T : Component
        {
            T component = target.GetComponent<T>();
            if (component == null)
            {
                component = target.AddComponent<T>();
            }

            return component;
        }
    }
}
