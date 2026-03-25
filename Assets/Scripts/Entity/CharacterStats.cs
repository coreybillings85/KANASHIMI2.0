using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    [SerializeField] private float strength = 10f;
    [SerializeField] private float agility = 10f;
    [SerializeField] private float spirit = 10f;
    [SerializeField] private float defense = 10f;
    [SerializeField] private float statBonusMultiplier = 0.1f;

    public float Strength { get; private set; }
    public float Agility { get; private set; }
    public float Spirit { get; private set; }
    public float Defense { get; private set; }

    private void Awake()
    {
        Strength = strength;
        Agility = agility;
        Spirit = spirit;
        Defense = defense;
    }

    public void AddBonus(string stat, float amount)
    {
        if (stat == "Strength") Strength += amount;
        if (stat == "Agility") Agility += amount;
        if (stat == "Spirit") Spirit += amount;
        if (stat == "Defense") Defense += amount;
    }

    public void RemoveBonus(string stat, float amount)
    {
        if (stat == "Strength") Strength -= amount;
        if (stat == "Agility") Agility -= amount;
        if (stat == "Spirit") Spirit -= amount;
        if (stat == "Defense") Defense -= amount;
    }

    public float GetAttackBonus()
    {
        return (Strength - 10f) * statBonusMultiplier;
    }

    public float GetCritBonus()
    {
        return (Agility - 10f) * statBonusMultiplier;
    }

    public float GetMoveSpeedBonus()
    {
        return (Agility - 10f) * statBonusMultiplier;
    }

    public float GetElementalMultiplier()
    {
        return 1f + (Spirit - 10f) * statBonusMultiplier;
    }

    public float GetDamageReduction()
    {
        return (Defense - 10f) * statBonusMultiplier;
    }

    public float GetHealthBonus()
    {
        return (Defense - 10f) * statBonusMultiplier;
    }

    public float GetSoulBonus()
    {
        return (Spirit - 10f) * statBonusMultiplier;
    }
}
