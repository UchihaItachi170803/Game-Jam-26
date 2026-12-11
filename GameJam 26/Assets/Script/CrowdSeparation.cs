using UnityEngine;

public class CrowdSeparation : MonoBehaviour
{
    [SerializeField] private float radius = 0.5f;
    [SerializeField] private float skin = 0.05f;
    [SerializeField] private LayerMask unitLayer;

    public bool bIsSeperated;

    private RaycastHit2D[] hits = new RaycastHit2D[32];

    public Vector2 GetAllowedMovement(Vector2 movement)
    {
        bIsSeperated = false;

        float distance = movement.magnitude;

        if (distance < 0.0001f)
            return Vector2.zero;

        Vector2 direction = movement.normalized;

        int count = Physics2D.CircleCast(
            transform.position,
            radius,
            direction,
            new ContactFilter2D
            {
                useLayerMask = true,
                layerMask = unitLayer,
                useTriggers = false
            },
            hits,
            distance + skin
        );

        float allowedDistance = distance;

        for (int i = 0; i < count; i++)
        {
            if (hits[i].collider.transform == transform ||
                hits[i].collider.transform.IsChildOf(transform))
                continue;

            
            if (hits[i].distance <= 0.0001f)
            {
                Vector2 away = (Vector2)transform.position -
                    (Vector2)hits[i].collider.bounds.center;

                if (Vector2.Dot(direction, away) > 0f)
                    continue;
            }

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
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}