using UnityEngine;

public class LevelExit : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D Collision)
    {
        if (Collision.gameObject.CompareTag("Player"))
        {
            FindAnyObjectByType<LevelManager>().LoadNextLevel();
        }
    }
}
