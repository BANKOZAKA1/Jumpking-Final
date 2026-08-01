using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Owns the active climb timer, local Top 5 records, HUD presentation,
/// and the serialized scoreboard page shown from the start menu.
/// </summary>
public sealed class ClimbRecordSystem : MonoBehaviour
{
    private const int MaxRecords = 5;
    private const string RecordCountKey = "ClimbRecords.Count";
    private const string RecordKeyPrefix = "ClimbRecords.Time.";

    [Header("Gameplay HUD")]
    [SerializeField] private CanvasGroup hudGroup;
    [SerializeField] private Text currentTimeText;
    [SerializeField] private Text bestRecordText;

    [Header("Start Menu Scoreboard")]
    [SerializeField] private GameObject mainPage;
    [SerializeField] private GameObject scoreboardPage;
    [SerializeField] private Text[] scoreboardRows;
    [SerializeField] private Button scoreboardBackButton;

    private readonly List<float> records = new List<float>(MaxRecords);
    private float elapsedTime;
    private float nextHudRefresh;
    private bool isRunning;
    private string latestResultText = string.Empty;

    public float ElapsedTime => elapsedTime;
    public bool IsRunning => isRunning;
    public string LatestResultText => latestResultText;

    public void Configure(
        CanvasGroup configuredHudGroup,
        Text configuredCurrentTimeText,
        Text configuredBestRecordText,
        GameObject configuredMainPage,
        GameObject configuredScoreboardPage,
        Text[] configuredScoreboardRows,
        Button configuredScoreboardBackButton)
    {
        hudGroup = configuredHudGroup;
        currentTimeText = configuredCurrentTimeText;
        bestRecordText = configuredBestRecordText;
        mainPage = configuredMainPage;
        scoreboardPage = configuredScoreboardPage;
        scoreboardRows = configuredScoreboardRows;
        scoreboardBackButton = configuredScoreboardBackButton;
    }

    private void Awake()
    {
        LoadRecords();
        SetHudVisible(false);
        RefreshHud();
        RefreshScoreboard();

        if (scoreboardPage != null)
            scoreboardPage.SetActive(false);
    }

    private void Update()
    {
        if (!isRunning || Time.timeScale <= 0f)
            return;

        elapsedTime += Time.deltaTime;
        if (Time.unscaledTime < nextHudRefresh)
            return;

        nextHudRefresh = Time.unscaledTime + 0.05f;
        RefreshHud();
    }

    public void BeginRun()
    {
        elapsedTime = 0f;
        latestResultText = string.Empty;
        isRunning = true;
        nextHudRefresh = 0f;
        SetHudVisible(true);
        RefreshHud();
    }

    public void FinishRun()
    {
        if (!isRunning)
            return;

        isRunning = false;
        bool isNewBest = records.Count == 0 || elapsedTime < records[0];
        InsertRecord(elapsedTime);
        latestResultText = isNewBest
            ? "TIME  " + FormatTime(elapsedTime) + "    NEW BEST RECORD!"
            : "TIME  " + FormatTime(elapsedTime) + "    BEST  " + FormatTime(records[0]);
        RefreshHud();
        RefreshScoreboard();
    }

    public void OpenScoreboard()
    {
        RefreshScoreboard();
        if (mainPage != null)
            mainPage.SetActive(false);
        if (scoreboardPage != null)
            scoreboardPage.SetActive(true);

        if (scoreboardBackButton != null)
        {
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(scoreboardBackButton.gameObject);
            else
                scoreboardBackButton.Select();
        }
    }

    public void CloseScoreboard()
    {
        if (scoreboardPage != null)
            scoreboardPage.SetActive(false);
        if (mainPage != null)
            mainPage.SetActive(true);

        Button firstButton = mainPage == null ? null : mainPage.GetComponentInChildren<Button>(true);
        if (firstButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
    }

    public static string FormatTime(float seconds)
    {
        if (float.IsNaN(seconds) || float.IsInfinity(seconds) || seconds < 0f)
            return "--:--.---";

        int totalMilliseconds = Mathf.Max(0, Mathf.FloorToInt(seconds * 1000f));
        int minutes = totalMilliseconds / 60000;
        int remainingMilliseconds = totalMilliseconds % 60000;
        int wholeSeconds = remainingMilliseconds / 1000;
        int milliseconds = remainingMilliseconds % 1000;
        return string.Format("{0:00}:{1:00}.{2:000}", minutes, wholeSeconds, milliseconds);
    }

    private void LoadRecords()
    {
        records.Clear();
        int count = Mathf.Clamp(PlayerPrefs.GetInt(RecordCountKey, 0), 0, MaxRecords);
        for (int index = 0; index < count; index++)
        {
            float value = PlayerPrefs.GetFloat(RecordKeyPrefix + index, -1f);
            if (!float.IsNaN(value) && !float.IsInfinity(value) && value >= 0f)
                records.Add(value);
        }
        records.Sort();
    }

    private void InsertRecord(float value)
    {
        records.Add(Mathf.Max(0f, value));
        records.Sort();
        if (records.Count > MaxRecords)
            records.RemoveRange(MaxRecords, records.Count - MaxRecords);

        PlayerPrefs.SetInt(RecordCountKey, records.Count);
        for (int index = 0; index < records.Count; index++)
            PlayerPrefs.SetFloat(RecordKeyPrefix + index, records[index]);
        PlayerPrefs.Save();
    }

    private void RefreshHud()
    {
        if (currentTimeText != null)
            currentTimeText.text = "CURRENT TIME\n" + FormatTime(elapsedTime);
        if (bestRecordText != null)
            bestRecordText.text = "BEST RECORD\n" + (records.Count > 0 ? FormatTime(records[0]) : "--:--.---");
    }

    private void RefreshScoreboard()
    {
        if (scoreboardRows == null)
            return;

        for (int index = 0; index < scoreboardRows.Length; index++)
        {
            if (scoreboardRows[index] == null)
                continue;

            string time = index < records.Count ? FormatTime(records[index]) : "--:--.---";
            scoreboardRows[index].text = "#" + (index + 1) + "     " + time;
        }
    }

    private void SetHudVisible(bool visible)
    {
        if (hudGroup == null)
            return;

        hudGroup.alpha = visible ? 1f : 0f;
        hudGroup.interactable = false;
        hudGroup.blocksRaycasts = false;
    }
}
