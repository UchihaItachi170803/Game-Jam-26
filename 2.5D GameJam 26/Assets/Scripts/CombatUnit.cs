using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public enum Team
{
    Friendly,
    Enemy
}


public class CombatUnit : MonoBehaviour
{
    public Team team;
    [SerializeField] private HitFlash FlashEffect;
    [SerializeField] private GameObject FloatingText;
    [SerializeField] private float maxHealth = 100f;
    private float newHealth;

    [SerializeField] private float knockBackForce;

    [Header("References")]
    [SerializeField] private Transform PlaceHolder;

    public float Health { get; private set; }

    public CombatUnit Opponent { get; private set; }

    public bool IsEngaged => Opponent != null;
    public bool IsAlive => Health > 0f;

    private void Awake()
    {
        Health = maxHealth;
        newHealth = maxHealth;
    }

    public bool TryEngage(CombatUnit target)
    {
        if (target == null || target == this)
            return false;

        if (!isActiveAndEnabled ||
            !target.isActiveAndEnabled)
            return false;

        if (!IsAlive || !target.IsAlive)
            return false;

        if (target.team == team)
            return false;

        if (IsEngaged || target.IsEngaged)
            return false;

        Opponent = target;
        target.Opponent = this;

        return true;
    }

    public void Disengage()
    {
        CombatUnit previousOpponent = Opponent;

        Opponent = null;

        if (previousOpponent != null &&
            previousOpponent.Opponent == this)
        {
            previousOpponent.Opponent = null;
        }
    }

    public void TakeDamage(float damage)
    {
        if (!IsAlive)
            return;
        transform.Translate(new Vector3(transform.position.x * - knockBackForce,
            0,transform.position.z));
        newHealth -= damage;
        FlashEffect.Flash();
        if(FloatingText != null)
        {
            FloatingTextInvoke();
        }

        Health = Mathf.Max(0, Health - damage);

        if (Health <= 0)
        {
            Disengage();
            Destroy(gameObject);
        }
    }

    void FloatingTextInvoke()
    {
        Instantiate(FloatingText,PlaceHolder.position, Quaternion.identity);
        FloatingText.GetComponent<TextMeshPro>().text = newHealth.ToString();

    }

    private void OnDisable()
    {
        Disengage();
    }
}