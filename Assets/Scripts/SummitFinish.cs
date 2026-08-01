using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public sealed class SummitFinish : MonoBehaviour
{
    private bool hasFinished;

    public bool HasFinished => hasFinished;

    private void Awake()
    {
        Collider2D finishCollider = GetComponent<Collider2D>();
        finishCollider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameplayScripts player = other.GetComponentInParent<GameplayScripts>();
        if (player != null)
            CompleteClimb(player);
    }

    public void CompleteClimb(GameplayScripts player)
    {
        if (hasFinished || player == null)
            return;

        hasFinished = true;

        ClimbRecordSystem recordSystem = FindAnyObjectByType<ClimbRecordSystem>();
        if (recordSystem != null)
            recordSystem.FinishRun();

        if (player.audioFeedback != null)
            player.audioFeedback.BeginVictory();

        Rigidbody2D playerBody = player.GetComponent<Rigidbody2D>();
        if (playerBody != null)
        {
            playerBody.linearVelocity = Vector2.zero;
            playerBody.angularVelocity = 0f;
            playerBody.constraints = RigidbodyConstraints2D.FreezeAll;
        }

        player.enabled = false;
        Time.timeScale = 0f;
        SummitWinUI.Show();
    }
}
