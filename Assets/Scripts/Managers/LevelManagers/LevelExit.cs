using UnityEngine;

public class LevelExit : MonoBehaviour
{
    [SerializeField] private GameObject victoryPanel;

    private void Start()
    {
        // Make sure the victory screen is hidden when the level starts
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        // LevelManager lives on a persistent object from Scene 1,
        // so it is looked up here at the moment it is needed
        LevelManager manager = FindAnyObjectByType<LevelManager>();

        if (manager != null && manager.HasNextLevel())
        {
            manager.LoadNextLevel();
        }
        else
        {
            ShowVictory();
        }
    }

    private void ShowVictory()
    {
        if (victoryPanel == null)
        {
            Debug.LogWarning("LevelExit: Victory Panel is not assigned.");
            return;
        }

        victoryPanel.SetActive(true);
        Time.timeScale = 0f;   // Freeze the game
    }
}