using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, -10f);

    [Header("Smoothing")]
    [SerializeField] private float smoothSpeed = 5f;

    [Header("Camera Limits")]
    [SerializeField] private float minX = -10f;
    [SerializeField] private float maxX = 10f;
    [SerializeField] private float minY = -5f;
    [SerializeField] private float maxY = 5f;

    private void LateUpdate()
    {
        if (!HasPlayer()) return;

        FollowPlayer();
    }

    // The player is destroyed on scene load, so the reference is looked up again when it is missing
    private bool HasPlayer()
    {
        if (player != null) return true;

        GameObject found = GameObject.FindGameObjectWithTag("Player");
        if (found == null) return false;   // No player in this scene (menu, loading, etc.)

        player = found.transform;

        // Snap to the player
        transform.position = GetTargetPosition();
        return true;
    }

    private void FollowPlayer()
    {
        transform.position = Vector3.Lerp(
            transform.position,
            GetTargetPosition(),
            smoothSpeed * Time.deltaTime);
    }

    private Vector3 GetTargetPosition()
    {
        Vector3 target = player.position + offset;
        target.x = Mathf.Clamp(target.x, minX, maxX);
        target.y = Mathf.Clamp(target.y, minY, maxY);
        return target;
    }
}