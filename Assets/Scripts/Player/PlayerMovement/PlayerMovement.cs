using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float jumpForce = 12f;
    [SerializeField] int maxJumps = 2;
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundCheckRadius = 0.1f;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float acceleration = 60f;
    [SerializeField] float deceleration = 10f;

    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    float moveInput;
    bool jumpPressed;
    int jumpsRemaining;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        jumpsRemaining = maxJumps;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        moveInput = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveInput -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput += 1f;

        // wasPressedThisFrame gör att man måste trycka på nytt för varje hopp,
        // annars skulle båda hoppen förbrukas direkt om man håller inne knappen
        if (kb.spaceKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
            jumpPressed = true;

        // Vänd spriten i rörelseriktningen
        if (moveInput > 0)
            spriteRenderer.flipX = false;
        else if (moveInput < 0)
            spriteRenderer.flipX = true;
    }

    void FixedUpdate()
    {
        // Accelerera vid input, annars bromsa in
        if (moveInput != 0f)
            rb.AddForce(new Vector2(moveInput * acceleration, 0f));
        else
            rb.AddForce(new Vector2(-rb.linearVelocity.x * deceleration, 0f));

        // Begränsa hastigheten i sidled
        float clampedX = Mathf.Clamp(rb.linearVelocity.x, -moveSpeed, moveSpeed);
        rb.linearVelocity = new Vector2(clampedX, rb.linearVelocity.y);

        bool grounded = IsGrounded();

        // Återställ hoppen vid landning om spelaren inte rör sig uppåt,
        // så att man inte får tillbaka hoppen samma frame som man lämnar marken
        if (grounded && rb.linearVelocity.y <= 0.01f)
            jumpsRemaining = maxJumps;

        // Gick av en kant utan att hoppa: det första hoppet försvinner
        if (!grounded && jumpsRemaining == maxJumps)
            jumpsRemaining = maxJumps - 1;

        // Hoppa om spelaren tryckt på hoppknappen och har hopp kvar
        if (jumpPressed && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsRemaining--;
        }
        jumpPressed = false;
    }
    bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
}