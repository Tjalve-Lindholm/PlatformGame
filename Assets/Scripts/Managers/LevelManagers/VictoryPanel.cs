using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryPanel : MonoBehaviour
{
    private const int FirstLevelIndex = 0;   // Level 1 is the first scene in Build Settings

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        ResetPersistentObjects();
        SceneManager.LoadScene(FirstLevelIndex);
    }

    // Objects marked DontDestroy survive scene loads, so they must be removed for the game (and the player's health) to start from scratch.
    // Level 1 creates fresh copies when it loads.
    private void ResetPersistentObjects()
    {
        foreach (DontDestroy persistent in FindObjectsByType<DontDestroy>())
        {
            Destroy(persistent.gameObject);
        }
    }
}