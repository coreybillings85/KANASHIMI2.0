using System;
using System.Collections;
using UnityEngine;

public enum EnemyMass
{
    Light,
    Medium,
    Heavy,
    Boss
}

public class EnemyBase : Entity, IDamageable
{
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float battleRange = 2f;
    [SerializeField] public EnemyMass mass = EnemyMass.Medium;
    [SerializeField] public bool canBeCountered = true;
    [SerializeField] public bool canBeStunned = true;
    [SerializeField] public string zoneID = "";
    [SerializeField] public bool isElite = false;
    [SerializeField] private float groundAcceleration = 10f;
    [SerializeField] private float groundDeceleration = 10f;

    public Transform cachedPlayerTransform { get; private set; }
    public bool PlayerDetected { get; private set; }
    public bool isStunned { get; set; }
    public bool isJuggled { get; set; }
    public float speedMultiplier { get; set; } = 1f;

    public Entity_Health health;
    public Entity_Combat combat;

    public event Action OnPlayerDetected;
    public event Action OnPlayerLost;

    protected override void Awake()
    {
        base.Awake();
        health = GetComponent<Entity_Health>();
        combat = GetComponent<Entity_Combat>();
        cachedPlayerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    public virtual void TakeDamage(float amount, DamageType damageType, Vector2 sourcePosition, bool isCrit = false)
    {
        if (IsDead) return;

        EnemyDefense enemyDefense = GetComponent<EnemyDefense>();
        if (enemyDefense != null)
            amount *= enemyDefense.GetDamageMultiplier();

        DamageResistance resistance = GetComponent<DamageResistance>();
        if (resistance != null)
            amount *= (1 - resistance.GetTotalResistance(damageType));

        health.TakeDamage(amount, damageType, sourcePosition, isCrit);

        Entity_VFX vfx = GetComponent<Entity_VFX>();
        if (vfx != null)
            vfx.PlayHitFlash();
    }

    public void ApplyHorizontalMovement(float targetSpeed)
    {
        if (isStunned) return;

        float currentX = Rb.linearVelocity.x;
        float newX;

        if (targetSpeed != 0)
            newX = Mathf.Lerp(currentX, targetSpeed, groundAcceleration * Time.deltaTime);
        else
            newX = Mathf.Lerp(currentX, 0, groundDeceleration * Time.deltaTime);

        SetVelocity(newX * speedMultiplier, Rb.linearVelocity.y);
    }

    public void ApplySlow(float multiplier, float duration)
    {
        StartCoroutine(SlowCoroutine(multiplier, duration));
    }

    private IEnumerator SlowCoroutine(float multiplier, float duration)
    {
        speedMultiplier = multiplier;
        yield return new WaitForSeconds(duration);
        speedMultiplier = 1f;
    }

    public void ApplyUpheavalLaunch(float forceX, float forceY)
    {
        if (mass == EnemyMass.Boss) return;
        SetVelocity(forceX, forceY);
        isJuggled = true;
    }

    public virtual void ResetEnemy()
    {
        isStunned = false;
        isJuggled = false;
        speedMultiplier = 1f;
        if (health != null) health.RestoreFullHealth();
    }

    protected void DetectPlayer()
    {
        if (cachedPlayerTransform == null) return;

        float distance = Vector2.Distance(transform.position, cachedPlayerTransform.position);

        if (distance < detectionRange && !PlayerDetected)
        {
            PlayerDetected = true;
            OnPlayerDetected?.Invoke();
        }
        else if (distance > detectionRange && PlayerDetected)
        {
            PlayerDetected = false;
            OnPlayerLost?.Invoke();
        }
    }
}
