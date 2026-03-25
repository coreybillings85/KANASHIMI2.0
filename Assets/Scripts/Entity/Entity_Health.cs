using System;
using System.Collections;
using UnityEngine;

public class Entity_Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private bool isPlayerDeath = false;
    [SerializeField] private bool hasIframes = false;
    [SerializeField] private float iframeDuration = 1.5f;
    [SerializeField] private float knockbackForceX = 8f;
    [SerializeField] private float knockbackForceY = 3f;
    [SerializeField] private float knockbackDamageScale = 0f;
    [SerializeField] private string deathAnimTrigger = "Death";
    [SerializeField] private float deathDestroyDelay = 1.5f;
    [SerializeField] private float airDeathGravityScale = 5f;
    [SerializeField] private float maxAirDeathFallTime = 2f;
    [SerializeField] private float fadeDelay = 0.5f;

    public float CurrentHealth { get; private set; }
    public float MaxHealth { get; private set; }
    public bool IsInvincible { get; private set; }
    public float DamageReduction { get; set; }
    public float ExposedDamageMultiplier { get; set; } = 1f;
    public Vector2 LastDamageSource { get; private set; }

    public event Action<float> OnDamageTaken;
    public event Action OnDeath;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        MaxHealth = maxHealth;
        DamageReduction = 0f;
    }

    public void TakeDamage(float amount, DamageType damageType, Vector2 sourcePosition, bool isCrit = false)
    {
        if (IsInvincible) return;

        LastDamageSource = sourcePosition;
        amount *= ExposedDamageMultiplier;
        amount *= (1f - DamageReduction);
        ReduceHealth(amount);
        ApplyKnockback(sourcePosition, knockbackForceX, knockbackForceY);

        if (hasIframes)
            StartCoroutine(IframeCoroutine());

        OnDamageTaken?.Invoke(amount);

        if (CurrentHealth <= 0)
            Die();
    }

    private void ReduceHealth(float amount)
    {
        CurrentHealth -= amount;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);
    }

    public void Heal(float amount)
    {
        CurrentHealth += amount;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);
    }

    public void RestoreFullHealth()
    {
        CurrentHealth = MaxHealth;
    }

    public void SetMaxHealth(float newMax)
    {
        MaxHealth = newMax;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);
    }

    public void ApplyKnockback(Vector2 sourcePosition, float forceX, float forceY)
    {
        Entity entity = GetComponent<Entity>();
        if (entity == null) return;

        float dirX = sourcePosition.x < transform.position.x ? 1 : -1;
        entity.SetVelocity(dirX * forceX, forceY);
    }

    private void Die()
    {
        Entity entity = GetComponent<Entity>();
        if (entity != null)
            entity.IsDead = true;

        Animator animator = GetComponent<Animator>();
        if (animator != null)
            animator.SetTrigger(deathAnimTrigger);

        OnDeath?.Invoke();

        if (isPlayerDeath)
            StartCoroutine(PlayerDeathCoroutine());
        else
            StartCoroutine(EnemyDeathCoroutine());
    }

    private IEnumerator IframeCoroutine()
    {
        IsInvincible = true;
        yield return new WaitForSeconds(iframeDuration);
        IsInvincible = false;
    }

    private IEnumerator EnemyDeathCoroutine()
    {
        yield return new WaitForSeconds(deathDestroyDelay);
        Destroy(gameObject);
    }

    private IEnumerator PlayerDeathCoroutine()
    {
        yield return new WaitForSeconds(fadeDelay);
        ScreenFade.Instance?.FadeToWhite();
    }
}
