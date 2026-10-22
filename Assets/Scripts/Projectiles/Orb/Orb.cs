using UnityEngine;

public class Orb : MonoBehaviour
{
    [SerializeField] float lifetime = 3f;
    [SerializeField] bool facesRightByDefault = true;

    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    int enemyLayer;
    int groundLayer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        enemyLayer = LayerMask.NameToLayer("Enemies");
        groundLayer = LayerMask.NameToLayer("Ground");
    }

    public void Launch(Vector2 direction, float speed)
    {
        rb.linearVelocity = direction.normalized * speed;

        bool goingLeft = direction.x < 0;
        spriteRenderer.flipX = facesRightByDefault ? goingLeft : !goingLeft;

        Destroy(gameObject, lifetime);
    }

    void LateUpdate()
    {
        transform.rotation = Quaternion.identity;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        int layer = other.gameObject.layer;

        if (layer == enemyLayer)
        {
            GameObject target = other.attachedRigidbody != null
                ? other.attachedRigidbody.gameObject
                : other.gameObject;

            Destroy(target);
            Destroy(gameObject);
        }
        else if (layer == groundLayer)
        {
            Destroy(gameObject);
        }
    }
}