using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(CrowdSeparation))]
[RequireComponent(typeof(UnitAI))]
public class NPCMovement : MonoBehaviour
{
    [SerializeField] private GameObject m_Target;
    [SerializeField] private float Speed = 3f;
    [SerializeField] private float SeperationDistance = 1f;

    [SerializeField] private CrowdSeparation separation;
    [SerializeField] private UnitAI AI;

    private void Awake()
    {
        separation = GetComponent<CrowdSeparation>();
        AI = GetComponent<UnitAI>();
    }

    private void Update()
    {
        if (m_Target == null ||
            !AI.isActiveAndEnabled ||
            AI.bIsEngagedChangeTarget)
            return;

        Vector3 offset =
            m_Target.transform.position - transform.position;

        offset.y = 0f;

        float distance = offset.magnitude;

        if (distance <= SeperationDistance)
            return;

        Vector3 direction = offset.normalized;

        float moveDistance = Mathf.Min(
            Speed * Time.deltaTime,
            distance - SeperationDistance
        );

        Vector3 movement = direction * moveDistance;

        movement = separation.GetAllowedMovement(movement);

        transform.position += movement;

        Physics.SyncTransforms();
    }
}