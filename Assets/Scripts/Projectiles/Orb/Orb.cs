using UnityEngine;

public class Orb : MonoBehaviour
{
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private bool facesRightByDefault = true;

    private const string EnemyLayerName = "Enemies";
    private const string GroundLayerName = "Ground";

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private int enemyLayer;
    private int groundLayer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        rb.freezeRotation = true;

        enemyLayer = LayerMask.NameToLayer(EnemyLayerName);
        groundLayer = LayerMask.NameToLayer(GroundLayerName);

        if (enemyLayer == -1 || groundLayer == -1)
            Debug.LogError("Orb: the 'Enemies' or 'Ground' layer doesn't exist. Check Project Settings > Tags and Layers.");
    }

    public void Launch(Vector2 direction, float speed)
    {
        rb.linearVelocity = direction.normalized * speed;
        FlipSprite(direction);

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        int layer = other.gameObject.layer;

        if (layer == enemyLayer)
            HitEnemy(other);
        else if (layer == groundLayer)
            Destroy(gameObject);
    }

    private void HitEnemy(Collider2D enemyCollider)
    {
        // The collider may be on a child, so destroy the object that owns the Rigidbody
        GameObject target = enemyCollider.attachedRigidbody != null
            ? enemyCollider.attachedRigidbody.gameObject
            : enemyCollider.gameObject;

        Destroy(target);
        Destroy(gameObject);
    }

    private void FlipSprite(Vector2 direction)
    {
        bool goingLeft = direction.x < 0;
        spriteRenderer.flipX = facesRightByDefault ? goingLeft : !goingLeft;
    }
}