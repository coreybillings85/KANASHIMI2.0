using System.Collections.Generic;
using UnityEngine;

public class Entity_Combat : MonoBehaviour
{
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float minDamage = 8f;
    [SerializeField] private float maxDamage = 14f;
    [SerializeField] private float critChance = 0.1f;
    [SerializeField] private float critMultiplier = 2f;
    [SerializeField] private float hitboxWidth = 1.2f;
    [SerializeField] private float hitboxHeight = 0.8f;
    [SerializeField] private LayerMask whatIsTarget;
    [SerializeField] private float chargeDashDamage = 20f;
    [SerializeField] public float bonusCritChance = 0f;

    private HashSet<Collider2D> hitTargets = new HashSet<Collider2D>();
    private bool chargeDashActive = false;
    private Entity entity;

    private void Awake()
    {
        entity = GetComponent<Entity>();
    }

    public void PerformAttack()
    {
        hitTargets.Clear();

        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, new Vector2(hitboxWidth * entity.facingDirection, hitboxHeight), 0, whatIsTarget);

        foreach (Collider2D col in hits)
        {
            if (hitTargets.Contains(col)) continue;
            hitTargets.Add(col);

            IDamageable damageable = col.GetComponent<IDamageable>();
            if (damageable != null)
            {
                bool isCrit = RollCrit();
                damageable.TakeDamage(RollDamage(), DamageType.Physical, transform.position, isCrit);
            }
        }
    }

    private float RollDamage()
    {
        return Random.Range(minDamage, maxDamage);
    }

    private bool RollCrit()
    {
        return Random.value < (critChance + bonusCritChance);
    }

    public void StartChargeDash()
    {
        hitTargets.Clear();
        chargeDashActive = true;
    }

    public void EndChargeDash()
    {
        chargeDashActive = false;
        hitTargets.Clear();
    }

    private void FixedUpdate()
    {
        if (!chargeDashActive) return;

        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, new Vector2(hitboxWidth, hitboxHeight), 0, whatIsTarget);

        foreach (Collider2D col in hits)
        {
            if (hitTargets.Contains(col)) continue;
            hitTargets.Add(col);

            IDamageable damageable = col.GetComponent<IDamageable>();
            if (damageable != null)
                damageable.TakeDamage(chargeDashDamage, DamageType.Physical, transform.position, false);
        }
    }

    protected virtual void OnDrawGizmos()
    {
        Gizmos.color = chargeDashActive ? Color.red : Color.white;
        Gizmos.DrawWireCube(transform.position, new Vector3(hitboxWidth, hitboxHeight, 0));
    }
}
