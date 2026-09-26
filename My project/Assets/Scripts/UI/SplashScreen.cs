using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// Splash screen — Rupakov S. | 214.32
/// </summary>
public class SplashScreen : MonoBehaviour
{
    [Header("UI")]
    public CanvasGroup        splashCanvasGroup;
    public TextMeshProUGUI    authorText;
    public TextMeshProUGUI    groupText;

    [Header("Content")]
    public string authorName  = "Rupakov S.";
    public string groupNumber = "214.32";

    [Header("Timing")]
    public float fadeInDuration  = 0.8f;
    public float holdDuration    = 2.2f;
    public float fadeOutDuration = 0.7f;

    public event System.Action OnSplashFinished;

    private void Awake()
    {
        if (authorText) authorText.text = authorName;
        if (groupText)  groupText.text  = groupNumber;
        if (splashCanvasGroup) splashCanvasGroup.alpha = 0f;
    }

    private void Start() => StartCoroutine(PlaySplash());

    private IEnumerator PlaySplash()
    {
        yield return StartCoroutine(Fade(0f, 1f, fadeInDuration));
        yield return new WaitForSeconds(holdDuration);
        yield return StartCoroutine(Fade(1f, 0f, fadeOutDuration));
        splashCanvasGroup?.gameObject.SetActive(false);
        OnSplashFinished?.Invoke();
    }

    private IEnumerator Fade(float from, float to, float dur)
    {
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            if (splashCanvasGroup) splashCanvasGroup.alpha = Mathf.Lerp(from, to, t / dur);
            yield return null;
        }
        if (splashCanvasGroup) splashCanvasGroup.alpha = to;
    }

}


