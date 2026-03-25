using System;
using UnityEngine;

public class SoulMeter : MonoBehaviour
{
    [SerializeField] private float maxSoul = 100f;
    [SerializeField] private float enemyDeathRestoreAmount = 10f;
    [SerializeField] private float parryRestoreAmount = 15f;

    public float CurrentSoul { get; private set; }
    public float MaxSoul { get; private set; }

    public event Action<float, float> OnSoulChanged;

    private void Awake()
    {
        CurrentSoul = maxSoul;
        MaxSoul = maxSoul;
    }

    public void AddSoul(float amount)
    {
        CurrentSoul += amount;
        CurrentSoul = Mathf.Clamp(CurrentSoul, 0, MaxSoul);
        OnSoulChanged?.Invoke(CurrentSoul, MaxSoul);
    }

    public bool SpendSoul(float amount)
    {
        if (CurrentSoul < amount) return false;
        CurrentSoul -= amount;
        CurrentSoul = Mathf.Clamp(CurrentSoul, 0, MaxSoul);
        OnSoulChanged?.Invoke(CurrentSoul, MaxSoul);
        return true;
    }

    public void RestoreSoul(float amount)
    {
        AddSoul(amount);
    }

    public void RestoreOnParry()
    {
        AddSoul(parryRestoreAmount);
    }

    public void RestoreOnEnemyDeath()
    {
        AddSoul(enemyDeathRestoreAmount);
    }

    public bool HasAnySoul()
    {
        return CurrentSoul > 0;
    }

    public bool HasSoul(float amount)
    {
        return CurrentSoul >= amount;
    }

    public float GetSoulPercent()
    {
        return CurrentSoul / MaxSoul;
    }

    public void SetMaxSoul(float newMax)
    {
        MaxSoul = newMax;
        CurrentSoul = Mathf.Clamp(CurrentSoul, 0, MaxSoul);
        OnSoulChanged?.Invoke(CurrentSoul, MaxSoul);
    }
}
