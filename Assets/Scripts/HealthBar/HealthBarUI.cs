using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class HealthBarUI : MonoBehaviour
{
    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    private void Start()
    {
        RegisterWithPlayerHealth();
    }

    private void RegisterWithPlayerHealth()
    {
        if (PlayerHealth.Instance == null)
        {
            Debug.LogWarning("HealthBarUI: no PlayerHealth found, the health bar will not update.");
            return;
        }

        PlayerHealth.Instance.RegisterHealthBar(slider);
    }
}