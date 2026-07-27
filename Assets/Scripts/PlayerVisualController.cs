using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Uses the supplied Jump King sprite sheet directly at runtime. It avoids
/// hand-slicing assets in the editor and chooses frames from movement state.
/// </summary>
[DefaultExecutionOrder(100)]
public class PlayerVisualController : MonoBehaviour
{
    private const float FramesPerSecond = 10f;
    private static readonly int[] IdleFrames = { 0 };
    // Frame 8 is the braced pose; unlike frame 1 it is not part of the walk cycle.
    private static readonly int[] ChargeFrames = { 4 };
    private static readonly int[] AscendingFrames = { 5 };
    private static readonly int[] FallingFrames = { 6 };
    private static readonly int[] WalkingFrames = { 0, 1, 2, 3 };
    private Sprite[] frames;
    private SpriteRenderer spriteRenderer;
    private GameplayScripts gameplay;
    private int lastFrame = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        // RuntimeInitializeOnLoadMethod runs at player startup, not on every
        // SceneManager.LoadScene call. Keep the visual attached after Play Again
        // by handling subsequent scene loads as well.
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
        AddToPlayer();
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AddToPlayer();
    }

    private static void AddToPlayer()
    {
        GameplayScripts player = Object.FindFirstObjectByType<GameplayScripts>();
        if (player != null && player.GetComponent<PlayerVisualController>() == null)
            player.gameObject.AddComponent<PlayerVisualController>();
    }

    private void Awake()
    {
        gameplay = GetComponent<GameplayScripts>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        FitCapsuleToSprite();
        Texture2D spriteSheet = Resources.Load<Texture2D>("Player/JumpKingSprites");

        if (spriteRenderer == null || spriteSheet == null)
        {
            Debug.LogWarning("[PlayerVisual] Missing SpriteRenderer or Resources/Player/JumpKingSprites.png");
            enabled = false;
            return;
        }

        frames = new Sprite[13];
        for (int index = 0; index < 9; index++)
            frames[index] = MakeFrame(spriteSheet, 48 + (index * 32), 4);
        for (int index = 0; index < 4; index++)
            frames[9 + index] = MakeFrame(spriteSheet, 48 + (index * 32), 40);

        spriteRenderer.sprite = frames[0];
    }

    private void Update()
    {
        if (gameplay == null || frames == null)
            return;

        int[] sequence;
        if (gameplay.IsCharging)
        {
            // Keep one deliberate charge pose. Cycling frames here made the legs
            // look like they were twitching while the player held the button.
            sequence = ChargeFrames;
        }
        else if (!gameplay.IsGrounded)
        {
            // One readable pose for each part of the jump: ascent and descent.
            sequence = gameplay.Velocity.y >= 0f ? AscendingFrames : FallingFrames;
        }
        else if (Mathf.Abs(gameplay.Velocity.x) > 0.05f)
        {
            // Frames 0–3 are the matching walk cycle in the supplied sheet.
            sequence = WalkingFrames;
        }
        else
        {
            sequence = IdleFrames;
        }

        float rate = FramesPerSecond;
        int frame = sequence[Mathf.FloorToInt(Time.time * rate) % sequence.Length];
        if (frame != lastFrame)
        {
            spriteRenderer.sprite = frames[frame];
            lastFrame = frame;
        }

        spriteRenderer.flipX = gameplay.FacingDirection < 0f;
    }

    private static Sprite MakeFrame(Texture2D texture, int x, int topY)
    {
        const int frameWidth = 32;
        const int frameHeight = 36;
        Rect rect = new Rect(x, texture.height - topY - frameHeight, frameWidth, frameHeight);
        // The capsule is two world-units tall. A low pivot made the visual sit
        // roughly one unit above its collider; this aligns the feet to its base.
        return Sprite.Create(texture, rect, new Vector2(0.5f, 0.67f), 24f, 0, SpriteMeshType.FullRect);
    }

    private void FitCapsuleToSprite()
    {
        CapsuleCollider2D capsule = GetComponent<CapsuleCollider2D>();
        if (capsule == null)
            return;

        // The original 1 x 2 capsule was much taller than the pixel character.
        // Keep its bottom at the same level while matching the visible body.
        capsule.size = new Vector2(0.85f, 1.25f);
        capsule.offset = new Vector2(0f, -0.375f);
    }
}
