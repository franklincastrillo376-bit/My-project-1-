using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class StoryImagePanel : MonoBehaviour
{
    public Image artImage;
    [Tooltip("Optional: puting Image na full screen para sa flash effect")]
    public Image flashOverlay;
    public float flashDuration = 0.2f;

    private CanvasGroup _group;
    private CanvasGroup group
    {
        get
        {
            if (_group == null) _group = GetComponent<CanvasGroup>();
            return _group;
        }
    }

    private RectTransform _artRect;
    private RectTransform artRect
    {
        get
        {
            if (_artRect == null) _artRect = artImage.rectTransform;
            return _artRect;
        }
    }

    void Awake()
    {
        group.alpha = 0f;
        group.blocksRaycasts = false;
        if (flashOverlay != null) flashOverlay.color = new Color(1f, 1f, 1f, 0f);
    }

    public void SetSprite(Sprite sprite, float alpha = 1f)
    {
        SwapSprite(sprite);
        artImage.color = Color.white;
        group.alpha = alpha;
    }

    // Kung nakikita na ang panel: dip sa itim (hindi lalabas ang scene sa likod).
    // Kung hindi pa: fade in.
    public IEnumerator Show(Sprite sprite, float fadeTime = 0.5f, bool waitForConfirm = false)
    {
        if (group.alpha > 0.01f)
        {
            yield return Tint(Color.black, fadeTime * 0.5f);
            SwapSprite(sprite);
            yield return Tint(Color.white, fadeTime * 0.5f);
        }
        else
        {
            SwapSprite(sprite);
            artImage.color = Color.white;
            yield return Fade(1f, fadeTime);
        }

        if (waitForConfirm) yield return WaitForConfirm();
    }

    // Mabilis na flash cut (para sa flashback images)
    public IEnumerator Flash(Sprite sprite, float hold = 0.4f)
    {
        SwapSprite(sprite);
        artImage.color = Color.white;
        group.alpha = 1f;

        if (flashOverlay != null)
        {
            float t = 0f;
            while (t < flashDuration)
            {
                t += Time.unscaledDeltaTime;
                flashOverlay.color = new Color(1f, 1f, 1f, 1f - t / flashDuration);
                yield return null;
            }
            flashOverlay.color = new Color(1f, 1f, 1f, 0f);
        }

        yield return new WaitForSecondsRealtime(hold);
    }

    public IEnumerator Hide(float fadeTime = 0.5f)
    {
        yield return Fade(0f, fadeTime);
    }

    public void HideInstant()
    {
        group.alpha = 0f;
        artImage.color = Color.white;
        ResetTransform();
    }

    public IEnumerator ZoomIn(Vector2 pivot, float targetScale, float duration)
    {
        artRect.pivot = pivot;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.SmoothStep(0f, 1f, t / duration);
            artRect.localScale = Vector3.one * Mathf.Lerp(1f, targetScale, p);
            yield return null;
        }
        artRect.localScale = Vector3.one * targetScale;
    }

    private void SwapSprite(Sprite sprite)
    {
        ResetTransform();
        if (sprite != null) artImage.sprite = sprite;
        else Debug.LogWarning("StoryImagePanel: sprite is null, gamit ulit ang dating art.", this);
    }

    private void ResetTransform()
    {
        artRect.pivot = new Vector2(0.5f, 0.5f);
        artRect.localScale = Vector3.one;
    }

    private IEnumerator Tint(Color target, float duration)
    {
        Color start = artImage.color;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            artImage.color = Color.Lerp(start, target, t / duration);
            yield return null;
        }
        artImage.color = target;
    }

    private IEnumerator Fade(float target, float duration)
    {
        float start = group.alpha;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(start, target, t / duration);
            yield return null;
        }
        group.alpha = target;
    }

    public static IEnumerator WaitForConfirm()
    {
        yield return null;
        while (Time.realtimeSinceStartup - DialogueManager.LastDialogueEndTime < 0.2f)
            yield return null;
        while (!GameInput.ConfirmPressed())
            yield return null;
    }
}