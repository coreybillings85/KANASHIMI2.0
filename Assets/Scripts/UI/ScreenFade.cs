using System.Collections;
using UnityEngine;

public class ScreenFade : MonoBehaviour
{
    public static ScreenFade Instance { get; private set; }

    [SerializeField] private UnityEngine.UI.Image fadeImage;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void FadeToWhite()
    {
        StartCoroutine(FadeCoroutine(Color.white));
    }

    public void FadeFromWhite()
    {
        StartCoroutine(FadeCoroutine(Color.clear));
    }

    private IEnumerator FadeCoroutine(Color targetColor)
    {
        Color startColor = fadeImage.color;
        float elapsed = 0f;
        float duration = 1f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            fadeImage.color = Color.Lerp(startColor, targetColor, elapsed / duration);
            yield return null;
        }

        fadeImage.color = targetColor;
    }
}
