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


    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    PlayerHealth playerHealth;
    float nextFireTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;

        bool firePressed =
            (mouse != null && mouse.leftButton.wasPressedThisFrame);

        if (firePressed && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    void Shoot()
    {
        Vector2 direction = spriteRenderer.flipX ? Vector2.left : Vector2.right;
        Vector3 spawnPos = transform.position + (Vector3)(direction * spawnOffset);

        GameObject orb = Instantiate(orbs, spawnPos, Quaternion.identity);
        orb.GetComponent<Orb>().Launch(direction, orbSpeed);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Enemies")) return;

        bool landedOnTop = collision.GetContact(0).normal.y > 0.5f;

        if (landedOnTop)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceForce);
            Destroy(collision.gameObject);
        }
        else
        {
            playerHealth.TakeDamage(playerHealth.ContactDamage);
        }
    }
}