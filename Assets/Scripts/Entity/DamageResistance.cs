using UnityEngine;

public class DamageResistance : MonoBehaviour
{
    [SerializeField] private float physicalResistance = 0f;
    [SerializeField] private float fireResistance = 0f;
    [SerializeField] private float holyResistance = 0f;
    [SerializeField] private float voidResistance = 0f;
    [SerializeField] private float lightningResistance = 0f;
    [SerializeField] private float iceResistance = 0f;

    private void OnValidate()
    {
        physicalResistance = Mathf.Clamp(physicalResistance, 0f, 1f);
        fireResistance = Mathf.Clamp(fireResistance, 0f, 1f);
        holyResistance = Mathf.Clamp(holyResistance, 0f, 1f);
        voidResistance = Mathf.Clamp(voidResistance, 0f, 1f);
        lightningResistance = Mathf.Clamp(lightningResistance, 0f, 1f);
        iceResistance = Mathf.Clamp(iceResistance, 0f, 1f);
    }

    public float GetTotalResistance(DamageType damageType)
    {
        switch (damageType)
        {
            case DamageType.Physical: return physicalResistance;
            case DamageType.Fire: return fireResistance;
            case DamageType.Holy: return holyResistance;
            case DamageType.Void: return voidResistance;
            case DamageType.Lightning: return lightningResistance;
            case DamageType.Ice: return iceResistance;
            default: return 0f;
        }
    }
}
