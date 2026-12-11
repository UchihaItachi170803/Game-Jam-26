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
    public bool bIsEngagedChangeTarget  = false;

    [Header("Detection")]
    [SerializeField] private float detectionInterval = 0.2f;

    [Header("Debug")]
    [SerializeField] private State currentState;

    private CombatUnit unit;
    private CrowdSeparation separation;

    private float nextAttackTime;
    private float nextDetectionTime;

    private Collider2D[] detectedUnits = new Collider2D[64];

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
            bIsEngagedChangeTarget = true;

        }
        else
        {
            HandleIdle();
            bIsEngagedChangeTarget = false;
        }
    }

    private void FindTarget()
    {
        ContactFilter2D filter = new ContactFilter2D
        {
            useLayerMask = true,
            layerMask = targetLayer,
            useTriggers = false
        };

        int count = Physics2D.OverlapCircle(
            transform.position,
            chaseRange,
            filter,
            detectedUnits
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

            float distance =
                ((Vector2)candidate.transform.position -
                 (Vector2)transform.position).sqrMagnitude;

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
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            target.transform.position
        );

        if (distance > disengageRange)
        {
            unit.Disengage();
            currentState = State.Idle;
            return;
        }

        if (distance <= attackRange)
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
        Vector2 targetPosition,
        float stoppingDistance)
    {
        Vector2 offset =
            targetPosition - (Vector2)transform.position;

        float distance = offset.magnitude;

        if (distance <= stoppingDistance)
            return;

        float moveDistance = Mathf.Min(
            speed * Time.deltaTime,
            distance - stoppingDistance
        );

        Vector2 movement =
            offset.normalized * moveDistance;

        movement = separation.GetAllowedMovement(movement);

        transform.position += (Vector3)movement;

        Physics2D.SyncTransforms();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position, chaseRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position, attackRange);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(
            transform.position, disengageRange);
    }
}