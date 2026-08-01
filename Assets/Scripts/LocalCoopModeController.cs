using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Owns local player spawning, per-player keyboard bindings, split-screen cameras,
/// nameplates, and independent fall recovery for the two-player mode.
/// </summary>
public sealed class LocalCoopModeController : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private GameplayScripts playerOne;
    [SerializeField] private Camera cameraOne;
    [SerializeField] private Camera cameraTwo;
    [SerializeField] private CanvasGroup coopHud;

    [Header("Co-op Setup")]
    [SerializeField] private Vector3 playerTwoSpawnOffset = new Vector3(1.5f, 0f, 0f);
    [SerializeField] private float fallRespawnY = -10f;

    private GameplayScripts playerTwo;
    private Vector3 playerOneSpawn;
    private Vector3 playerTwoSpawn;
    private bool isLocalCoop;

    public bool IsLocalCoop => isLocalCoop;
    public GameplayScripts PlayerTwo => playerTwo;

    public void Configure(GameplayScripts configuredPlayerOne, Camera configuredCameraOne, Camera configuredCameraTwo, CanvasGroup configuredCoopHud)
    {
        playerOne = configuredPlayerOne;
        cameraOne = configuredCameraOne;
        cameraTwo = configuredCameraTwo;
        coopHud = configuredCoopHud;
    }

    private void Awake()
    {
        if (playerOne != null)
            playerOneSpawn = playerOne.transform.position;
        ApplySinglePlayerCamera();
        SetCoopHudVisible(false);
    }

    private void Update()
    {
        if (!isLocalCoop || Time.timeScale <= 0f)
            return;

        RespawnIfFallen(playerOne, playerOneSpawn);
        RespawnIfFallen(playerTwo, playerTwoSpawn);
    }

    public void StartSinglePlayer()
    {
        isLocalCoop = false;
        if (playerTwo != null)
            Destroy(playerTwo.gameObject);

        playerTwo = null;
        playerOne.ConfigureControls("P1", KeyCode.A, KeyCode.D, KeyCode.Space);
        EnsureNameplate(playerOne, "P1", new Color(1f, 0.72f, 0.22f));
        SetNameplateVisible(playerOne, false);
        ApplySinglePlayerCamera();
        SetCoopHudVisible(false);
    }

    public void StartLocalCoop()
    {
        isLocalCoop = true;
        playerOneSpawn = playerOne.transform.position;
        playerTwoSpawn = playerOneSpawn + playerTwoSpawnOffset;

        playerOne.ConfigureControls("P1", KeyCode.A, KeyCode.D, KeyCode.Space);
        EnsureNameplate(playerOne, "P1", new Color(1f, 0.72f, 0.22f));
        SetNameplateVisible(playerOne, true);

        if (playerTwo == null)
        {
            GameObject clone = Instantiate(playerOne.gameObject, playerTwoSpawn, playerOne.transform.rotation);
            clone.name = "Player 2";
            playerTwo = clone.GetComponent<GameplayScripts>();
        }

        playerTwo.ConfigureControls("P2", KeyCode.LeftArrow, KeyCode.RightArrow, KeyCode.RightControl);
        playerTwo.enabled = true;
        EnsureNameplate(playerTwo, "P2", new Color(0.25f, 0.9f, 1f));
        SetNameplateVisible(playerTwo, true);

        SpriteRenderer playerTwoRenderer = playerTwo.GetComponent<SpriteRenderer>();
        if (playerTwoRenderer != null)
            playerTwoRenderer.color = new Color(0.62f, 0.9f, 1f, 1f);

        Collider2D playerOneCollider = playerOne.GetComponent<Collider2D>();
        Collider2D playerTwoCollider = playerTwo.GetComponent<Collider2D>();
        if (playerOneCollider != null && playerTwoCollider != null)
            Physics2D.IgnoreCollision(playerOneCollider, playerTwoCollider, true);

        ApplyCoopCameras();
        SetCoopHudVisible(true);
    }

    private void ApplySinglePlayerCamera()
    {
        ConfigureCamera(cameraOne, playerOne, new Rect(0f, 0f, 1f, 1f), true, true);
        ConfigureCamera(cameraTwo, playerOne, new Rect(0f, 0f, 1f, 1f), false, false);
    }

    private void ApplyCoopCameras()
    {
        ConfigureCamera(cameraOne, playerOne, new Rect(0f, 0f, 0.5f, 1f), true, false);
        ConfigureCamera(cameraTwo, playerTwo, new Rect(0.5f, 0f, 0.5f, 1f), true, false);
    }

    private static void ConfigureCamera(Camera targetCamera, GameplayScripts targetPlayer, Rect viewport, bool cameraEnabled, bool reloadOnFall)
    {
        if (targetCamera == null)
            return;

        targetCamera.rect = viewport;
        targetCamera.enabled = cameraEnabled;

        CameraFlow flow = targetCamera.GetComponent<CameraFlow>();
        if (flow != null)
        {
            flow.Player = targetPlayer == null ? null : targetPlayer.transform;
            flow.reloadSceneOnFall = reloadOnFall;
            flow.enabled = cameraEnabled;
        }

        AudioListener listener = targetCamera.GetComponent<AudioListener>();
        if (listener != null)
            listener.enabled = cameraEnabled && viewport.x <= 0f;
    }

    private void RespawnIfFallen(GameplayScripts player, Vector3 spawnPosition)
    {
        if (player == null || player.transform.position.y >= fallRespawnY)
            return;

        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        player.transform.position = spawnPosition;
        if (body != null)
        {
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
        }
    }

    private static void EnsureNameplate(GameplayScripts player, string label, Color color)
    {
        if (player == null)
            return;

        Transform existing = player.transform.Find("Player Nameplate");
        GameObject nameplateObject;
        Text text;
        if (existing == null)
        {
            nameplateObject = new GameObject("Player Nameplate", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            nameplateObject.transform.SetParent(player.transform, false);
            nameplateObject.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            nameplateObject.transform.localScale = Vector3.one * 0.01f;

            Canvas canvas = nameplateObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 320;
            RectTransform canvasRect = nameplateObject.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(150f, 42f);

            GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(Outline));
            textObject.transform.SetParent(nameplateObject.transform, false);
            text = textObject.GetComponent<Text>();
            RectTransform textRect = text.rectTransform;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            text.alignment = TextAnchor.MiddleCenter;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 30;
            text.fontStyle = FontStyle.Bold;
            text.raycastTarget = false;
            Outline outline = textObject.GetComponent<Outline>();
            outline.effectColor = new Color(0.08f, 0.04f, 0.03f, 0.95f);
            outline.effectDistance = new Vector2(2f, -2f);
        }
        else
        {
            nameplateObject = existing.gameObject;
            text = existing.GetComponentInChildren<Text>(true);
        }

        if (text != null)
        {
            text.text = label;
            text.color = color;
        }
        nameplateObject.SetActive(true);
    }

    private static void SetNameplateVisible(GameplayScripts player, bool visible)
    {
        if (player == null)
            return;
        Transform nameplate = player.transform.Find("Player Nameplate");
        if (nameplate != null)
            nameplate.gameObject.SetActive(visible);
    }

    private void SetCoopHudVisible(bool visible)
    {
        if (coopHud == null)
            return;
        coopHud.alpha = visible ? 1f : 0f;
        coopHud.interactable = false;
        coopHud.blocksRaycasts = false;
    }
}
