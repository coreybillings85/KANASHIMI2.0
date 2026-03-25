using System.Collections;
using UnityEngine;

public class Entity_VFX : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private float flashDuration = 0.1f;
    [SerializeField] private Color hitColor = Color.white;
    [SerializeField] private SpriteRenderer secondSr;
    [SerializeField] private Color counterPulseColor = Color.yellow;
    [SerializeField] private Color smitePulseColor = Color.cyan;

    private Color originalColor;
    private Color secondOriginalColor;

    private void Awake()
    {
        if (sr != null) originalColor = sr.color;
        if (secondSr != null) secondOriginalColor = secondSr.color;
    }

    public void PlayHitFlash()
    {
        if (sr == null) return;
        StartCoroutine(HitFlashCoroutine());
    }

    public void PlayCounterPulse()
    {
        if (secondSr == null) return;
        StartCoroutine(PulseCoroutine(secondSr, counterPulseColor, secondOriginalColor));
    }

    public void PlaySmitePulse()
    {
        if (secondSr == null) return;
        StartCoroutine(PulseCoroutine(secondSr, smitePulseColor, secondOriginalColor));
    }

    private IEnumerator HitFlashCoroutine()
    {
        sr.color = hitColor;
        yield return new WaitForSeconds(flashDuration);
        sr.color = originalColor;
    }

    private IEnumerator PulseCoroutine(SpriteRenderer target, Color pulseColor, Color returnColor)
    {
        target.color = pulseColor;
        yield return new WaitForSeconds(flashDuration);
        target.color = returnColor;
    }
}
