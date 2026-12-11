using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float Speed;
    [SerializeField] private GameObject AttackPlaceHolder;

    [Header("Circle")]
    [SerializeField] private float Radius;
    [SerializeField] private float Distance = 5f;
    [SerializeField] private LayerMask layer;
    private CombatUnit unit;

    [Header("References")]
    [SerializeField] private CrowdSeparation separation;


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
        float Horizontal = Input.GetAxisRaw("Horizontal");

  
        Vector2 Direction = new Vector2(Horizontal, vertical);
        Direction = Direction.normalized;

        transform.Translate(Direction* Speed * Time.deltaTime);
       // separation.bIsSeperated = false;
    }

    void Attack()
    {
        if (!Input.GetKeyDown(KeyCode.Mouse0))
            return;

        RaycastHit2D hit = Physics2D.CircleCast(
            AttackPlaceHolder.transform.position,
            Radius,
            Vector2.right,
            Distance,
            layer
        );

        if (hit.collider == null)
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
        if (AttackPlaceHolder == null) return;

        Gizmos.color = Color.red;

        Vector3 startPos = AttackPlaceHolder.transform.position;
        Vector3 endPos = startPos + (Vector3)(Vector2.right * Distance);

        
        Gizmos.DrawWireSphere(startPos, Radius);
        Gizmos.DrawWireSphere(endPos, Radius);
        Gizmos.DrawLine(startPos, endPos);
    }
}
