using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    [SerializeField] private float lifetime = 4f;
    [SerializeField] private float hitRadius = 0.08f;

    private CombatUnit owner;
    private Team ownerTeam;

    private Vector3 direction;
    private float damage;
    private float speed;
    private LayerMask targetLayer;

    private bool initialized;

    private RaycastHit[] hits = new RaycastHit[16];

    public void Initialize(CombatUnit owner,Vector3 direction,float damage,float speed,LayerMask targetLayer)
    {
        this.owner = owner;
        this.ownerTeam = owner.team;
        this.direction = direction.normalized;
        this.damage = damage;
        this.speed = speed;
        this.targetLayer = targetLayer;
        //transform.rotation = Quaternion.Euler()
        initialized = true;

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (!initialized)
            return;

        float moveDistance = speed * Time.deltaTime;

        int count = Physics.SphereCastNonAlloc(
            transform.position,
            hitRadius,
            direction,
            hits,
            moveDistance,
            targetLayer,
            QueryTriggerInteraction.Ignore
        );

        CombatUnit closestTarget = null;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            CombatUnit target = hits[i].collider
                .GetComponentInParent<CombatUnit>();

            if (target == null ||
                target == owner ||
                target.team == ownerTeam ||
                !target.IsAlive)
                continue;

            if (hits[i].distance < closestDistance)
            {
                closestDistance = hits[i].distance;
                closestTarget = target;
            }
        }

        if (closestTarget != null)
        {
            closestTarget.TakeDamage(damage, owner);

            Destroy(gameObject);
            return;
        }

        transform.position += direction * moveDistance;
    }
}