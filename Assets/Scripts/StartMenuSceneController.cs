using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Controls the start-menu objects serialized in the scene.
/// Visual properties stay on the UI components so they can be edited in the Inspector.
/// </summary>
public sealed class StartMenuSceneController : MonoBehaviour
{
    [Header("Pages")]
    [SerializeField] private GameObject mainPage;
    [SerializeField] private GameObject tutorialPage;
    [SerializeField] private GameObject settingsPage;
    [SerializeField] private GameObject creditsPage;
    [SerializeField] private GameObject exitConfirmationPage;
    [SerializeField] private GameObject gameModePage;

    [Header("Settings UI")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Text masterVolumeLabel;
    [SerializeField] private Text fullscreenLabel;

    [Header("Gameplay")]
    [SerializeField] private GameplayScripts player;
    [SerializeField] private CameraFlow cameraFlow;
    [SerializeField] private LocalCoopModeController localCoopMode;

    public void Configure(
        GameObject configuredMainPage,
        GameObject configuredTutorialPage,
        GameObject configuredSettingsPage,
        GameObject configuredCreditsPage,
        GameObject configuredExitConfirmationPage,
        Slider configuredMasterVolumeSlider,
        Text configuredMasterVolumeLabel,
        Text configuredFullscreenLabel,
        GameplayScripts configuredPlayer,
        CameraFlow configuredCameraFlow)
    {
        mainPage = configuredMainPage;
        tutorialPage = configuredTutorialPage;
        settingsPage = configuredSettingsPage;
        creditsPage = configuredCreditsPage;
        exitConfirmationPage = configuredExitConfirmationPage;
        masterVolumeSlider = configuredMasterVolumeSlider;
        masterVolumeLabel = configuredMasterVolumeLabel;
        fullscreenLabel = configuredFullscreenLabel;
        player = configuredPlayer;
        cameraFlow = configuredCameraFlow;
    }

    public void ShowAtStartup()
    {
        gameObject.SetActive(true);

        if (player == null)
            player = FindAnyObjectByType<GameplayScripts>();
        if (cameraFlow == null)
            cameraFlow = FindAnyObjectByType<CameraFlow>();

        Time.timeScale = 0f;

        if (player != null)
            player.enabled = false;
        if (cameraFlow != null)
            cameraFlow.enabled = false;

        float savedVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("MasterVolume", 1f));
        AudioListener.volume = savedVolume;
        if (masterVolumeSlider != null)
            masterVolumeSlider.SetValueWithoutNotify(savedVolume);
        RefreshVolumeLabel(savedVolume);
        RefreshFullscreenLabel();
        ShowPage(mainPage);
    }

    public void PlayGame()
    {
        ShowPage(gameModePage);
    }

    public void StartSinglePlayer()
    {
        if (localCoopMode != null)
            localCoopMode.StartSinglePlayer();
        BeginGameplay();
    }

    public void StartLocalCoop()
    {
        if (localCoopMode != null)
            localCoopMode.StartLocalCoop();
        BeginGameplay();
    }

    public void BackFromModeSelection()
    {
        ShowPage(mainPage);
    }

    public void ConfigureModeSelection(GameObject configuredGameModePage, LocalCoopModeController configuredLocalCoopMode)
    {
        gameModePage = configuredGameModePage;
        localCoopMode = configuredLocalCoopMode;
    }

    private void BeginGameplay()
    {
        ClimbRecordSystem recordSystem = FindAnyObjectByType<ClimbRecordSystem>();
        if (recordSystem != null)
            recordSystem.BeginRun();

        Time.timeScale = 1f;

        if (player != null)
            player.enabled = true;
        if (cameraFlow != null)
            cameraFlow.enabled = true;

        gameObject.SetActive(false);
    }

    public void OpenTutorial()
    {
        ShowPage(tutorialPage);
    }

    public void OpenSettings()
    {
        ShowPage(settingsPage);
    }

    public void OpenCredits()
    {
        ShowPage(creditsPage);
    }

    public void OpenExitConfirmation()
    {
        ShowPage(exitConfirmationPage);
    }

    public void BackToMain()
    {
        ShowPage(mainPage);
    }

    public void SaveSettingsAndBack()
    {
        PlayerPrefs.Save();
        ShowPage(mainPage);
    }

    public void SetMasterVolume(float value)
    {
        value = Mathf.Clamp01(value);
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("MasterVolume", value);
        RefreshVolumeLabel(value);
    }

    public void ToggleFullscreen()
    {
        Screen.fullScreen = !Screen.fullScreen;
        RefreshFullscreenLabel();
    }

    public void QuitGame()
    {
        PlayerPrefs.Save();
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ShowPage(GameObject pageToShow)
    {
        SetPageActive(mainPage, pageToShow == mainPage);
        SetPageActive(tutorialPage, pageToShow == tutorialPage);
        SetPageActive(settingsPage, pageToShow == settingsPage);
        SetPageActive(creditsPage, pageToShow == creditsPage);
        SetPageActive(exitConfirmationPage, pageToShow == exitConfirmationPage);
        SetPageActive(gameModePage, pageToShow == gameModePage);

        if (pageToShow == null)
            return;

        Button firstButton = pageToShow.GetComponentInChildren<Button>(true);
        if (firstButton == null)
            return;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
        else
            firstButton.Select();
    }

    private static void SetPageActive(GameObject page, bool active)
    {
        if (page != null)
            page.SetActive(active);
    }

    private void RefreshVolumeLabel(float value)
    {
        if (masterVolumeLabel != null)
            masterVolumeLabel.text = "MASTER VOLUME  " + Mathf.RoundToInt(value * 100f) + "%";
    }

    private void RefreshFullscreenLabel()
    {
        if (fullscreenLabel != null)
            fullscreenLabel.text = Screen.fullScreen ? "FULLSCREEN  ON" : "FULLSCREEN  OFF";
    }
}
