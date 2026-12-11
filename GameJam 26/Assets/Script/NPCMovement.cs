using Unity.VisualScripting;
using UnityEngine;

public class NPCMovement : MonoBehaviour
{
    [SerializeField] private GameObject m_Target;
    [SerializeField] private float Speed = 3f;
    [SerializeField] private float SeperationDistance = 1f;
    [SerializeField] private CrowdSeparation separation;
    [SerializeField] private UnitAI AI;
    private void Update()
    {
        if (m_Target == null || AI.bIsEngagedChangeTarget == true)
            return;

        Vector2 offset =
            m_Target.transform.position - transform.position;

        float distance = offset.magnitude;

        if (distance <= SeperationDistance)
            return;

        Vector2 direction = offset.normalized;

        float moveDistance = Mathf.Min(
            Speed * Time.deltaTime,
            distance - SeperationDistance
        );

        Vector2 movement = direction * moveDistance;

        movement = separation.GetAllowedMovement(movement);

        transform.position += (Vector3)movement;

        Physics2D.SyncTransforms();
    }
}