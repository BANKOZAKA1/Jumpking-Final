using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Owns the in-game pause menu and survives scene reloads.
/// </summary>
public sealed class PauseMenuUI : MonoBehaviour
{
    private static readonly Color Ink = new Color(0.08f, 0.055f, 0.07f, 1f);
    private static readonly Color Card = new Color(0.11f, 0.075f, 0.085f, 0.99f);
    private static readonly Color CardLight = new Color(0.18f, 0.12f, 0.12f, 1f);
    private static readonly Color Gold = new Color(1f, 0.55f, 0.12f, 1f);
    private static readonly Color GoldHighlight = new Color(1f, 0.72f, 0.28f, 1f);
    private static readonly Color Cream = new Color(1f, 0.93f, 0.80f, 1f);
    private static readonly Color Danger = new Color(0.62f, 0.16f, 0.12f, 1f);

    private GameObject canvasObject;
    private GameObject mainPage;
    private GameObject settingsPage;
    private GameplayScripts gameplay;
    private CameraFlow cameraFlow;
    private bool gameplayWasEnabled;
    private bool cameraWasEnabled;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (FindAnyObjectByType<PauseMenuUI>() != null)
            return;

        GameObject controller = new GameObject("Pause Menu Controller");
        DontDestroyOnLoad(controller);
        controller.AddComponent<PauseMenuUI>();
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        if (GameObject.Find("Start Menu Canvas") != null ||
            GameObject.Find("Summit Win Canvas") != null)
            return;

        if (canvasObject == null)
            Open();
        else
            ResumeGame();
    }

    /// <summary>
    /// Opens or resumes the pause menu from the serialized mobile HUD button.
    /// Kept public so the button can invoke it through its controller.
    /// </summary>
    public void TogglePauseFromButton()
    {
        if (GameObject.Find("Start Menu Canvas") != null ||
            GameObject.Find("Summit Win Canvas") != null)
            return;

        if (canvasObject == null)
            Open();
        else
            ResumeGame();
    }

    private void Open()
    {
        gameplay = FindAnyObjectByType<GameplayScripts>();
        cameraFlow = FindAnyObjectByType<CameraFlow>();
        gameplayWasEnabled = gameplay != null && gameplay.enabled;
        cameraWasEnabled = cameraFlow != null && cameraFlow.enabled;

        if (gameplay != null)
            gameplay.enabled = false;
        if (cameraFlow != null)
            cameraFlow.enabled = false;

        Time.timeScale = 0f;
        EnsureEventSystem();
        BuildInterface();
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f;

        if (gameplay != null)
            gameplay.enabled = gameplayWasEnabled;
        if (cameraFlow != null)
            cameraFlow.enabled = cameraWasEnabled;

        if (canvasObject != null)
            Destroy(canvasObject);

        canvasObject = null;
        gameplay = null;
        cameraFlow = null;
    }

    private void ReturnToMainMenu()
    {
        PlayerPrefs.Save();
        Time.timeScale = 1f;

        if (canvasObject != null)
            Destroy(canvasObject);

        canvasObject = null;
        StartMenuUI.ReturnToMainMenu();
    }

    private void BuildInterface()
    {
        canvasObject = new GameObject(
            "Pause Menu Canvas",
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 400;
        canvas.pixelPerfect = true;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Image dimmer = CreateImage(
            "Pause Dimmer",
            canvasObject.transform,
            new Color(0.025f, 0.015f, 0.025f, 0.82f),
            true);
        Stretch(dimmer.rectTransform);

        mainPage = CreateContainer("Pause Page", canvasObject.transform);
        Stretch(mainPage.GetComponent<RectTransform>());
        settingsPage = CreateContainer("Pause Settings Page", canvasObject.transform);
        Stretch(settingsPage.GetComponent<RectTransform>());

        BuildMainPage(font);
        BuildSettingsPage(font);

        mainPage.SetActive(true);
        settingsPage.SetActive(false);
        SelectFirstButton(mainPage);
    }

    private void BuildMainPage(Font font)
    {
        Image shadow = CreateImage("Pause Card Shadow", mainPage.transform, new Color(0f, 0f, 0f, 0.52f), false);
        SetRect(shadow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(736f, 796f), new Vector2(14f, -14f));

        Image card = CreateImage("Pause Card", mainPage.transform, Card, false);
        SetRect(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(720f, 780f));
        AddTopAccent(card.transform);

        Text title = CreateText("Title", card.transform, font, "GAME PAUSED", 58, FontStyle.Bold, Color.white);
        SetRect(title.rectTransform, new Vector2(0.5f, 0.84f), new Vector2(620f, 100f));

        Text hint = CreateText("Hint", card.transform, font, "Press ESC to continue", 21, FontStyle.Normal, GoldHighlight);
        SetRect(hint.rectTransform, new Vector2(0.5f, 0.75f), new Vector2(560f, 45f));

        Button continueButton = CreateButton("Continue Button", card.transform, font, "CONTINUE", Gold, Ink);
        SetRect(continueButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0.60f), new Vector2(520f, 82f));
        continueButton.onClick.AddListener(ResumeGame);

        Button settingsButton = CreateButton("Settings Button", card.transform, font, "SETTINGS", CardLight, Cream);
        SetRect(settingsButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0.45f), new Vector2(520f, 78f));
        settingsButton.onClick.AddListener(() => ShowPage(mainPage, settingsPage));

        Button menuButton = CreateButton("Main Menu Button", card.transform, font, "MAIN MENU", CardLight, Cream);
        SetRect(menuButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0.30f), new Vector2(520f, 78f));
        menuButton.onClick.AddListener(ReturnToMainMenu);

        Button exitButton = CreateButton("Exit Game Button", card.transform, font, "EXIT GAME", Danger, Cream);
        SetRect(exitButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0.15f), new Vector2(520f, 78f));
        exitButton.onClick.AddListener(QuitGame);
    }

    private void BuildSettingsPage(Font font)
    {
        Image card = CreateImage("Settings Card", settingsPage.transform, Card, false);
        SetRect(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(820f, 700f));
        AddTopAccent(card.transform);

        Text title = CreateText("Title", card.transform, font, "SETTINGS", 52, FontStyle.Bold, Color.white);
        SetRect(title.rectTransform, new Vector2(0.5f, 0.84f), new Vector2(650f, 90f));

        float savedVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("MasterVolume", 1f));
        AudioListener.volume = savedVolume;

        Text volumeLabel = CreateText(
            "Volume Label",
            card.transform,
            font,
            "MASTER VOLUME  " + Mathf.RoundToInt(savedVolume * 100f) + "%",
            25,
            FontStyle.Bold,
            Cream);
        volumeLabel.alignment = TextAnchor.MiddleLeft;
        SetRect(volumeLabel.rectTransform, new Vector2(0.5f, 0.65f), new Vector2(620f, 55f));

        Slider volume = CreateSlider("Master Volume", card.transform, savedVolume);
        SetRect(volume.GetComponent<RectTransform>(), new Vector2(0.5f, 0.55f), new Vector2(620f, 48f));
        volume.onValueChanged.AddListener(value =>
        {
            AudioListener.volume = value;
            PlayerPrefs.SetFloat("MasterVolume", value);
            volumeLabel.text = "MASTER VOLUME  " + Mathf.RoundToInt(value * 100f) + "%";
        });

        Text displayLabel = CreateText("Display Label", card.transform, font, "DISPLAY MODE", 25, FontStyle.Bold, Cream);
        displayLabel.alignment = TextAnchor.MiddleLeft;
        SetRect(displayLabel.rectTransform, new Vector2(0.5f, 0.40f), new Vector2(620f, 55f));

        Button fullscreen = CreateButton(
            "Fullscreen Button",
            card.transform,
            font,
            Screen.fullScreen ? "FULLSCREEN  ON" : "FULLSCREEN  OFF",
            CardLight,
            Cream);
        SetRect(fullscreen.GetComponent<RectTransform>(), new Vector2(0.5f, 0.30f), new Vector2(620f, 72f));
        Text fullscreenLabel = fullscreen.GetComponentInChildren<Text>();
        fullscreen.onClick.AddListener(() =>
        {
            Screen.fullScreen = !Screen.fullScreen;
            fullscreenLabel.text = Screen.fullScreen ? "FULLSCREEN  ON" : "FULLSCREEN  OFF";
        });

        Button back = CreateButton("Back Button", card.transform, font, "SAVE & BACK", Gold, Ink);
        SetRect(back.GetComponent<RectTransform>(), new Vector2(0.5f, 0.11f), new Vector2(360f, 72f));
        back.onClick.AddListener(() =>
        {
            PlayerPrefs.Save();
            ShowPage(settingsPage, mainPage);
        });
    }

    private static void ShowPage(GameObject current, GameObject next)
    {
        current.SetActive(false);
        next.SetActive(true);
        SelectFirstButton(next);
    }

    private static void SelectFirstButton(GameObject page)
    {
        Button firstButton = page.GetComponentInChildren<Button>();
        if (firstButton != null)
            firstButton.Select();
    }

    private static void QuitGame()
    {
        PlayerPrefs.Save();
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private static void EnsureEventSystem()
    {
        if (EventSystem.current != null)
            return;

        GameObject eventSystem = new GameObject(
            "EventSystem",
            typeof(EventSystem),
            typeof(StandaloneInputModule));
        DontDestroyOnLoad(eventSystem);
    }

    private static GameObject CreateContainer(string name, Transform parent)
    {
        GameObject container = new GameObject(name, typeof(RectTransform));
        container.transform.SetParent(parent, false);
        return container;
    }

    private static Image CreateImage(string name, Transform parent, Color color, bool raycastTarget)
    {
        GameObject imageObject = new GameObject(
            name,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        imageObject.transform.SetParent(parent, false);
        Image image = imageObject.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = raycastTarget;
        return image;
    }

    private static Text CreateText(
        string name,
        Transform parent,
        Font font,
        string value,
        int size,
        FontStyle style,
        Color color)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(parent, false);

        Text text = textObject.GetComponent<Text>();
        text.font = font;
        text.text = value;
        text.fontSize = size;
        text.fontStyle = style;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        text.raycastTarget = false;

        Shadow shadow = textObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.75f);
        shadow.effectDistance = new Vector2(2f, -2f);
        return text;
    }

    private static Button CreateButton(
        string name,
        Transform parent,
        Font font,
        string label,
        Color normalColor,
        Color textColor)
    {
        Image image = CreateImage(name, parent, normalColor, true);
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.navigation = new Navigation { mode = Navigation.Mode.Automatic };

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = GoldHighlight;
        colors.selectedColor = GoldHighlight;
        colors.pressedColor = new Color(0.78f, 0.34f, 0.08f, 1f);
        colors.fadeDuration = 0.08f;
        button.colors = colors;

        Text text = CreateText("Label", image.transform, font, label, 30, FontStyle.Bold, textColor);
        Stretch(text.rectTransform);
        return button;
    }

    private static Slider CreateSlider(string name, Transform parent, float value)
    {
        GameObject sliderObject = new GameObject(name, typeof(RectTransform), typeof(Slider));
        sliderObject.transform.SetParent(parent, false);

        Image background = CreateImage("Background", sliderObject.transform, new Color(0.055f, 0.04f, 0.05f, 1f), false);
        Stretch(background.rectTransform, new Vector2(0f, 0.32f), new Vector2(1f, 0.68f));

        GameObject fillArea = CreateContainer("Fill Area", sliderObject.transform);
        RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
        Stretch(fillAreaRect, new Vector2(0f, 0.2f), new Vector2(1f, 0.8f));
        fillAreaRect.offsetMin = new Vector2(5f, 0f);
        fillAreaRect.offsetMax = new Vector2(-5f, 0f);

        Image fill = CreateImage("Fill", fillArea.transform, Gold, false);
        Stretch(fill.rectTransform);

        GameObject handleArea = CreateContainer("Handle Slide Area", sliderObject.transform);
        RectTransform handleAreaRect = handleArea.GetComponent<RectTransform>();
        Stretch(handleAreaRect);
        handleAreaRect.offsetMin = new Vector2(14f, 0f);
        handleAreaRect.offsetMax = new Vector2(-14f, 0f);

        Image handle = CreateImage("Handle", handleArea.transform, Cream, true);
        handle.rectTransform.sizeDelta = new Vector2(28f, 48f);

        Slider slider = sliderObject.GetComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = value;
        return slider;
    }

    private static void AddTopAccent(Transform parent)
    {
        Image accent = CreateImage("Top Accent", parent, Gold, false);
        RectTransform rect = accent.rectTransform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(0f, 8f);
        rect.anchoredPosition = Vector2.zero;
    }

    private static void Stretch(RectTransform rect)
    {
        Stretch(rect, Vector2.zero, Vector2.one);
    }

    private static void Stretch(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void SetRect(RectTransform rect, Vector2 anchor, Vector2 size, Vector2 position = default)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }
}
