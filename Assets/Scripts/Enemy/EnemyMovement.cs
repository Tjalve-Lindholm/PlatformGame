using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float flipCooldown = 0.2f;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float edgeCheckDistance = 0.5f;

    private const float EdgeCheckOffset = 0.05f;      // How far in front of the enemy the ground check starts
    private const float EdgeCheckHeight = 0.1f;       // How far above the feet the ray starts
    private const float WallNormalThreshold = -0.5f;  // How directly we must hit a surface to count it as a wall

    private Rigidbody2D rb;
    private Collider2D enemyCollider;
    private float lastFlipTime;

    private float Direction => Mathf.Sign(moveSpeed);

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<Collider2D>();
    }

    private void FixedUpdate()
    {
        Move();
        CheckForEdge();
    }

    private void Move()
    {
        rb.linearVelocityX = moveSpeed;
    }

    private void CheckForEdge()
    {
        if (enemyCollider.IsTouchingLayers(groundLayer) && !GroundAhead())
        {
            FlipHorizontalMovement();
        }
    }

    private bool GroundAhead()
    {
        Bounds bounds = enemyCollider.bounds;
        Vector2 origin = new Vector2(
            bounds.center.x + Direction * (bounds.extents.x + EdgeCheckOffset),
            bounds.min.y + EdgeCheckHeight);

        return Physics2D.Raycast(origin, Vector2.down, edgeCheckDistance, groundLayer);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (HitWall(collision))
        {
            FlipHorizontalMovement();
        }
    }

    private bool HitWall(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            // The contact normal points away from the surface we hit.
            // If it points against our walking direction, we ran into a wall.
            if (contact.normal.x * Direction < WallNormalThreshold)
            {
                return true;
            }
        }

        return false;
    }

    private void FlipHorizontalMovement()
    {
        if (Time.time < lastFlipTime + flipCooldown) return;
        lastFlipTime = Time.time;

        moveSpeed = -moveSpeed;
        transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);
    }
}