using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(CrowdSeparation))]
[RequireComponent(typeof(UnitAI))]
public class NPCMovement : MonoBehaviour
{
    [Header("Recruitment")]
    [SerializeField] private float recruitmentRadius = 3f;
    [SerializeField] private bool isRecruited = false;

    [Header("Movement")]
    [SerializeField] private float Speed = 3f;
    [SerializeField] private float SeperationDistance = 4f;

    [Header("References")]
    [SerializeField] private GameObject m_Target;

    private CrowdSeparation separation;
    private UnitAI AI;
    private Transform player;

    public bool IsRecruited => isRecruited;

    private void Awake()
    {
        separation = GetComponent<CrowdSeparation>();
        AI = GetComponent<UnitAI>();
    }

    private void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;

        if (isRecruited && player != null)
            m_Target = player.gameObject;
    }

    private void Update()
    {
        if (!isRecruited)
        {
            CheckRecruitment();

            if (!isRecruited)
                return;
        }

        if (m_Target == null ||
            !AI.isActiveAndEnabled ||
            AI.bIsEngagedChangeTarget)
            return;

        FollowPlayer();
    }

    private void CheckRecruitment()
    {
        if (player == null)
            return;

        Vector3 offset =
            player.position - transform.position;

        offset.y = 0f;

        if (offset.sqrMagnitude <=
            recruitmentRadius * recruitmentRadius)
        {
            Recruit();
        }
    }

    private void Recruit()
    {
        isRecruited = true;
        m_Target = player.gameObject;

        Debug.Log(gameObject.name + " joined the army!");
    }

    private void FollowPlayer()
    {
        Vector3 offset =
            m_Target.transform.position - transform.position;

        offset.y = 0f;

        float distance = offset.magnitude;

        if (distance <= SeperationDistance)
            return;

        float moveDistance = Mathf.Min(
            Speed * Time.deltaTime,
            distance - SeperationDistance
        );

        Vector3 movement =
            offset.normalized * moveDistance;

        movement = separation.GetAllowedMovement(movement);

        transform.position += movement;

        Physics.SyncTransforms();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = isRecruited
            ? Color.green
            : Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            recruitmentRadius
        );
    }
}