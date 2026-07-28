using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class SummitVictoryPresentation : MonoBehaviour
{
    private const float InteractionDelay = 1.55f;

    private Image dimmer;
    private Image glowOuter;
    private Image glowInner;
    private RectTransform sparkleLayer;
    private Image[] sparkles;
    private RectTransform topBar;
    private RectTransform bottomBar;
    private RectTransform shadow;
    private RectTransform card;
    private CanvasGroup cardGroup;
    private Button restartButton;
    private Button exitButton;
    private Vector2[] sparkleOrigins;
    private float[] sparkleSpeeds;
    private float[] sparklePhases;
    private float elapsed;
    private bool interactionEnabled;

    public void Configure(
        Image dimmerImage,
        Image outerGlow,
        Image innerGlow,
        RectTransform sparkleContainer,
        Image[] sparkleImages,
        RectTransform cinematicTop,
        RectTransform cinematicBottom,
        RectTransform shadowRect,
        RectTransform cardRect,
        CanvasGroup victoryCardGroup,
        Button restart,
        Button exit)
    {
        dimmer = dimmerImage;
        glowOuter = outerGlow;
        glowInner = innerGlow;
        sparkleLayer = sparkleContainer;
        sparkles = sparkleImages;
        topBar = cinematicTop;
        bottomBar = cinematicBottom;
        shadow = shadowRect;
        card = cardRect;
        cardGroup = victoryCardGroup;
        restartButton = restart;
        exitButton = exit;

        PrepareSparkles();
    }

    private void PrepareSparkles()
    {
        if (sparkles == null)
            return;

        sparkleOrigins = new Vector2[sparkles.Length];
        sparkleSpeeds = new float[sparkles.Length];
        sparklePhases = new float[sparkles.Length];

        for (int index = 0; index < sparkles.Length; index++)
        {
            float side = index % 2 == 0 ? -1f : 1f;
            float ring = 250f + ((index * 73) % 500);
            float x = side * ring;
            float y = -390f + ((index * 137) % 720);
            sparkleOrigins[index] = new Vector2(x, y);
            sparkleSpeeds[index] = 34f + ((index * 17) % 42);
            sparklePhases[index] = index * 0.73f;
            sparkles[index].rectTransform.anchoredPosition = sparkleOrigins[index];
            SetAlpha(sparkles[index], 0f);
        }
    }

    private void Update()
    {
        elapsed += Time.unscaledDeltaTime;

        AnimateBackdrop();
        AnimateCard();
        AnimateSparkles();

        if (!interactionEnabled && elapsed >= InteractionDelay)
            EnableInteraction();
    }

    private void AnimateBackdrop()
    {
        float fade = Smooth01(elapsed / 0.62f);
        SetAlpha(dimmer, 0.84f * fade);

        float glowFade = Smooth01((elapsed - 0.18f) / 0.95f);
        SetAlpha(glowOuter, 0.115f * glowFade);
        SetAlpha(glowInner, 0.08f * glowFade);

        if (glowOuter != null)
        {
            glowOuter.rectTransform.Rotate(0f, 0f, 4.5f * Time.unscaledDeltaTime);
            float pulse = 1f + (Mathf.Sin(elapsed * 1.8f) * 0.025f);
            glowOuter.rectTransform.localScale = Vector3.one * pulse;
        }

        if (glowInner != null)
        {
            glowInner.rectTransform.Rotate(0f, 0f, -7f * Time.unscaledDeltaTime);
            float pulse = 1f - (Mathf.Sin(elapsed * 2.1f) * 0.02f);
            glowInner.rectTransform.localScale = Vector3.one * pulse;
        }

        float barHeight = Mathf.Lerp(170f, 54f, Smooth01(elapsed / 0.82f));
        SetBarHeight(topBar, barHeight);
        SetBarHeight(bottomBar, barHeight);
    }

    private void AnimateCard()
    {
        float enter = Mathf.Clamp01((elapsed - 0.28f) / 0.92f);
        if (cardGroup != null)
            cardGroup.alpha = Smooth01(enter);

        float scale = Mathf.LerpUnclamped(0.82f, 1f, EaseOutBack(enter));
        if (card != null)
            card.localScale = Vector3.one * scale;

        if (shadow != null)
        {
            shadow.localScale = Vector3.one * Mathf.Lerp(0.78f, 1f, Smooth01(enter));
            float shadowDrift = Mathf.Lerp(34f, 20f, Smooth01(enter));
            shadow.anchoredPosition = new Vector2(shadowDrift, -shadowDrift);
        }
    }

    private void AnimateSparkles()
    {
        if (sparkles == null || sparkleOrigins == null)
            return;

        float reveal = Smooth01((elapsed - 0.36f) / 0.9f);
        for (int index = 0; index < sparkles.Length; index++)
        {
            float loop = Mathf.Repeat(elapsed * sparkleSpeeds[index], 780f);
            float drift = Mathf.Sin((elapsed * 1.45f) + sparklePhases[index]) * 20f;
            sparkles[index].rectTransform.anchoredPosition =
                sparkleOrigins[index] + new Vector2(drift, loop);

            float twinkle = 0.28f + (0.72f * Mathf.Abs(Mathf.Sin((elapsed * 2.7f) + sparklePhases[index])));
            SetAlpha(sparkles[index], reveal * twinkle * 0.82f);
        }

        if (sparkleLayer != null)
            sparkleLayer.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(elapsed * 0.35f) * 0.7f);
    }

    private void EnableInteraction()
    {
        interactionEnabled = true;
        restartButton.interactable = true;
        exitButton.interactable = true;
        restartButton.Select();
        EventSystem.current?.SetSelectedGameObject(restartButton.gameObject);
    }

    private static void SetBarHeight(RectTransform bar, float height)
    {
        if (bar == null)
            return;

        Vector2 size = bar.sizeDelta;
        size.y = height;
        bar.sizeDelta = size;
    }

    private static void SetAlpha(Image image, float alpha)
    {
        if (image == null)
            return;

        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }

    private static float Smooth01(float value)
    {
        value = Mathf.Clamp01(value);
        return value * value * (3f - (2f * value));
    }

    private static float EaseOutBack(float value)
    {
        value = Mathf.Clamp01(value);
        const float overshoot = 1.70158f;
        float shifted = value - 1f;
        return 1f + ((overshoot + 1f) * shifted * shifted * shifted) +
               (overshoot * shifted * shifted);
    }
}
