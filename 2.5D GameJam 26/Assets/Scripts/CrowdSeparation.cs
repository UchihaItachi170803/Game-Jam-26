using UnityEngine;

public class CrowdSeparation : MonoBehaviour
{
    [Header("Separation")]
    [SerializeField] private float radius = 0.5f;
    [SerializeField] private float skin = 0.05f;
    [SerializeField] private float heightOffset = 0.5f;
    [SerializeField] private LayerMask unitLayer;

    [Header("Avoidance")]
    [SerializeField] private bool enableAvoidance = true;
    [SerializeField] private float avoidanceAngle = 80f;

    [Header("Debug")]
    [SerializeField] private bool ignoreSameLayer = false;

    public bool bIsSeperated;

    private RaycastHit[] hits = new RaycastHit[32];

    private int preferredSide = 1;

    private void Awake()
    {
        preferredSide = (GetInstanceID() & 1) == 0 ? 1 : -1;
    }

    public Vector3 GetAllowedMovement(Vector3 movement)
    {
        bIsSeperated = false;

        movement.y = 0f;

        float distance = movement.magnitude;

        if (distance < 0.0001f)
            return Vector3.zero;

        Vector3 direction = movement.normalized;

        // First, try normal forward movement.
        Vector3 forward = CastMovement(direction, distance);

        // Forward path is clear.
        if (forward.magnitude >= distance - 0.0001f)
            return forward;

        bIsSeperated = true;

        // Use normal movement if only slightly blocked.
        if (!enableAvoidance ||
            forward.magnitude >= distance * 0.5f)
        {
            return forward;
        }

        // Try moving around the obstacle.
        Vector3 sideDirection = Quaternion.AngleAxis(
            avoidanceAngle * preferredSide,
            Vector3.up
        ) * direction;

        Vector3 sideMovement = CastMovement(
            sideDirection, distance
        );

        // Preferred side is sufficiently clear.
        if (sideMovement.magnitude >= distance * 0.8f)
            return sideMovement;

        // Try the opposite side.
        Vector3 oppositeDirection = Quaternion.AngleAxis(
            -avoidanceAngle * preferredSide,
            Vector3.up
        ) * direction;

        Vector3 oppositeMovement = CastMovement(
            oppositeDirection, distance
        );

        if (oppositeMovement.sqrMagnitude >
            sideMovement.sqrMagnitude)
        {
            preferredSide *= -1;
            sideMovement = oppositeMovement;
        }

        // Choose whichever movement provides more space.
        if (sideMovement.sqrMagnitude > forward.sqrMagnitude)
            return sideMovement;

        return forward;
    }

    private Vector3 CastMovement(
        Vector3 direction, float distance)
    {
        Vector3 origin = transform.position +
                         Vector3.up * heightOffset;

        int mask = unitLayer.value;

        // Temporarily ignore units on our own layer.
        if (ignoreSameLayer)
        {
            mask &= ~(1 << gameObject.layer);
        }

        if (mask == 0)
            return direction * distance;

        int count = Physics.SphereCastNonAlloc(
            origin,
            radius,
            direction,
            hits,
            distance + skin,
            mask,
            QueryTriggerInteraction.Ignore
        );

        float allowedDistance = distance;

        for (int i = 0; i < count; i++)
        {
            Collider other = hits[i].collider;

            if (other == null)
                continue;

            if (other.transform == transform ||
                other.transform.IsChildOf(transform))
                continue;

            allowedDistance = Mathf.Min(
                allowedDistance,
                Mathf.Max(0f, hits[i].distance - skin)
            );
        }

        return direction * allowedDistance;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position +
            Vector3.up * heightOffset,
            radius
        );
    }
}