using UnityEngine;

public interface IDamageable
{
    void TakeDamage(float amount, DamageType damageType, Vector2 sourcePosition, bool isCrit = false);
}
