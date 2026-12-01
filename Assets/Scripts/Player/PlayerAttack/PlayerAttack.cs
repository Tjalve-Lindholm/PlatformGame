using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [Header("Orb")]
    [SerializeField] GameObject orbs;
    [SerializeField] float orbSpeed = 7f;
    [SerializeField] float spawnOffset = 0.6f;
    [SerializeField] float fireCooldown = 0.4f;

    [Header("Stomp")]
    [SerializeField] float bounceForce = 8f;

    [Header("Hazards")]
    [SerializeField] int spikeDamage = 1;

    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    float nextFireTime;
    int enemyLayer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        enemyLayer = LayerMask.NameToLayer("Enemies");
        if (enemyLayer == -1)
            Debug.LogError("Layer 'Enemies' doesn't exist. Check the layer name in Project Settings > Tags and Layers.");
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        if (mouse.leftButton.wasPressedThisFrame && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    void Shoot()
    {
        Vector2 direction = spriteRenderer.flipX ? Vector2.left : Vector2.right;
        Vector3 spawnPos = transform.position + (Vector3)(direction * spawnOffset);

        GameObject orbObject = Instantiate(orbs, spawnPos, Quaternion.identity);

        if (orbObject.TryGetComponent(out Orb orb))
            orb.Launch(direction, orbSpeed);
        else
            Debug.LogWarning("The orb prefab is missing an Orb component.", orbObject);
    }

    void OnCollisionEnter2D(Collision2D collision) => HandleEnemyContact(collision);

    // Keeps hurting the player if an enemy stays in contact after the invincibility time ends
    void OnCollisionStay2D(Collision2D collision) => HandleEnemyContact(collision);

    void HandleEnemyContact(Collision2D collision)
    {
        if (collision.gameObject.layer != enemyLayer) return;

        if (IsStomp(collision))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceForce);
            Destroy(collision.gameObject);
        }
        else
        {
            TakeContactDamage();
        }
    }

    // A stomp is any contact point where the surface faces upward
    bool IsStomp(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
                return true;
        }
        return false;
    }

    void TakeContactDamage()
    {
        if (PlayerHealth.Instance == null) return;
        PlayerHealth.Instance.TakeDamage(PlayerHealth.Instance.ContactDamage);
    }

    // Spikes are triggers, so they use OnTrigger instead of OnCollision
    void OnTriggerEnter2D(Collider2D other) => HandleSpikeContact(other);

    // Keeps hurting the player if they stay standing in spikes after invincibility ends
    void OnTriggerStay2D(Collider2D other) => HandleSpikeContact(other);

    void HandleSpikeContact(Collider2D other)
    {
        if (!other.CompareTag("Spikes")) return;

        if (PlayerHealth.Instance != null)
        {
            PlayerHealth.Instance.TakeDamage(spikeDamage);
        }
    }
}