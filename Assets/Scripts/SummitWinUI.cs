using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class SummitWinUI
{
    private static readonly Color Ink = new Color(0.055f, 0.04f, 0.075f, 1f);
    private static readonly Color Card = new Color(0.12f, 0.075f, 0.13f, 0.985f);
    private static readonly Color Gold = new Color(1f, 0.62f, 0.16f, 1f);
    private static readonly Color GoldLight = new Color(1f, 0.83f, 0.42f, 1f);
    private static readonly Color Cream = new Color(1f, 0.94f, 0.82f, 1f);
    private static readonly Color ExitRed = new Color(0.56f, 0.13f, 0.13f, 1f);

    public static GameObject Show()
    {
        GameObject existing = GameObject.Find("Summit Win Canvas");
        if (existing != null)
            return existing;

        EnsureEventSystem();

        GameObject canvasObject = new GameObject(
            "Summit Win Canvas",
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster),
            typeof(SummitVictoryPresentation));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        canvas.pixelPerfect = false;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Image dimmer = CreateImage(
            "Victory Dimmer",
            canvasObject.transform,
            new Color(0.025f, 0.015f, 0.045f, 0f));
        Stretch(dimmer.rectTransform);

        Image glowOuter = CreateImage(
            "Summit Glow Outer",
            canvasObject.transform,
            new Color(1f, 0.35f, 0.08f, 0f));
        SetRect(glowOuter.rectTransform, new Vector2(0.5f, 0.54f), new Vector2(1180f, 1180f));
        glowOuter.rectTransform.localEulerAngles = new Vector3(0f, 0f, 45f);

        Image glowInner = CreateImage(
            "Summit Glow Inner",
            canvasObject.transform,
            new Color(1f, 0.74f, 0.24f, 0f));
        SetRect(glowInner.rectTransform, new Vector2(0.5f, 0.54f), new Vector2(820f, 820f));
        glowInner.rectTransform.localEulerAngles = new Vector3(0f, 0f, 45f);

        RectTransform sparkleLayer = CreateSparkleLayer(canvasObject.transform, out Image[] sparkles);

        Image topBar = CreateImage("Cinematic Bar Top", canvasObject.transform, Ink);
        SetHorizontalBar(topBar.rectTransform, true, 170f);

        Image bottomBar = CreateImage("Cinematic Bar Bottom", canvasObject.transform, Ink);
        SetHorizontalBar(bottomBar.rectTransform, false, 170f);

        Image shadow = CreateImage(
            "Victory Card Shadow",
            canvasObject.transform,
            new Color(0f, 0f, 0f, 0.58f));
        SetRect(shadow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(900f, 716f), new Vector2(20f, -20f));

        Image card = CreateImage("Victory Card", canvasObject.transform, Card);
        SetRect(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(880f, 700f));
        CanvasGroup cardGroup = card.gameObject.AddComponent<CanvasGroup>();
        cardGroup.alpha = 0f;
        card.rectTransform.localScale = Vector3.one * 0.82f;
        shadow.rectTransform.localScale = Vector3.one * 0.82f;

        CreateFrame(card.transform);

        Text emblem = CreateText(
            "Summit Emblem",
            card.transform,
            font,
            "◆  ✦  ◆",
            34,
            FontStyle.Bold,
            Gold);
        SetRect(emblem.rectTransform, new Vector2(0.5f, 0.90f), new Vector2(440f, 50f));

        Text eyebrow = CreateText(
            "Eyebrow",
            card.transform,
            font,
            "THE SUMMIT HAS BEEN CONQUERED",
            24,
            FontStyle.Bold,
            GoldLight);
        SetRect(eyebrow.rectTransform, new Vector2(0.5f, 0.81f), new Vector2(740f, 55f));

        Text title = CreateText(
            "Victory Title",
            card.transform,
            font,
            "YOU WIN",
            94,
            FontStyle.Bold,
            Color.white);
        SetRect(title.rectTransform, new Vector2(0.5f, 0.65f), new Vector2(780f, 130f));

        Image titleLine = CreateImage("Title Divider", card.transform, Gold);
        SetRect(titleLine.rectTransform, new Vector2(0.5f, 0.555f), new Vector2(460f, 4f));

        Text message = CreateText(
            "Victory Message",
            card.transform,
            font,
            "Every fall taught you how to climb higher.",
            27,
            FontStyle.Normal,
            Cream);
        SetRect(message.rectTransform, new Vector2(0.5f, 0.49f), new Vector2(740f, 70f));

        ClimbRecordSystem recordSystem = Object.FindAnyObjectByType<ClimbRecordSystem>();
        string resultLine = recordSystem != null && !string.IsNullOrEmpty(recordSystem.LatestResultText)
            ? recordSystem.LatestResultText
            : "CLIMB COMPLETE";
        Text recordResult = CreateText(
            "Record Result",
            card.transform,
            font,
            resultLine,
            24,
            FontStyle.Bold,
            GoldLight);
        SetRect(recordResult.rectTransform, new Vector2(0.5f, 0.40f), new Vector2(760f, 54f));

        Button restart = CreateButton(
            "Play Again Button",
            card.transform,
            font,
            "PLAY AGAIN",
            Gold,
            Ink);
        SetRect(restart.GetComponent<RectTransform>(), new Vector2(0.5f, 0.28f), new Vector2(540f, 86f));
        restart.onClick.AddListener(RestartGame);

        Button exit = CreateButton(
            "Exit Game Button",
            card.transform,
            font,
            "EXIT GAME",
            ExitRed,
            Cream);
        SetRect(exit.GetComponent<RectTransform>(), new Vector2(0.5f, 0.13f), new Vector2(540f, 76f));
        exit.onClick.AddListener(QuitGame);

        restart.interactable = false;
        exit.interactable = false;

        SummitVictoryPresentation presentation = canvasObject.GetComponent<SummitVictoryPresentation>();
        presentation.Configure(
            dimmer,
            glowOuter,
            glowInner,
            sparkleLayer,
            sparkles,
            topBar.rectTransform,
            bottomBar.rectTransform,
            shadow.rectTransform,
            card.rectTransform,
            cardGroup,
            restart,
            exit);

        return canvasObject;
    }

    private static void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private static void QuitGame()
    {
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

        new GameObject(
            "EventSystem",
            typeof(EventSystem),
            typeof(StandaloneInputModule));
    }

    private static RectTransform CreateSparkleLayer(Transform parent, out Image[] sparkles)
    {
        GameObject layerObject = new GameObject("Victory Sparkles", typeof(RectTransform));
        layerObject.transform.SetParent(parent, false);
        RectTransform layer = layerObject.GetComponent<RectTransform>();
        Stretch(layer);

        sparkles = new Image[28];
        for (int index = 0; index < sparkles.Length; index++)
        {
            Image sparkle = CreateImage(
                $"Sparkle {index + 1:00}",
                layer,
                index % 3 == 0 ? GoldLight : Gold);
            sparkle.raycastTarget = false;
            sparkle.rectTransform.sizeDelta = Vector2.one * (index % 4 == 0 ? 12f : 7f);
            sparkle.rectTransform.localEulerAngles = new Vector3(0f, 0f, 45f);
            sparkles[index] = sparkle;
        }

        return layer;
    }

    private static void CreateFrame(Transform card)
    {
        Image top = CreateImage("Frame Top", card, Gold);
        SetFrameEdge(top.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 8f));

        Image bottom = CreateImage("Frame Bottom", card, new Color(Gold.r, Gold.g, Gold.b, 0.48f));
        SetFrameEdge(bottom.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 3f));

        Image left = CreateImage("Frame Left", card, new Color(Gold.r, Gold.g, Gold.b, 0.62f));
        SetFrameEdge(left.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(3f, 0f));

        Image right = CreateImage("Frame Right", card, new Color(Gold.r, Gold.g, Gold.b, 0.62f));
        SetFrameEdge(right.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(3f, 0f));
    }

    private static void SetFrameEdge(RectTransform rect, Vector2 min, Vector2 max, Vector2 size)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
    }

    private static void SetHorizontalBar(RectTransform rect, bool top, float height)
    {
        rect.anchorMin = new Vector2(0f, top ? 1f : 0f);
        rect.anchorMax = new Vector2(1f, top ? 1f : 0f);
        rect.pivot = new Vector2(0.5f, top ? 1f : 0f);
        rect.sizeDelta = new Vector2(0f, height);
        rect.anchoredPosition = Vector2.zero;
    }

    private static Image CreateImage(string name, Transform parent, Color color)
    {
        GameObject imageObject = new GameObject(
            name,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        imageObject.transform.SetParent(parent, false);
        Image image = imageObject.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private static Text CreateText(
        string name,
        Transform parent,
        Font font,
        string value,
        int fontSize,
        FontStyle fontStyle,
        Color color)
    {
        GameObject textObject = new GameObject(
            name,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Text));
        textObject.transform.SetParent(parent, false);

        Text text = textObject.GetComponent<Text>();
        text.font = font;
        text.text = value;
        text.fontSize = fontSize;
        text.fontStyle = fontStyle;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;

        Shadow shadow = textObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
        shadow.effectDistance = new Vector2(3f, -3f);
        return text;
    }

    private static Button CreateButton(
        string name,
        Transform parent,
        Font font,
        string label,
        Color background,
        Color foreground)
    {
        Image image = CreateImage(name, parent, background);
        image.raycastTarget = true;

        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = GoldLight;
        colors.selectedColor = GoldLight;
        colors.pressedColor = new Color(0.75f, 0.34f, 0.08f, 1f);
        colors.disabledColor = new Color(1f, 1f, 1f, 0.45f);
        colors.fadeDuration = 0.08f;
        button.colors = colors;

        Text text = CreateText(
            "Label",
            image.transform,
            font,
            label,
            32,
            FontStyle.Bold,
            foreground);
        Stretch(text.rectTransform);
        return button;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void SetRect(
        RectTransform rect,
        Vector2 anchor,
        Vector2 size,
        Vector2 position = default)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }
}
