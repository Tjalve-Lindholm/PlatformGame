using UnityEngine;

public class DontDestroy : MonoBehaviour
{
    private void Awake()
    {
        int numberOfInstances = FindObjectsByType<DontDestroy>().Length;

        if (numberOfInstances > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}