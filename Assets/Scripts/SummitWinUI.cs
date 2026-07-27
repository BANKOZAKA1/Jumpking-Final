using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class SummitWinUI
{
    private static readonly Color Ink = new Color(0.055f, 0.04f, 0.075f, 1f);
    private static readonly Color Card = new Color(0.12f, 0.075f, 0.13f, 0.98f);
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
            typeof(GraphicRaycaster));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        canvas.pixelPerfect = true;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Image dimmer = CreateImage(
            "Victory Dimmer",
            canvasObject.transform,
            new Color(0.025f, 0.015f, 0.045f, 0.82f));
        Stretch(dimmer.rectTransform);

        Image rays = CreateImage(
            "Summit Glow",
            canvasObject.transform,
            new Color(1f, 0.48f, 0.12f, 0.12f));
        SetRect(rays.rectTransform, new Vector2(0.5f, 0.58f), new Vector2(1120f, 1120f));
        rays.rectTransform.localEulerAngles = new Vector3(0f, 0f, 45f);

        Image shadow = CreateImage(
            "Victory Card Shadow",
            canvasObject.transform,
            new Color(0f, 0f, 0f, 0.55f));
        SetRect(shadow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(876f, 696f), new Vector2(16f, -16f));

        Image card = CreateImage("Victory Card", canvasObject.transform, Card);
        SetRect(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(860f, 680f));

        Image topAccent = CreateImage("Gold Crown Line", card.transform, Gold);
        RectTransform accentRect = topAccent.rectTransform;
        accentRect.anchorMin = new Vector2(0f, 1f);
        accentRect.anchorMax = new Vector2(1f, 1f);
        accentRect.pivot = new Vector2(0.5f, 1f);
        accentRect.sizeDelta = new Vector2(0f, 10f);

        Text eyebrow = CreateText(
            "Eyebrow",
            card.transform,
            font,
            "THE SUMMIT HAS BEEN CONQUERED",
            25,
            FontStyle.Bold,
            GoldLight);
        SetRect(eyebrow.rectTransform, new Vector2(0.5f, 0.83f), new Vector2(720f, 55f));

        Text title = CreateText(
            "Victory Title",
            card.transform,
            font,
            "YOU WIN",
            92,
            FontStyle.Bold,
            Color.white);
        SetRect(title.rectTransform, new Vector2(0.5f, 0.66f), new Vector2(760f, 130f));

        Text message = CreateText(
            "Victory Message",
            card.transform,
            font,
            "Every fall taught you how to climb higher.",
            26,
            FontStyle.Normal,
            Cream);
        SetRect(message.rectTransform, new Vector2(0.5f, 0.51f), new Vector2(720f, 70f));

        Button restart = CreateButton(
            "Play Again Button",
            card.transform,
            font,
            "PLAY AGAIN",
            Gold,
            Ink);
        SetRect(restart.GetComponent<RectTransform>(), new Vector2(0.5f, 0.30f), new Vector2(520f, 84f));
        restart.onClick.AddListener(RestartGame);

        Button exit = CreateButton(
            "Exit Game Button",
            card.transform,
            font,
            "EXIT GAME",
            ExitRed,
            Cream);
        SetRect(exit.GetComponent<RectTransform>(), new Vector2(0.5f, 0.15f), new Vector2(520f, 76f));
        exit.onClick.AddListener(QuitGame);

        restart.Select();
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
