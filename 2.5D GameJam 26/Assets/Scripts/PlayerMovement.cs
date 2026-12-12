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

        bool hasHit = Physics.SphereCast(
            AttackPlaceHolder.transform.position,
            Radius,
            Vector3.right,
            out RaycastHit hit,
            Distance,
            layer,
            QueryTriggerInteraction.Ignore
        );

        if (!hasHit)
            return;

        CombatUnit target =
            hit.collider.GetComponentInParent<CombatUnit>();

        if (target == null || target.team == unit.team)
            return;

        if (!unit.IsEngaged)
        {
            unit.TryEngage(target);
        }

        if (unit.Opponent == target)
        {
            target.TakeDamage(10f);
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