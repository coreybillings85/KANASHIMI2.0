using UnityEngine;

public class EnemyDefense : MonoBehaviour
{
    [SerializeField] private float damageMultiplier = 1f;

    private void OnValidate()
    {
        damageMultiplier = Mathf.Clamp(damageMultiplier, 0f, 1f);
    }

    public float GetDamageMultiplier()
    {
        return damageMultiplier;
    }
}
