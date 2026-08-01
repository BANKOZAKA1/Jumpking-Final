using UnityEngine;

/// <summary>
/// Keeps the touch-style pause button visible only during active gameplay.
/// The Canvas and Button remain serialized in SampleScene for Inspector editing.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public sealed class MobilePauseButtonController : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;

    private void Awake()
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();
    }

    private void Update()
    {
        bool gameplayVisible =
            GameObject.Find("Start Menu Canvas") == null &&
            GameObject.Find("Pause Menu Canvas") == null &&
            GameObject.Find("Summit Win Canvas") == null;

        canvasGroup.alpha = gameplayVisible ? 1f : 0f;
        canvasGroup.interactable = gameplayVisible;
        canvasGroup.blocksRaycasts = gameplayVisible;
    }

    public void TogglePause()
    {
        if (!canvasGroup.interactable)
            return;

        PauseMenuUI pauseMenu = FindAnyObjectByType<PauseMenuUI>();
        if (pauseMenu != null)
            pauseMenu.TogglePauseFromButton();
    }
}
