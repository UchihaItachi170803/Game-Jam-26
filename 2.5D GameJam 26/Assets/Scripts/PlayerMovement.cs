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
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer Renderer;
    [SerializeField] private GameObject InstructionUI;

    private bool bIsAttacking = false;

    private CombatUnit unit;

    private void Awake()
    {
        unit = GetComponent<CombatUnit>();
        animator = GetComponent<Animator>();
        if(InstructionUI)
        {
            InstructionUI.SetActive(true);
            Time.timeScale = 0.0f;

        }
    }

    private void Update()
    {
        Move();
        Attack();
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            InstructionUI.SetActive(false);
            Time.timeScale = 1.0f;
        }
    }

    void Move()
    {
        float vertical = Input.GetAxisRaw("Vertical");
        float horizontal = Input.GetAxisRaw("Horizontal");

        if(horizontal > 0)
        {
            Renderer.flipX = true;
        }
        if(horizontal < 0)
        {
            Renderer.flipX = false;
        }

        Vector3 direction = new Vector3(
            horizontal, 0f, vertical
        ).normalized;

        Vector3 movement = direction * Speed * Time.deltaTime;

        if (separation != null)
        {
            movement = separation.GetAllowedMovement(movement);
        }

        transform.position += movement;
        if(vertical != 0f || horizontal != 0f && bIsAttacking != true)
        {
            animator.Play("Walk");
        }
        else if(bIsAttacking != true)
        {
            animator.Play("Idle");
        }
        Physics.SyncTransforms();
    }

    public void NotAttacking()
    {
        bIsAttacking = false;
    }
    void Attack()
    {
        if (!Input.GetKeyDown(KeyCode.Mouse0))
            return;

        if (AttackPlaceHolder == null)
            return;
        if(Input.GetKeyDown(KeyCode.Mouse0))
        {
            bIsAttacking = true;
            animator.Play("Attack");
        }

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