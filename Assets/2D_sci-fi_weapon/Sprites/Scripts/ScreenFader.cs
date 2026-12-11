using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }

    [Tooltip("Magsisimula sa itim, tapos fade in pag nag-load ang scene")]
    public bool fadeInOnStart = false;
    public float startFadeDuration = 1f;

    private CanvasGroup group;

    void Awake()
    {
        Instance = this;
        group = GetComponent<CanvasGroup>();
        group.interactable = false;
        group.blocksRaycasts = false;
        group.alpha = fadeInOnStart ? 1f : 0f;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        if (fadeInOnStart) StartCoroutine(FadeIn(startFadeDuration));
    }

    public void SetBlack()
    {
        group.alpha = 1f;
        group.blocksRaycasts = true;
    }

    public IEnumerator FadeIn(float duration)  { return FadeTo(0f, duration); }
    public IEnumerator FadeOut(float duration) { return FadeTo(1f, duration); }

    public IEnumerator FadeTo(float target, float duration)
    {
        float start = group.alpha;
        float t = 0f;
        group.blocksRaycasts = true; // harangan ang click habang nagfa-fade

        while (t < duration)
        {
            t += Time.unscaledDeltaTime; // gumagana kahit timeScale = 0
            group.alpha = Mathf.Lerp(start, target, t / duration);
            yield return null;
        }

        group.alpha = target;
        group.blocksRaycasts = target > 0.5f;
    }
}