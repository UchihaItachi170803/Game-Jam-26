using UnityEngine;

[RequireComponent(typeof(CombatUnit))]
[RequireComponent(typeof(CrowdSeparation))]
public class UnitAI : MonoBehaviour
{
    public enum State
    {
        Idle,
        Following,
        Chasing,
        Attacking
    }

    [Header("Movement")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private Transform followTarget;
    [SerializeField] private float followDistance = 2f;

    [Header("Combat")]
    [SerializeField] private float chaseRange = 8f;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float disengageRange = 12f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private LayerMask targetLayer;

    public bool bIsEngagedChangeTarget =>
        unit != null && unit.IsEngaged;

    [Header("Detection")]
    [SerializeField] private float detectionInterval = 0.2f;
    [SerializeField] private float detectionHeight = 0.5f;

    [Header("Debug")]
    [SerializeField] private State currentState;

    private CombatUnit unit;
    private CrowdSeparation separation;

    private float nextAttackTime;
    private float nextDetectionTime;

    private Collider[] detectedUnits = new Collider[64];

    private void Awake()
    {
        unit = GetComponent<CombatUnit>();
        separation = GetComponent<CrowdSeparation>();
    }

    private void Update()
    {
        if (!unit.IsAlive)
            return;

        if (!unit.IsEngaged &&
            Time.time >= nextDetectionTime)
        {
            FindTarget();

            nextDetectionTime =
                Time.time + detectionInterval;
        }

        if (unit.IsEngaged)
        {
            HandleCombat();
        }
        else
        {
            HandleIdle();
        }
    }

    private void FindTarget()
    {
        Vector3 origin = transform.position +
                         Vector3.up * detectionHeight;

        int count = Physics.OverlapSphereNonAlloc(
            origin,
            chaseRange,
            detectedUnits,
            targetLayer,
            QueryTriggerInteraction.Ignore
        );

        CombatUnit closestTarget = null;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            CombatUnit candidate =
                detectedUnits[i]
                .GetComponentInParent<CombatUnit>();

            if (candidate == null || candidate == unit)
                continue;

            if (candidate.team == unit.team)
                continue;

            if (candidate.IsEngaged || !candidate.IsAlive)
                continue;

            Vector3 offset =
                candidate.transform.position -
                transform.position;

            offset.y = 0f;

            float distance = offset.sqrMagnitude;

            if (distance > chaseRange * chaseRange)
                continue;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTarget = candidate;
            }
        }

        if (closestTarget != null)
        {
            unit.TryEngage(closestTarget);
        }
    }

    private void HandleCombat()
    {
        CombatUnit target = unit.Opponent;

        if (target == null || !target.IsAlive)
        {
            unit.Disengage();
            currentState = State.Idle;
            return;
        }

        Vector3 offset =
            target.transform.position - transform.position;

        offset.y = 0f;

        float distance = offset.magnitude;

        if (distance > disengageRange)
        {
            unit.Disengage();
            currentState = State.Idle;
            return;
        }

        if (distance <= attackRange + 0.001f)
        {
            currentState = State.Attacking;

            Attack(target);
        }
        else
        {
            currentState = State.Chasing;

            MoveTowards(
                target.transform.position,
                attackRange
            );
        }
    }

    private void Attack(CombatUnit target)
    {
        if (Time.time < nextAttackTime)
            return;

        target.TakeDamage(damage);

        nextAttackTime = Time.time + attackCooldown;
    }

    private void HandleIdle()
    {
        if (followTarget == null)
        {
            currentState = State.Idle;
            return;
        }

        currentState = State.Following;

        MoveTowards(
            followTarget.position,
            followDistance
        );
    }

    private void MoveTowards(
        Vector3 targetPosition,
        float stoppingDistance)
    {
        Vector3 offset =
            targetPosition - transform.position;

        offset.y = 0f;

        float distance = offset.magnitude;

        if (distance <= stoppingDistance)
            return;

        float moveDistance = Mathf.Min(
            speed * Time.deltaTime,
            distance - stoppingDistance
        );

        Vector3 movement =
            offset.normalized * moveDistance;

        movement = separation.GetAllowedMovement(movement);

        transform.position += movement;

        Physics.SyncTransforms();
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = transform.position +
                         Vector3.up * detectionHeight;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origin, chaseRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(origin, attackRange);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(origin, disengageRange);
    }
}