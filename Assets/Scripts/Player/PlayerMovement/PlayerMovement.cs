using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float acceleration = 60f;
    [SerializeField] private float deceleration = 10f;

    [Header("Jumping")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private int maxJumps = 2;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.1f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Game feel")]
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.1f;
    [SerializeField, Range(0f, 1f)] private float jumpCutMultiplier = 0.5f;

    private const float GroundedVelocityThreshold = 0.01f;   // Counts as standing still vertically

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private float moveInput;
    private bool jumpReleased;
    private int jumpsRemaining;
    private float coyoteCounter;
    private float jumpBufferCounter;
    private float knockbackTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        jumpsRemaining = maxJumps;
    }

    private void Update()
    {
        ReadInput();
        UpdateFacing();
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;

        HandleHorizontalMovement(dt);
        UpdateGroundState(IsGrounded(), dt);
        HandleJump(dt);
        ApplyJumpCut();
    }

    // Called by other scripts (for example hazards) to push the player away
    public void ApplyKnockback(Vector2 velocity, float duration = 0.2f)
    {
        knockbackTimer = duration;
        rb.linearVelocity = velocity;
    }


    private void ReadInput()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        moveInput = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveInput -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput += 1f;

        if (kb.spaceKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
            jumpBufferCounter = jumpBufferTime;

        if (kb.spaceKey.wasReleasedThisFrame || kb.wKey.wasReleasedThisFrame || kb.upArrowKey.wasReleasedThisFrame)
            jumpReleased = true;
    }

    private void UpdateFacing()
    {
        if (moveInput > 0)
            spriteRenderer.flipX = false;
        else if (moveInput < 0)
            spriteRenderer.flipX = true;
    }


    private void HandleHorizontalMovement(float dt)
    {
        // During knockback the player has no control, so the pushed velocity is left alone
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= dt;
            return;
        }

        if (moveInput != 0f)
            rb.AddForce(new Vector2(moveInput * acceleration, 0f));
        else
            rb.AddForce(new Vector2(-rb.linearVelocity.x * deceleration, 0f));

        float clampedX = Mathf.Clamp(rb.linearVelocity.x, -moveSpeed, moveSpeed);
        rb.linearVelocity = new Vector2(clampedX, rb.linearVelocity.y);
    }

    private void UpdateGroundState(bool grounded, float dt)
    {
        if (grounded && rb.linearVelocity.y <= GroundedVelocityThreshold)
        {
            jumpsRemaining = maxJumps;
            coyoteCounter = coyoteTime;
        }
        else if (!grounded)
        {
            coyoteCounter -= dt;
        }

        // Walked off a ledge: once coyote time has run out, the first jump is used up
        if (!grounded && coyoteCounter <= 0f && jumpsRemaining == maxJumps)
            jumpsRemaining = maxJumps - 1;
    }

    private void HandleJump(float dt)
    {
        if (jumpBufferCounter > 0f && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsRemaining--;
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
        }

        jumpBufferCounter -= dt;
    }

    // Releasing the jump key early cuts the jump short, so a tap gives a small hop
    private void ApplyJumpCut()
    {
        if (jumpReleased && rb.linearVelocity.y > 0f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);

        jumpReleased = false;
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
}