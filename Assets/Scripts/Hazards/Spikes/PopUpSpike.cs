using UnityEngine;

public class PopUpSpike : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform spikeTransform;
    [SerializeField] private Collider2D spikeCollider;

    [Header("Movement")]
    [SerializeField] private float popUpHeight = 0.8f;
    [SerializeField] private float popUpSpeed = 12f;
    [SerializeField] private float retractSpeed = 4f;

    [Header("Distances")]
    [SerializeField] private float triggerDistance = 3f;   // Pops up when the player is closer than this
    [SerializeField] private float retractDistance = 5f;   // Retracts when the player is farther than this

    private Vector3 hiddenPos;
    private Vector3 extendedPos;
    private Transform player;
    private bool isExtended;

    private void Start()
    {
        hiddenPos = spikeTransform.localPosition;
        extendedPos = hiddenPos + Vector3.up * popUpHeight;
        spikeCollider.enabled = false;
    }

    private void Update()
    {
        if (!HasPlayer()) return;

        UpdateExtendedState();
        MoveSpike();
        UpdateCollider();
    }

    // Finds the player once and keeps the reference.
    // Looks again if it is lost, e.g. when the player is destroyed on respawn.
    private bool HasPlayer()
    {
        if (player != null) return true;

        GameObject found = GameObject.FindGameObjectWithTag("Player");
        if (found == null) return false;

        player = found.transform;
        return true;
    }

    private void UpdateExtendedState()
    {
        // Measured from this object (the base), not the spike, because the spike moves.
        // Squared distances are compared so we avoid a square root every frame.
        Vector2 offset = player.position - transform.position;
        float sqrDistance = offset.sqrMagnitude;

        if (!isExtended && sqrDistance <= triggerDistance * triggerDistance)
        {
            isExtended = true;
            spikeCollider.enabled = true;   // Damage on as soon as it starts rising
        }
        else if (isExtended && sqrDistance >= retractDistance * retractDistance)
        {
            isExtended = false;
        }
    }

    private void MoveSpike()
    {
        Vector3 target = isExtended ? extendedPos : hiddenPos;
        float speed = isExtended ? popUpSpeed : retractSpeed;

        spikeTransform.localPosition = Vector3.MoveTowards(
            spikeTransform.localPosition,
            target,
            speed * Time.deltaTime);
    }

    // Damage is turned off only once the spike is fully hidden again
    private void UpdateCollider()
    {
        if (!isExtended && spikeTransform.localPosition == hiddenPos)
        {
            spikeCollider.enabled = false;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, triggerDistance);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, retractDistance);
    }
}