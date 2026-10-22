using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float edgeCheckDistance = 0.5f;
    [SerializeField] private float flipCooldown = 0.2f;

    private Rigidbody2D rb;
    private Collider2D col;
    private float lastFlipTime;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    void Update()
    {
        rb.linearVelocityX = moveSpeed;

        if (col.IsTouchingLayers(groundLayer) && !GroundAhead())
        {
            FlipHorizontalMovement();
        }
    }

    private bool GroundAhead()
    {
        Bounds bounds = col.bounds;
        float direction = Mathf.Sign(moveSpeed);

        Vector2 origin = new Vector2(
            bounds.center.x + direction * (bounds.extents.x + 0.05f),
            bounds.min.y + 0.1f);

        return Physics2D.Raycast(origin, Vector2.down, edgeCheckDistance, groundLayer);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.x * Mathf.Sign(moveSpeed) < -0.5f)
            {
                FlipHorizontalMovement();
                break;
            }
        }
    }

    private void FlipHorizontalMovement()
    {
        if (Time.time < lastFlipTime + flipCooldown) return;
        lastFlipTime = Time.time;

        moveSpeed = -moveSpeed;
        transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);
    }
}