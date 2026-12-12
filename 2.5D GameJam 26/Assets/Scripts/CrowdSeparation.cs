using UnityEngine;

public class CrowdSeparation : MonoBehaviour
{
    [SerializeField] private float radius = 0.5f;
    [SerializeField] private float skin = 0.05f;
    [SerializeField] private float heightOffset = 0.5f;
    [SerializeField] private LayerMask unitLayer;

    public bool bIsSeperated;

    private RaycastHit[] hits = new RaycastHit[32];

    public Vector3 GetAllowedMovement(Vector3 movement)
    {
        bIsSeperated = false;

        movement.y = 0f;

        float distance = movement.magnitude;

        if (distance < 0.0001f)
            return Vector3.zero;

        Vector3 direction = movement.normalized;

        Vector3 origin = transform.position +
                         Vector3.up * heightOffset;

        int count = Physics.SphereCastNonAlloc(
            origin,
            radius,
            direction,
            hits,
            distance + skin,
            unitLayer,
            QueryTriggerInteraction.Ignore
        );

        float allowedDistance = distance;

        for (int i = 0; i < count; i++)
        {
            if (hits[i].collider.transform == transform ||
                hits[i].collider.transform.IsChildOf(transform))
                continue;

            allowedDistance = Mathf.Min(
                allowedDistance,
                Mathf.Max(0f, hits[i].distance - skin)
            );
        }

        bIsSeperated = allowedDistance < distance;

        return direction * allowedDistance;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position + Vector3.up * heightOffset,
            radius
        );
    }
}