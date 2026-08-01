using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class GameplayScripts : MonoBehaviour
{
    [Header("Movement Specs")]
    public float moveSpeed = 4f;

    [Header("Jump Specs")]
    public float jumpForceX = 7f;
    public float jumpForceY = 14f;
    public float maxChargeTime = 1.0f;

    [Header("Punishment Mechanics")]
    public float wallBounceVelocityMultiplier = 0.6f;
    public float minimumVelocityForSplat = -18f;
    public float splatStunDuration = 0.8f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Audio Feedback")]
    public JumpKingAudio audioFeedback;

    [Header("Player Controls")]
    [SerializeField] private string playerLabel = "P1";
    [SerializeField] private KeyCode moveLeftKey = KeyCode.A;
    [SerializeField] private KeyCode moveRightKey = KeyCode.D;
    [SerializeField] private KeyCode jumpKey = KeyCode.Space;

    // Internal States
    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private float horizontalInput;
    private float facingDirection = 1f;

    private bool isGrounded;
    private bool isCharging;
    private bool isStunned;
    private float chargeTimer;
    private float lastFrameYVelocity;

    public bool IsGrounded => isGrounded;
    public bool IsCharging => isCharging;
    public float ChargeRatio => maxChargeTime <= 0f ? 0f : chargeTimer / maxChargeTime;
    public Vector2 Velocity => rb == null ? Vector2.zero : rb.linearVelocity;
    public float FacingDirection => facingDirection;
    public string PlayerLabel => playerLabel;

    public void ConfigureControls(
        string configuredPlayerLabel,
        KeyCode configuredMoveLeftKey,
        KeyCode configuredMoveRightKey,
        KeyCode configuredJumpKey)
    {
        playerLabel = configuredPlayerLabel;
        moveLeftKey = configuredMoveLeftKey;
        moveRightKey = configuredMoveRightKey;
        jumpKey = configuredJumpKey;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        if (audioFeedback == null)
            audioFeedback = GetComponent<JumpKingAudio>();

        // ถ้าไม่ได้ลาก GroundCheck ใส่ใน Inspector ให้สร้างอัตโนมัติ
        if (groundCheck == null)
        {
            GameObject gc = new GameObject("GroundCheck");
            gc.transform.SetParent(transform);
            Collider2D col = GetComponent<Collider2D>();
            // Use the actual collider bottom, including any offset. This keeps
            // the ground probe at the feet after the capsule is resized.
            float feetLocalY = col.bounds.min.y - transform.position.y;
            gc.transform.localPosition = new Vector3(0, feetLocalY, 0);
            groundCheck = gc.transform;
            Debug.Log("[Gameplay] สร้าง GroundCheck อัตโนมัติที่ตำแหน่ง: " + gc.transform.localPosition);
        }
    }

    void Update()
    {
        lastFrameYVelocity = rb.linearVelocity.y;

        // GROUND CHECK ด้วย OverlapCircle (เสถียรที่สุด ไม่มีปัญหายิงชนตัวเอง)
        bool wasGrounded = isGrounded;
        isGrounded = CheckGrounded();

        // ถ้า groundLayer ไม่ได้ตั้งค่า (เป็น Nothing) ให้ลองสแกน Layer Default แทน

        if (isGrounded && !wasGrounded)
        {
            HandleLanding();
        }



        // เดินได้เมื่ออยู่บนพื้นและไม่ได้ชาร์จ
        if (isGrounded && !isCharging)
        {
            horizontalInput = 0f;
            if (Input.GetKey(moveLeftKey)) horizontalInput -= 1f;
            if (Input.GetKey(moveRightKey)) horizontalInput += 1f;
            if (horizontalInput != 0)
            {
                facingDirection = horizontalInput;
            }
        }

        // ระบบชาร์จกระโดด - เริ่มชาร์จเมื่ออยู่บนพื้น
        if (isGrounded)
        {
            if (Input.GetKeyDown(jumpKey))
            {
                isCharging = true;
                chargeTimer = 0f;
                audioFeedback?.BeginCharge();
                //rb.linearVelocity = Vector2.zero; 
            }
        }

        // สะสมพลังและปล่อยกระโดด (แยกออกจาก isGrounded เพื่อป้องกันบั๊กค้าง)
        if (isCharging)
        {
            //horizontalInput = 0; // หยุดเดินขณะชาร์จ
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

            if (Input.GetKey(jumpKey))
            {
                chargeTimer += Time.deltaTime;
                chargeTimer = Mathf.Min(chargeTimer, maxChargeTime);
            }

            audioFeedback?.UpdateCharge(ChargeRatio);

            if (Input.GetKeyUp(jumpKey))
            {
                ExecuteJump();
            }
        }
    }

    void FixedUpdate()
    {
        if (isStunned) return;

        if (isGrounded && !isCharging)
        {
            rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
        }
    }

    private bool CheckGrounded()
    {
        // Platforms in this scene use more than one layer. When no dedicated
        // ground layer is assigned, inspect every layer and reject this player
        // below rather than assuming that ground is always on Default.
        LayerMask mask = groundLayer.value == 0 ? Physics2D.AllLayers : groundLayer;
        Collider2D[] hits = Physics2D.OverlapCircleAll(groundCheck.position, groundCheckRadius, mask);

        foreach (Collider2D hit in hits)
        {
            if (hit != null && hit != bodyCollider && !hit.isTrigger)
                return true;
        }

        return false;
    }

    void ExecuteJump()
    {
        isCharging = false;
        float chargeRatio = chargeTimer / maxChargeTime;
        audioFeedback?.PlayJump(chargeRatio);

        // เช็กทิศทางกระโดดตอนปล่อยปุ่ม
        float jumpDirectionX = 0f;
        if (Input.GetKey(moveLeftKey)) jumpDirectionX = -1f;
        if (Input.GetKey(moveRightKey)) jumpDirectionX = 1f;

        float finalVelocityX = jumpDirectionX * jumpForceX * chargeRatio;
        float finalVelocityY = jumpForceY * chargeRatio;

        // กระโดดขั้นต่ำเล็กน้อยถ้าชาร์จน้อยเกินไป
        if (chargeRatio < 0.1f)
        {
            finalVelocityY = jumpForceY * 0.5f;
            finalVelocityX = jumpDirectionX * jumpForceX * 0.5f; // ลดความเร็วแนวนอนลงครึ่งหนึ่ง
        }

        rb.linearVelocity = new Vector2(finalVelocityX, finalVelocityY);
    }

    void HandleLanding()
    {
        isCharging = false;
        audioFeedback?.CancelCharge();
        if (lastFrameYVelocity <= minimumVelocityForSplat)
        {
            StartCoroutine(SplatRoutine());
        }
    }

    IEnumerator SplatRoutine()
    {
        isStunned = true;
        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(splatStunDuration);
        isStunned = false;
    }

    private void OnDisable()
    {
        audioFeedback?.CancelCharge();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isGrounded)
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            // A normal that points mostly left or right identifies a vertical
            // wall. Use the impact velocity because the solver may already
            // have reduced rb.linearVelocity before this callback runs.
            if (Mathf.Abs(contact.normal.x) > 0.7f)
            {
                float impactX = Mathf.Abs(collision.relativeVelocity.x);
                if (impactX < 0.01f)
                    continue;

                float bouncedX = contact.normal.x * impactX * wallBounceVelocityMultiplier;
                rb.linearVelocity = new Vector2(bouncedX, rb.linearVelocity.y);
                facingDirection = bouncedX >= 0f ? 1f : -1f;
                break;
            }
        }
    }

    // แสดง Gizmos เพื่อดีบัก GroundCheck ใน Scene View
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
