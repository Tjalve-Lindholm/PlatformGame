using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance { get; private set; }

    [SerializeField] private int maxHealth = 5;
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private float invincibleTime = 1f;

    private Slider healthBar;   // Set by HealthBarUI each scene, not in the Inspector
    private int currentHealth;
    private float lastHitTime = -100f;

    public int ContactDamage => contactDamage;
    public int GetMaxHealth() => maxHealth;
    public int GetCurrentHealth() => currentHealth;

    private bool IsInvincible => Time.time < lastHitTime + invincibleTime;

    private void Awake()
    {
        // Keep one PlayerHealth across scenes; destroy duplicates
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Only root objects can be marked directly. If this is a child, the parent's own DontDestroy script keeps it alive.
        if (transform.parent == null)
            DontDestroyOnLoad(gameObject);

        currentHealth = maxHealth;
    }

    public void RegisterHealthBar(Slider slider)
    {
        healthBar = slider;
        healthBar.maxValue = maxHealth;
        UpdateHealthBar();
    }

    public void TakeDamage(int amount)
    {
        if (IsInvincible) return;

        lastHitTime = Time.time;
        ChangeHealth(-amount);

        if (currentHealth <= 0)
            Die();
    }

    public void Heal(int amount)
    {
        ChangeHealth(amount);
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void ChangeHealth(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (healthBar != null)
            healthBar.value = currentHealth;
    }

    private void Die()
    {
        // This object survives scene loads, so health is reset here, otherwise the level would restart with the same amount of health
        ResetHealth();
        RestartScene();
    }

    private void ResetHealth()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }
}