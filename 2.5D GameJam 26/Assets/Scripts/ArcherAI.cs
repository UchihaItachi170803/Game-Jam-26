using UnityEngine;

[RequireComponent(typeof(CombatUnit))]
[RequireComponent(typeof(CrowdSeparation))]
public class ArcherAI : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float retreatSpeed = 2.5f;

    [Header("Combat")]
    [SerializeField] private float detectionRange = 12f;
    [SerializeField] private float attackRange = 8f;
    [SerializeField] private float minimumRange = 4f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private LayerMask targetLayer;

    [Header("Projectile")]
    [SerializeField] private ArrowProjectile arrowPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float arrowSpeed = 15f;
    [SerializeField] private float aimHeight = 0.8f;

    [Header("Detection")]
    [SerializeField] private float detectionInterval = 0.2f;

    private CombatUnit unit;
    private CombatUnit target;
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

        if (Time.time >= nextDetectionTime)
        {
            FindTarget();

            nextDetectionTime =
                Time.time + detectionInterval;
        }

        if (target == null || !target.IsAlive)
            return;

        Vector3 offset =
            target.transform.position - transform.position;

        offset.y = 0f;

        float distance = offset.magnitude;

        if (distance > detectionRange)
        {
            target = null;
            return;
        }

        Vector3 direction = offset.normalized;

        
        if (distance < minimumRange)
        {
            float moveDistance = Mathf.Min(
                retreatSpeed * Time.deltaTime,
                minimumRange - distance
            );

            Move(-direction * moveDistance);
        }

        
        else if (distance > attackRange)
        {
            float moveDistance = Mathf.Min(
                moveSpeed * Time.deltaTime,
                distance - attackRange
            );

            Move(direction * moveDistance);
        }

        
        if (distance <= attackRange)
        {
            Shoot();
        }
    }

    private void FindTarget()
    {
        int count = Physics.OverlapSphereNonAlloc(
            transform.position + Vector3.up * aimHeight,
            detectionRange,
            detectedUnits,
            targetLayer,
            QueryTriggerInteraction.Ignore
        );

        CombatUnit closestTarget = null;

        float closestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            CombatUnit candidate = detectedUnits[i]
                .GetComponentInParent<CombatUnit>();

            if (candidate == null ||
                candidate == unit ||
                !candidate.IsAlive ||
                !candidate.isActiveAndEnabled ||
                candidate.team == unit.team)
                continue;

            Vector3 offset =
                candidate.transform.position -
                transform.position;

            offset.y = 0f;

            float distance = offset.sqrMagnitude;

            if (distance > detectionRange * detectionRange)
                continue;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTarget = candidate;
            }
        }

        target = closestTarget;
    }

    private void Move(Vector3 movement)
    {
        movement = separation.GetAllowedMovement(movement);

        transform.position += movement;

        Physics.SyncTransforms();
    }

    private void Shoot()
    {
        if (Time.time < nextAttackTime)
            return;

        if (arrowPrefab == null || firePoint == null)
            return;

        Vector3 aimPosition =
            target.transform.position +
            Vector3.up * aimHeight;

        Vector3 direction =
            (aimPosition - firePoint.position).normalized;

        if (direction.sqrMagnitude < 0.0001f)
            return;

        ArrowProjectile arrow = Instantiate(
            arrowPrefab,
            firePoint.position,
            Quaternion.LookRotation(direction)
        );

        arrow.Initialize(
            unit,
            direction,
            damage,
            arrowSpeed,
            targetLayer
        );

        nextAttackTime = Time.time + attackCooldown;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position, detectionRange);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(
            transform.position, attackRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position, minimumRange);
    }
}