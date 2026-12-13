using TMPro;
using UnityEngine;
using FirstGearGames.SmoothCameraShaker;
using UnityEngine.Rendering.Universal;

public enum Team
{
    Friendly,
    Enemy
}

public class CombatUnit : MonoBehaviour
{
    public Team team;

    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Effects")]
    [SerializeField] private HitFlash FlashEffect;
    [SerializeField] private GameObject FloatingText;

    [Header("Knockback")]
    [SerializeField] private float knockBackForce = 1f;

    [Header("References")]
    [SerializeField] private Transform UIPlaceHolder;
    [SerializeField] private ShakeData shakeData;
    [SerializeField] private Animator hurtAnim;
    [SerializeField] private GameObject WinUI;

    private CrowdSeparation separation;

    public float Health { get; private set; }

    public CombatUnit Opponent { get; private set; }

    public bool IsEngaged => Opponent != null;
    public bool IsAlive => Health > 0f;

    private void Awake()
    {
        Health = maxHealth;

        separation = GetComponent<CrowdSeparation>();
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

    public void TakeDamage(float damage,CombatUnit attacker = null)
    {
        if (!IsAlive)
            return;

        Health = Mathf.Max(0, Health - damage);
        

        if (FlashEffect != null)
        {
            FlashEffect.Flash();
        }

        if(hurtAnim != null)
        {
            hurtAnim.Play("Hurt");
        }

        ApplyKnockback();

        FloatingTextInvoke();

        if (Health <= 0)
        {
            Disengage();
            if(WinUI != null)
            {
                WinUI.SetActive(true);
            }
            Destroy(gameObject);
        }
        if (shakeData != null)
        {
            CameraShakerHandler.Shake(shakeData);
        }
    }

    private void ApplyKnockback()
    {
        if (Opponent == null || separation == null)
            return;

        
        Vector3 direction =
            transform.position - Opponent.transform.position;

        direction.y = 0f;
        direction.Normalize();

        
        Vector3 movement = direction * knockBackForce;

        Physics.SyncTransforms();

        
        movement = separation.GetAllowedMovement(movement);

        transform.position += movement;

        Physics.SyncTransforms();
    }

    private void FloatingTextInvoke()
    {
        if (FloatingText == null || UIPlaceHolder == null)
            return;

        GameObject instance = Instantiate(
            FloatingText,
            UIPlaceHolder.position,
            Quaternion.identity
        );

        TextMeshPro text =
            instance.GetComponentInChildren<TextMeshPro>();

        if (text != null)
        {
            text.text = Health.ToString("0");
        }
    }
    public bool ForceEngage(CombatUnit target)
    {
        if (target == null || target == this)
            return false;

        if (!IsAlive || !target.IsAlive)
            return false;

        if (!isActiveAndEnabled ||
            !target.isActiveAndEnabled)
            return false;

        if (target.team == team)
            return false;

        if (Opponent == target)
            return true;


        Disengage();
        target.Disengage();
        return TryEngage(target);
    }
    private void OnDisable()
    {
        Disengage();
    }
}