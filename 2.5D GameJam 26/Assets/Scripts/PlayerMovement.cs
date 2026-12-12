using UnityEngine;

[RequireComponent(typeof(CombatUnit))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float Speed = 5f;
    [SerializeField] private GameObject AttackPlaceHolder;

    [Header("Attack")]
    [SerializeField] private float Radius = 0.5f;
    [SerializeField] private float Distance = 5f;
    [SerializeField] private LayerMask layer;

    [Header("References")]
    [SerializeField] private CrowdSeparation separation;

    private CombatUnit unit;

    private void Awake()
    {
        unit = GetComponent<CombatUnit>();
    }

    private void Update()
    {
        Move();
        Attack();
    }

    void Move()
    {
        float vertical = Input.GetAxisRaw("Vertical");
        float horizontal = Input.GetAxisRaw("Horizontal");

        Vector3 direction = new Vector3(
            horizontal, 0f, vertical
        ).normalized;

        Vector3 movement = direction * Speed * Time.deltaTime;

        if (separation != null)
        {
            movement = separation.GetAllowedMovement(movement);
        }

        transform.position += movement;

        Physics.SyncTransforms();
    }

    void Attack()
    {
        if (!Input.GetKeyDown(KeyCode.Mouse0))
            return;

        if (AttackPlaceHolder == null)
            return;

        Vector3 start = AttackPlaceHolder.transform.position;
        Vector3 end = start + Vector3.right * Distance;

        Collider[] hits = Physics.OverlapCapsule(
            start,
            end,
            Radius,
            layer,
            QueryTriggerInteraction.Ignore
        );

        CombatUnit closestTarget = null;
        float closestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            CombatUnit target =
                hit.GetComponentInParent<CombatUnit>();

            if (target == null ||
                target == unit ||
                target.team == unit.team ||
                !target.IsAlive)
                continue;

            float distance =
                (target.transform.position - start).sqrMagnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTarget = target;
            }
        }

        if (closestTarget != null)
        {
            closestTarget.ForceEngage(unit);
            closestTarget.TakeDamage(10f);

            Debug.Log("Player attacked: " + closestTarget.name);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (AttackPlaceHolder == null)
            return;

        Gizmos.color = Color.red;

        Vector3 startPos = AttackPlaceHolder.transform.position;

        Vector3 endPos = startPos + Vector3.right * Distance;

        Gizmos.DrawWireSphere(startPos, Radius);
        Gizmos.DrawWireSphere(endPos, Radius);
        Gizmos.DrawLine(startPos, endPos);
    }
}