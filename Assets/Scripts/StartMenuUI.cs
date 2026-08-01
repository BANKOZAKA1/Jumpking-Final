using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Builds a responsive first-launch menu without requiring serialized scene UI.
/// </summary>
public static class StartMenuUI
{
    private static readonly Color Ink = new Color(0.08f, 0.055f, 0.07f, 1f);
    private static readonly Color Card = new Color(0.11f, 0.075f, 0.085f, 0.98f);
    private static readonly Color CardLight = new Color(0.18f, 0.12f, 0.12f, 1f);
    private static readonly Color Gold = new Color(1f, 0.55f, 0.12f, 1f);
    private static readonly Color GoldHighlight = new Color(1f, 0.72f, 0.28f, 1f);
    private static readonly Color Cream = new Color(1f, 0.93f, 0.80f, 1f);
    private static readonly Color Danger = new Color(0.62f, 0.16f, 0.12f, 1f);

    private static bool hasShownMenu;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        hasShownMenu = false;
        SceneManager.sceneLoaded -= HandleMainMenuSceneLoaded;
    }

    public static void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        hasShownMenu = false;
        SceneManager.sceneLoaded -= HandleMainMenuSceneLoaded;
        SceneManager.sceneLoaded += HandleMainMenuSceneLoaded;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private static void HandleMainMenuSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= HandleMainMenuSceneLoaded;
        CreateMenu();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateMenu()
    {
        if (hasShownMenu)
            return;

        StartMenuSceneController sceneController =
            Object.FindFirstObjectByType<StartMenuSceneController>(FindObjectsInactive.Include);
        if (sceneController != null)
        {
            hasShownMenu = true;
            sceneController.ShowAtStartup();
            return;
        }

        hasShownMenu = true;
        Time.timeScale = 0f;

        GameplayScripts player = Object.FindFirstObjectByType<GameplayScripts>();
        if (player != null)
            player.enabled = false;

        CameraFlow cameraFlow = Object.FindFirstObjectByType<CameraFlow>();
        if (cameraFlow != null)
            cameraFlow.enabled = false;

        EnsureEventSystem();

        GameObject canvasObject = new GameObject(
            "Start Menu Canvas",
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvas.pixelPerfect = true;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        scaler.referencePixelsPerUnit = 100f;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject backdrop = CreatePanel(
            "Backdrop",
            canvasObject.transform,
            new Color(0.035f, 0.02f, 0.035f, 0.82f),
            false);
        Stretch(backdrop.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        GameObject leftShade = CreatePanel(
            "Left Shade",
            canvasObject.transform,
            new Color(0.04f, 0.025f, 0.04f, 0.88f),
            false);
        SetAnchoredRect(leftShade.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(0.46f, 1f));

        GameObject accent = CreatePanel("Gold Accent", canvasObject.transform, Gold, false);
        SetAnchoredRect(accent.GetComponent<RectTransform>(), new Vector2(0.455f, 0f), new Vector2(0.46f, 1f));

        Text title = CreateText("Title", canvasObject.transform, font, "JUMP KING", 92, FontStyle.Bold, Color.white);
        title.alignment = TextAnchor.MiddleCenter;
        SetRect(title.rectTransform, new Vector2(0.23f, 0.81f), new Vector2(780f, 120f));

        Text subtitle = CreateText(
            "Subtitle",
            canvasObject.transform,
            font,
            "CLIMB.  FALL.  TRY AGAIN.",
            27,
            FontStyle.Bold,
            Gold);
        subtitle.alignment = TextAnchor.MiddleCenter;
        SetRect(subtitle.rectTransform, new Vector2(0.23f, 0.73f), new Vector2(760f, 60f));

        Text version = CreateText(
            "Menu Hint",
            canvasObject.transform,
            font,
            "A precision platformer about patience.",
            21,
            FontStyle.Normal,
            new Color(1f, 1f, 1f, 0.68f));
        version.alignment = TextAnchor.MiddleCenter;
        SetRect(version.rectTransform, new Vector2(0.23f, 0.67f), new Vector2(760f, 50f));

        GameObject mainPanel = CreateContainer("Main Page", canvasObject.transform);
        Stretch(mainPanel.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        GameObject tutorialPanel = CreateContainer("Tutorial Page", canvasObject.transform);
        Stretch(tutorialPanel.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        GameObject settingsPanel = CreateContainer("Settings Page", canvasObject.transform);
        Stretch(settingsPanel.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        GameObject creditsPanel = CreateContainer("Credits Page", canvasObject.transform);
        Stretch(creditsPanel.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        GameObject exitPanel = CreateContainer("Exit Confirmation", canvasObject.transform);
        Stretch(exitPanel.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        BuildMainPage(
            mainPanel,
            tutorialPanel,
            settingsPanel,
            creditsPanel,
            exitPanel,
            font,
            canvasObject,
            player,
            cameraFlow);
        BuildTutorialPage(tutorialPanel, mainPanel, font);
        BuildSettingsPage(settingsPanel, mainPanel, font);
        BuildCreditsPage(creditsPanel, mainPanel, font);
        BuildExitPage(exitPanel, mainPanel, font);

        mainPanel.SetActive(true);
        tutorialPanel.SetActive(false);
        settingsPanel.SetActive(false);
        creditsPanel.SetActive(false);
        exitPanel.SetActive(false);

        Button firstButton = mainPanel.GetComponentInChildren<Button>();
        if (firstButton != null)
            firstButton.Select();
    }

    private static void BuildMainPage(
        GameObject page,
        GameObject tutorialPage,
        GameObject settingsPage,
        GameObject creditsPage,
        GameObject exitPage,
        Font font,
        GameObject canvasObject,
        GameplayScripts player,
        CameraFlow cameraFlow)
    {
        Vector2 buttonSize = new Vector2(520f, 84f);
        const float anchorX = 0.23f;

        Button play = CreateButton("Play Button", page.transform, font, "PLAY", Gold, Ink, 38);
        SetRect(play.GetComponent<RectTransform>(), new Vector2(anchorX, 0.57f), buttonSize);
        play.onClick.AddListener(() => StartGame(canvasObject, player, cameraFlow));

        Button tutorial = CreateButton("Tutorial Button", page.transform, font, "TUTORIAL", CardLight, Cream, 31);
        SetRect(tutorial.GetComponent<RectTransform>(), new Vector2(anchorX, 0.47f), buttonSize);
        tutorial.onClick.AddListener(() => ShowPage(page, tutorialPage));

        Button settings = CreateButton("Settings Button", page.transform, font, "SETTINGS", CardLight, Cream, 31);
        SetRect(settings.GetComponent<RectTransform>(), new Vector2(anchorX, 0.37f), buttonSize);
        settings.onClick.AddListener(() => ShowPage(page, settingsPage));

        Button credits = CreateButton("Credits Button", page.transform, font, "CREDITS", CardLight, Cream, 31);
        SetRect(credits.GetComponent<RectTransform>(), new Vector2(anchorX, 0.27f), buttonSize);
        credits.onClick.AddListener(() => ShowPage(page, creditsPage));

        Button exit = CreateButton("Exit Button", page.transform, font, "EXIT GAME", Danger, Cream, 29);
        SetRect(exit.GetComponent<RectTransform>(), new Vector2(anchorX, 0.17f), buttonSize);
        exit.onClick.AddListener(() => ShowPage(page, exitPage));

        Text controls = CreateText(
            "Quick Controls",
            page.transform,
            font,
            "MOVE  A / D     •     CHARGE  HOLD SPACE     •     JUMP  RELEASE SPACE",
            20,
            FontStyle.Bold,
            new Color(1f, 1f, 1f, 0.74f));
        controls.alignment = TextAnchor.MiddleCenter;
        SetRect(controls.rectTransform, new Vector2(anchorX, 0.055f), new Vector2(820f, 48f));
    }

    private static void BuildTutorialPage(GameObject page, GameObject mainPage, Font font)
    {
        GameObject dimmer = CreatePanel("Tutorial Dimmer", page.transform, new Color(0f, 0f, 0f, 0.72f), true);
        Stretch(dimmer.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        GameObject card = CreateCard("Tutorial Card", page.transform, new Vector2(1080f, 720f));

        Text heading = CreateText("Heading", card.transform, font, "HOW TO CLIMB", 50, FontStyle.Bold, Color.white);
        SetRect(heading.rectTransform, new Vector2(0.5f, 0.87f), new Vector2(900f, 90f));

        Text subheading = CreateText(
            "Subheading",
            card.transform,
            font,
            "Every jump is a commitment. Plan the landing before you release.",
            23,
            FontStyle.Normal,
            GoldHighlight);
        SetRect(subheading.rectTransform, new Vector2(0.5f, 0.77f), new Vector2(900f, 60f));

        AddTutorialRow(card.transform, font, "A  /  D", "Choose your direction while standing.", 0.63f);
        AddTutorialRow(card.transform, font, "HOLD  SPACE", "Charge the jump. A longer hold means more height.", 0.49f);
        AddTutorialRow(card.transform, font, "RELEASE", "Launch. You cannot steer freely in the air.", 0.35f);

        Text tip = CreateText(
            "Tip",
            card.transform,
            font,
            "TIP  •  Small jumps are safer near platform edges.",
            22,
            FontStyle.Bold,
            Cream);
        SetRect(tip.rectTransform, new Vector2(0.5f, 0.20f), new Vector2(850f, 60f));

        Button back = CreateButton("Back Button", card.transform, font, "BACK", CardLight, Cream, 28);
        SetRect(back.GetComponent<RectTransform>(), new Vector2(0.5f, 0.08f), new Vector2(300f, 64f));
        back.onClick.AddListener(() => ShowPage(page, mainPage));
    }

    private static void BuildSettingsPage(GameObject page, GameObject mainPage, Font font)
    {
        GameObject dimmer = CreatePanel("Settings Dimmer", page.transform, new Color(0f, 0f, 0f, 0.72f), true);
        Stretch(dimmer.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        GameObject card = CreateCard("Settings Card", page.transform, new Vector2(920f, 650f));

        Text heading = CreateText("Heading", card.transform, font, "SETTINGS", 50, FontStyle.Bold, Color.white);
        SetRect(heading.rectTransform, new Vector2(0.5f, 0.84f), new Vector2(760f, 90f));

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
        SetRect(volumeLabel.rectTransform, new Vector2(0.5f, 0.64f), new Vector2(690f, 55f));

        Slider volume = CreateSlider("Master Volume", card.transform, savedVolume);
        SetRect(volume.GetComponent<RectTransform>(), new Vector2(0.5f, 0.54f), new Vector2(690f, 48f));
        volume.onValueChanged.AddListener(value =>
        {
            AudioListener.volume = value;
            PlayerPrefs.SetFloat("MasterVolume", value);
            volumeLabel.text = "MASTER VOLUME  " + Mathf.RoundToInt(value * 100f) + "%";
        });

        Text displayLabel = CreateText("Display Label", card.transform, font, "DISPLAY MODE", 25, FontStyle.Bold, Cream);
        displayLabel.alignment = TextAnchor.MiddleLeft;
        SetRect(displayLabel.rectTransform, new Vector2(0.5f, 0.39f), new Vector2(690f, 55f));

        Button fullscreen = CreateButton(
            "Fullscreen Button",
            card.transform,
            font,
            Screen.fullScreen ? "FULLSCREEN  ON" : "FULLSCREEN  OFF",
            CardLight,
            Cream,
            25);
        SetRect(fullscreen.GetComponent<RectTransform>(), new Vector2(0.5f, 0.29f), new Vector2(690f, 68f));
        Text fullscreenLabel = fullscreen.GetComponentInChildren<Text>();
        fullscreen.onClick.AddListener(() =>
        {
            Screen.fullScreen = !Screen.fullScreen;
            fullscreenLabel.text = Screen.fullScreen ? "FULLSCREEN  ON" : "FULLSCREEN  OFF";
        });

        Button back = CreateButton("Back Button", card.transform, font, "SAVE & BACK", Gold, Ink, 28);
        SetRect(back.GetComponent<RectTransform>(), new Vector2(0.5f, 0.10f), new Vector2(340f, 68f));
        back.onClick.AddListener(() =>
        {
            PlayerPrefs.Save();
            ShowPage(page, mainPage);
        });
    }

    private static void BuildCreditsPage(GameObject page, GameObject mainPage, Font font)
    {
        GameObject dimmer = CreatePanel("Credits Dimmer", page.transform, new Color(0f, 0f, 0f, 0.78f), true);
        Stretch(dimmer.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        GameObject card = CreateCard("Credits Card", page.transform, new Vector2(1580f, 850f));

        Text heading = CreateText(
            "Heading",
            card.transform,
            font,
            "3CS1 TEAM PROJECT",
            54,
            FontStyle.Bold,
            Color.white);
        SetRect(heading.rectTransform, new Vector2(0.5f, 0.91f), new Vector2(1300f, 78f));

        Text subheading = CreateText(
            "Subheading",
            card.transform,
            font,
            "This game was created for fun and relaxation in your free time.",
            19,
            FontStyle.Bold,
            GoldHighlight);
        SetRect(subheading.rectTransform, new Vector2(0.5f, 0.84f), new Vector2(1100f, 48f));

        AddCreditMember(
            card.transform,
            font,
            "Credits/Thaipphachan",
            "Thaipphachan Changakham",
            "Narrative Designer",
            0.18f);
        AddCreditMember(
            card.transform,
            font,
            "Credits/Pengsue",
            "Pengsue Chasuakao",
            "Game Developer",
            0.50f);
        AddCreditMember(
            card.transform,
            font,
            "Credits/Soukkaserm",
            "Soukkaserm Layspulivong",
            "Game Designer",
            0.82f);

        GameObject thanksPanel = CreatePanel(
            "Special Thanks",
            card.transform,
            new Color(0.09f, 0.055f, 0.075f, 1f),
            false);
        SetRect(
            thanksPanel.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.15f),
            new Vector2(1180f, 82f));

        GameObject thanksAccent = CreatePanel("Thanks Accent", thanksPanel.transform, Gold, false);
        RectTransform thanksAccentRect = thanksAccent.GetComponent<RectTransform>();
        Stretch(thanksAccentRect, new Vector2(0f, 0f), new Vector2(0.012f, 1f));

        Text thanksLabel = CreateText(
            "Thanks Label",
            thanksPanel.transform,
            font,
            "SPECIAL THANKS",
            20,
            FontStyle.Bold,
            GoldHighlight);
        SetRect(thanksLabel.rectTransform, new Vector2(0.14f, 0.5f), new Vector2(260f, 62f));

        Text teacherName = CreateText(
            "Teacher Name",
            thanksPanel.transform,
            font,
            "LATSAMEE CHIDTAVONG",
            23,
            FontStyle.Bold,
            Color.white);
        SetRect(teacherName.rectTransform, new Vector2(0.47f, 0.5f), new Vector2(500f, 62f));

        Text thanksMessage = CreateText(
            "Thanks Message",
            thanksPanel.transform,
            font,
            "For the guidance and support throughout\nour game development journey.",
            17,
            FontStyle.Normal,
            Cream);
        thanksMessage.alignment = TextAnchor.MiddleLeft;
        SetRect(thanksMessage.rectTransform, new Vector2(0.80f, 0.5f), new Vector2(430f, 62f));

        Button back = CreateButton("Back Button", card.transform, font, "BACK", Gold, Ink, 28);
        SetRect(back.GetComponent<RectTransform>(), new Vector2(0.5f, 0.055f), new Vector2(330f, 56f));
        back.onClick.AddListener(() => ShowPage(page, mainPage));
    }

    private static void BuildExitPage(GameObject page, GameObject mainPage, Font font)
    {
        GameObject dimmer = CreatePanel("Exit Dimmer", page.transform, new Color(0f, 0f, 0f, 0.62f), true);
        Stretch(dimmer.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        GameObject card = CreateCard("Exit Card", page.transform, new Vector2(720f, 390f));

        Text heading = CreateText("Heading", card.transform, font, "LEAVE THE CLIMB?", 42, FontStyle.Bold, Color.white);
        SetRect(heading.rectTransform, new Vector2(0.5f, 0.72f), new Vector2(630f, 75f));

        Text warning = CreateText(
            "Warning",
            card.transform,
            font,
            "Unsaved progress may be lost.",
            23,
            FontStyle.Normal,
            new Color(1f, 1f, 1f, 0.72f));
        SetRect(warning.rectTransform, new Vector2(0.5f, 0.53f), new Vector2(600f, 55f));

        Button cancel = CreateButton("Cancel Button", card.transform, font, "CANCEL", CardLight, Cream, 25);
        SetRect(cancel.GetComponent<RectTransform>(), new Vector2(0.30f, 0.23f), new Vector2(250f, 70f));
        cancel.onClick.AddListener(() => ShowPage(page, mainPage));

        Button confirm = CreateButton("Confirm Exit Button", card.transform, font, "EXIT", Danger, Cream, 25);
        SetRect(confirm.GetComponent<RectTransform>(), new Vector2(0.70f, 0.23f), new Vector2(250f, 70f));
        confirm.onClick.AddListener(QuitGame);
    }

    private static void AddCreditMember(
        Transform parent,
        Font font,
        string resourcePath,
        string memberName,
        string role,
        float anchorX)
    {
        GameObject memberCard = CreatePanel(memberName + " Card", parent, CardLight, false);
        SetRect(
            memberCard.GetComponent<RectTransform>(),
            new Vector2(anchorX, 0.49f),
            new Vector2(430f, 500f));

        GameObject portraitBorder = CreatePanel("Portrait Frame", memberCard.transform, Gold, false);
        SetRect(
            portraitBorder.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.67f),
            new Vector2(342f, 310f));

        GameObject portraitBackground = CreatePanel(
            "Portrait Background",
            portraitBorder.transform,
            new Color(0.035f, 0.025f, 0.035f, 1f),
            false);
        RectTransform backgroundRect = portraitBackground.GetComponent<RectTransform>();
        Stretch(backgroundRect, Vector2.zero, Vector2.one);
        backgroundRect.offsetMin = new Vector2(8f, 8f);
        backgroundRect.offsetMax = new Vector2(-8f, -8f);

        Texture2D portraitTexture = Resources.Load<Texture2D>(resourcePath);
        if (portraitTexture != null)
        {
            GameObject portraitObject = new GameObject(
                "Portrait",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(RawImage),
                typeof(AspectRatioFitter));
            portraitObject.transform.SetParent(portraitBackground.transform, false);

            RawImage portrait = portraitObject.GetComponent<RawImage>();
            portrait.texture = portraitTexture;
            portrait.color = Color.white;
            portrait.raycastTarget = false;

            RectTransform portraitRect = portraitObject.GetComponent<RectTransform>();
            Stretch(portraitRect, Vector2.zero, Vector2.one);

            AspectRatioFitter fitter = portraitObject.GetComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fitter.aspectRatio = portraitTexture.width / (float)portraitTexture.height;
        }
        else
        {
            Text missing = CreateText(
                "Missing Portrait",
                portraitBackground.transform,
                font,
                "PORTRAIT",
                20,
                FontStyle.Bold,
                new Color(1f, 1f, 1f, 0.35f));
            Stretch(missing.rectTransform, Vector2.zero, Vector2.one);
        }

        Text nameLabel = CreateText(
            "Name",
            memberCard.transform,
            font,
            memberName,
            27,
            FontStyle.Bold,
            Color.white);
        SetRect(nameLabel.rectTransform, new Vector2(0.5f, 0.27f), new Vector2(390f, 78f));

        GameObject divider = CreatePanel("Role Divider", memberCard.transform, Gold, false);
        SetRect(
            divider.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.19f),
            new Vector2(90f, 4f));

        Text roleLabel = CreateText(
            "Role",
            memberCard.transform,
            font,
            role.ToUpperInvariant(),
            22,
            FontStyle.Bold,
            GoldHighlight);
        SetRect(roleLabel.rectTransform, new Vector2(0.5f, 0.11f), new Vector2(390f, 52f));
    }

    private static void AddTutorialRow(Transform parent, Font font, string key, string description, float anchorY)
    {
        GameObject keyPanel = CreatePanel("Key " + key, parent, CardLight, false);
        SetRect(keyPanel.GetComponent<RectTransform>(), new Vector2(0.27f, anchorY), new Vector2(260f, 82f));

        Text keyText = CreateText("Key Label", keyPanel.transform, font, key, 27, FontStyle.Bold, GoldHighlight);
        Stretch(keyText.rectTransform, Vector2.zero, Vector2.one);

        Text body = CreateText("Description", parent, font, description, 24, FontStyle.Normal, Cream);
        body.alignment = TextAnchor.MiddleLeft;
        SetRect(body.rectTransform, new Vector2(0.68f, anchorY), new Vector2(560f, 82f));
    }

    private static void ShowPage(GameObject current, GameObject next)
    {
        current.SetActive(false);
        next.SetActive(true);

        Button firstButton = next.GetComponentInChildren<Button>();
        if (firstButton != null)
            firstButton.Select();
    }

    private static void StartGame(GameObject canvasObject, GameplayScripts player, CameraFlow cameraFlow)
    {
        Time.timeScale = 1f;
        if (player != null)
            player.enabled = true;
        if (cameraFlow != null)
            cameraFlow.enabled = true;
        Object.Destroy(canvasObject);
    }

    private static void QuitGame()
    {
        PlayerPrefs.Save();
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
        if (Application.isPlaying)
            Object.DontDestroyOnLoad(eventSystem);
    }

    private static GameObject CreateContainer(string name, Transform parent)
    {
        GameObject container = new GameObject(name, typeof(RectTransform));
        container.transform.SetParent(parent, false);
        return container;
    }

    private static GameObject CreateCard(string name, Transform parent, Vector2 size)
    {
        GameObject shadow = CreatePanel(name + " Shadow", parent, new Color(0f, 0f, 0f, 0.45f), false);
        SetRect(shadow.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), size + new Vector2(24f, 24f), new Vector2(12f, -12f));

        GameObject card = CreatePanel(name, parent, Card, false);
        SetRect(card.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), size);

        GameObject accent = CreatePanel("Top Accent", card.transform, Gold, false);
        RectTransform accentRect = accent.GetComponent<RectTransform>();
        accentRect.anchorMin = new Vector2(0f, 1f);
        accentRect.anchorMax = new Vector2(1f, 1f);
        accentRect.pivot = new Vector2(0.5f, 1f);
        accentRect.sizeDelta = new Vector2(0f, 8f);
        accentRect.anchoredPosition = Vector2.zero;
        return card;
    }

    private static GameObject CreatePanel(string name, Transform parent, Color color, bool raycastTarget)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(parent, false);
        Image image = panel.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = raycastTarget;
        return panel;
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
        text.lineSpacing = 1.08f;
        text.supportRichText = true;
        text.raycastTarget = false;
        text.alignByGeometry = true;

        Shadow shadow = textObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.72f);
        shadow.effectDistance = new Vector2(2f, -2f);
        shadow.useGraphicAlpha = true;
        return text;
    }

    private static Button CreateButton(
        string name,
        Transform parent,
        Font font,
        string label,
        Color normalColor,
        Color textColor,
        int fontSize)
    {
        GameObject buttonObject = CreatePanel(name, parent, normalColor, true);
        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = buttonObject.GetComponent<Image>();
        button.transition = Selectable.Transition.ColorTint;
        button.navigation = new Navigation { mode = Navigation.Mode.Automatic };

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = GoldHighlight;
        colors.pressedColor = new Color(0.78f, 0.34f, 0.08f, 1f);
        colors.selectedColor = GoldHighlight;
        colors.disabledColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        button.colors = colors;

        Text text = CreateText("Label", buttonObject.transform, font, label, fontSize, FontStyle.Bold, textColor);
        Stretch(text.rectTransform, Vector2.zero, Vector2.one);
        return button;
    }

    private static Slider CreateSlider(string name, Transform parent, float value)
    {
        GameObject sliderObject = new GameObject(name, typeof(RectTransform), typeof(Slider));
        sliderObject.transform.SetParent(parent, false);

        GameObject background = CreatePanel("Background", sliderObject.transform, new Color(0.055f, 0.04f, 0.05f, 1f), false);
        Stretch(background.GetComponent<RectTransform>(), new Vector2(0f, 0.32f), new Vector2(1f, 0.68f));

        GameObject fillArea = CreateContainer("Fill Area", sliderObject.transform);
        RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
        fillAreaRect.anchorMin = new Vector2(0f, 0.2f);
        fillAreaRect.anchorMax = new Vector2(1f, 0.8f);
        fillAreaRect.offsetMin = new Vector2(5f, 0f);
        fillAreaRect.offsetMax = new Vector2(-5f, 0f);

        GameObject fill = CreatePanel("Fill", fillArea.transform, Gold, false);
        Stretch(fill.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        GameObject handleArea = CreateContainer("Handle Slide Area", sliderObject.transform);
        RectTransform handleAreaRect = handleArea.GetComponent<RectTransform>();
        Stretch(handleAreaRect, Vector2.zero, Vector2.one);
        handleAreaRect.offsetMin = new Vector2(14f, 0f);
        handleAreaRect.offsetMax = new Vector2(-14f, 0f);

        GameObject handle = CreatePanel("Handle", handleArea.transform, Cream, true);
        RectTransform handleRect = handle.GetComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(28f, 48f);

        Slider slider = sliderObject.GetComponent<Slider>();
        slider.fillRect = fill.GetComponent<RectTransform>();
        slider.handleRect = handleRect;
        slider.targetGraphic = handle.GetComponent<Image>();
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.value = value;
        return slider;
    }

    private static void Stretch(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void SetAnchoredRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void SetRect(RectTransform rect, Vector2 anchor, Vector2 size)
    {
        SetRect(rect, anchor, size, Vector2.zero);
    }

    private static void SetRect(RectTransform rect, Vector2 anchor, Vector2 size, Vector2 position)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }

#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/Jump King/Create Editable Start Menu In Scene")]
    private static void CreateEditableStartMenuInScene()
    {
        CreateEditableStartMenuInSceneCore(true);
    }

    public static void CreateEditableStartMenuInSceneFromAutomation()
    {
        CreateEditableStartMenuInSceneCore(false);
    }

    private static void CreateEditableStartMenuInSceneCore(bool showCompletionDialog)
    {
        if (UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
        {
            UnityEditor.EditorUtility.DisplayDialog(
                "Jump King Start Menu",
                "Exit Play Mode before creating the editable start menu.",
                "OK");
            return;
        }

        UnityEngine.SceneManagement.Scene scene =
            UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (!scene.IsValid() || string.IsNullOrEmpty(scene.path))
        {
            UnityEditor.EditorUtility.DisplayDialog(
                "Jump King Start Menu",
                "Save the active scene before creating the editable start menu.",
                "OK");
            return;
        }

        StartMenuSceneController existingController =
            Object.FindFirstObjectByType<StartMenuSceneController>(FindObjectsInactive.Include);
        if (existingController != null)
        {
            UnityEditor.Selection.activeGameObject = existingController.gameObject;
            UnityEditor.EditorUtility.DisplayDialog(
                "Jump King Start Menu",
                "The scene already contains an editable Start Menu Canvas.",
                "OK");
            return;
        }

        GameplayScripts player = Object.FindFirstObjectByType<GameplayScripts>();
        CameraFlow cameraFlow = Object.FindFirstObjectByType<CameraFlow>();
        bool playerWasEnabled = player != null && player.enabled;
        bool cameraWasEnabled = cameraFlow != null && cameraFlow.enabled;
        float previousTimeScale = Time.timeScale;

        hasShownMenu = false;
        CreateMenu();

        GameObject canvasObject = GameObject.Find("Start Menu Canvas");
        if (canvasObject == null)
        {
            RestoreEditorState(player, playerWasEnabled, cameraFlow, cameraWasEnabled, previousTimeScale);
            throw new System.InvalidOperationException("Start Menu Canvas was not created.");
        }

        UnityEditor.Undo.RegisterCreatedObjectUndo(canvasObject, "Create editable start menu");
        StartMenuSceneController controller =
            UnityEditor.Undo.AddComponent<StartMenuSceneController>(canvasObject);

        Transform root = canvasObject.transform;
        GameObject mainPage = RequireTransform(root, "Main Page").gameObject;
        GameObject tutorialPage = RequireTransform(root, "Tutorial Page").gameObject;
        GameObject settingsPage = RequireTransform(root, "Settings Page").gameObject;
        GameObject creditsPage = RequireTransform(root, "Credits Page").gameObject;
        GameObject exitPage = RequireTransform(root, "Exit Confirmation").gameObject;

        Slider volumeSlider =
            RequireTransform(root, "Settings Page/Settings Card/Master Volume").GetComponent<Slider>();
        Text volumeLabel =
            RequireTransform(root, "Settings Page/Settings Card/Volume Label").GetComponent<Text>();
        Text fullscreenLabel =
            RequireTransform(root, "Settings Page/Settings Card/Fullscreen Button/Label").GetComponent<Text>();

        controller.Configure(
            mainPage,
            tutorialPage,
            settingsPage,
            creditsPage,
            exitPage,
            volumeSlider,
            volumeLabel,
            fullscreenLabel,
            player,
            cameraFlow);

        WireButton(root, "Main Page/Play Button", controller.PlayGame);
        WireButton(root, "Main Page/Tutorial Button", controller.OpenTutorial);
        WireButton(root, "Main Page/Settings Button", controller.OpenSettings);
        WireButton(root, "Main Page/Credits Button", controller.OpenCredits);
        WireButton(root, "Main Page/Exit Button", controller.OpenExitConfirmation);
        WireButton(root, "Tutorial Page/Tutorial Card/Back Button", controller.BackToMain);
        WireButton(root, "Settings Page/Settings Card/Fullscreen Button", controller.ToggleFullscreen);
        WireButton(root, "Settings Page/Settings Card/Back Button", controller.SaveSettingsAndBack);
        WireButton(root, "Credits Page/Credits Card/Back Button", controller.BackToMain);
        WireButton(root, "Exit Confirmation/Exit Card/Cancel Button", controller.BackToMain);
        WireButton(root, "Exit Confirmation/Exit Card/Confirm Exit Button", controller.QuitGame);

        volumeSlider.onValueChanged.RemoveAllListeners();
        UnityEditor.Events.UnityEventTools.AddPersistentListener(
            volumeSlider.onValueChanged,
            controller.SetMasterVolume);

        mainPage.SetActive(true);
        tutorialPage.SetActive(false);
        settingsPage.SetActive(false);
        creditsPage.SetActive(false);
        exitPage.SetActive(false);

        RestoreEditorState(player, playerWasEnabled, cameraFlow, cameraWasEnabled, previousTimeScale);
        UnityEditor.EditorUtility.SetDirty(controller);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
        UnityEditor.Selection.activeGameObject = canvasObject;
        hasShownMenu = false;

        if (showCompletionDialog)
        {
            UnityEditor.EditorUtility.DisplayDialog(
                "Jump King Start Menu",
                "Editable Start Menu Canvas was created and saved in the scene.",
                "OK");
        }
    }

    private static void RestoreEditorState(
        GameplayScripts player,
        bool playerWasEnabled,
        CameraFlow cameraFlow,
        bool cameraWasEnabled,
        float previousTimeScale)
    {
        Time.timeScale = previousTimeScale;
        if (player != null)
            player.enabled = playerWasEnabled;
        if (cameraFlow != null)
            cameraFlow.enabled = cameraWasEnabled;
    }

    private static Transform RequireTransform(Transform root, string path)
    {
        Transform result = root.Find(path);
        if (result == null)
            throw new System.InvalidOperationException("Missing start-menu object: " + path);
        return result;
    }

    private static void WireButton(
        Transform root,
        string path,
        UnityEngine.Events.UnityAction callback)
    {
        Button button = RequireTransform(root, path).GetComponent<Button>();
        if (button == null)
            throw new System.InvalidOperationException("Missing Button component: " + path);

        button.onClick.RemoveAllListeners();
        UnityEditor.Events.UnityEventTools.AddPersistentListener(button.onClick, callback);
        UnityEditor.EditorUtility.SetDirty(button);
    }
#endif
}
