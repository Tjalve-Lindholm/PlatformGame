using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    private int CurrentSceneIndex => SceneManager.GetActiveScene().buildIndex;

    public void RestartScene()
    {
        LoadLevel(CurrentSceneIndex);
    }

    public bool HasNextLevel()
    {
        return CurrentSceneIndex + 1 < SceneManager.sceneCountInBuildSettings;
    }

    public void LoadNextLevel()
    {
        LoadLevel(CurrentSceneIndex + 1);
    }

    private void LoadLevel(int buildIndex)
    {
        // The game may be frozen so it always unfreezes first
        Time.timeScale = 1f;
        SceneManager.LoadScene(buildIndex);
    }
}